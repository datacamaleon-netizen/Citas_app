using Microsoft.AspNetCore.Mvc;
using CitasApp.Core.Ports.In;
using CitasApp.Core.Domain;

public class CitaController : Controller
{
    private readonly IGestionarCitaUseCase _useCase;

    public CitaController(IGestionarCitaUseCase useCase)
    {
        _useCase = useCase;
    }

    public IActionResult Index(string medico)
    {
        var agenda = _useCase.ObtenerAgendaDelMedico(medico);
        return View(agenda);
    }
}
