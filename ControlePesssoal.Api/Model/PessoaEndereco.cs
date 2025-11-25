namespace ControlePesssoal.Api.Model
{
	public class PessoaEndereco
	{
		public int Codigo { get; set; }
		public int CodigoPessoa { get; set; }
		public string? Tipo { get; set; }
		public string? Logradouro { get; set; }
		public string? Numrero { get; set; }
		public string? Complemento { get; set; }
		public string? Bairro { get; set; }
		public string? Cidade { get; set; }
		public string? UF { get; set; }
		public string? CEP { get; set; }
		public bool Excluido { get; set; }
	}
}
