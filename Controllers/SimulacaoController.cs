using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/simulacao")]
public class SimulacaoController : ControllerBase
{
    private readonly LoanSimulationService _service;

    public SimulacaoController(LoanSimulationService service)
    {
        _service = service;
    }

    [HttpPost("emprestimo")]
    public IActionResult SimularEmprestimo([FromBody] LoanSimulationRequest request)
    {
        var resultado = _service.SimularEmprestimo(request);
        return Ok(resultado);
    }
}
