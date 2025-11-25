using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Repositorio.Interface;
using ControlePesssoal.Api.Service.Interface;
using System.Linq;

namespace ControlePesssoal.Api.Service
{
	public class PessoaCobrancaService : IPessoaCobrancaService
	{
		private readonly IRepositorioDapper<PessoaCobranca> _repositorio;
		private readonly IRepositorioDapper<PessoaCobrancaHistorico> _repositorioHistorico;

		public PessoaCobrancaService(IRepositorioDapper<PessoaCobranca> repositorio, IRepositorioDapper<PessoaCobrancaHistorico> repositorioHistorico)
		{
			_repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
			_repositorioHistorico = repositorioHistorico ?? throw new ArgumentNullException(nameof(repositorioHistorico));
		}

		public async Task<IEnumerable<PessoaCobranca>> GetAllAsync(bool includeDeleted = false)
		{
			var all = (await _repositorio.GetAllAsync()).ToList();			
			if (includeDeleted) return all;
			return all.Where(c => !c.Excluido);
		}

		public async Task<PessoaCobranca?> GetByIdAsync(int codigo, bool includeDeleted = false)
		{
			var cobranca = await _repositorio.GetByIdAsync(codigo);			
			if (cobranca == null)
				return null;
			else
			{
				var cobrancaHist = (await _repositorioHistorico.GetAllAsync()).Where(x => x.CodigoCobranca == cobranca.Codigo).ToList();
				if (cobrancaHist.Count > 0)
					cobranca.Historicos = cobrancaHist;
			}
			if (!includeDeleted && cobranca.Excluido) return null;
			return cobranca;
		}

		public async Task<PessoaCobranca?> CreateAsync(PessoaCobranca cobranca)
		{
			if (cobranca == null) throw new ArgumentNullException(nameof(cobranca));
			// set defaults if needed
			cobranca.Excluido = cobranca.Excluido;
			var result = await _repositorio.InsertAsync(cobranca);
			if (result == null) return null;
			try
			{
				cobranca.Codigo = Convert.ToInt32(result);
				PessoaCobrancaHistorico pessoaCobrancaHistorico = new PessoaCobrancaHistorico();
				pessoaCobrancaHistorico.CodigoCobranca = cobranca.Codigo;
				if (cobranca.TipoCobranca == "semanal")
				{
					pessoaCobrancaHistorico.DataVencimento = cobranca.DataInicio.AddDays(7);
				}
				else{
					if (cobranca.TipoCobranca == "mensal")
					{
						pessoaCobrancaHistorico.DataVencimento = cobranca.DataInicio.AddDays(30);
					}
					else
					{
						pessoaCobrancaHistorico.DataVencimento = cobranca.DataInicio.AddDays(15);
					}
				}
				pessoaCobrancaHistorico.ValorPagamento = null;
				pessoaCobrancaHistorico.DataPagamento = null;
				await CreateCobrancaHistoricoAsync(pessoaCobrancaHistorico);
				List<PessoaCobrancaHistorico> historicos = new List<PessoaCobrancaHistorico>();
				historicos.Add(pessoaCobrancaHistorico);
				cobranca.Historicos = historicos;
				return cobranca;
			}
			catch
			{
				return null;
			}
		}

		public async Task<bool> UpdateAsync(PessoaCobranca cobranca)
		{
			if (cobranca == null) throw new ArgumentNullException(nameof(cobranca));
			var rows = await _repositorio.UpdateAsync(cobranca);

			if(cobranca.PessoaCobrancaHistorico != null)
			{
				await CreateCobrancaHistoricoAsync(cobranca.PessoaCobrancaHistorico);

				var cobrancaHist = (await _repositorioHistorico.GetAllAsync()).Where(x => x.CodigoCobranca == cobranca.Codigo).ToList();
				if (cobrancaHist.Count > 0)
				{
					decimal? _valorhist = 0;
					foreach (var item in cobrancaHist)
					{
						_valorhist = _valorhist + item.ValorPagamento;
					}
					if (_valorhist >= cobranca.ValorTotal)
					{
						cobranca.Status = 2;
						cobranca.DataPagamento = DateTime.Now;
						 
						await _repositorio.UpdateAsync(cobranca);
					}
					else
					{ 
					    cobranca.ValorTotal = (cobranca.Valor + cobranca.Valor * (cobranca.Juros / 100));
						cobranca.ValorTotal = cobranca.ValorTotal - Convert.ToDecimal(_valorhist);
					    cobranca.ValorTotal = CalcularValorComMulta(cobranca.ValorTotal, cobranca.Multa, cobranca.PessoaCobrancaHistorico.DataVencimento);

						await _repositorio.UpdateAsync(cobranca);
					}
				}
			}
			try
			{
				return rows > 0;
			}
			catch
			{
				return false;
			}

		}
		private decimal CalcularValorComMulta(decimal valor, decimal multa , DateTime dateVencimento)
		{
			var dataDirenca = DateTime.Now - dateVencimento;
			if (dataDirenca.Days > 0)
			{
				for (int i = 0; i < dataDirenca.Days; i++)
				{
					valor = valor + multa;
				}				
			}
			return valor;
		}

		public async Task<bool> DeleteAsync(int codigo)
		{
			var cobranca = await _repositorio.GetByIdAsync(codigo);
			if (cobranca == null) return false;
			if (cobranca.Excluido) return false;
			cobranca.Excluido = true;
			var rows = await _repositorio.UpdateAsync(cobranca);
			return rows > 0;
		}

		public async Task<int> HardDeleteAsync(int codigo)
		{
			return await _repositorio.DeleteAsync(codigo);
		}

		public async Task<PessoaCobrancaHistorico?> CreateCobrancaHistoricoAsync(PessoaCobrancaHistorico pessoaCobrancaHistorico)
		{
			if (pessoaCobrancaHistorico == null) throw new ArgumentNullException(nameof(pessoaCobrancaHistorico));
			// set defaults if needed

			var rowsObj = await _repositorioHistorico.InsertAsync(pessoaCobrancaHistorico);
			int rows = 0;
			if (rowsObj is int intRows)
				rows = intRows;
			else if (rowsObj != null && int.TryParse(rowsObj.ToString(), out int parsedRows))
				rows = parsedRows;

			if (rows > 0)
			{
				pessoaCobrancaHistorico.Codigo = rows;
				return pessoaCobrancaHistorico;
			}
			else
				return null;
		}

		public async Task<PessoaCobrancaHistorico?> UpdateCobrancaHistoricoAsync(PessoaCobrancaHistorico pessoaCobrancaHistorico)
		{
			if (pessoaCobrancaHistorico == null) throw new ArgumentNullException(nameof(pessoaCobrancaHistorico));

			var rows = await _repositorioHistorico.UpdateAsync(pessoaCobrancaHistorico);
			if (rows > 0)
				return pessoaCobrancaHistorico;
			else
				return null;
		}
	}
}
