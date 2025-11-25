using ControlePesssoal.Api.Model;

namespace ControlePesssoal.Api.Service.Interface
{
	/// <summary>
	/// Service contract for PessoaCobranca operations.
	/// </summary>
	public interface IPessoaCobrancaService
	{
		Task<IEnumerable<PessoaCobranca>> GetAllAsync(bool includeDeleted = false);
		Task<PessoaCobranca?> GetByIdAsync(int codigo, bool includeDeleted = false);
		Task<PessoaCobranca?> CreateAsync(PessoaCobranca cobranca);
		Task<bool> UpdateAsync(PessoaCobranca cobranca);
		Task<bool> DeleteAsync(int codigo);
		Task<int> HardDeleteAsync(int codigo);
		Task<PessoaCobrancaHistorico?> CreateCobrancaHistoricoAsync(PessoaCobrancaHistorico pessoaCobrancaHistorico);
		Task<PessoaCobrancaHistorico?> UpdateCobrancaHistoricoAsync(PessoaCobrancaHistorico pessoaCobrancaHistorico);
	}
}
