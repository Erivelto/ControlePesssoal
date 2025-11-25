using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ControlePesssoal.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PessoaCobrancaController : ControllerBase
	{
		private readonly IPessoaCobrancaService _service;

		public PessoaCobrancaController(IPessoaCobrancaService service) => _service = service;

		[HttpGet]
		public async Task<ActionResult<IEnumerable<PessoaCobranca>>> GetAll([FromQuery] bool includeDeleted = false)
			=> Ok(await _service.GetAllAsync(includeDeleted));

		[HttpGet("{id:int}", Name = "GetPessoaCobrancaById")]
		public async Task<ActionResult<PessoaCobranca>> GetById(int id, [FromQuery] bool includeDeleted = false)
		{
			var item = await _service.GetByIdAsync(id, includeDeleted);
			if (item == null) return NotFound();
			return Ok(item);
		}

		[HttpPost]
		public async Task<PessoaCobranca> Create([FromBody] PessoaCobranca cobranca)
		{
			try
			{
				await _service.CreateAsync(cobranca);
				var item = await _service.GetByIdAsync(cobranca.Codigo, false);
				return item;
			}
			catch (Exception)
			{
				throw;
			}

		}

		[HttpPut]
		public async Task<PessoaCobranca> Update([FromBody] PessoaCobranca cobranca)
		{
			try
			{
				await _service.UpdateAsync(cobranca);
				var item = await _service.GetByIdAsync(cobranca.Codigo, false);
				return item;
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