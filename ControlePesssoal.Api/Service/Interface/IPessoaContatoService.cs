using ControlePesssoal.Api.Model;

namespace ControlePesssoal.Api.Service.Interface
{
	/// <summary>
	/// Service contract for PessoaContato operations.
	/// </summary>
	public interface IPessoaContatoService
	{
		Task<IEnumerable<PessoaContato>> GetAllAsync(bool includeDeleted = false);
		Task<PessoaContato?> GetByIdAsync(int codigo, bool includeDeleted = false);
		Task<int?> CreateAsync(PessoaContato contato);
		Task<bool> UpdateAsync(PessoaContato contato);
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