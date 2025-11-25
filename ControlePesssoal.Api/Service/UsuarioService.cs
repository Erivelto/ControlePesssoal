using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Repositorio.Interface;
using ControlePesssoal.Api.Service.Interface;

namespace ControlePesssoal.Api.Service
{
	public class UsuarioService : IUsuarioService
	{
		private readonly IRepositorioDapper<Usuario> _repositorio;

		public UsuarioService(IRepositorioDapper<Usuario> repositorio)
		{
			_repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
		}

		public async Task<IEnumerable<Usuario>> GetAllAsync()
		{
			return await _repositorio.GetAllAsync();
		}

		public async Task<Usuario?> GetByIdAsync(int id)
		{
			return await _repositorio.GetByIdAsync(id);
		}

		public async Task<int?> CreateAsync(Usuario usuario)
		{
			if (usuario == null) throw new ArgumentNullException(nameof(usuario));
			usuario.DataCadastro = DateTime.Now;
			usuario.DataAtualizacao = DateTime.Now;

			var result = await _repositorio.InsertAsync(usuario);
			if (result == null) return null;
			try
			{
				return Convert.ToInt32(result);
			}
			catch
			{
				return null;
			}
		}

		public async Task<bool> UpdateAsync(Usuario usuario)
		{
			if (usuario == null) throw new ArgumentNullException(nameof(usuario));
			usuario.DataAtualizacao = DateTime.UtcNow;
			var rows = await _repositorio.UpdateAsync(usuario);
			return rows > 0;
		}

		public async Task<int> DeleteAsync(int id)
		{
			return await _repositorio.DeleteAsync(id);
		}
	}
}