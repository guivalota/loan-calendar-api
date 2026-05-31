public class InstallmentDetail
{
    public int Numero { get; set; }
    public DateOnly? DataVencimento { get; set; }
    public decimal SaldoDevedor { get; set; }
    public decimal Amortizacao { get; set; }
    public decimal Juros { get; set; }
    public decimal ValorParcela { get; set; }
}
