using Microsoft.AspNetCore.Mvc;
using SistemaPlanillas.Data;
namespace SistemaPlanillas.Controllers;
public class HorasExtraController : Controller
{
    private readonly ModulosBD db = new();
    public IActionResult Index()
    {
        ViewBag.Empleados = db.Empleados();
        ViewBag.Registros = db.Consultar(@"SELECT h.id_hora_extra ID, CONCAT(e.nombre,' ',e.apellido1) Empleado, h.fecha Fecha, h.horas Horas, h.valor_hora `Valor hora`, ROUND(h.horas*h.valor_hora*1.5,2) `Pago estimado`,h.estado Estado FROM horas_extra h JOIN empleado e ON e.id_empleado=h.id_empleado ORDER BY h.id_hora_extra DESC");
        return View();
    }
    [HttpPost][ValidateAntiForgeryToken]
    public IActionResult Guardar(int id_empleado, DateTime fecha, decimal horas, decimal valor_hora, string? motivo)
    {
        if (id_empleado <= 0) ModelState.AddModelError("id_empleado", "Seleccione un empleado."); if (fecha == default) ModelState.AddModelError("fecha", "Indique una fecha."); if (horas < 0) ModelState.AddModelError("horas", "El valor no puede ser negativo."); if (valor_hora < 0) ModelState.AddModelError("valor_hora", "El valor no puede ser negativo."); if (horas <= 0 || horas > 24) ModelState.AddModelError("horas", "Las horas deben ser mayores a 0 y como máximo 24; revise además los límites legales.");
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
            return RedirectToAction(nameof(Index));
        }
        try
        {
            db.Ejecutar("INSERT INTO horas_extra (id_empleado, fecha, horas, valor_hora, motivo, estado) VALUES (@id_empleado, @fecha, @horas, @valor_hora, @motivo, 'Pendiente')", ModulosBD.P("@id_empleado", id_empleado), ModulosBD.P("@fecha", fecha), ModulosBD.P("@horas", horas), ModulosBD.P("@valor_hora", valor_hora), ModulosBD.P("@motivo", motivo));
            TempData["Ok"] = "Registro guardado correctamente.";
        }
        catch (Exception ex) when (ex is MySql.Data.MySqlClient.MySqlException)
        {
            TempData["Error"] = "No se pudo guardar. Revise que el empleado exista y que no haya un registro duplicado.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost][ValidateAntiForgeryToken]
    public IActionResult Resolver(int id, string decision, string etapa)
    {
        if (id <= 0 || (decision != "Aprobada" && decision != "Rechazada") || (etapa != "Jefatura" && etapa != "RRHH")) return BadRequest();
        var actual = db.Consultar("SELECT estado FROM horas_extra WHERE id_hora_extra=@id", ModulosBD.P("@id", id));
        if (actual.Rows.Count == 0) return NotFound();
        var estado = actual.Rows[0]["estado"].ToString();
        var permitido = etapa == "Jefatura" && estado == "Pendiente" || etapa == "RRHH" && estado == "Aprobada jefatura";
        if (!permitido) { TempData["Error"] = "La solicitud no está en la etapa indicada."; return RedirectToAction(nameof(Index)); }
        var nuevo = decision == "Rechazada" ? "Rechazada" : etapa == "Jefatura" ? "Aprobada jefatura" : "Aprobada RRHH";
        db.Ejecutar("UPDATE horas_extra SET estado=@estado WHERE id_hora_extra=@id", ModulosBD.P("@estado", nuevo), ModulosBD.P("@id", id));
        db.Ejecutar("INSERT INTO notificaciones (id_empleado,mensaje) SELECT id_empleado,@mensaje FROM horas_extra WHERE id_hora_extra=@id", ModulosBD.P("@mensaje", $"Horas extra #{id}: {nuevo}"), ModulosBD.P("@id", id));
        TempData["Ok"] = "Solicitud actualizada y notificación registrada.";
        return RedirectToAction(nameof(Index));
    }
}
