using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Web;
using System.Web.Services;

namespace ws3ero2026PVI
{
    /// <summary>
    /// Summary description for wsPlanilla
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsPlanilla : System.Web.Services.WebService
    {

 
        [WebMethod]
        public double metBruto(int intSalario, int intHoras)
        {
            double intBruto;
            intBruto = intSalario * intHoras * 1.2;

            return intBruto;

        }

        [WebMethod]
        public double metCCSS(double intBruto)
        {
            double intCCSS;
            intCCSS = intBruto * 0.12;

            return intCCSS;
        }

        [WebMethod]
        public double metBanco(double intBruto)
        {
            double intBanco;
            intBanco = intBruto * 0.02;

            return intBanco;
        }

        [WebMethod]
        public double metAsociacion(double intBruto)
        {
            double intAso;
            intAso = intBruto * 0.03;

            return intAso;
        }
        [WebMethod]
        public double metNeto(double intBruto,double intCCSS,double intBanco, double intAso )
        {
            double intNeto;
            intNeto = intBruto - intAso -intCCSS - intBanco;

            return intNeto;
        }


    }
}
