using System;
using System.Collections.Generic;
using Datos;
using Entidades;

namespace Negocio
{
    public class CitaNegocio
    {
        private CitaDatos datos = new CitaDatos();

        public List<Cita> Listar()
        {
            return datos.Consultar(null);
        }

        public Cita ObtenerPorId(int idCita)
        {
            List<Cita> lista = datos.Consultar(idCita);
            return lista.Count > 0 ? lista[0] : null;
        }

        public void Guardar(Cita c)
        {
            Validar(c);
            if (c.IdCita == 0)
                datos.Insertar(c);
            else
                datos.Actualizar(c);
        }

        public void Eliminar(int idCita)
        {
            datos.Eliminar(idCita);
        }

        private void Validar(Cita c)
        {
            if (string.IsNullOrWhiteSpace(c.Paciente))
                throw new Exception("El nombre del paciente es obligatorio.");
            if (c.Fecha.Date < DateTime.Today && c.IdCita == 0)
                throw new Exception("No puedes agendar una cita en una fecha pasada.");
        }
    }
}
