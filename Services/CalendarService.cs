using LoanCalendar.Api.Utils;

public class CalendarService
{
    public List<DateTime> GerarDatasParcelas(int quantidade, int dia, DateTime dataInicial)
    {
        var datas = new List<DateTime>();

        var dataBase = new DateTime(dataInicial.Year, dataInicial.Month, 1);

        for (int i = 0; i < quantidade; i++)
        {
            var mes = dataBase.AddMonths(i);

            var ultimoDia = DateTime.DaysInMonth(mes.Year, mes.Month);
            var diaAjustado = Math.Min(dia, ultimoDia);

            var vencimento = new DateTime(mes.Year, mes.Month, diaAjustado);

            vencimento = AjustarParaDiaUtil(vencimento);

            datas.Add(vencimento);
        }

        return datas;
    }

    private DateTime AjustarParaDiaUtil(DateTime data)
    {
        while (IsFimDeSemana(data) || FeriadosBrasil.IsFeriado(data))
        {
            data = data.AddDays(1);
        }

        return data;
    }

    private bool IsFimDeSemana(DateTime data)
    {
        return data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday;
    }
}
