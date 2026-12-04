using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _3ero2026PVI
{
    public partial class frm_Operaciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnCalcular_Click(object sender, EventArgs e)
        {
            //wsOper.wsOperaciones obCalculos = new wsOper.wsOperaciones();
            wsLocalOperaciones.wsOperaciones obCalculos = new wsLocalOperaciones.wsOperaciones();
            double intNum1, intNum2, intResult=0;

            intNum1 = Convert.ToInt32(txtNum1.Text) ;
            intNum2 = Convert.ToInt32(txtNum2.Text);
           
            if (optSuma.Checked)
                intResult = obCalculos.metSuma(intNum1, intNum2);
            else if (optResta.Checked)
                intResult = obCalculos.metResta(intNum1, intNum2);
            else if (optMulti.Checked)
                intResult = obCalculos.metMulti(intNum1, intNum2);
            else if (optDivide.Checked)
                intResult = obCalculos.metDivide(intNum1, intNum2);


            txtResult.Text = intResult.ToString();




        }
    }
}