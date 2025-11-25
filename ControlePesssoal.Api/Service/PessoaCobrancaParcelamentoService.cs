using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Repositorio.Interface;
using ControlePesssoal.Api.Service.Interface;

namespace ControlePesssoal.Api.Service
{
	public class PessoaCobrancaParcelamentoService : IPessoaCobrancaParcelamentoService
	{
		private readonly IRepositorioDapper<PessoaCobrancaParcelamento> _repositorio;

		public PessoaCobrancaParcelamentoService(IRepositorioDapper<PessoaCobrancaParcelamento> repositorio)
		{
			_repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
		}

		public async Task<IEnumerable<PessoaCobrancaParcelamento>> GetAllAsync(bool includeDeleted = false)
		{
			var all = (await _repositorio.GetAllAsync()).ToList();
			if (includeDeleted) return all;
			return all.Where(p => !p.Excluido);
		}

		public async Task<PessoaCobrancaParcelamento?> GetByIdAsync(int codigo, bool includeDeleted = false)
		{
			var item = await _repositorio.GetByIdAsync(codigo);
			if (item == null) return null;
			if (!includeDeleted && item.Excluido) return null;
			return item;
		}

		public async Task<int?> CreateAsync(PessoaCobrancaParcelamento parcelamento)
		{
			if (parcelamento == null) throw new ArgumentNullException(nameof(parcelamento));
			var result = await _repositorio.InsertAsync(parcelamento);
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

		public async Task<bool> UpdateAsync(PessoaCobrancaParcelamento parcelamento)
		{
			if (parcelamento == null) throw new ArgumentNullException(nameof(parcelamento));
			var rows = await _repositorio.UpdateAsync(parcelamento);
			return rows > 0;
		}

		public async Task<bool> DeleteAsync(int codigo)
		{
			var item = await _repositorio.GetByIdAsync(codigo);
			if (item == null) return false;
			if (item.Excluido) return false;
			item.Excluido = true;
			var rows = await _repositorio.UpdateAsync(item);
			return rows > 0;
		}

		public async Task<int> HardDeleteAsync(int codigo)
		{
			return await _repositorio.DeleteAsync(codigo);
		}
	}
}