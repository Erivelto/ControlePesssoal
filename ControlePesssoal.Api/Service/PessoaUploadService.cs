using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Repositorio.Interface;
using ControlePesssoal.Api.Service.Interface;

namespace ControlePesssoal.Api.Service
{
	public class PessoaUploadService : IPessoaUploadService
	{
		private readonly IRepositorioDapper<PessoaUpload> _repositorio;

		public PessoaUploadService(IRepositorioDapper<PessoaUpload> repositorio)
		{
			_repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
		}

		public async Task<IEnumerable<PessoaUpload>> GetAllAsync(bool includeDeleted = false)
		{
			var all = (await _repositorio.GetAllAsync()).ToList();
			if (includeDeleted) return all;
			return all.Where(u => !u.Excluido);
		}

		public async Task<PessoaUpload?> GetByIdAsync(int codigo, bool includeDeleted = false)
		{
			var upload = await _repositorio.GetByIdAsync(codigo);
			if (upload == null) return null;
			if (!includeDeleted && upload.Excluido) return null;
			return upload;
		}

		public async Task<int?> CreateAsync(PessoaUpload upload)
		{
			if (upload == null) throw new ArgumentNullException(nameof(upload));
			if (upload.DataCriacao == default) upload.DataCriacao = DateTime.UtcNow;
			var result = await _repositorio.InsertAsync(upload);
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

		public async Task<bool> UpdateAsync(PessoaUpload upload)
		{
			if (upload == null) throw new ArgumentNullException(nameof(upload));
			var rows = await _repositorio.UpdateAsync(upload);
			return rows > 0;
		}

		public async Task<bool> DeleteAsync(int codigo)
		{
			var upload = await _repositorio.GetByIdAsync(codigo);
			if (upload == null) return false;
			if (upload.Excluido) return false;
			upload.Excluido = true;
			var rows = await _repositorio.UpdateAsync(upload);
			return rows > 0;
		}

		public async Task<int> HardDeleteAsync(int codigo)
		{
			return await _repositorio.DeleteAsync(codigo);
		}
	}
}
