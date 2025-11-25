using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ControlePesssoal.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PessoaController : ControllerBase
	{
		private readonly IPessoaService _service;

		public PessoaController(IPessoaService service) => _service = service;

		[HttpGet]
		public async Task<ActionResult<IEnumerable<Pessoa>>> GetAll([FromQuery] bool includeDeleted = false)
			=> Ok(await _service.GetAllAsync(includeDeleted));

		[HttpGet("{id:int}", Name = "GetPessoaById")]
		public async Task<ActionResult<Pessoa>> GetById(int id, [FromQuery] bool includeDeleted = false)
		{
			var item = await _service.GetByIdAsync(id, includeDeleted);
			if (item == null) return NotFound();
			return Ok(item);
		}

		[HttpGet("usuario/{usuarioId:int}")]
		public async Task<ActionResult<IEnumerable<Pessoa>>> GetByUsuario(int usuarioId, [FromQuery] bool includeDeleted = false)
			=> Ok(await _service.GetByUsuarioAsync(usuarioId, includeDeleted));

		[HttpGet("me")]
		[Authorize]
		public async Task<ActionResult<IEnumerable<Pessoa>>> GetMinhasPessoas([FromQuery] bool includeDeleted = false)
		{
			var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int id))
				return BadRequest(new { message = "ID de usuário inválido" });

			var pessoas = await _service.GetByUsuarioAsync(id, includeDeleted);
			return Ok(pessoas);
		}

		[HttpPost]
		public async Task<Pessoa> Create([FromBody] Pessoa pessoa)
		{
			if(pessoa.DataAtulizacao == null || pessoa.DataInclusao == null)
				pessoa.DataInclusao = pessoa.DataAtulizacao = DateTime.Now;
			var id = await _service.CreateAsync(pessoa);
			if (id == null)
				return new Pessoa();
			else { 
				pessoa.Codigo = id.Value;
				return pessoa;
			}
		}

		[HttpPut("{id:int}")]
		public async Task<Pessoa> Update(int id, [FromBody] Pessoa pessoa)
		{
			try
			{
				await _service.UpdateAsync(pessoa);
				return pessoa;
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