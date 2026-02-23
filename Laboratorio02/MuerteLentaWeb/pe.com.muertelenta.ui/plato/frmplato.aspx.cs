using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.plato
{
    public partial class frmplato : System.Web.UI.Page
    {
        private PlatoBAL bal = new PlatoBAL();
        private TipoPlatoBAL baltp = new TipoPlatoBAL();
        private RefrigerablePlatoBAL balrfp = new RefrigerablePlatoBAL();
        //creamos un objeto de TipoPlatoBO
        private PlatoBO obj = new PlatoBO();
        private TipoPlatoBO objtp = new TipoPlatoBO();
        private RefrigerablePlatoBO objref = new RefrigerablePlatoBO();
        //declarando variables
        private int cod = 0, can = 0, codtp = 0, codref = 0;
        private string nom = "", des = "";
        private decimal pre = 0;
        private DateTime fecpre, feccad;
        private bool est = false, res = false;

        //cremos un procedimiento para cargar el tipo de plato
        private void CargarPlato()
        {
            //creamos una lista para almacenar los valores
            List<PlatoBO> lista = bal.findAllCustom();
            //asignamos los valores al GridView
            gvPlato.DataSource = lista;
            gvPlato.DataBind();
        }

        //creamos un procedimiento para bloquear controles
        private void Bloquear()
        {
            txtCod.Enabled = false;
            txtNom.Enabled = false;
            txtDes.Enabled = false;
            txtPre.Enabled = false;
            txtCan.Enabled = false;
            txtFecPre.Enabled = false;
            txtFecCad.Enabled = false;
            cboTipoPlato.Enabled = false;
            cboRefrigerablePlato.Enabled = false;
            chkEst.Enabled = false;
            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        //creamos un procedimiento para desbloquear
        private void Desbloquear()
        {
            txtCod.Enabled = true;
            txtNom.Enabled = true;
            txtDes.Enabled = true;
            txtPre.Enabled = true;
            txtCan.Enabled = true;
            txtFecPre.Enabled = true;
            txtFecCad.Enabled = true;
            cboTipoPlato.Enabled = true;
            cboRefrigerablePlato.Enabled = true;
            chkEst.Enabled = true;
            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        //creamos un procedimiento para limpiar
        private void Limpiar()
        {
            txtCod.Text = "";
            txtNom.Text = "";
            txtDes.Text = "";
            txtPre.Text = "";
            txtCan.Text = "";
            txtFecPre.Text = "";
            txtFecCad.Text = "";
            cboTipoPlato.SelectedIndex = 0;
            cboRefrigerablePlato.SelectedIndex = 0;
            chkEst.Checked = false;
            //agregamos el foco
            txtNom.Focus();
        }

        //creamos un procedimiento para solo lectura
        private void SoloLectura()
        {
            txtCod.ReadOnly = true;
        }

        //creamos un procedimiento para cargar los combos
        private void CargarCombos()
        {
            //generamos las listas con los valores
            List<TipoPlatoBO> tipoPlatos = baltp.findAllCustom();
            List<RefrigerablePlatoBO> refrigerables = balrfp.findAllCustom();

            //refrigerable plato
            TipoPlatoBO tipoplato = new TipoPlatoBO
            {
                codigo = 0,
                nombre = "Seleccione un tipo de plato",
                estado = true
            };
            //insertamos el valor en la lista
            tipoPlatos.Insert(0, tipoplato);

            //refrigerable plato
            RefrigerablePlatoBO refrigerable = new RefrigerablePlatoBO
            {
                codigo = 0,
                nombre = "Seleccione un estado de refrigeracion",
                estado = true
            };
            //insertamos el valor en la lista
            refrigerables.Insert(0, refrigerable);

            //cargamos los combos
            //tipo de plato
            cboTipoPlato.DataSource = tipoPlatos;
            //texto
            cboTipoPlato.DataTextField = "nombre";
            //valor
            cboTipoPlato.DataValueField = "codigo";
            cboTipoPlato.DataBind();

            //refrigerable plato
            cboRefrigerablePlato.DataSource = refrigerables;
            //texto
            cboRefrigerablePlato.DataTextField = "nombre";
            //valor
            cboRefrigerablePlato.DataValueField = "codigo";
            cboRefrigerablePlato.DataBind();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarPlato();
                CargarCombos();
                Bloquear();
                SoloLectura();
            }
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Desbloquear();
            Limpiar();
            btnNuevo.Enabled = false;
            txtCod.Text = bal.setCode().ToString();
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNom.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(),
    "Registrando Plato", "alert('Ingrese el nombre');", true);
                    txtNom.Focus();
                }
                else if (txtDes.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(),
    "Registrando Plato", "alert('Ingrese la descripcion');", true);
                    txtDes.Focus();
                }
                else if (txtPre.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(),
    "Registrando Plato", "alert('Ingrese el preplat');", true);
                    txtPre.Focus();
                }
                else if (txtCan.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(),
    "Registrando Plato", "alert('Ingrese la cantidad');", true);
                    txtCan.Focus();
                }
                else if (txtFecPre.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(),
    "Registrando Plato", "alert('Ingrese la fecha de preparacion');", true);
                    txtFecPre.Focus();
                }
                else if (txtFecCad.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(),
    "Registrando Plato", "alert('Ingrese la fecha de caducidad');", true);
                    txtFecCad.Focus();
                }
                else if (cboTipoPlato.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(),
    "Registrando Plato", "alert('Seleccione el tipo de plato');", true);
                    cboTipoPlato.Focus();
                }
                else if (cboRefrigerablePlato.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(),
    "Registrando Plato", "alert('Seleccione el refrogerable');", true);
                    cboRefrigerablePlato.Focus();
                }
                else
                {
                    nom = txtNom.Text;
                    des = txtDes.Text;
                    pre = Convert.ToDecimal(txtPre.Text);
                    can = Convert.ToInt32(txtCan.Text);
                    fecpre = Convert.ToDateTime(txtFecPre.Text);
                    feccad = Convert.ToDateTime(txtFecCad.Text);
                    codtp = Convert.ToInt32(cboTipoPlato.SelectedValue);
                    codref = Convert.ToInt32(cboRefrigerablePlato.SelectedValue);
                    est = chkEst.Checked;

                    obj.nombre = nom;
                    obj.descripcion = des;
                    obj.preplat = pre;
                    obj.cantidad = can;
                    obj.fechaingreso = fecpre;
                    obj.fechacaducidad = feccad;
                    obj.estado = est;

                    objtp.codigo = codtp;
                    obj.tipoplato = objtp;

                    objref.codigo = codref;
                    obj.refrigerableplato = objref;

                    res = bal.add(obj);

                    if (res == true)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(),
"Registro Plato", "alert('Se registro el plato');", true);
                        CargarPlato();
                        Limpiar();
                        Bloquear();
                        btnNuevo.Enabled = true;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(),
"Registro Plato", "alert('No se registro el plato');", true);
                    }

                }
            }
            catch (Exception ex)
            {

                Debug.WriteLine(ex.Message);
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                cod = Convert.ToInt32(txtCod.Text);
                nom = txtNom.Text;
                des = txtDes.Text;
                pre = Convert.ToDecimal(txtPre.Text);
                can = Convert.ToInt32(txtCan.Text);
                fecpre = Convert.ToDateTime(txtFecPre.Text);
                feccad = Convert.ToDateTime(txtFecCad.Text);
                codtp = Convert.ToInt32(cboTipoPlato.SelectedValue);
                codref = Convert.ToInt32(cboRefrigerablePlato.SelectedValue);
                est = chkEst.Checked;

                obj.codigo = cod;
                obj.nombre = nom;
                obj.descripcion = des;
                obj.preplat = pre;
                obj.cantidad = can;
                obj.fechaingreso = fecpre;
                obj.fechacaducidad = feccad;
                obj.estado = est;

                objtp.codigo = codtp;
                obj.tipoplato = objtp;

                objref.codigo = codref;
                obj.refrigerableplato = objref;

                res = bal.update(obj, cod);

                if (res == true)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(),
"Actualizacion de Plato", "alert('Se actualizo el plato');", true);
                    CargarPlato();
                    Limpiar();
                    Bloquear();
                    btnNuevo.Enabled = true;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(),
"Actualizacion de Plato", "alert('No se actualizo el plato');", true);
                }
            }
            catch (Exception ex)
            {

                Debug.WriteLine(ex.ToString());
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            cod = Convert.ToInt32(txtCod.Text);
            obj.codigo = cod;
            res = bal.delete(cod);
            if (res == true)
            {
                ScriptManager.RegisterStartupScript(this, GetType(),
"Eliminando Plato", "alert('Se elimino el plato');", true);
                CargarPlato();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(),
"Eliminando Plato", "alert('No se elimino el plato');", true);
            }
        }

        protected void btnHabilitar_Click(object sender, EventArgs e)
        {
            Response.Redirect("frmhabilitarplato.aspx");
        }

        protected void gvPlato_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                Desbloquear();
                btnRegistrar.Enabled = false;
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow selectedRow = gvPlato.Rows[index];
                txtCod.Text = selectedRow.Cells[0].Text;
                txtNom.Text = HttpUtility.HtmlDecode(selectedRow.Cells[1].Text);
                txtDes.Text = HttpUtility.HtmlDecode(selectedRow.Cells[2].Text);
                txtPre.Text = selectedRow.Cells[3].Text;
                txtCan.Text = selectedRow.Cells[4].Text;
                txtFecPre.Text = Convert.ToDateTime(selectedRow.Cells[5].Text).ToString("yyyy-MM-dd");
                txtFecCad.Text = Convert.ToDateTime(selectedRow.Cells[6].Text).ToString("yyyy-MM-dd");
                cboTipoPlato.SelectedIndex = cboTipoPlato.Items.IndexOf(cboTipoPlato.Items.FindByText(selectedRow.Cells[7].Text));
                cboRefrigerablePlato.SelectedIndex = cboRefrigerablePlato.Items.IndexOf(cboRefrigerablePlato.Items.FindByText(selectedRow.Cells[8].Text));
                //para el checkbox
                if ((selectedRow.Cells[9].Controls[0] as DataBoundLiteralControl).Text.Trim().Equals("Habilitado"))
                {
                    chkEst.Checked = true;
                }
                else
                {
                    chkEst.Checked = false;
                }

            }
        }

    }
}
