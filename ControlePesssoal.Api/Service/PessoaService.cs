using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Repositorio.Interface;
using ControlePesssoal.Api.Service.Interface;

namespace ControlePesssoal.Api.Service
{
	public class PessoaService : IPessoaService
	{
		private readonly IRepositorioDapper<Pessoa> _repositorio;

		public PessoaService(IRepositorioDapper<Pessoa> repositorio)
		{
			_repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
		}

		public async Task<IEnumerable<Pessoa>> GetAllAsync(bool includeDeleted = false)
		{
			var all = (await _repositorio.GetAllAsync()).ToList();
			if (includeDeleted) return all;
			return all.Where(p => !p.Excluido);
		}

		public async Task<Pessoa?> GetByIdAsync(int codigo, bool includeDeleted = false)
		{
			var pessoa = await _repositorio.GetByIdAsync(codigo);
			if (pessoa == null) return null;
			if (!includeDeleted && pessoa.Excluido) return null;
			return pessoa;
		}

		public async Task<int?> CreateAsync(Pessoa pessoa)
		{
			if (pessoa == null) throw new ArgumentNullException(nameof(pessoa));

			// Ensure default flags
			pessoa.Excluido = pessoa.Excluido;
			var result = await _repositorio.InsertAsync(pessoa);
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

		public async Task<bool> UpdateAsync(Pessoa pessoa)
		{
			if (pessoa == null) throw new ArgumentNullException(nameof(pessoa));
			pessoa.DataAtulizacao = DateTime.UtcNow;
			var rows = await _repositorio.UpdateAsync(pessoa);
			return rows > 0;
		}

		public async Task<bool> DeleteAsync(int codigo)
		{
			var pessoa = await _repositorio.GetByIdAsync(codigo);
			if (pessoa == null) return false;
			if (pessoa.Excluido) return false;
			pessoa.Excluido = true;
			pessoa.DataAtulizacao = DateTime.UtcNow;
			var rows = await _repositorio.UpdateAsync(pessoa);
			return rows > 0;
		}

		public async Task<int> HardDeleteAsync(int codigo)
		{
			return await _repositorio.DeleteAsync(codigo);
		}

		public async Task<IEnumerable<Pessoa>> GetByUsuarioAsync(int usuarioId, bool includeDeleted = false)
		{
			var all = (await _repositorio.GetAllAsync()).Where(p => p.UsuarioId == usuarioId);
			if (includeDeleted) return all;
			return all.Where(p => !p.Excluido);
		}
	}
}
