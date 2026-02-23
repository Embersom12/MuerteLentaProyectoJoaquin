using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.test;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui
{
    public partial class index : System.Web.UI.Page
    {
        //declarando variables
        private string usu = "", cla = "";
        private bool res = false;
        private EmpleadoBO obj = new EmpleadoBO();
        private EmpleadoBAL bal = new EmpleadoBAL();
        //creamos un metodo para controlar las pruebas
        private void Probar()
        {
            //conexion
            //llamamos al metodo para probar la conexion
            //ConexionTest.ProbarConexion();
            //TipoPlato
            //TipoPlatoDALTest.findAllTest();
            //TipoPlatoDALTest.findAllCustomTest();
            //TipoPlatoDALTest.addTest();
            //TipoPlatoDALTest.findAllTest();
            //TipoPlatoDALTest.findByIdTest();
            //TipoPlatoDALTest.updateTest();
            //TipoPlatoDALTest.findByIdTest();
            //TipoPlatoDALTest.deleteTest();
            //TipoPlatoDALTest.findByIdTest();
            //TipoPlatoDALTest.enableTest();
            //TipoPlatoDALTest.findByIdTest();
            //Plato
            //PlatoDALTest.findAllTest();
            //PlatoDALTest.findAllCustomTest();
            //PlatoDALTest.addTest();
            //PlatoDALTest.findAllTest();
            //PlatoDALTest.findByIdTest();
            //PlatoDALTest.updateTest();
            //PlatoDALTest.findByIdTest();
            //PlatoDALTest.deleteTest();
            //PlatoDALTest.findByIdTest();
            //PlatoDALTest.enableTest();
            //PlatoDALTest.findByIdTest();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //Probar();
            }

        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            //capturamos valores en controles HTML
            usu = username.Value;
            cla = pass.Value;

            //enviamos los datos al objeto
            obj.usuemp = usu;
            obj.claemp = cla;

            EmpleadoBO lista = bal.login(obj);

            //evaluamos el resultado
            if (lista != null && lista.codemp > 0 && lista.estemp)
            {
                ScriptManager.RegisterStartupScript(this, GetType(),
"Ingresando al Sistema", "alert('Bienvenidos al sistema'); window.location='menuprincipal.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(),
"Ingresando al Sistema", "alert('Usuario o Clave incorrecta'); window.location='index.aspx';", true);
            }

        }
    }
}
