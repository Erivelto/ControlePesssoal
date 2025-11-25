namespace ControlePesssoal.Api.Repositorio.Interface
{
	public interface IRepositorioDapper<T> where T : class
	{
		Task<IEnumerable<T>> GetAllAsync();
		Task<T?> GetByIdAsync(object id);
		Task<object?> InsertAsync(T entity);
		Task<int> UpdateAsync(T entity);
		Task<int> DeleteAsync(object id);
	}
}
