namespace SistemaPlanillas.Models
{
    public class Permiso
    {
        public int IdPermiso { get; set; }

        public int IdEmpleado { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public string? Motivo { get; set; }

        public string GoceSalarial { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;
    }
}