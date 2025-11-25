using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Repositorio.Interface;
using ControlePesssoal.Api.Service.Interface;

namespace ControlePesssoal.Api.Service
{
	public class PessoaCobrancaDetalheService : IPessoaCobrancaDetalheService
	{
		private readonly IRepositorioDapper<PessoaCobrancaDetalhe> _repositorio;

		public PessoaCobrancaDetalheService(IRepositorioDapper<PessoaCobrancaDetalhe> repositorio)
		{
			_repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
		}

		public async Task<IEnumerable<PessoaCobrancaDetalhe>> GetAllAsync(bool includeDeleted = false)
		{
			var all = (await _repositorio.GetAllAsync()).ToList();
			if (includeDeleted) return all;
			return all.Where(d => !d.Excluido);
		}

		public async Task<PessoaCobrancaDetalhe?> GetByIdAsync(int codigo, bool includeDeleted = false)
		{
			var detalhe = await _repositorio.GetByIdAsync(codigo);
			if (detalhe == null) return null;
			if (!includeDeleted && detalhe.Excluido) return null;
			return detalhe;
		}

		public async Task<int?> CreateAsync(PessoaCobrancaDetalhe detalhe)
		{
			if (detalhe == null) throw new ArgumentNullException(nameof(detalhe));
			var result = await _repositorio.InsertAsync(detalhe);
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

		public async Task<bool> UpdateAsync(PessoaCobrancaDetalhe detalhe)
		{
			if (detalhe == null) throw new ArgumentNullException(nameof(detalhe));
			var rows = await _repositorio.UpdateAsync(detalhe);
			return rows > 0;
		}

		public async Task<bool> DeleteAsync(int codigo)
		{
			var detalhe = await _repositorio.GetByIdAsync(codigo);
			if (detalhe == null) return false;
			if (detalhe.Excluido) return false;
			detalhe.Excluido = true;
			var rows = await _repositorio.UpdateAsync(detalhe);
			return rows > 0;
		}

		public async Task<int> HardDeleteAsync(int codigo)
		{
			return await _repositorio.DeleteAsync(codigo);
		}
	}
}