using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ControlePesssoal.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PessoaContatoController : ControllerBase
	{
		private readonly IPessoaContatoService _service;

		public PessoaContatoController(IPessoaContatoService service) => _service = service;

		[HttpGet]
		public async Task<ActionResult<IEnumerable<PessoaContato>>> GetAll([FromQuery] bool includeDeleted = false)
			=> Ok(await _service.GetAllAsync(includeDeleted));
		[HttpGet("pessoa/{codigoPessoa:int}")]
		public async Task<ActionResult<IEnumerable<PessoaContato>>> GetAllCodigoPessoa(int codigoPessoa)
		{
			var contatos = await _service.GetAllAsync(false);
			var result = contatos.Where(x => x.CodigoPessoa == codigoPessoa);
			return Ok(result);
		}

		[HttpGet("{id:int}", Name = "GetPessoaContatoById")]
		public async Task<ActionResult<PessoaContato>> GetById(int id, [FromQuery] bool includeDeleted = false)
		{
			var item = await _service.GetByIdAsync(id, includeDeleted);
			if (item == null) return NotFound();
			return Ok(item);
		}

		[HttpPost]
		public async Task<PessoaContato> Create([FromBody] PessoaContato contato)
		{
			try
			{
				var id = await _service.CreateAsync(contato);
				contato.Codigo = id.Value;

				return contato;
			}
			catch (Exception)
			{

				throw;
			}

		}

		[HttpPut("{id:int}")]
		public async Task<PessoaContato> Update(int id, [FromBody] PessoaContato contato)
		{
			try
			{
				await _service.UpdateAsync(contato);
				return contato;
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