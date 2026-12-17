using MySql.Data.MySqlClient;
using System.Data;
namespace SistemaPlanillas.Data;
public class ModulosBD
{
    private readonly ConexionBD _bd = new();
    public DataTable Consultar(string sql, params MySqlParameter[] parametros)
    {
        using var cn = _bd.ObtenerConexion(); using var cmd = new MySqlCommand(sql, cn);
        cmd.Parameters.AddRange(parametros); using var da = new MySqlDataAdapter(cmd);
        var dt = new DataTable(); da.Fill(dt); return dt;
    }
    public int Ejecutar(string sql, params MySqlParameter[] parametros)
    {
        using var cn = _bd.ObtenerConexion(); cn.Open(); using var cmd = new MySqlCommand(sql, cn);
        cmd.Parameters.AddRange(parametros); return cmd.ExecuteNonQuery();
    }
    public DataTable Empleados() => Consultar("SELECT id_empleado, CONCAT(nombre,' ',apellido1,' ',COALESCE(apellido2,'')) nombre FROM empleado ORDER BY nombre,apellido1");
    public static MySqlParameter P(string nombre, object? valor) => new(nombre, valor ?? DBNull.Value);
}
