using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/calendario")]
public class CalendarController : ControllerBase
{
    private readonly CalendarService _service;

    public CalendarController(CalendarService service)
    {
        _service = service;
    }

    [HttpPost("parcelas")]
    public IActionResult GerarParcelas([FromBody] InstallmentDateRequest request)
    {
        var datas = _service.GerarDatasParcelas(
            request.QuantidadeParcelas,
            request.DiaDoMes,
            request.DataInicial
        );

        return Ok(new InstallmentDateResponse { Datas = datas });
    }
}
