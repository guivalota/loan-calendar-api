public class LoanSimulationResponse
{
    public decimal ValorSolicitado { get; set; }
    public decimal ValorLiquidoRecebido { get; set; }
    public decimal ValorIOF { get; set; }
    public decimal IOFDiario { get; set; }
    public decimal IOFAdicional { get; set; }
    public decimal ValorTotalPago { get; set; }
    public decimal TotalJuros { get; set; }
    public List<InstallmentDetail> Parcelas { get; set; } = new();
}
