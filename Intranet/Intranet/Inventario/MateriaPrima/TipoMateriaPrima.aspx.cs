using Datos;
using Datos.Inventario;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_MateriaPrima_TipoMateriaPrima : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de tipos de materia prima" });
        //if (User.Identity.IsAuthenticated)
        //{
        //    genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

        //    if (_usuario != null && _usuario.InvTipoMovimiento.Substring(0, 1) == "1")
        //    {
        //        ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
        //        ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
        //    }
        //    else
        //    {
        //        Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        //    }
        //}
        //else
        //{
        //    Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        //}

        List<invTipoMateriaPrima> _tipoMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
        grvTipoTiposMateriaPrima.DataSource = _tipoMateriaPrima;
        grvTipoTiposMateriaPrima.DataBind();

        if (!Page.IsPostBack)
        {

        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        lblId.Text = "";
        txtCodigoTipoTipoMateriaPrima.Text = "";
        txtDescripcion.Text = "";
        txtCaracteristicasDelEmpaque.Text = "";
        txtSacosPorEstiba.Text = "";
        txtPesoPorSaco.Text = "";
        txtPesoPorEstiba.Text = "";

        lblError.Text = "";
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        ////// verifica si tiene permisos para eliminar
        //genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        //if (_usuario != null && _usuario.InvTipoMovimiento.Substring(1, 1) != "1")
        //{
        //    lblError.Text = "No tiene permisos para realizar esta acción.";
        //    lblError.ForeColor = System.Drawing.Color.Red;
        //    return;
        //}

        if (txtCodigoTipoTipoMateriaPrima.Text != "")
        {
            try
            {
                invTipoMateriaPrima _tipoMateriaPrima = new invTipoMateriaPrima
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoTipoMateriaPrima = txtCodigoTipoTipoMateriaPrima.Text,
                    Descripcion = txtDescripcion.Text,
                    CaracteristicasDelEmpaque = txtCaracteristicasDelEmpaque.Text,
                    SacosPorEstiba = int.Parse(txtSacosPorEstiba.Text),
                    PesoPorSaco = decimal.Parse(txtPesoPorSaco.Text),
                    PesoPorEstiba = decimal.Parse(txtPesoPorEstiba.Text),
                    Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                };
                if (_tipoMateriaPrima.Id == 0)
                {
                    if (MetodosTipoMateriaPrima.Insertar(_tipoMateriaPrima, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosTipoMateriaPrima.Actualizar(_tipoMateriaPrima, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<invTipoMateriaPrima> _tiposMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
                grvTipoTiposMateriaPrima.DataSource = _tiposMateriaPrima;
                grvTipoTiposMateriaPrima.DataBind();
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

    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        invTipoMateriaPrima _tipoMateriaPrima = MetodosTipoMateriaPrima.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigoTipoTipoMateriaPrima.Text = _tipoMateriaPrima.CodigoTipoMateriaPrima;
        txtDescripcion.Text = _tipoMateriaPrima.Descripcion;
        txtCaracteristicasDelEmpaque.Text = _tipoMateriaPrima.CaracteristicasDelEmpaque;
        txtSacosPorEstiba.Text = _tipoMateriaPrima.SacosPorEstiba.ToString();
        txtPesoPorSaco.Text = _tipoMateriaPrima.PesoPorSaco.ToString();
        txtPesoPorEstiba.Text = _tipoMateriaPrima.PesoPorEstiba.ToString();

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvTipoTiposMateriaPrima.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvTipoTiposMateriaPrima.SelectedIndex = fila.RowIndex;
        }
    }
}