using ControlePesssoal.Api.Model;

namespace ControlePesssoal.Api.Service.Interface
{
	/// <summary>
	/// Service contract for PessoaCobrancaDetalhe operations.
	/// </summary>
	public interface IPessoaCobrancaDetalheService
	{
		Task<IEnumerable<PessoaCobrancaDetalhe>> GetAllAsync(bool includeDeleted = false);
		Task<PessoaCobrancaDetalhe?> GetByIdAsync(int codigo, bool includeDeleted = false);
		Task<int?> CreateAsync(PessoaCobrancaDetalhe detalhe);
		Task<bool> UpdateAsync(PessoaCobrancaDetalhe detalhe);
		/// <summary>
		/// Soft delete (marks Excluido = true).
		/// </summary>
		Task<bool> DeleteAsync(int codigo);
		/// <summary>
		/// Hard delete from database (physical delete).
		/// </summary>
		Task<int> HardDeleteAsync(int codigo);
	}
}