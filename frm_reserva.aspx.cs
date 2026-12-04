using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;



namespace Dylan_Artavia_examen2
{
    public partial class frm_reserva : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            {
                // Cargar los datos de la cookie si existe
                if (!IsPostBack)
                {
                    HttpCookie cookieHotel = Request.Cookies["HotelCookie"];
                    if (cookieHotel != null)
                    {
                        txtHabitacion.Text = cookieHotel["habitacion"];
                        txtNombre.Text = cookieHotel["nombre"];
                        txtCedula.Text = cookieHotel["cedula"];
                        txtCorreo.Text = cookieHotel["correo"];
                        txtTelefono.Text = cookieHotel["telefono"];
                        txtAdultos.Text = cookieHotel["adultos"];
                        ddlTipo.SelectedValue = cookieHotel["tarifa"];
                        txtDias.Text = cookieHotel["dias"];
                        chkIngreso.Checked = (cookieHotel["ingreso"] == "1");
                    }
                }
            }


        }

        protected void btnSiguiente_Click(object sender, EventArgs e)
        {
            {
                // Validar los campos antes de guardar la cookie
                if (Page.IsValid)
                {
                    string strIngreso;
                    if (chkIngreso.Checked == true)
                        strIngreso = "1";
                    else
                        strIngreso = "0";

                    //  Creación de la cookie
                    HttpCookie cookieHotel = new HttpCookie("HotelCookie");

                    //  Llena los datos
                    cookieHotel["habitacion"] = txtHabitacion.Text;
                    cookieHotel["nombre"] = txtNombre.Text;
                    cookieHotel["cedula"] = txtCedula.Text;
                    cookieHotel["correo"] = txtCorreo.Text;
                    cookieHotel["telefono"] = txtTelefono.Text;
                    cookieHotel["adultos"] = txtAdultos.Text;
                    cookieHotel["ingreso"] = strIngreso;
                    cookieHotel["tarifa"] = ddlTipo.SelectedValue;
                    cookieHotel["dias"] = txtDias.Text;

                    //  Expiración
                    cookieHotel.Expires = DateTime.Today.AddDays(10);

                    //  Escribirla
                    Response.Cookies.Add(cookieHotel);

                    Response.Redirect("frm_sumario.aspx");
                }
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            {
                // Limpiar los campos del formulario
                txtHabitacion.Text = "";
                txtNombre.Text = "";
                txtCedula.Text = "";
                txtCorreo.Text = "";
                txtTelefono.Text = "";
                txtAdultos.Text = "";
                txtDias.Text = "";
                chkIngreso.Checked = false;
                ddlTipo.SelectedIndex = 0;

                // Elimina la cookie para que no vuelva a cargar los datos anteriores al abrir la página
                if (Request.Cookies["HotelCookie"] != null)
                {
                    HttpCookie cookieLimpiar = new HttpCookie("HotelCookie");
                    cookieLimpiar.Expires = DateTime.Now.AddDays(-1);
                    Response.Cookies.Add(cookieLimpiar);
                }
            }
        }
    }
}
 