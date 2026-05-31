using System.ComponentModel.DataAnnotations;

public class LoanSimulationRequest
{
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "ValorDesejado deve ser maior que zero.")]
    public decimal ValorDesejado { get; set; }

    [Required]
    [Range(0.001, 0.50, ErrorMessage = "TaxaJurosMensal deve ser entre 0,1% e 50%.")]
    public decimal TaxaJurosMensal { get; set; }

    [Required]
    [Range(1, 360, ErrorMessage = "QuantidadeParcelas deve ser entre 1 e 360.")]
    public int QuantidadeParcelas { get; set; }

    [Required]
    public Modalidade Modalidade { get; set; }

    public TipoPessoa TipoPessoa { get; set; } = TipoPessoa.PF;

    // Se informado, as parcelas terão datas de vencimento ajustadas por dias úteis
    public DateOnly? DataPrimeiraParcela { get; set; }
}
