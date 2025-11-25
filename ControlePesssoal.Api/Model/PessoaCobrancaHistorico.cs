namespace ControlePesssoal.Api.Model
{
	public class PessoaCobrancaHistorico
	{
		public int Codigo { get; set; }
		public int CodigoCobranca { get; set; }
		public DateTime DataVencimento { get; set; }
		public DateTime? DataPagamento { get; set; }
		public decimal? ValorPagamento { get; set; }
	}
}
