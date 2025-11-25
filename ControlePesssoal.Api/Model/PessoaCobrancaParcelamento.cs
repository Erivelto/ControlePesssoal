namespace ControlePesssoal.Api.Model
{
	public class PessoaCobrancaParcelamento
	{
		public int Codigo { get; set; }
		public int CodigoCobranca { get; set; }
		public int QuantidadeParcelas { get; set; }
		public decimal ValorTotal { get; set; }
		public decimal ValorParcela { get; set; }
		public bool Excluido { get; set; }
	}
}
