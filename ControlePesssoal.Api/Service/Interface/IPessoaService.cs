using ControlePesssoal.Api.Model;

namespace ControlePesssoal.Api.Service.Interface
{
	/// <summary>
	/// Service contract for Pessoa operations.
	/// </summary>
	public interface IPessoaService
	{
		Task<IEnumerable<Pessoa>> GetAllAsync(bool includeDeleted = false);
		Task<Pessoa?> GetByIdAsync(int codigo, bool includeDeleted = false);
		Task<int?> CreateAsync(Pessoa pessoa);
		Task<bool> UpdateAsync(Pessoa pessoa);
		Task<bool> DeleteAsync(int codigo);
		Task<int> HardDeleteAsync(int codigo);

		// Queries by Usuario
		Task<IEnumerable<Pessoa>> GetByUsuarioAsync(int usuarioId, bool includeDeleted = false);
	}
}