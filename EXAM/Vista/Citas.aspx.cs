using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

namespace EXAM.Vista
{
    public partial class Citas : System.Web.UI.Page
    {
        private CitaNegocio negocio = new CitaNegocio();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCitas();
            }
        }

        // READ
        private void CargarCitas()
        {
            try
            {
                gvCitas.DataSource = negocio.Listar();
                gvCitas.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al cargar las citas: " + ex.Message, false);
            }
        }

        // CREATE / UPDATE
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Cita c = new Cita();
                c.IdCita = Convert.ToInt32(hfIdCita.Value);
                c.Paciente = txtPaciente.Text.Trim();
                c.Fecha = DateTime.ParseExact(txtFecha.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                c.Hora = TimeSpan.Parse(txtHora.Text);
                c.Motivo = txtMotivo.Text.Trim();

                bool esNueva = c.IdCita == 0;
                negocio.Guardar(c);

                MostrarMensaje(esNueva ? "Cita registrada correctamente." : "Cita actualizada correctamente.", true);
                LimpiarFormulario();
                CargarCitas();
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        // Botones Editar / Eliminar de la tabla
        protected void gvCitas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idCita;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idCita)) return;

            try
            {
                if (e.CommandName == "Editar")
                {
                    Cita c = negocio.ObtenerPorId(idCita);
                    if (c == null) return;

                    hfIdCita.Value = c.IdCita.ToString();
                    txtPaciente.Text = c.Paciente;
                    txtFecha.Text = c.Fecha.ToString("yyyy-MM-dd");
                    txtHora.Text = c.Hora.ToString(@"hh\:mm");
                    txtMotivo.Text = c.Motivo;
                    lblTituloForm.Text = "Editar cita #" + c.IdCita;
                    btnGuardar.Text = "Actualizar";
                }
                else if (e.CommandName == "Eliminar")  // DELETE
                {
                    negocio.Eliminar(idCita);
                    MostrarMensaje("Cita eliminada.", true);
                    LimpiarFormulario();
                    CargarCitas();
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Visible = false;
        }

        private void LimpiarFormulario()
        {
            hfIdCita.Value = "0";
            txtPaciente.Text = "";
            txtFecha.Text = "";
            txtHora.Text = "";
            txtMotivo.Text = "";
            lblTituloForm.Text = "Nueva cita";
            btnGuardar.Text = "Guardar";
        }

        private void MostrarMensaje(string texto, bool exito)
        {
            lblMensaje.Text = texto;
            lblMensaje.CssClass = exito ? "alert alert-success" : "alert alert-danger";
            lblMensaje.Style["display"] = "block";
            lblMensaje.Visible = true;
        }
    }
}
