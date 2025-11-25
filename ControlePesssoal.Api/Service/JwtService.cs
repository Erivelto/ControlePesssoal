using ControlePesssoal.Api.Model;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ControlePesssoal.Api.Service
{
	public interface IJwtService
	{
		string GenerateToken(Usuario usuario);
		string GenerateRefreshToken();
		ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
	}

	public class JwtService : IJwtService
	{
		private readonly JwtSettings _settings;

		public JwtService(IOptions<JwtSettings> options)
		{
			_settings = options.Value ?? throw new ArgumentNullException(nameof(options));
			if (string.IsNullOrWhiteSpace(_settings.SecretKey))
				throw new InvalidOperationException("JwtSettings:SecretKey is missing or empty.");
		}

		/// <summary>
		/// Gera um token JWT para o usuário
		/// </summary>
		public string GenerateToken(Usuario usuario)
		{
			var keyBytes = Encoding.UTF8.GetBytes(_settings.SecretKey);
			var creds = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);

			var claims = new[]
			{
				new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
				new Claim(ClaimTypes.Name, usuario.User),
				new Claim(ClaimTypes.Role, usuario.Tipo)
			};

			var token = new JwtSecurityToken(
				issuer: _settings.Issuer,
				audience: _settings.Audience,
				claims: claims,
				expires: DateTime.UtcNow.AddMinutes(_settings.ExpirationInMinutes),
				signingCredentials: creds);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}

		/// <summary>
		/// Gera um refresh token aleatório
		/// </summary>
		public string GenerateRefreshToken()
		{
			var randomNumber = new byte[64];
			using var rng = RandomNumberGenerator.Create();
			rng.GetBytes(randomNumber);
			return Convert.ToBase64String(randomNumber);
		}

		/// <summary>
		/// Obtém o principal de um token expirado (para refresh)
		/// </summary>
		public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
		{
			var tokenValidationParameters = new TokenValidationParameters
			{
				ValidateIssuer = true,
				ValidateAudience = true,
				ValidateLifetime = false, // Não validar expiração
				ValidateIssuerSigningKey = true,
				ValidIssuer = _settings.Issuer,
				ValidAudience = _settings.Audience,
				IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey))
			};

			var tokenHandler = new JwtSecurityTokenHandler();

			try
			{
				var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);

				if (securityToken is not JwtSecurityToken jwtSecurityToken ||
					!jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
				{
					return null;
				}

				return principal;
			}
			catch
			{
				return null;
			}
		}
	}
}
