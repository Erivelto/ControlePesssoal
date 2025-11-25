using ControlePesssoal.Api.Repositorio.Interface;
using Dapper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ControlePesssoal.Api.Repositorio
{
	public class RepositorioDapper<T> : IRepositorioDapper<T> where T : class
	{
		private readonly Func<IDbConnection> _connectionFactory;
		private readonly string _tableName;
		private readonly string _keyName;
		private readonly bool _keyIsIdentity;

		// Names to always exclude from SQL generation
		private static readonly HashSet<string> AlwaysExcludePropertyNames = new(StringComparer.OrdinalIgnoreCase)
		{
			"Historicos",
			"PessoaCobrancaHistorico"
		};

		public RepositorioDapper(Func<IDbConnection> connectionFactory, string tableName, string keyName = "Id", bool keyIsIdentity = true)
		{
			_connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
			_tableName = ValidateSqlName(tableName);
			_keyName = ValidateSqlName(keyName);
			_keyIsIdentity = keyIsIdentity;
		}

		public async Task<IEnumerable<T>> GetAllAsync()
		{
			using var db = _connectionFactory();
			var sql = $"SELECT * FROM [{_tableName}]";
			return await db.QueryAsync<T>(sql);
		}

		public async Task<T?> GetByIdAsync(object id)
		{
			using var db = _connectionFactory();
			var sql = $"SELECT * FROM [{_tableName}] WHERE [{_keyName}] = @Id";
			return await db.QueryFirstOrDefaultAsync<T>(sql, new { Id = id });
		}

		public async Task<object?> InsertAsync(T entity)
		{
			try
			{
				if (entity == null) throw new ArgumentNullException(nameof(entity));

				var props = GetWriteableProperties();
				// Exclude key for identity inserts
				if (_keyIsIdentity)
				{
					props = props.Where(p => !string.Equals(p.Name, _keyName, StringComparison.OrdinalIgnoreCase)).ToArray();
				}

				var insertProps = props
						.Where(p => !string.Equals(p.Name, "Id", StringComparison.OrdinalIgnoreCase)
								 && !string.Equals(p.Name, "Codigo", StringComparison.OrdinalIgnoreCase))
						.ToArray();

				var columnNames = insertProps.Select(p => $"[{p.Name}]");
				var paramNames = insertProps.Select(p => "@" + p.Name);

				var sql = new StringBuilder();
				sql.Append($"INSERT INTO [{_tableName}] ({string.Join(", ", columnNames)}) ");
				sql.Append($"VALUES ({string.Join(", ", paramNames)});");

				// Try to return identity for SQL Server
				if (_keyIsIdentity)
				{
					sql.Append("SELECT CAST(SCOPE_IDENTITY() AS bigint);");
					using var db = _connectionFactory();
					var parameters = BuildParameterObject(entity, insertProps); // use insertProps
					return await db.ExecuteScalarAsync<object>(sql.ToString(), parameters);
				}
				else
				{
					using var db = _connectionFactory();
					var parameters = BuildParameterObject(entity, insertProps); // use insertProps
					await db.ExecuteAsync(sql.ToString(), parameters);
					return null;
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		public async Task<int> UpdateAsync(T entity)
		{
			try
			{
				if (entity == null) throw new ArgumentNullException(nameof(entity));

				var props = GetWriteableProperties()
							 .Where(p => !string.Equals(p.Name, _keyName, StringComparison.OrdinalIgnoreCase))
							 .ToArray();
				if (!props.Any()) return 0;

				var setClauses = props.Select(p => $"[{p.Name}] = @{p.Name}");
				var sql = $"UPDATE [{_tableName}] SET {string.Join(", ", setClauses)} WHERE [{_keyName}] = @{_keyName}";

				// Find the key property (case-insensitive)
				var keyProp = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
									   .FirstOrDefault(p => string.Equals(p.Name, _keyName, StringComparison.OrdinalIgnoreCase));
				if (keyProp == null) throw new InvalidOperationException($"Key property '{_keyName}' not found on type {typeof(T).Name}");

				// Include key property when building parameters so @KeyName is present
				var parameters = BuildParameterObject(entity, props.Concat(new[] { keyProp }));

				using var db = _connectionFactory();
				return await db.ExecuteAsync(sql, parameters);
			}
			catch (Exception ex)
			{

				throw;
			}

		}

		public async Task<int> DeleteAsync(object id)
		{
			using var db = _connectionFactory();
			var sql = $"DELETE FROM [{_tableName}] WHERE [{_keyName}] = @Id";
			return await db.ExecuteAsync(sql, new { Id = id });
		}

		#region Helpers

		/// <summary>
		/// Returns public read/write properties filtered to exclude:
		/// - [NotMapped] properties
		/// - Always excluded names (Historicos, PessoaCobrancaHistorico)
		/// - Complex types and collections (except string and byte[])
		/// </summary>
		private static PropertyInfo[] GetWriteableProperties()
			=> typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
						.Where(p => p.CanRead && p.CanWrite)
						.Where(p => p.GetCustomAttribute<NotMappedAttribute>() == null)
						.Where(p => !AlwaysExcludePropertyNames.Contains(p.Name))
						.Where(p => IsSimpleType(p.PropertyType))
						.ToArray();

		private static object BuildParameterObject(T entity, IEnumerable<PropertyInfo> props)
		{
			var parameters = new DynamicParameters();
			foreach (var p in props)
			{
				parameters.Add(p.Name, p.GetValue(entity));
			}
			return parameters;
		}

		private static string ValidateSqlName(string name)
		{
			if (string.IsNullOrWhiteSpace(name))
				throw new ArgumentException("Name cannot be null or whitespace.", nameof(name));

			// Basic validation: allow letters, digits, underscore and dot (for schema.table)
			if (!Regex.IsMatch(name, @"^[\w\.]+$"))
				throw new ArgumentException("Invalid name. Only letters, digits, underscore and dot are allowed.", nameof(name));

			return name;
		}

		private static bool IsSimpleType(Type type)
		{
			var underlying = Nullable.GetUnderlyingType(type) ?? type;

			// treat common DB mappable types as simple
			if (underlying.IsEnum) return true;
			if (underlying.IsPrimitive) return true;
			if (underlying == typeof(string)) return true;
			if (underlying == typeof(decimal)) return true;
			if (underlying == typeof(DateTime)) return true;
			if (underlying == typeof(DateTimeOffset)) return true;
			if (underlying == typeof(Guid)) return true;
			if (underlying == typeof(TimeSpan)) return true;
			if (underlying == typeof(byte[])) return true;

			// exclude collections (except string which is handled above)
			if (typeof(IEnumerable).IsAssignableFrom(underlying) && underlying != typeof(string))
				return false;

			// exclude classes (POCOs)
			if (underlying.IsClass) return false;

			// structs/value types are acceptable
			return true;
		}

		#endregion
	}
}