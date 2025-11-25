namespace ControlePesssoal.Api.Model
{
	public class PessoaContato
	{
		public int Codigo { get; set; }
		public int CodigoPessoa { get; set; }
		public string? email { get; set; }
		public string? Site { get; set; }
		public string? DDD { get; set; }
		public string? Celular { get; set; }
		public bool Excluido { get; set; }
		public string? Tipo { get; set; }
	}
}
