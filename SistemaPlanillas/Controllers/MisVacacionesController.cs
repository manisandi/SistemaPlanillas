

using Microsoft.AspNetCore.Mvc;
using SistemaPlanillas.Models;

namespace SistemaPlanillas.Controllers
{
    public class MisVacacionesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var modelo = new MisVacacionesViewModel
            {
                SaldoDisponible = 12,
                Solicitudes = new List<VacacionHistorial>()
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(MisVacacionesViewModel modelo)
        {
            // Saldo provisional
            modelo.SaldoDisponible = 12;

            // Historial provisional
            modelo.Solicitudes = new List<VacacionHistorial>();

            // Validar fechas
            if (modelo.FechaInicio.HasValue &&
                modelo.FechaFin.HasValue)
            {
                if (modelo.FechaFin.Value.Date <=
                    modelo.FechaInicio.Value.Date)
                {
                    ModelState.AddModelError(
                        "FechaFin",
                        "La fecha final debe ser posterior a la fecha inicial."
                    );
                }
                else
                {
                    int dias = (modelo.FechaFin.Value.Date -
                                modelo.FechaInicio.Value.Date).Days + 1;

                    if (dias > modelo.SaldoDisponible)
                    {
                        ModelState.AddModelError(
                            "FechaFin",
                            "No tienes suficientes días disponibles."
                        );
                    }
                }
            }

            // Si existen errores, regresar a la vista
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            // Validación correcta.
            // Todavía no se registra ninguna solicitud.

            TempData["Aviso"] =
                "Las fechas y el saldo fueron validados correctamente. " +
                "Tu solicitud todavía no ha sido enviada.";

            return RedirectToAction("Index");
        }
    }
}

