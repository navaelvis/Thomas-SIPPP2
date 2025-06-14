using Aplicacion.Compras;
using Datos;
using Datos.Compras;
using Datos.General;
using Datos.SGC;
using Dominio.Compras;
using Dominio.General;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;
using Transversal.Utilidades;

public partial class Compras_Requisicion_CrearModificarRequisicion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Crear requisición de compra" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComRequisicionDeCompra.Substring(0, 1) == "1")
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

        _dt.Columns.AddRange(new DataColumn[]
            {
            new DataColumn("id"),
            new DataColumn("referencia"),
            new DataColumn("descripcion"),
            new DataColumn("cantidad"),
            new DataColumn("requiereVerificacion"),
            new DataColumn("requiereCertificado")
            });

        if (!IsPostBack)
        {
            _dt.Rows.Add("");
            grvItems.DataSource = _dt;
            grvItems.DataBind();

            txtFecha.Text = DateTime.Now.ToShortDateString();

            drpPrioridad.DataSource = MetodosPrioridadRequisicionDeCompra.ObtenerTodos(conZupla);
            drpPrioridad.DataTextField = "codigoDePrioridad";
            drpPrioridad.DataValueField = "id";
            drpPrioridad.DataBind();
            drpPrioridad.Items.Insert(0, "Seleccione...");

            drpSolicitante.DataSource = MetodosUsuario.ObtenerTodos(conZupla).Where(usu => usu.Activo);
            drpSolicitante.DataTextField = "nombre";
            drpSolicitante.DataValueField = "username";
            drpSolicitante.DataBind();
            drpSolicitante.Items.Insert(0, "Seleccione...");

            foreach (sgcProceso _proceso in MetodosProceso.ObtenerTodos(conZupla))
            {
                drpProceso.Items.Add(new ListItem(_proceso.CodigoProceso, _proceso.Id.ToString()));
            }
            drpProceso.Items.Insert(0, "Seleccione...");
        }
    }

    protected void lnkNumeroDeRequisicion_Click(object sender, EventArgs e)
    {

    }

    protected void lnkAgregarItem_Click(object sender, EventArgs e)
    {
        _dt.Rows.Clear();

        foreach (GridViewRow _linea in grvItems.Rows)
        {
            if (((TextBox)_linea.Cells[0].Controls[1]).Text != "" &&
                ((TextBox)_linea.Cells[1].Controls[1]).Text != "" &&
                ((TextBox)_linea.Cells[2].Controls[1]).Text != ""
                )
                _dt.Rows.Add(
                    ((TextBox)_linea.Cells[0].Controls[1]).ToolTip,
                    ((TextBox)_linea.Cells[0].Controls[1]).Text,
                    ((TextBox)_linea.Cells[1].Controls[1]).Text,
                    ((TextBox)_linea.Cells[2].Controls[1]).Text,
                    ((CheckBox)_linea.Cells[3].Controls[1]).Checked,
                    ((CheckBox)_linea.Cells[4].Controls[1]).Checked
                    );
        }
        _dt.Rows.Add("");
        grvItems.DataSource = _dt;
        grvItems.DataBind();
    }

    protected void btnGuardarRequisicionDeCompra_Click(object sender, EventArgs e)
    {
        if (!FormularioEsValido())
        {
            lblInfo.Text = Recursos.NoSePuedeGenerarRequisicion;
            lblInfo.ForeColor = Color.Red;

            return;
        }

        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComRequisicionDeCompra.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = Color.Red;
            return;
        }

        DateTime _hoy = DateTime.Now;
        comRequisicionDeCompra _requisicion = new comRequisicionDeCompra
        {
            Id = lnkNumeroDeRequisicion.ToolTip != "" ? int.Parse(lnkNumeroDeRequisicion.ToolTip) : 0,
            Correlativo = lnkNumeroDeRequisicion.ToolTip != "" ? int.Parse(lnkNumeroDeRequisicion.ToolTip) : 0,
            CodigoRequisicionDeCompra = _hoy.ToString("yyyyMMddHHmmssff"),
            Fecha = DateTime.Parse(_hoy.ToString("yyyy-MM-dd")),
            IdProceso = int.Parse(drpProceso.SelectedValue),
            IdPrioridad = int.Parse(drpPrioridad.SelectedValue),
            Solicitante = drpSolicitante.Text,
            Uso = txtUso.Text,
            Completa = radLstCompleta.SelectedIndex == 0,
            Usuario = User.Identity.Name.Split('\\').ElementAt(1)
        };

        List<comRequisicionDeCompraDetalle> _detalles = new List<comRequisicionDeCompraDetalle>();
        foreach (GridViewRow _linea in grvItems.Rows)
        {
            if (((TextBox)_linea.Cells[0].Controls[1]).Text != "")
            {
                comRequisicionDeCompraDetalle _detalle = new comRequisicionDeCompraDetalle
                {
                    Referencia = ((TextBox)_linea.Cells[0].Controls[1]).Text,
                    Descripcion = ((TextBox)_linea.Cells[1].Controls[1]).Text,
                    Cantidad = decimal.Parse(((TextBox)_linea.Cells[2].Controls[1]).Text),
                    RequiereVerificacion = ((CheckBox)_linea.Cells[3].Controls[1]).Checked,
                    RequiereCertificado = ((CheckBox)_linea.Cells[4].Controls[1]).Checked
                };
                _detalles.Add(_detalle);
            }
        }

        if (ServicioComCompra.GenerarActualizarRequisicionDeCompra(ref _requisicion, _detalles))
        {
            lnkNumeroDeRequisicion.Text = _requisicion.Correlativo.ToString();
            lnkNumeroDeRequisicion.Visible = true;
            txtNumeroDeRequisicion.Visible = false;

            lblInfo.Text = Recursos.ExitoGenerandoRegistro;
            lblInfo.ForeColor = Color.Green;

            //if (_requisicion.Completa) Utilidades.EnviarCorreoDeRequisicionDeCompraNueva(
            //     "eapedraja@zupla.com.ve",
            //     _requisicion.Id.ToString(),
            //     _requisicion.Correlativo.ToString(),
            //     _requisicion.Solicitante,
            //     _requisicion.Uso
            //     );
        }

        btnGuardarRequisicionDeCompra.Enabled = false;
    }

    private bool FormularioEsValido()
    {
        return drpSolicitante.SelectedIndex > 0 &&
               drpProceso.SelectedIndex > 0 &&
               drpPrioridad.SelectedIndex > 0 &&
               txtUso.Text != "" &&
               txtFecha.Text != "" &&
               (grvItems.Rows.Count > 0 && ((TextBox)grvItems.Rows[0].Cells[0].Controls[1]).Text != "" && ((TextBox)grvItems.Rows[0].Cells[1].Controls[1]).Text != "" && ((TextBox)grvItems.Rows[0].Cells[2].Controls[1]).Text != "") &&
               radLstCompleta.SelectedIndex > -1;
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {

    }

    protected void drpSolicitante_SelectedIndexChanged(object sender, EventArgs e)
    {
        ValidarSeleccionEnDropDown((DropDownList)sender);
    }

    protected void drpProceso_SelectedIndexChanged(object sender, EventArgs e)
    {
        ValidarSeleccionEnDropDown((DropDownList)sender);
    }

    protected void drpPrioridad_SelectedIndexChanged(object sender, EventArgs e)
    {
        ValidarSeleccionEnDropDown((DropDownList)sender);
    }

    private void ValidarSeleccionEnDropDown(DropDownList pSender)
    {
        if (pSender.SelectedIndex > 0)
            pSender.BackColor = Color.White;
        else
            pSender.BackColor = Color.Orange;
    }

    protected void btnBuscarRequisicionDeCompra_Click(object sender, System.Web.UI.ImageClickEventArgs e)
    {
        comRequisicionDeCompra _requisicion = MetodosRequisicionDeCompra.BuscarPorCorrelativo(txtNumeroDeRequisicion.Text, conZupla);
        if (_requisicion != null)
        {
            //// cabecera
            lnkNumeroDeRequisicion.ToolTip = _requisicion.Id.ToString();
            lnkNumeroDeRequisicion.Text = _requisicion.Correlativo.ToString();
            lnkNumeroDeRequisicion.Visible = true;
            txtNumeroDeRequisicion.Visible = false;
            txtFecha.Text = _requisicion.Fecha.ToShortDateString();
            txtUso.Text = _requisicion.Uso;
            drpSolicitante.SelectedIndex = drpSolicitante.Items.IndexOf(drpSolicitante.Items.FindByValue(_requisicion.Solicitante));
            drpPrioridad.SelectedIndex = drpPrioridad.Items.IndexOf(drpPrioridad.Items.FindByValue(_requisicion.IdPrioridad.ToString()));
            drpProceso.SelectedIndex = drpProceso.Items.IndexOf(drpProceso.Items.FindByValue(_requisicion.IdProceso.ToString()));
            drpSolicitante.BackColor = Color.White;
            drpPrioridad.BackColor = Color.White;
            drpProceso.BackColor = Color.White;
            radLstCompleta.SelectedIndex = _requisicion.Completa ? 0 : 1;

            //// detalle
            _dt.Clear();
            foreach (comRequisicionDeCompraDetalle _detalle in MetodosRequisicionDeCompraDetalle.BuscarPorIdRequisicionDeCompra(_requisicion.Id, conZupla))
            {
                _dt.Rows.Add(
                    _detalle.Id,
                    _detalle.Referencia,
                    _detalle.Descripcion,
                    _detalle.Cantidad,
                    _detalle.RequiereVerificacion,
                    _detalle.RequiereCertificado
                    );
            }
            grvItems.DataSource = _dt;
            grvItems.DataBind();

            //// si aprobada bloquea la edición
            if (_requisicion.Aprobado)
            {
                txtUso.Enabled = false;
                drpSolicitante.Enabled = false;
                drpPrioridad.Enabled = false;
                drpProceso.Enabled = false;
                radLstCompleta.Enabled = false;
                grvItems.Enabled = false;
                lnkAgregarItem.Enabled = false;
                btnGuardarRequisicionDeCompra.Enabled = false;

            }
        }
    }
}