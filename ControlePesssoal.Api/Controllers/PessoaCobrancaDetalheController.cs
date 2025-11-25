using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ControlePesssoal.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PessoaCobrancaDetalheController : ControllerBase
	{
		private readonly IPessoaCobrancaDetalheService _service;

		public PessoaCobrancaDetalheController(IPessoaCobrancaDetalheService service) => _service = service;

		[HttpGet]
		public async Task<ActionResult<IEnumerable<PessoaCobrancaDetalhe>>> GetAll([FromQuery] bool includeDeleted = false)
			=> Ok(await _service.GetAllAsync(includeDeleted));

		[HttpGet("{id:int}", Name = "GetPessoaCobrancaDetalheById")]
		public async Task<ActionResult<PessoaCobrancaDetalhe>> GetById(int id, [FromQuery] bool includeDeleted = false)
		{
			var item = await _service.GetByIdAsync(id, includeDeleted);
			if (item == null) return NotFound();
			return Ok(item);
		}

		[HttpPost]
		public async Task<ActionResult> Create([FromBody] PessoaCobrancaDetalhe detalhe)
		{
			var id = await _service.CreateAsync(detalhe);
			if (id == null) return BadRequest();
			return CreatedAtRoute("GetPessoaCobrancaDetalheById", new { id = id.Value }, detalhe);
		}

		[HttpPut("{id:int}")]
		public async Task<IActionResult> Update(int id, [FromBody] PessoaCobrancaDetalhe detalhe)
		{
			if (detalhe == null || detalhe.Codigo != id) return BadRequest();
			var ok = await _service.UpdateAsync(detalhe);
			return ok ? NoContent() : NotFound();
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