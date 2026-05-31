public class LoanSimulationService
{
    private const decimal TaxaIOFAdicional = 0.0038m;   // 0,38% fixo
    private const decimal TaxaIOFDiariaPF  = 0.000082m; // 0,0082%/dia - pessoa física
    private const decimal TaxaIOFDiariaPJ  = 0.000041m; // 0,0041%/dia - pessoa jurídica

    private readonly CalendarService _calendarService;

    public LoanSimulationService(CalendarService calendarService)
    {
        _calendarService = calendarService;
    }

    public LoanSimulationResponse SimularEmprestimo(LoanSimulationRequest request)
    {
        int diasTotais = request.QuantidadeParcelas * 30;

        decimal valorBruto = CalcularValorBruto(request.ValorDesejado, diasTotais, request.TipoPessoa);
        var (iofTotal, iofDiario, iofAdicional) = CalcularIOF(valorBruto, diasTotais, request.TipoPessoa);

        var parcelas = request.Modalidade == Modalidade.SAC
            ? CalcularSAC(valorBruto, request.TaxaJurosMensal, request.QuantidadeParcelas)
            : CalcularPrice(valorBruto, request.TaxaJurosMensal, request.QuantidadeParcelas);

        if (request.DataPrimeiraParcela.HasValue)
        {
            var datas = _calendarService.GerarDatasParcelas(
                request.QuantidadeParcelas,
                request.DataPrimeiraParcela.Value.Day,
                request.DataPrimeiraParcela.Value);

            for (int i = 0; i < parcelas.Count; i++)
                parcelas[i].DataVencimento = datas[i];
        }

        return new LoanSimulationResponse
        {
            ValorSolicitado      = Math.Round(valorBruto, 2),
            ValorLiquidoRecebido = Math.Round(request.ValorDesejado, 2),
            ValorIOF             = Math.Round(iofTotal, 2),
            IOFDiario            = Math.Round(iofDiario, 2),
            IOFAdicional         = Math.Round(iofAdicional, 2),
            ValorTotalPago       = Math.Round(parcelas.Sum(p => p.ValorParcela), 2),
            TotalJuros           = Math.Round(parcelas.Sum(p => p.Juros), 2),
            Parcelas             = parcelas
        };
    }

    public decimal CalcularValorBruto(decimal valorLiquido, int diasTotais, TipoPessoa tipo)
    {
        decimal taxaDiaria = tipo == TipoPessoa.PF ? TaxaIOFDiariaPF : TaxaIOFDiariaPJ;
        decimal k = TaxaIOFAdicional + taxaDiaria * Math.Min(diasTotais, 365);
        return valorLiquido / (1m - k);
    }

    public (decimal total, decimal diario, decimal adicional) CalcularIOF(decimal principal, int diasTotais, TipoPessoa tipo)
    {
        decimal taxaDiaria   = tipo == TipoPessoa.PF ? TaxaIOFDiariaPF : TaxaIOFDiariaPJ;
        decimal iofAdicional = principal * TaxaIOFAdicional;
        decimal iofDiario    = principal * taxaDiaria * Math.Min(diasTotais, 365);
        return (iofAdicional + iofDiario, iofDiario, iofAdicional);
    }

    public List<InstallmentDetail> CalcularSAC(decimal principal, decimal taxaMensal, int n)
    {
        var parcelas          = new List<InstallmentDetail>();
        decimal amortizacaoBase = Math.Round(principal / n, 2);
        decimal saldo         = principal;

        for (int i = 1; i <= n; i++)
        {
            decimal juros      = Math.Round(saldo * taxaMensal, 2);
            decimal amortizacao = i == n ? saldo : amortizacaoBase;
            decimal valorParcela = Math.Round(amortizacao + juros, 2);

            parcelas.Add(new InstallmentDetail
            {
                Numero       = i,
                SaldoDevedor = Math.Round(saldo, 2),
                Amortizacao  = Math.Round(amortizacao, 2),
                Juros        = juros,
                ValorParcela = valorParcela
            });

            saldo = Math.Round(saldo - amortizacao, 2);
        }

        return parcelas;
    }

    public List<InstallmentDetail> CalcularPrice(decimal principal, decimal taxaMensal, int n)
    {
        var parcelas   = new List<InstallmentDetail>();
        decimal fator  = Pow(1m + taxaMensal, n);
        decimal pmt    = Math.Round(principal * taxaMensal * fator / (fator - 1m), 2);
        decimal saldo  = principal;

        for (int i = 1; i <= n; i++)
        {
            decimal juros       = Math.Round(saldo * taxaMensal, 2);
            decimal amortizacao = i == n ? saldo : Math.Round(pmt - juros, 2);
            decimal valorParcela = i == n ? Math.Round(amortizacao + juros, 2) : pmt;

            parcelas.Add(new InstallmentDetail
            {
                Numero       = i,
                SaldoDevedor = Math.Round(saldo, 2),
                Amortizacao  = Math.Round(amortizacao, 2),
                Juros        = juros,
                ValorParcela = valorParcela
            });

            saldo = Math.Round(saldo - amortizacao, 2);
        }

        return parcelas;
    }

    private static decimal Pow(decimal baseVal, int exp)
    {
        decimal result = 1m;
        for (int i = 0; i < exp; i++) result *= baseVal;
        return result;
    }
}
