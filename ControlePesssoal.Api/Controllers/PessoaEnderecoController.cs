using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ControlePesssoal.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PessoaEnderecoController : ControllerBase
	{
		private readonly IPessoaEnderecoService _service;

		public PessoaEnderecoController(IPessoaEnderecoService service) => _service = service;

		[HttpGet]
		public async Task<ActionResult<IEnumerable<PessoaEndereco>>> GetAll([FromQuery] bool includeDeleted = false)
			=> Ok(await _service.GetAllAsync(includeDeleted));

		[HttpGet("{id:int}", Name = "GetPessoaEnderecoById")]
		public async Task<ActionResult<PessoaEndereco>> GetById(int id, [FromQuery] bool includeDeleted = false)
		{
			var item = await _service.GetByIdAsync(id, includeDeleted);
			if (item == null) return NotFound();
			return Ok(item);
		}

		[HttpPost]
		public async Task<PessoaEndereco> Create([FromBody] PessoaEndereco endereco)
		{
			var id = await _service.CreateAsync(endereco);
			
			if (id == null)
				return new PessoaEndereco();
			else
			{
				endereco.Codigo = id.Value;
				return endereco;
			}
			
		}

		[HttpPut("{id:int}")]
		public async Task<PessoaEndereco> Update(int id, [FromBody] PessoaEndereco endereco)
		{
			try
			{
				await _service.UpdateAsync(endereco);
				return endereco;
			}
			catch (Exception)
			{

				throw;
			}
		}

		[HttpDelete("{id:int}")]
		public async Task<IActionResult> Delete(int id)
		{
			var ok = await _service.DeleteAsync(id);
			return ok ? NoContent() : NotFound();
		}

		[HttpDelete("hard/{id:int}")]
		public async Task<IActionResult> HardDelete(int id)
		{
			var rows = await _service.HardDeleteAsync(id);
			return rows > 0 ? NoContent() : NotFound();
		}
	}
}