using Microsoft.AspNetCore.Mvc;
using SistemaPlanillas.Data;
namespace SistemaPlanillas.Controllers;
public class LiquidacionController : Controller
{
    private readonly ModulosBD db = new();
    public IActionResult Index()
    {
        ViewBag.Empleados = db.Empleados();
        ViewBag.Registros = db.Consultar(@"SELECT l.id_liquidacion ID,CONCAT(e.nombre,' ',e.apellido1) Empleado,l.fecha_salida Salida,l.motivo_salida Motivo, (l.aguinaldo_pendiente+l.vacaciones_pendientes+l.preaviso+l.cesantia) `Total preliminar`,l.estado Estado FROM liquidaciones l JOIN empleado e ON e.id_empleado=l.id_empleado ORDER BY l.id_liquidacion DESC");
        return View();
    }
    [HttpPost][ValidateAntiForgeryToken]
    public IActionResult Guardar(int id_empleado, DateTime fecha_salida, string? motivo_salida, decimal aguinaldo_pendiente, decimal vacaciones_pendientes, decimal preaviso, decimal cesantia, string? observaciones)
    {
        if (id_empleado <= 0) ModelState.AddModelError("id_empleado", "Seleccione un empleado."); if (fecha_salida == default) ModelState.AddModelError("fecha_salida", "Indique una fecha."); if (aguinaldo_pendiente < 0) ModelState.AddModelError("aguinaldo_pendiente", "El valor no puede ser negativo."); if (vacaciones_pendientes < 0) ModelState.AddModelError("vacaciones_pendientes", "El valor no puede ser negativo."); if (preaviso < 0) ModelState.AddModelError("preaviso", "El valor no puede ser negativo."); if (cesantia < 0) ModelState.AddModelError("cesantia", "El valor no puede ser negativo.");
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
            return RedirectToAction(nameof(Index));
        }
        try
        {
            db.Ejecutar("INSERT INTO liquidaciones (id_empleado, fecha_salida, motivo_salida, aguinaldo_pendiente, vacaciones_pendientes, preaviso, cesantia, observaciones, estado) VALUES (@id_empleado, @fecha_salida, @motivo_salida, @aguinaldo_pendiente, @vacaciones_pendientes, @preaviso, @cesantia, @observaciones, 'Borrador')", ModulosBD.P("@id_empleado", id_empleado), ModulosBD.P("@fecha_salida", fecha_salida), ModulosBD.P("@motivo_salida", motivo_salida), ModulosBD.P("@aguinaldo_pendiente", aguinaldo_pendiente), ModulosBD.P("@vacaciones_pendientes", vacaciones_pendientes), ModulosBD.P("@preaviso", preaviso), ModulosBD.P("@cesantia", cesantia), ModulosBD.P("@observaciones", observaciones));
            TempData["Ok"] = "Registro guardado correctamente.";
        }
        catch (Exception ex) when (ex is MySql.Data.MySqlClient.MySqlException)
        {
            TempData["Error"] = "No se pudo guardar. Revise que el empleado exista y que no haya un registro duplicado.";
        }
        return RedirectToAction(nameof(Index));
    }
}
