using System;

namespace Entidades
{
    public class Cita
    {
        public int IdCita { get; set; }
        public string Paciente { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public string Motivo { get; set; }
    }
}
