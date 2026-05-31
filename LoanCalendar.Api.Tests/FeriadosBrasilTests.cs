public class FeriadosBrasilTests
{
    [Theory]
    [InlineData(2024, 1, 1)]   // Ano Novo
    [InlineData(2024, 4, 21)]  // Tiradentes
    [InlineData(2024, 5, 1)]   // Dia do Trabalho
    [InlineData(2024, 9, 7)]   // Independência
    [InlineData(2024, 10, 12)] // Nossa Senhora Aparecida
    [InlineData(2024, 11, 2)]  // Finados
    [InlineData(2024, 11, 15)] // Proclamação da República
    [InlineData(2024, 12, 25)] // Natal
    public void IsFeriado_FeriadosFixos_RetornaVerdadeiro(int ano, int mes, int dia)
    {
        Assert.True(FeriadosBrasil.IsFeriado(new DateOnly(ano, mes, dia)));
    }

    [Fact]
    public void IsFeriado_CarnavalSegunda2024_RetornaVerdadeiro()
    {
        // Páscoa 2024 = 31/03 → Segunda de Carnaval = 12/02
        Assert.True(FeriadosBrasil.IsFeriado(new DateOnly(2024, 2, 12)));
    }

    [Fact]
    public void IsFeriado_CarnavalTerca2024_RetornaVerdadeiro()
    {
        // Páscoa 2024 = 31/03 → Terça de Carnaval = 13/02
        Assert.True(FeriadosBrasil.IsFeriado(new DateOnly(2024, 2, 13)));
    }

    [Fact]
    public void IsFeriado_SextaSanta2024_RetornaVerdadeiro()
    {
        // Páscoa 2024 = 31/03 → Sexta-feira Santa = 29/03
        Assert.True(FeriadosBrasil.IsFeriado(new DateOnly(2024, 3, 29)));
    }

    [Fact]
    public void IsFeriado_CorpusChristi2024_RetornaVerdadeiro()
    {
        // Páscoa 2024 = 31/03 → Corpus Christi = 30/05
        Assert.True(FeriadosBrasil.IsFeriado(new DateOnly(2024, 5, 30)));
    }

    [Theory]
    [InlineData(2024, 3, 15)]
    [InlineData(2024, 7, 4)]
    [InlineData(2024, 8, 20)]
    public void IsFeriado_DiasNormais_RetornaFalso(int ano, int mes, int dia)
    {
        Assert.False(FeriadosBrasil.IsFeriado(new DateOnly(ano, mes, dia)));
    }
}
