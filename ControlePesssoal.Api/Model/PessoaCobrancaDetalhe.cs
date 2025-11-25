namespace ControlePesssoal.Api.Model
{
	public class PessoaCobrancaDetalhe
	{
		public int Codigo { get; set; }
		public int CodigoCobranca { get; set; }
		public bool Semanal { get; set; }
		public bool Quinzenal { get; set; }
		public bool Mensal { get; set; }
		public bool Parcelamento { get; set; }
		public bool Excluido { get; set; }
	}
}
