using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _3ero2026PVI
{
    public partial class frm_Consulta : System.Web.UI.Page
    {
        SqlDataAdapter AdaptadorEmpleados = new SqlDataAdapter();
        DataSet DataEmpleados;
        


        void metConexion()
        {
            // Creamos objeto de conexion
            SqlConnection conexion = new SqlConnection();

            // Cargamos el string de conexion
            string strconexion = ConfigurationManager.ConnectionStrings["planilla"]
                    .ConnectionString;

            conexion.ConnectionString = strconexion;
            conexion.Open();
          

            AdaptadorEmpleados = new SqlDataAdapter("select cedula,nombre,salario from empleados",
                                                  conexion);
            SqlCommandBuilder Command = new SqlCommandBuilder(AdaptadorEmpleados);

            //Creamos datset
            DataEmpleados = new DataSet();
            AdaptadorEmpleados.Fill(DataEmpleados, "empleados");
            conexion.Close();



        }

        protected void Page_Load(object sender, EventArgs e)
        {
            metConexion();
            if (!IsPostBack)
            {
                grdEmpleados.DataSource = DataEmpleados.Tables["empleados"];
                grdEmpleados.DataBind();
            }


            }
    }
}