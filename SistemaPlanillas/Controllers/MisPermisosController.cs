using Microsoft.AspNetCore.Mvc;
using SistemaPlanillas.Data;
using SistemaPlanillas.Models;
using MySql.Data.MySqlClient;

namespace SistemaPlanillas.Controllers
{
    public class MisPermisosController : Controller
    {
        private readonly ConexionBD _conexionBD;

        public MisPermisosController()
        {
            _conexionBD = new ConexionBD();
        }

        private List<Empleado> ObtenerEmpleados()
        {
            List<Empleado> lista = new List<Empleado>();

            using (MySqlConnection conexion = _conexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = "SELECT * FROM empleado";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Empleado
                            {
                                IdEmpleado = Convert.ToInt32(reader["id_empleado"]),
                                Nombre = reader["nombre"].ToString() ?? ""
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public IActionResult Index()
        {
            ViewBag.Empleados = ObtenerEmpleados();

            return View();
        }
    }
}