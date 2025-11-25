using System.Collections.Generic;
using System.Threading.Tasks;
using ControlePesssoal.Api.Model;

namespace ControlePesssoal.Api.Service.Interface
{
	public interface IPessoaEnderecoService
	{
		Task<IEnumerable<PessoaEndereco>> GetAllAsync(bool includeDeleted = false);
		Task<PessoaEndereco?> GetByIdAsync(int codigo, bool includeDeleted = false);
		Task<int?> CreateAsync(PessoaEndereco endereco);
		Task<bool> UpdateAsync(PessoaEndereco endereco);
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