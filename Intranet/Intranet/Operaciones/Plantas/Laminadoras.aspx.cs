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

public partial class Operaciones_Plantas_Laminadoras : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de laminadoras" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProLaminadora.Substring(0, 1) == "1")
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

        List<proLaminadora> _laminadoras = MetodosLaminadora.ObtenerTodos(conZupla);
        grvLaminadoras.DataSource = _laminadoras;
        grvLaminadoras.DataBind();

        if (!Page.IsPostBack)
        {
            drpPlanta.Items.Clear();
            drpPlanta.Items.Add(new ListItem("Seleccione...", "0"));
            List<proPlanta> _plantas = MetodosPlanta.ObtenerTodos(conZupla);
            foreach (proPlanta pla in _plantas)
            {
                drpPlanta.Items.Add(new ListItem(pla.Nombre, pla.Id.ToString()));
            }
            drpPlanta.SelectedIndex = -1;
            drpPlanta.DataBind();
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        proLaminadora _laminadora = MetodosLaminadora.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigo.Text = _laminadora.CodigoLaminadora;
        txtDescripcion.Text = _laminadora.Descripcion;
        txtCapacidad.Text = _laminadora.Capacidad;
        drpPlanta.SelectedIndex = _laminadora.IdPlanta.HasValue ? drpPlanta.Items.IndexOf(drpPlanta.Items.FindByValue(_laminadora.IdPlanta.Value.ToString())) : -1;

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvLaminadoras.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvLaminadoras.SelectedIndex = fila.RowIndex;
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
        if (_usuario != null && _usuario.ProLaminadora.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigo.Text != "")
        {
            try
            {
                proLaminadora _laminadora = new proLaminadora
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoLaminadora = txtCodigo.Text,
                    Descripcion = txtDescripcion.Text,
                    Capacidad = txtCapacidad.Text,
                    IdPlanta = drpPlanta.SelectedIndex > 0 ? Int32.Parse(drpPlanta.SelectedValue) : (int?)null
                };
                if (_laminadora.Id == 0)
                {
                    if (MetodosLaminadora.Insertar(_laminadora, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosLaminadora.Actualizar(_laminadora, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<proLaminadora> _laminadoras = MetodosLaminadora.ObtenerTodos(conZupla);
                grvLaminadoras.DataSource = _laminadoras;
                grvLaminadoras.DataBind();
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
        if (_usuario != null && _usuario.ProLaminadora.Substring(2, 1) != "1")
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
                if (MetodosLaminadora.Borrar(Int32.Parse(lblId.Text), conZupla))
                {
                    lblError.Text = "Registro eliminado con éxito.";
                    lblError.ForeColor = System.Drawing.Color.Green;
                }

                List<proLaminadora> _laminadoras = MetodosLaminadora.ObtenerTodos(conZupla);
                grvLaminadoras.DataSource = _laminadoras;
                grvLaminadoras.DataBind();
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
        txtCapacidad.Text = "";

        lblError.Text = "";
    }
}