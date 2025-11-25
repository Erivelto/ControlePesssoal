using ControlePesssoal.Api.Model;

namespace ControlePesssoal.Api.Service.Interface
{
	public interface IUsuarioService
	{
		Task<IEnumerable<Usuario>> GetAllAsync();
		Task<Usuario?> GetByIdAsync(int id);
		Task<int?> CreateAsync(Usuario usuario);
		Task<bool> UpdateAsync(Usuario usuario);
		Task<int> DeleteAsync(int id); // hard delete
	}
}