using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Repositorio.Interface;
using ControlePesssoal.Api.Service.Interface;

namespace ControlePesssoal.Api.Service
{
	public class PessoaEnderecoService : IPessoaEnderecoService
	{
		private readonly IRepositorioDapper<PessoaEndereco> _repositorio;

		public PessoaEnderecoService(IRepositorioDapper<PessoaEndereco> repositorio)
		{
			_repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
		}

		public async Task<IEnumerable<PessoaEndereco>> GetAllAsync(bool includeDeleted = false)
		{
			var all = (await _repositorio.GetAllAsync()).ToList();
			if (includeDeleted) return all;
			return all.Where(e => !e.Excluido);
		}

		public async Task<PessoaEndereco?> GetByIdAsync(int codigo, bool includeDeleted = false)
		{
			var endereco = await _repositorio.GetByIdAsync(codigo);
			if (endereco == null) return null;
			if (!includeDeleted && endereco.Excluido) return null;
			return endereco;
		}

		public async Task<int?> CreateAsync(PessoaEndereco endereco)
		{
			if (endereco == null) throw new ArgumentNullException(nameof(endereco));
			var result = await _repositorio.InsertAsync(endereco);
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

		public async Task<bool> UpdateAsync(PessoaEndereco endereco)
		{
			if (endereco == null) throw new ArgumentNullException(nameof(endereco));
			var rows = await _repositorio.UpdateAsync(endereco);
			return rows > 0;
		}

		public async Task<bool> DeleteAsync(int codigo)
		{
			var endereco = await _repositorio.GetByIdAsync(codigo);
			if (endereco == null) return false;
			if (endereco.Excluido) return false;
			endereco.Excluido = true;
			var rows = await _repositorio.UpdateAsync(endereco);
			return rows > 0;
		}

		public async Task<int> HardDeleteAsync(int codigo)
		{
			return await _repositorio.DeleteAsync(codigo);
		}
	}
}