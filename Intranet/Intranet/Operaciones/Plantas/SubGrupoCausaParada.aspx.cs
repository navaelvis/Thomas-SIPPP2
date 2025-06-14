using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Plantas_SubGrupoCausaParada : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de subgrupos para causas de parada" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProGrupoCausaParada.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\matencio" }.Contains(User.Identity.Name))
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

        List<proSubGrupoCausaParada> _causaParadas = MetodosSubGrupoCausaParada.ObtenerTodos(conZupla).OrderBy(gru => gru.CodigoSubGrupoCausaParada).ToList();
        grvSubGrupoCausaParada.DataSource = _causaParadas;
        grvSubGrupoCausaParada.DataBind();

        if (!Page.IsPostBack)
        {
            drpGrupoCausasParada.DataSource = MetodosGrupoCausaParada.ObtenerTodos(conZupla);
            drpGrupoCausasParada.DataTextField = "codigoGrupoCausaParada";
            drpGrupoCausasParada.DataValueField = "id";
            drpGrupoCausasParada.DataBind();
            drpGrupoCausasParada.Items.Insert(0, "Seleccione...");
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        proSubGrupoCausaParada _causaParada = MetodosSubGrupoCausaParada.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigo.Text = _causaParada.CodigoSubGrupoCausaParada;
        txtDescripcion.Text = _causaParada.Descripcion;
        drpGrupoCausasParada.SelectedIndex = drpGrupoCausasParada.Items.IndexOf(drpGrupoCausasParada.Items.FindByValue(_causaParada.IdGrupoCausaParada.ToString()));

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvSubGrupoCausaParada.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvSubGrupoCausaParada.SelectedIndex = fila.RowIndex;
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProGrupoCausaParada.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigo.Text != "")
        {
            try
            {
                proSubGrupoCausaParada _causaParada = new proSubGrupoCausaParada
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoSubGrupoCausaParada = txtCodigo.Text,
                    Descripcion = txtDescripcion.Text,
                    IdGrupoCausaParada = drpGrupoCausasParada.SelectedIndex > 0 ? int.Parse(drpGrupoCausasParada.SelectedValue) : (int?)null
                };
                if (_causaParada.Id == 0)
                {
                    if (MetodosSubGrupoCausaParada.Insertar(_causaParada, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosSubGrupoCausaParada.Actualizar(_causaParada, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<proSubGrupoCausaParada> _causaParadas = MetodosSubGrupoCausaParada.ObtenerTodos(conZupla).OrderBy(gru => gru.CodigoSubGrupoCausaParada).ToList();
                grvSubGrupoCausaParada.DataSource = _causaParadas;
                grvSubGrupoCausaParada.DataBind();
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
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProGrupoCausaParada.Substring(2, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (lblId.Text == "")
        {
            lblError.Text = "Seleccione un registro para eliminar.";
            lblError.ForeColor = System.Drawing.Color.Red;
        }
        else
        {
            try
            {
                if (MetodosSubGrupoCausaParada.Borrar(Int32.Parse(lblId.Text), conZupla))
                {
                    lblError.Text = "Registro eliminado con éxito.";
                    lblError.ForeColor = System.Drawing.Color.Green;
                }

                List<proSubGrupoCausaParada> _causaParadas = MetodosSubGrupoCausaParada.ObtenerTodos(conZupla);
                grvSubGrupoCausaParada.DataSource = _causaParadas;
                grvSubGrupoCausaParada.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    private void LimpiarFormulario()
    {
        lblId.Text = "";
        txtCodigo.Text = "";
        txtDescripcion.Text = "";
        drpGrupoCausasParada.SelectedIndex = 0;

        lblError.Text = "";
    }
}