
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;




namespace SistemaPlanillas.Models
{
    public class MisVacacionesViewModel
    {
        public int SaldoDisponible { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime? FechaInicio { get; set; }

        [Required(ErrorMessage = "La fecha final es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }

        public string? Observaciones { get; set; }

        public string? Mensaje { get; set; }

        public List<VacacionHistorial> Solicitudes { get; set; }
            = new List<VacacionHistorial>();
    }

    public class VacacionHistorial
    {
        public DateTime FechaSolicitud { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public int DiasSolicitados { get; set; }

        public string? Observaciones { get; set; }

        public string Estado { get; set; } = "Pendiente";
    }
}

