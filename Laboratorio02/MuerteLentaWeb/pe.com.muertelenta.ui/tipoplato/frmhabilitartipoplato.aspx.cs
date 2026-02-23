using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.tipoplato
{
    public partial class frmhabilitartipoplato : System.Web.UI.Page
    {
        private TipoPlatoBAL bal = new TipoPlatoBAL();
        private TipoPlatoBO obj = new TipoPlatoBO();
        private int cod = 0, indice = -1;
        private bool res = false;

        private void CargarTipoPlato()
        {
            List<TipoPlatoBO> lista = bal.findAll();
            gvTipoPlato.DataSource = lista;
            gvTipoPlato.DataBind();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarTipoPlato();
            }
        }

        protected void btnHabilitar_Click(object sender, EventArgs e)
        {
            cod = Convert.ToInt32(lblCodTipp.Text);
            obj.codigo = cod;
            res = bal.enable(cod);
            if (res == true)
            {
                ScriptManager.RegisterStartupScript(this, GetType(),
"Habilitando Tipo Plato", "alert('Se habilito el tipo de plato');", true);
                CargarTipoPlato();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(),
"Habilitando Tipo Plato", "alert('No se habilito el tipo de plato');", true);
            }
        }

        protected void btnDeshabilitar_Click(object sender, EventArgs e)
        {
            cod = Convert.ToInt32(lblCodTipp.Text);
            obj.codigo = cod;
            res = bal.delete(cod);
            if (res == true)
            {
                ScriptManager.RegisterStartupScript(this, GetType(),
"Deshabilitando Tipo Plato", "alert('Se deshabilito el tipo de plato');", true);
                CargarTipoPlato();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(),
"Deshabilitando Tipo Plato", "alert('No se deshabilito el tipo de plato');", true);
            }
        }

        protected void btnRegresar_Click(object sender, EventArgs e)
        {
            Response.Redirect("frmtipoplato.aspx");
        }

        protected void gvTipoPlato_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                //fila seleccionada
                GridViewRow selectedRow = gvTipoPlato.Rows[index];
                lblCodTipp.Text = selectedRow.Cells[0].Text;
            }
        }
    }
}
