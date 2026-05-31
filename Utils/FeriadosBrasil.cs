namespace LoanCalendar.Api.Utils;

public static class FeriadosBrasil
{
    public static bool IsFeriado(DateOnly data)
    {
        return ObterFeriados(data.Year).Contains(data);
    }

    public static List<DateOnly> ObterFeriados(int ano)
    {
        var pascoa = CalcularPascoa(ano);

        return new List<DateOnly>
        {
            new DateOnly(ano, 1, 1),    // Ano Novo
            new DateOnly(ano, 4, 21),   // Tiradentes
            new DateOnly(ano, 5, 1),    // Dia do Trabalho
            new DateOnly(ano, 9, 7),    // Independência
            new DateOnly(ano, 10, 12),  // Nossa Senhora Aparecida
            new DateOnly(ano, 11, 2),   // Finados
            new DateOnly(ano, 11, 15),  // Proclamação da República
            new DateOnly(ano, 12, 25),  // Natal
            pascoa.AddDays(-48),        // Segunda de Carnaval
            pascoa.AddDays(-47),        // Terça de Carnaval
            pascoa.AddDays(-2),         // Sexta-feira Santa
            pascoa.AddDays(60),         // Corpus Christi
        };
    }

    private static DateOnly CalcularPascoa(int ano)
    {
        int a = ano % 19;
        int b = ano / 100;
        int c = ano % 100;
        int d = b / 4;
        int e = b % 4;
        int f = (b + 8) / 25;
        int g = (b - f + 1) / 3;
        int h = (19 * a + b - d - g + 15) % 30;
        int i = c / 4;
        int k = c % 4;
        int l = (32 + 2 * e + 2 * i - h - k) % 7;
        int m = (a + 11 * h + 22 * l) / 451;
        int mes = (h + l - 7 * m + 114) / 31;
        int dia = ((h + l - 7 * m + 114) % 31) + 1;

        return new DateOnly(ano, mes, dia);
    }
}
