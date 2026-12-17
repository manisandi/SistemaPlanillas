using Microsoft.AspNetCore.Mvc;
using SistemaPlanillas.Data;
namespace SistemaPlanillas.Controllers;
public class AsistenciaController : Controller
{
    private readonly ModulosBD db = new();
    public IActionResult Index()
    {
        ViewBag.Empleados = db.Empleados();
        ViewBag.Registros = db.Consultar(@"SELECT a.id_asistencia ID,CONCAT(e.nombre,' ',e.apellido1) Empleado,a.fecha Fecha,a.hora_entrada Entrada,a.hora_salida Salida,a.observaciones Observaciones FROM asistencia a JOIN empleado e ON e.id_empleado=a.id_empleado ORDER BY a.fecha DESC,a.id_asistencia DESC");
        return View();
    }
    [HttpPost][ValidateAntiForgeryToken]
    public IActionResult Guardar(int id_empleado, DateTime fecha, TimeSpan? hora_entrada, TimeSpan? hora_salida, string? observaciones)
    {
        if (id_empleado <= 0) ModelState.AddModelError("id_empleado", "Seleccione un empleado."); if (fecha == default) ModelState.AddModelError("fecha", "Indique una fecha."); if (hora_salida.HasValue && !hora_entrada.HasValue) ModelState.AddModelError("hora_entrada", "Indique la entrada antes de la salida.");
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
            return RedirectToAction(nameof(Index));
        }
        try
        {
            db.Ejecutar("INSERT INTO asistencia (id_empleado, fecha, hora_entrada, hora_salida, observaciones) VALUES (@id_empleado, @fecha, @hora_entrada, @hora_salida, @observaciones)", ModulosBD.P("@id_empleado", id_empleado), ModulosBD.P("@fecha", fecha), ModulosBD.P("@hora_entrada", hora_entrada), ModulosBD.P("@hora_salida", hora_salida), ModulosBD.P("@observaciones", observaciones));
            TempData["Ok"] = "Registro guardado correctamente.";
        }
        catch (Exception ex) when (ex is MySql.Data.MySqlClient.MySqlException)
        {
            TempData["Error"] = "No se pudo guardar. Revise que el empleado exista y que no haya un registro duplicado.";
        }
        return RedirectToAction(nameof(Index));
    }
}
