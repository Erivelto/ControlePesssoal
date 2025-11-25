using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Repositorio.Interface;
using ControlePesssoal.Api.Service.Interface;

namespace ControlePesssoal.Api.Service
{
	public class PessoaContatoService : IPessoaContatoService
	{
		private readonly IRepositorioDapper<PessoaContato> _repositorio;

		public PessoaContatoService(IRepositorioDapper<PessoaContato> repositorio)
		{
			_repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
		}

		public async Task<IEnumerable<PessoaContato>> GetAllAsync(bool includeDeleted = false)
		{
			var all = (await _repositorio.GetAllAsync()).ToList();
			if (includeDeleted) return all;
			return all.Where(c => !c.Excluido);
		}

		public async Task<PessoaContato?> GetByIdAsync(int codigo, bool includeDeleted = false)
		{
			var contato = await _repositorio.GetByIdAsync(codigo);
			if (contato == null) return null;
			if (!includeDeleted && contato.Excluido) return null;
			return contato;
		}

		public async Task<int?> CreateAsync(PessoaContato contato)
		{
			if (contato == null) throw new ArgumentNullException(nameof(contato));
			// default flags if needed
			contato.Excluido = contato.Excluido;
			var result = await _repositorio.InsertAsync(contato);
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

		public async Task<bool> UpdateAsync(PessoaContato contato)
		{
			if (contato == null) throw new ArgumentNullException(nameof(contato));
			var rows = await _repositorio.UpdateAsync(contato);
			return rows > 0;
		}

		public async Task<bool> DeleteAsync(int codigo)
		{
			var contato = await _repositorio.GetByIdAsync(codigo);
			if (contato == null) return false;
			if (contato.Excluido) return false;
			contato.Excluido = true;
			var rows = await _repositorio.UpdateAsync(contato);
			return rows > 0;
		}

		public async Task<int> HardDeleteAsync(int codigo)
		{
			return await _repositorio.DeleteAsync(codigo);
		}
	}
}
