using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Dylan_Artavia_examen2
{
    public partial class frm_inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            // Redirigir a la página de reserva
            Response.Redirect("frm_reserva.aspx");
        }
    }
}