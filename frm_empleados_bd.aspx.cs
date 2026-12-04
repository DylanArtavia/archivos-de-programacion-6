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
    public partial class frm_empleados_bd : System.Web.UI.Page
    {

        SqlDataAdapter AdaptadorEmpleados = new SqlDataAdapter();
        DataSet DataEmpleados;
        int i;
        DataRow ofila;


        void metConexion()
        {
            // Creamos objeto de conexion
            SqlConnection conexion = new SqlConnection();
           
                // Cargamos el string de conexion
                string strconexion = ConfigurationManager.ConnectionStrings["planilla"]
                        .ConnectionString;

                conexion.ConnectionString = strconexion;
                conexion.Open();
                lblMensaje.Text = "Conexion Exitosa";

                AdaptadorEmpleados = new SqlDataAdapter("select * from empleados",
                                                      conexion);
                SqlCommandBuilder Command = new SqlCommandBuilder(AdaptadorEmpleados);

                //Creamos datset
                DataEmpleados = new DataSet();
                AdaptadorEmpleados.Fill(DataEmpleados, "empleados");
                conexion.Close();



        }

        protected void btnInsertar_Click(object sender, EventArgs e)
        {
            

            ofila = DataEmpleados.Tables["empleados"].NewRow();

            ofila["cedula"] = txtCedula.Text;
            ofila["nombre"] = txtNombre.Text;
            ofila["email"] = txtEmail.Text;
            ofila["telefono"] = txtTelefono.Text;
            ofila["salario"] = int.Parse(txtSalario.Text);
            ofila["edad"] = int.Parse(txtEdad.Text);
            if (optSi.Checked)
                ofila["asociado"] = 1;
            else
                ofila["asociado"] = 0;

            DataEmpleados.Tables["empleados"].Rows.Add(ofila);

            AdaptadorEmpleados.Update(DataEmpleados, "empleados");

            lblMensaje.Text = "Datos Insertados!!!";





        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                metConexion();
                if (!IsPostBack)
                {
                    i = 0;
                    Session["i"] = i;
                    cargardatos();
                }


            }
            catch (SqlException ex)
            {
                lblMensaje.Text = "Problemas con el servidor";
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error no identificado en el proceso de conexion";

            }
}
protected void btnAdelante_Click(object sender, EventArgs e)
        {
            
            i = int.Parse(Session["i"].ToString());
            i++;
            Session["i"] = i;
            try
            {
                cargardatos();
            }
            catch (IndexOutOfRangeException ex)
            {
                lblMensaje.Text = "Ultimo Registro";
                i--;
                Session["i"] = i;
            }
        }
         void cargardatos()
            { 
            ofila = DataEmpleados.Tables["empleados"].Rows[i];

            txtCedula.Text = ofila["cedula"].ToString().Trim();
            txtSalario.Text = ofila["salario"].ToString().Trim();
            txtEdad.Text = ofila["edad"].ToString().Trim();
            txtNombre.Text = ofila["nombre"].ToString().Trim();
            txtTelefono.Text = ofila["telefono"].ToString().Trim();
            txtEmail.Text = ofila["email"].ToString().Trim();
            txtNuevoEmail.Text = ofila["email"].ToString().Trim();

            if (ofila["asociado"].ToString() == "1")
            {
                optSi.Checked = true;
                OptNo.Checked = false;
            }
            else
            {
                optSi.Checked = false;
                OptNo.Checked = true;
            }
        }

        protected void btnAtras_Click(object sender, EventArgs e)
        {
            i = int.Parse(Session["i"].ToString());
            i--;
            Session["i"] = i;
            try { 
            cargardatos();

            }
            catch (IndexOutOfRangeException ex)
            {
                lblMensaje.Text = "Primer Registro";
                i++;
                Session["i"] = i;
            }
}

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            i = int.Parse(Session["i"].ToString());
            ofila = DataEmpleados.Tables["empleados"].Rows[i];

            ofila["cedula"] = txtCedula.Text;
            ofila["nombre"] = txtNombre.Text;
            ofila["email"] = txtEmail.Text;
            ofila["telefono"] = txtTelefono.Text;
            ofila["salario"] = int.Parse(txtSalario.Text);
            ofila["edad"] = int.Parse(txtEdad.Text);
            if (optSi.Checked)
                ofila["asociado"] = 1;
            else
                ofila["asociado"] = 0;

            AdaptadorEmpleados.Update(DataEmpleados, "empleados");

            lblMensaje.Text = "Datos Modificados!!!";

        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {

            i = int.Parse(Session["i"].ToString());
            ofila = DataEmpleados.Tables["empleados"].Rows[i];

            ofila.Delete();

            AdaptadorEmpleados.Update(DataEmpleados, "empleados");

            lblMensaje.Text = "Datos Eliminados!!!";

            i = 0;
            Session["i"] = i;
            cargardatos();
        }
    }
}