using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ControlePesssoal.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PessoaCobrancaParcelamentoController : ControllerBase
	{
		private readonly IPessoaCobrancaParcelamentoService _service;

		public PessoaCobrancaParcelamentoController(IPessoaCobrancaParcelamentoService service) => _service = service;

		[HttpGet]
		public async Task<ActionResult<IEnumerable<PessoaCobrancaParcelamento>>> GetAll([FromQuery] bool includeDeleted = false)
			=> Ok(await _service.GetAllAsync(includeDeleted));

		[HttpGet("{id:int}", Name = "GetPessoaCobrancaParcelamentoById")]
		public async Task<ActionResult<PessoaCobrancaParcelamento>> GetById(int id, [FromQuery] bool includeDeleted = false)
		{
			var item = await _service.GetByIdAsync(id, includeDeleted);
			if (item == null) return NotFound();
			return Ok(item);
		}

		[HttpPost]
		public async Task<ActionResult> Create([FromBody] PessoaCobrancaParcelamento parcelamento)
		{
			var id = await _service.CreateAsync(parcelamento);
			if (id == null) return BadRequest();
			return CreatedAtRoute("GetPessoaCobrancaParcelamentoById", new { id = id.Value }, parcelamento);
		}

		[HttpPut("{id:int}")]
		public async Task<IActionResult> Update(int id, [FromBody] PessoaCobrancaParcelamento parcelamento)
		{
			if (parcelamento == null || parcelamento.Codigo != id) return BadRequest();
			var ok = await _service.UpdateAsync(parcelamento);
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