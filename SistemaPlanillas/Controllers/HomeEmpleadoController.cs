using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using SistemaPlanillas.Data;

namespace SistemaPlanillas.Controllers
{
    public class HomeEmpleadoController : Controller
    {
        private readonly ConexionBD _conexionBD = new ConexionBD();

        // MOSTRAR PÁGINA DEL EMPLEADO
        public IActionResult Index(int? idEmpleado)
        {
            ViewBag.Empleados = ObtenerEmpleados();

            if (idEmpleado.HasValue)
            {
                ViewBag.Empleado = ObtenerEmpleado(idEmpleado.Value);
            }

            return View();
        }

        // OBTENER LISTA DE EMPLEADOS
        private List<dynamic> ObtenerEmpleados()
        {
            var lista = new List<dynamic>();

            using (var conexion = _conexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
                    SELECT
                        id_empleado,
                        CONCAT(
                            nombre, ' ',
                            apellido1, ' ',
                            COALESCE(apellido2, '')
                        ) AS nombre_completo
                    FROM empleado
                    ORDER BY nombre, apellido1";

                using (var cmd = new MySqlCommand(sql, conexion))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new
                        {
                            IdEmpleado =
                                Convert.ToInt32(reader["id_empleado"]),

                            NombreCompleto =
                                reader["nombre_completo"].ToString() ?? ""
                        });
                    }
                }
            }

            return lista;
        }

        // OBTENER INFORMACIÓN DEL EMPLEADO
        private Dictionary<string, object>? ObtenerEmpleado(int idEmpleado)
        {
            using (var conexion = _conexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
                    SELECT
                        e.id_empleado,
                        e.cedula,

                        CONCAT(
                            e.nombre, ' ',
                            e.apellido1, ' ',
                            COALESCE(e.apellido2, '')
                        ) AS nombre_completo,

                        COALESCE(
                            d.nombre_departamento,
                            'Sin asignar'
                        ) AS departamento,

                        COALESCE(
                            p.nombre_puesto,
                            'Sin asignar'
                        ) AS puesto,

                        COALESCE(
                            p.salario_base,
                            0
                        ) AS salario_base

                    FROM empleado e

                    LEFT JOIN departamento d
                        ON e.id_departamento = d.id_departamento

                    LEFT JOIN puesto p
                        ON e.id_puesto = p.id_puesto

                    WHERE e.id_empleado = @idEmpleado";

                using (var cmd = new MySqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue(
                        "@idEmpleado",
                        idEmpleado
                    );

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Dictionary<string, object>
                            {
                                ["IdEmpleado"] =
                                    reader["id_empleado"],

                                ["Cedula"] =
                                    reader["cedula"].ToString() ?? "",

                                ["NombreCompleto"] =
                                    reader["nombre_completo"].ToString() ?? "",

                                ["Departamento"] =
                                    reader["departamento"].ToString() ?? "",

                                ["Puesto"] =
                                    reader["puesto"].ToString() ?? "",

                                ["SalarioBase"] =
                                    Convert.ToDecimal(reader["salario_base"])
                            };
                        }
                    }
                }
            }

            return null;
        }
    }
}