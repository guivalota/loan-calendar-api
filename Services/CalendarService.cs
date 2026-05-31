using LoanCalendar.Api.Utils;

public class CalendarService
{
    public List<DateOnly> GerarDatasParcelas(int quantidade, int dia, DateOnly dataInicial)
    {
        var datas = new List<DateOnly>();
        var dataBase = new DateOnly(dataInicial.Year, dataInicial.Month, 1);

        // Se o dia-alvo no mês inicial cair antes da dataInicial, começa no mês seguinte
        var diaNoMesInicial = Math.Min(dia, DateTime.DaysInMonth(dataBase.Year, dataBase.Month));
        if (new DateOnly(dataBase.Year, dataBase.Month, diaNoMesInicial) < dataInicial)
            dataBase = dataBase.AddMonths(1);

        for (int i = 0; i < quantidade; i++)
        {
            var mes = dataBase.AddMonths(i);
            var ultimoDia = DateTime.DaysInMonth(mes.Year, mes.Month);
            var diaAjustado = Math.Min(dia, ultimoDia);
            var vencimento = new DateOnly(mes.Year, mes.Month, diaAjustado);

            vencimento = AjustarParaDiaUtil(vencimento);
            datas.Add(vencimento);
        }

        return datas;
    }

    private DateOnly AjustarParaDiaUtil(DateOnly data)
    {
        while (IsFimDeSemana(data) || FeriadosBrasil.IsFeriado(data))
            data = data.AddDays(1);

        return data;
    }

    private bool IsFimDeSemana(DateOnly data)
    {
        return data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday;
    }
}
