public class LoanSimulationServiceTests
{
    private readonly LoanSimulationService _service = new(new CalendarService());

    // PRICE

    [Fact]
    public void CalcularPrice_ParcelasIntermediariasSaoConstantes()
    {
        var parcelas = _service.CalcularPrice(10000m, 0.025m, 12);

        for (int i = 1; i < parcelas.Count - 1; i++)
            Assert.Equal(parcelas[0].ValorParcela, parcelas[i].ValorParcela);
    }

    [Fact]
    public void CalcularPrice_SaldoChegaAZeroNaUltimaParcela()
    {
        var parcelas = _service.CalcularPrice(10000m, 0.025m, 12);
        decimal saldoApos = parcelas.Last().SaldoDevedor - parcelas.Last().Amortizacao;
        Assert.Equal(0m, saldoApos);
    }

    [Fact]
    public void CalcularPrice_SomaAmortizacoesIgualPrincipal()
    {
        var parcelas = _service.CalcularPrice(10000m, 0.025m, 12);
        Assert.Equal(10000m, parcelas.Sum(p => p.Amortizacao));
    }

    // SAC

    [Fact]
    public void CalcularSAC_PrimeiraParcelaMaiorQueUltima()
    {
        var parcelas = _service.CalcularSAC(10000m, 0.025m, 12);
        Assert.True(parcelas.First().ValorParcela > parcelas.Last().ValorParcela);
    }

    [Fact]
    public void CalcularSAC_AmortizacaoConstanteNasParcelasIntermediarias()
    {
        var parcelas = _service.CalcularSAC(10000m, 0.025m, 12);
        for (int i = 1; i < parcelas.Count - 1; i++)
            Assert.Equal(parcelas[0].Amortizacao, parcelas[i].Amortizacao);
    }

    [Fact]
    public void CalcularSAC_SomaAmortizacoesIgualPrincipal()
    {
        var parcelas = _service.CalcularSAC(10000m, 0.025m, 12);
        Assert.Equal(10000m, parcelas.Sum(p => p.Amortizacao));
    }

    // IOF

    [Fact]
    public void CalcularValorBruto_PF_BrutoMenosIOFIgualLiquido()
    {
        decimal valorLiquido = 10000m;
        int diasTotais = 12 * 30;

        decimal bruto = _service.CalcularValorBruto(valorLiquido, diasTotais, TipoPessoa.PF);
        var (iofTotal, _, _) = _service.CalcularIOF(bruto, diasTotais, TipoPessoa.PF);

        Assert.Equal(valorLiquido, Math.Round(bruto - iofTotal, 2));
    }

    [Fact]
    public void CalcularIOF_PF_MaiorQuePJ()
    {
        var (iofPF, _, _) = _service.CalcularIOF(10000m, 360, TipoPessoa.PF);
        var (iofPJ, _, _) = _service.CalcularIOF(10000m, 360, TipoPessoa.PJ);
        Assert.True(iofPF > iofPJ);
    }

    [Fact]
    public void CalcularIOF_DiasAcimaDe365_UsaMaximo365Dias()
    {
        var (iof365, _, _) = _service.CalcularIOF(10000m, 365, TipoPessoa.PF);
        var (iof370, _, _) = _service.CalcularIOF(10000m, 370, TipoPessoa.PF);
        Assert.Equal(iof365, iof370);
    }

    // Simulação completa

    [Fact]
    public void SimularEmprestimo_ValorLiquidoRecebidoIgualAoDesejado()
    {
        var request = new LoanSimulationRequest
        {
            ValorDesejado      = 10000m,
            TaxaJurosMensal    = 0.025m,
            QuantidadeParcelas = 12,
            Modalidade         = Modalidade.PRICE,
            TipoPessoa         = TipoPessoa.PF
        };

        var resultado = _service.SimularEmprestimo(request);
        Assert.Equal(10000m, resultado.ValorLiquidoRecebido);
    }

    [Fact]
    public void SimularEmprestimo_ValorSolicitadoMaiorQueValorLiquido()
    {
        var request = new LoanSimulationRequest
        {
            ValorDesejado      = 10000m,
            TaxaJurosMensal    = 0.025m,
            QuantidadeParcelas = 12,
            Modalidade         = Modalidade.SAC,
            TipoPessoa         = TipoPessoa.PF
        };

        var resultado = _service.SimularEmprestimo(request);
        Assert.True(resultado.ValorSolicitado > resultado.ValorLiquidoRecebido);
    }

    [Fact]
    public void SimularEmprestimo_ComData_TodasParcelasTemDataVencimento()
    {
        var request = new LoanSimulationRequest
        {
            ValorDesejado       = 5000m,
            TaxaJurosMensal     = 0.02m,
            QuantidadeParcelas  = 3,
            Modalidade          = Modalidade.PRICE,
            TipoPessoa          = TipoPessoa.PF,
            DataPrimeiraParcela = new DateOnly(2025, 1, 10)
        };

        var resultado = _service.SimularEmprestimo(request);
        Assert.All(resultado.Parcelas, p => Assert.NotNull(p.DataVencimento));
    }

    [Fact]
    public void SimularEmprestimo_SemData_ParcelasNaoTemDataVencimento()
    {
        var request = new LoanSimulationRequest
        {
            ValorDesejado      = 5000m,
            TaxaJurosMensal    = 0.02m,
            QuantidadeParcelas = 3,
            Modalidade         = Modalidade.SAC
        };

        var resultado = _service.SimularEmprestimo(request);
        Assert.All(resultado.Parcelas, p => Assert.Null(p.DataVencimento));
    }
}
