using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class CitaDatos
    {
        public List<Cita> Consultar(int? idCita)
        {
            List<Cita> lista = new List<Cita>();

            using (SqlConnection cn = Conexion.Obtener())
            using (SqlCommand cmd = new SqlCommand("sp_Citas_Consultar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IdCita", SqlDbType.Int).Value = (object)idCita ?? DBNull.Value;

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Cita c = new Cita();
                        c.IdCita = Convert.ToInt32(dr["IdCita"]);
                        c.Paciente = dr["Paciente"].ToString();
                        c.Fecha = Convert.ToDateTime(dr["Fecha"]);
                        c.Hora = (TimeSpan)dr["Hora"];
                        c.Motivo = dr["Motivo"] == DBNull.Value ? "" : dr["Motivo"].ToString();
                        lista.Add(c);
                    }
                }
            }
            return lista;
        }

        public void Insertar(Cita c)
        {
            using (SqlConnection cn = Conexion.Obtener())
            using (SqlCommand cmd = new SqlCommand("sp_Citas_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                AgregarParametros(cmd, c);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Cita c)
        {
            using (SqlConnection cn = Conexion.Obtener())
            using (SqlCommand cmd = new SqlCommand("sp_Citas_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IdCita", SqlDbType.Int).Value = c.IdCita;
                AgregarParametros(cmd, c);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idCita)
        {
            using (SqlConnection cn = Conexion.Obtener())
            using (SqlCommand cmd = new SqlCommand("sp_Citas_Eliminar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IdCita", SqlDbType.Int).Value = idCita;
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void AgregarParametros(SqlCommand cmd, Cita c)
        {
            cmd.Parameters.Add("@Paciente", SqlDbType.NVarChar, 100).Value = c.Paciente;
            cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = c.Fecha.Date;
            cmd.Parameters.Add("@Hora", SqlDbType.Time).Value = c.Hora;
            cmd.Parameters.Add("@Motivo", SqlDbType.NVarChar, 200).Value =
                string.IsNullOrWhiteSpace(c.Motivo) ? (object)DBNull.Value : c.Motivo;
        }
    }
}
