using System.ComponentModel.DataAnnotations;

namespace ControlePesssoal.Api.Model
{
	public class LogInFormModel
	{
		[Required(ErrorMessage = "Usuário é obrigatório")]
		public string Username { get; set; } = string.Empty;

		[Required(ErrorMessage = "Senha é obrigatória")]
		public string Password { get; set; } = string.Empty;

		public bool RememberMe { get; set; } = false;
	}
}
