using Microsoft.AspNetCore.Mvc;
using SistemaPlanillas.Data;
namespace SistemaPlanillas.Controllers;
public class AguinaldoController : Controller
{
    private readonly ModulosBD db = new();
    public IActionResult Index()
    {
        ViewBag.Empleados = db.Empleados();
        ViewBag.Registros = db.Consultar(@"SELECT s.id_salario ID,CONCAT(e.nombre,' ',e.apellido1) Empleado,s.mes Mes,s.salario_ordinario Ordinario,s.salario_extraordinario Extraordinario, (s.salario_ordinario+s.salario_extraordinario) Total FROM salarios_devengados s JOIN empleado e ON e.id_empleado=s.id_empleado ORDER BY s.mes DESC,s.id_salario DESC");
        return View();
    }
    [HttpPost][ValidateAntiForgeryToken]
    public IActionResult Guardar(int id_empleado, DateTime mes, decimal salario_ordinario, decimal salario_extraordinario)
    {
        if (id_empleado <= 0) ModelState.AddModelError("id_empleado", "Seleccione un empleado."); if (mes == default) ModelState.AddModelError("mes", "Indique una fecha."); if (salario_ordinario < 0) ModelState.AddModelError("salario_ordinario", "El valor no puede ser negativo."); if (salario_extraordinario < 0) ModelState.AddModelError("salario_extraordinario", "El valor no puede ser negativo."); if (mes.Day != 1) ModelState.AddModelError("mes", "Use el primer día del mes para evitar duplicados.");
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
            return RedirectToAction(nameof(Index));
        }
        try
        {
            db.Ejecutar("INSERT INTO salarios_devengados (id_empleado, mes, salario_ordinario, salario_extraordinario) VALUES (@id_empleado, @mes, @salario_ordinario, @salario_extraordinario)", ModulosBD.P("@id_empleado", id_empleado), ModulosBD.P("@mes", mes), ModulosBD.P("@salario_ordinario", salario_ordinario), ModulosBD.P("@salario_extraordinario", salario_extraordinario));
            TempData["Ok"] = "Registro guardado correctamente.";
        }
        catch (Exception ex) when (ex is MySql.Data.MySqlClient.MySqlException)
        {
            TempData["Error"] = "No se pudo guardar. Revise que el empleado exista y que no haya un registro duplicado.";
        }
        return RedirectToAction(nameof(Index));
    }
}
