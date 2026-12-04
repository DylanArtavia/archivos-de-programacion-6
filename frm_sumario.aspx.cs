using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Dylan_Artavia_examen2
{
    public partial class frm_sumario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            {
                // Cargar los datos de la cookie si existe
                if (!IsPostBack)
                {
                    HttpCookie cookieHotel = Request.Cookies["HotelCookie"];

                    if (cookieHotel == null)
                    {
                        lblMensaje.Text = "No existen datos de reservación!!!";
                    }
                    else
                    {
                        // Cargar los datos de la cookie en los campos de texto
                        txtHabitacion.Text = cookieHotel["habitacion"];
                        txtNombre.Text = cookieHotel["nombre"];
                        txtCedula.Text = cookieHotel["cedula"];
                        txtCorreo.Text = cookieHotel["correo"];
                        txtTelefono.Text = cookieHotel["telefono"];
                        txtAdultos.Text = cookieHotel["adultos"];
                        ddlTipo.SelectedValue = cookieHotel["tarifa"];
                        txtDias.Text = cookieHotel["dias"];

                        int intIngreso = Convert.ToInt32(cookieHotel["ingreso"]);
                        chkIngreso.Checked = (intIngreso == 1);

                        // Variables para cálculos 
                        int intTarifa = Convert.ToInt32(cookieHotel["tarifa"]);
                        int intDias = Convert.ToInt32(cookieHotel["dias"]);
                        int intAdultos = Convert.ToInt32(cookieHotel["adultos"]);
                        
                        double dblEstadiaBase, dblAdicionales = 0, dblCargoTemprano = 0;
                        double dblSubtotal, dblImpuestos, dblTotal;

                        //  Tarifa base aplica para 1 o 2 personas por día
                        dblEstadiaBase = intTarifa * intDias;

                        //  Personas adicionales (más de 2) pagan 25% de la tarifa por día por persona
                        if (intAdultos > 2)
                        {
                            int intPersonasExtra = intAdultos - 2;
                            dblAdicionales = intPersonasExtra * (intTarifa * 0.25) * intDias;
                        }

                        //  Ingreso temprano cobra la mitad de la tarifa de 1 día
                        if (intIngreso == 1)
                        {
                            dblCargoTemprano = intTarifa * 0.50;
                        }

                        //  Subtotal, Impuestos (15%) y Total
                        dblSubtotal = dblEstadiaBase + dblAdicionales + dblCargoTemprano;
                        dblImpuestos = dblSubtotal * 0.15;
                        dblTotal = dblSubtotal + dblImpuestos;

                        // Despliegue en pantalla
                        txtSubtotal.Text = dblSubtotal.ToString("0.00");
                        txtImpuestos.Text = dblImpuestos.ToString("0.00");
                        txtTotal.Text = dblTotal.ToString("0.00");
                    }
                }
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            {
                // Guardar los datos en la base de datos
                try
                {
                    //  Cadena de conexión
                    string strCadena = ConfigurationManager.ConnectionStrings["Hoteles"].ConnectionString;
                    
                    using (SqlConnection con = new SqlConnection(strCadena))
                    {
                        //  Consulta SQL para insertar los datos en la tabla Reservas
                        string strQuery = @"INSERT INTO Reservas 
                                        (Habitacion, Nombre, Cedula, Correo, Telefono, Adultos, tarifa, Ingreso, Dias, Subtotal, Impuestos, Total) 
                                        VALUES 
                                        (@Habitacion, @Nombre, @Cedula, @Correo, @Telefono, @Adultos, @tarifa, @Ingreso, @Dias, @Subtotal, @Impuestos, @Total)";
                        //  Crear el comando SQL y agregar los parámetros
                        SqlCommand cmd = new SqlCommand(strQuery, con);
                        cmd.Parameters.AddWithValue("@Habitacion", Convert.ToInt32(txtHabitacion.Text));
                        cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                        cmd.Parameters.AddWithValue("@Cedula", txtCedula.Text);
                        cmd.Parameters.AddWithValue("@Correo", txtCorreo.Text);
                        cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                        cmd.Parameters.AddWithValue("@Adultos", Convert.ToInt32(txtAdultos.Text));
                        cmd.Parameters.AddWithValue("@tarifa", Convert.ToInt32(ddlTipo.SelectedValue));
                        cmd.Parameters.AddWithValue("@Ingreso", chkIngreso.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@Dias", Convert.ToInt32(txtDias.Text));
                        cmd.Parameters.AddWithValue("@Subtotal", Convert.ToDecimal(txtSubtotal.Text));
                        cmd.Parameters.AddWithValue("@Impuestos", Convert.ToDecimal(txtImpuestos.Text));
                        cmd.Parameters.AddWithValue("@Total", Convert.ToDecimal(txtTotal.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                        // Mostrar mensaje de éxito
                        lblMensaje.ForeColor = System.Drawing.Color.Green;
                        lblMensaje.Text = "¡Reservación guardada exitosamente en la base de datos!";
                        btnGuardar.Enabled = false;
                    }
                }
                
                catch (Exception ex)
                {
                    // Mostrar mensaje de error
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "Error al guardar: " + ex.Message;
                }
            }
        }

        protected void txtHabitacion_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
  