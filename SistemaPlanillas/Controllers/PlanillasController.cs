using Microsoft.AspNetCore.Mvc;
using SistemaPlanillas.Data;
namespace SistemaPlanillas.Controllers;
public class PlanillasController : Controller
{
 private readonly ModulosBD db = new();
 public IActionResult Index()
 {
  ViewBag.Empleados = db.Empleados();
  ViewBag.Planillas = db.Consultar("SELECT * FROM planillas ORDER BY id_planilla DESC");
  ViewBag.Detalles = db.Consultar(@"SELECT d.id_detalle, d.id_planilla, CONCAT(e.nombre,' ',e.apellido1) empleado, d.salario_base, d.horas_extra, d.otros_ingresos, d.deducciones, (d.salario_base+d.horas_extra+d.otros_ingresos-d.deducciones) neto FROM detalle_planilla d JOIN empleado e ON e.id_empleado=d.id_empleado ORDER BY d.id_detalle DESC");
  return View();
 }
 [HttpPost][ValidateAntiForgeryToken]
 public IActionResult Crear(DateTime fecha_inicio,DateTime fecha_fin,string? descripcion)
 {
  if(fecha_fin<fecha_inicio) {TempData["Error"]="Rango de fechas inválido.";return RedirectToAction(nameof(Index));}
  db.Ejecutar("INSERT INTO planillas(fecha_inicio,fecha_fin,descripcion) VALUES(@a,@b,@c)",ModulosBD.P("@a",fecha_inicio),ModulosBD.P("@b",fecha_fin),ModulosBD.P("@c",descripcion));
  return RedirectToAction(nameof(Index));
 }
 [HttpPost][ValidateAntiForgeryToken]
 public IActionResult Detalle(int id_planilla,int id_empleado,decimal salario_base,decimal horas_extra,decimal otros_ingresos,decimal deducciones)
 {
  if(id_planilla<=0||id_empleado<=0||salario_base<0||horas_extra<0||otros_ingresos<0||deducciones<0) return BadRequest();
  db.Ejecutar("INSERT INTO detalle_planilla(id_planilla,id_empleado,salario_base,horas_extra,otros_ingresos,deducciones) VALUES(@p,@e,@s,@h,@o,@d) ON DUPLICATE KEY UPDATE salario_base=@s,horas_extra=@h,otros_ingresos=@o,deducciones=@d",ModulosBD.P("@p",id_planilla),ModulosBD.P("@e",id_empleado),ModulosBD.P("@s",salario_base),ModulosBD.P("@h",horas_extra),ModulosBD.P("@o",otros_ingresos),ModulosBD.P("@d",deducciones));
  return RedirectToAction(nameof(Index));
 }
}
