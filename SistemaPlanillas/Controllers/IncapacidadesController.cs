using Microsoft.AspNetCore.Mvc;
using SistemaPlanillas.Data;
namespace SistemaPlanillas.Controllers;
public class IncapacidadesController : Controller
{
    private readonly ModulosBD db = new();
    public IActionResult Index()
    {
        ViewBag.Empleados = db.Empleados();
        ViewBag.Registros = db.Consultar(@"SELECT i.id_incapacidad ID,CONCAT(e.nombre,' ',e.apellido1) Empleado,i.fecha_inicio Inicio,i.fecha_fin Fin,i.entidad Entidad,i.numero_boleta Boleta,i.estado Estado FROM incapacidades i JOIN empleado e ON e.id_empleado=i.id_empleado ORDER BY i.id_incapacidad DESC");
        return View();
    }
    [HttpPost][ValidateAntiForgeryToken]
    public IActionResult Guardar(int id_empleado, DateTime fecha_inicio, DateTime fecha_fin, string? entidad, string? numero_boleta, string? observaciones)
    {
        if (id_empleado <= 0) ModelState.AddModelError("id_empleado", "Seleccione un empleado."); if (fecha_inicio == default) ModelState.AddModelError("fecha_inicio", "Indique una fecha."); if (fecha_fin == default) ModelState.AddModelError("fecha_fin", "Indique una fecha."); if (fecha_fin < fecha_inicio) ModelState.AddModelError("fecha_fin", "La fecha final debe ser igual o posterior a la inicial.");
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
            return RedirectToAction(nameof(Index));
        }
        try
        {
            db.Ejecutar("INSERT INTO incapacidades (id_empleado, fecha_inicio, fecha_fin, entidad, numero_boleta, observaciones, estado) VALUES (@id_empleado, @fecha_inicio, @fecha_fin, @entidad, @numero_boleta, @observaciones, 'Registrada')", ModulosBD.P("@id_empleado", id_empleado), ModulosBD.P("@fecha_inicio", fecha_inicio), ModulosBD.P("@fecha_fin", fecha_fin), ModulosBD.P("@entidad", entidad), ModulosBD.P("@numero_boleta", numero_boleta), ModulosBD.P("@observaciones", observaciones));
            TempData["Ok"] = "Registro guardado correctamente.";
        }
        catch (Exception ex) when (ex is MySql.Data.MySqlClient.MySqlException)
        {
            TempData["Error"] = "No se pudo guardar. Revise que el empleado exista y que no haya un registro duplicado.";
        }
        return RedirectToAction(nameof(Index));
    }
}
