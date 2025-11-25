using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ControlePesssoal.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PessoaUploadController : ControllerBase
	{
		private readonly IPessoaUploadService _service;

		public PessoaUploadController(IPessoaUploadService service) => _service = service;

		[HttpGet]
		public async Task<ActionResult<IEnumerable<PessoaUpload>>> GetAll([FromQuery] bool includeDeleted = false)
			=> Ok(await _service.GetAllAsync(includeDeleted));

		[HttpGet("{id:int}", Name = "GetPessoaUploadById")]
		public async Task<ActionResult<PessoaUpload>> GetById(int id, [FromQuery] bool includeDeleted = false)
		{
			var item = await _service.GetByIdAsync(id, includeDeleted);
			if (item == null) return NotFound();
			return Ok(item);
		}

		[HttpPost]
		public async Task<ActionResult> Create([FromBody] PessoaUpload upload)
		{
			var id = await _service.CreateAsync(upload);
			if (id == null) return BadRequest();
			return CreatedAtRoute("GetPessoaUploadById", new { id = id.Value }, upload);
		}

		[HttpPut("{id:int}")]
		public async Task<IActionResult> Update(int id, [FromBody] PessoaUpload upload)
		{
			if (upload == null || upload.Codigo != id) return BadRequest();
			var ok = await _service.UpdateAsync(upload);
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