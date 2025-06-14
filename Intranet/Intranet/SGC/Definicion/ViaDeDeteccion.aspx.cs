using Datos;
using Datos.General;
using Datos.SGC;
using Dominio.General;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SGC_Definicion_ViaDeteccion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de vías de detección" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SgcViaDeteccion.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        grvViaDeteccions.DataSource = MetodosViaDeteccion.ObtenerTodos(conZupla);
        grvViaDeteccions.DataBind();

        if (!Page.IsPostBack)
        {

        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        sgcViaDeteccion _viaDeteccion = MetodosViaDeteccion.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigoViaDeteccion.Text = _viaDeteccion.CodigoViaDeteccion;
        txtDescripcion.Text = _viaDeteccion.Descripcion;
        chkActiva.Checked = _viaDeteccion.Activa;
        chkAcciones.Checked = _viaDeteccion.AplicaAcciones;
        chkMejoras.Checked = _viaDeteccion.AplicaMejoras;
        chkPNC.Checked = _viaDeteccion.AplicaPNC;
        chkCalidad.Checked = _viaDeteccion.Calidad;
        chkSHA.Checked = _viaDeteccion.SHA;

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvViaDeteccions.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvViaDeteccions.SelectedIndex = fila.RowIndex;
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        ////// verifica si tiene permisos para eliminar
        //genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        //if (_usuario != null && _usuario.SgcViaDeteccion.Substring(1, 1) != "1")
        //{
        //    lblError.Text = "No tiene permisos para realizar esta acción.";
        //    lblError.ForeColor = System.Drawing.Color.Red;
        //    return;
        //}

        if (txtCodigoViaDeteccion.Text != "")
        {
            try
            {
                sgcViaDeteccion _viaDeteccion = new sgcViaDeteccion
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoViaDeteccion = txtCodigoViaDeteccion.Text,
                    Descripcion = txtDescripcion.Text,
                    Activa = chkActiva.Checked,
                    AplicaAcciones = chkAcciones.Checked,
                    AplicaMejoras = chkMejoras.Checked,
                    AplicaPNC = chkPNC.Checked,
                    Calidad = chkCalidad.Checked,
                    SHA = chkSHA.Checked,
                    Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                };
                if (_viaDeteccion.Id == 0)
                {
                    if (MetodosViaDeteccion.Insertar(_viaDeteccion, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosViaDeteccion.Actualizar(_viaDeteccion, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<sgcViaDeteccion> _viaDeteccions = MetodosViaDeteccion.ObtenerTodos(conZupla);
                grvViaDeteccions.DataSource = _viaDeteccions;
                grvViaDeteccions.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        ////// verifica si tiene permisos para eliminar
        //genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        //if (_usuario != null && _usuario.InvViaDeteccion.Substring(2, 1) != "1")
        //{
        //    lblError.Text = "No tiene permisos para realizar esta acción.";
        //    lblError.ForeColor = System.Drawing.Color.Red;
        //    return;
        //}

        //if (lblId.Text == "")
        //{
        //    lblError.Text = "Seleccione un registro para eliminar.";
        //    lblError.ForeColor = System.Drawing.Color.Red;
        //}
        //else
        //{
        //    try
        //    {

        //    }
        //    catch (Exception ex)
        //    {
        //        lblError.Text = ex.Message;
        //        lblError.ForeColor = System.Drawing.Color.Red;
        //    }
        //}
    }

    private void LimpiarFormulario()
    {
        lblId.Text = "";
        txtCodigoViaDeteccion.Text = "";
        txtDescripcion.Text = "";
        chkActiva.Checked = false;
        chkAcciones.Checked = false;
        chkMejoras.Checked = false;
        chkPNC.Checked = false;
        chkCalidad.Checked = false;
        chkSHA.Checked = false;

        lblError.Text = "";
    }
}