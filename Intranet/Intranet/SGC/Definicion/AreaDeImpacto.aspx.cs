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

public partial class SGC_Definicion_AreaDeImpacto : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de áreas de impacto" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SgcAreaImpacto.Substring(0, 1) == "1")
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

        grvAreaQueImpactas.DataSource = MetodosAreaImpacto.ObtenerTodos(conZupla);
        grvAreaQueImpactas.DataBind();

        if (!Page.IsPostBack)
        {
            
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        sgcAreaImpacto _areaQueImpacta = MetodosAreaImpacto.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigoAreaQueImpacta.Text = _areaQueImpacta.CodigoAreaImpacto;
        txtDescripcion.Text = _areaQueImpacta.Descripcion;
        chkActiva.Checked = _areaQueImpacta.Activa;
        chkAcciones.Checked = _areaQueImpacta.AplicaAcciones;
        chkMejoras.Checked = _areaQueImpacta.AplicaMejoras;
        chkPNC.Checked = _areaQueImpacta.AplicaPNC;

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvAreaQueImpactas.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvAreaQueImpactas.SelectedIndex = fila.RowIndex;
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
        //if (_usuario != null && _usuario.SgcAreaQueImpacta.Substring(1, 1) != "1")
        //{
        //    lblError.Text = "No tiene permisos para realizar esta acción.";
        //    lblError.ForeColor = System.Drawing.Color.Red;
        //    return;
        //}

        if (txtCodigoAreaQueImpacta.Text != "")
        {
            try
            {
                sgcAreaImpacto _areaQueImpacta = new sgcAreaImpacto
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoAreaImpacto = txtCodigoAreaQueImpacta.Text,
                    Descripcion = txtDescripcion.Text,
                    Activa = chkActiva.Checked,
                    AplicaAcciones = chkAcciones.Checked,
                    AplicaMejoras = chkMejoras.Checked,
                    AplicaPNC = chkPNC.Checked,
                    Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                };
                if (_areaQueImpacta.Id == 0)
                {
                    if (MetodosAreaImpacto.Insertar(_areaQueImpacta, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosAreaImpacto.Actualizar(_areaQueImpacta, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<sgcAreaImpacto> _areaQueImpactas = MetodosAreaImpacto.ObtenerTodos(conZupla);
                grvAreaQueImpactas.DataSource = _areaQueImpactas;
                grvAreaQueImpactas.DataBind();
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
        //if (_usuario != null && _usuario.InvAreaQueImpacta.Substring(2, 1) != "1")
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
        txtCodigoAreaQueImpacta.Text = "";
        txtDescripcion.Text = "";
        chkActiva.Checked = false;
        chkAcciones.Checked = false;
        chkMejoras.Checked = false;
        chkPNC.Checked = false;

        lblError.Text = "";
    }
}