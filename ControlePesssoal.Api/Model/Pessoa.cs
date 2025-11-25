using System.ComponentModel.DataAnnotations.Schema;

namespace ControlePesssoal.Api.Model
{
	public class Pessoa
	{
		public int Codigo { get; set; }
		public string? Nome { get; set; }
		public string? Documento { get; set; }
		public DateTime? DataInclusao { get; set; }
		public DateTime? DataAtulizacao { get; set; }
		public int Status { get; set; }
		public bool Excluido { get; set; }

		// Foreign key to Usuario
		public int UsuarioId { get; set; }
	}
}
