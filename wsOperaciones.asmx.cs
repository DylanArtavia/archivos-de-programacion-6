using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace ws3ero2026PVI
{
    /// <summary>
    /// Summary description for wsOperaciones
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsOperaciones : System.Web.Services.WebService
    {

        [WebMethod]
        public double metSuma(double intNum1,double intNum2 )
        {
            double intResult;
            intResult = intNum1 + intNum2;
            return intResult;
        }

        [WebMethod]
        public double metResta(double intNum1, double intNum2)
        {
            double intResult;
            intResult = intNum1 - intNum2;
            return intResult;
        }

        [WebMethod]
        public double metDivide(double intNum1, double intNum2)
        {
            double intResult;
            intResult = intNum1 / intNum2;
            return intResult;
        }

        [WebMethod]
        public double metMulti(double intNum1, double intNum2)
        {
            double intResult;
            intResult = intNum1 * intNum2;
            return intResult;
        }
    }
}
