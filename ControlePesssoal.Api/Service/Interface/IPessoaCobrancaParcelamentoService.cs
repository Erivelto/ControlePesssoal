using ControlePesssoal.Api.Model;

namespace ControlePesssoal.Api.Service.Interface
{

	public interface IPessoaCobrancaParcelamentoService
	{
		Task<IEnumerable<PessoaCobrancaParcelamento>> GetAllAsync(bool includeDeleted = false);
		Task<PessoaCobrancaParcelamento?> GetByIdAsync(int codigo, bool includeDeleted = false);
		Task<int?> CreateAsync(PessoaCobrancaParcelamento parcelamento);
		Task<bool> UpdateAsync(PessoaCobrancaParcelamento parcelamento);

		Task<bool> DeleteAsync(int codigo);

		Task<int> HardDeleteAsync(int codigo);
	}
}