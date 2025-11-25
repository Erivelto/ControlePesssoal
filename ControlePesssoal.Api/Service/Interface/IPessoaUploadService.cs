using ControlePesssoal.Api.Model;

namespace ControlePesssoal.Api.Service.Interface
{
	/// <summary>
	/// Service contract for PessoaUpload operations.
	/// </summary>
	public interface IPessoaUploadService
	{
		Task<IEnumerable<PessoaUpload>> GetAllAsync(bool includeDeleted = false);
		Task<PessoaUpload?> GetByIdAsync(int codigo, bool includeDeleted = false);
		Task<int?> CreateAsync(PessoaUpload upload);
		Task<bool> UpdateAsync(PessoaUpload upload);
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