public class CalendarServiceTests
{
    private readonly CalendarService _service = new();

    [Fact]
    public void GerarDatasParcelas_RetornaQuantidadeCorreta()
    {
        var datas = _service.GerarDatasParcelas(6, 10, new DateOnly(2025, 1, 1));
        Assert.Equal(6, datas.Count);
    }

    [Fact]
    public void GerarDatasParcelas_AjustaSabadoParaSegunda()
    {
        // 01/06/2024 é sábado → ajusta para 03/06/2024 (segunda)
        var datas = _service.GerarDatasParcelas(1, 1, new DateOnly(2024, 6, 1));
        Assert.Equal(new DateOnly(2024, 6, 3), datas[0]);
    }

    [Fact]
    public void GerarDatasParcelas_AjustaFeriadoEmFimDeSemanaParaProximoDiaUtil()
    {
        // 15/11/2025 é sábado E Proclamação da República → ajusta para 17/11/2025 (segunda)
        var datas = _service.GerarDatasParcelas(1, 15, new DateOnly(2025, 11, 1));
        Assert.Equal(new DateOnly(2025, 11, 17), datas[0]);
    }

    [Fact]
    public void GerarDatasParcelas_DiaMaiorQueDiasDoMes_UsaUltimoDia()
    {
        // dia=31 em fevereiro de 2024 (bissexto) → 29/02/2024
        var datas = _service.GerarDatasParcelas(1, 31, new DateOnly(2024, 2, 1));
        Assert.Equal(new DateOnly(2024, 2, 29), datas[0]);
    }

    [Fact]
    public void GerarDatasParcelas_DiaCaiAntesDataInicial_ComecaNoProximoMes()
    {
        // DiaDoMes=10, DataInicial=20/01/2025: jan 10 < jan 20 → primeira parcela em fev 10
        var datas = _service.GerarDatasParcelas(2, 10, new DateOnly(2025, 1, 20));
        Assert.Equal(new DateOnly(2025, 2, 10), datas[0]);
        Assert.Equal(new DateOnly(2025, 3, 10), datas[1]);
    }

    [Fact]
    public void GerarDatasParcelas_DiaIgualDataInicial_NaoAvancaMes()
    {
        // DiaDoMes=15, DataInicial=15/01/2025: jan 15 == jan 15 → começa em janeiro
        var datas = _service.GerarDatasParcelas(1, 15, new DateOnly(2025, 1, 15));
        Assert.Equal(1, datas[0].Month);
        Assert.Equal(15, datas[0].Day);
    }
}
