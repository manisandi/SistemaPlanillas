using Microsoft.AspNetCore.Mvc;
using SistemaPlanillas.Data;
namespace SistemaPlanillas.Controllers;
public class ConsultasController : Controller
{
 public IActionResult Index(string? tabla)
 {
  var disponibles = new Dictionary<string,string> { ["empleado"]="SELECT id_empleado,cedula,nombre,apellido1,apellido2 FROM empleado",["departamento"]="SELECT * FROM departamento",["puesto"]="SELECT * FROM puesto",["permisos"]="SELECT * FROM permisos",["vacaciones"]="SELECT * FROM vacaciones",["horas_extra"]="SELECT * FROM horas_extra",["incapacidades"]="SELECT * FROM incapacidades",["asistencia"]="SELECT * FROM asistencia",["planillas"]="SELECT * FROM planillas",["liquidaciones"]="SELECT * FROM liquidaciones",["notificaciones"]="SELECT * FROM notificaciones"};
  ViewBag.Tablas=disponibles.Keys.ToArray(); ViewBag.Tabla=tabla;
  ViewBag.Datos=tabla!=null&&disponibles.TryGetValue(tabla,out var sql)?new ModulosBD().Consultar(sql+" LIMIT 500"):null;
  return View();
 }
}
