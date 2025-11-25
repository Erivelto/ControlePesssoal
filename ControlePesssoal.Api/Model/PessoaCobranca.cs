using System.ComponentModel.DataAnnotations.Schema;

namespace ControlePesssoal.Api.Model
{
	public class PessoaCobranca
	{
		public int Codigo { get; set; }
		public int CodigoPessoa { get; set; }
		public string? TipoCobranca { get; set; }
		public decimal Valor { get; set; }
		public decimal Juros { get; set; }
		public decimal Multa { get; set; }
		public decimal ValorTotal { get; set; }
		public DateTime DataInicio { get; set; }
		public int DiaVencimento { get; set; }
		public DateTime? DataPagamento { get; set; }		
		public int Status { get; set; }
		public bool Excluido { get; set; }
		[NotMapped]
		public List<PessoaCobrancaHistorico>? Historicos { get; set; } = null;
		[NotMapped]
		public PessoaCobrancaHistorico? PessoaCobrancaHistorico { get; set; } = null;
	}
}
