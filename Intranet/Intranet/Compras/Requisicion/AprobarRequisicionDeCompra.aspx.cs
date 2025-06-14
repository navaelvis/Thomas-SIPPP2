using Aplicacion.Compras;
using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Inventario;
using Datos.SGC;
using Dominio.Compras;
using Dominio.General;
using Dominio.Inventario;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Requisicion_AprobarRequisicionDeCompra : Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable _dt = new DataTable();
    private List<invArticulo> _articulos = new List<invArticulo>();  

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Aprobar Requisición de Compra" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComRequisicionDeCompra.Substring(0, 1) == "1")
            {
                ((Label)Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)Master.FindControl("btnSesion")).Text = "Cerrar sesión";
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
        _articulos = MetodosArticulo.ObtenerTodos(conZupla);

        if (!Page.IsPostBack)
        {
            DataTable dtRequisicionesAbiertas = new DataTable();
            dtRequisicionesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroRequisicionDeCompra" },
                new DataColumn { ColumnName = "solicitante" },
                new DataColumn { ColumnName = "aprobada" }
            });
            List<genUsuario> _usuarios = MetodosUsuario.ObtenerTodos(conZupla);
            foreach (comRequisicionDeCompra _Requisicion in MetodosRequisicionDeCompra.BuscarRequisicionesPorAprobar(conZupla).OrderBy(oc => oc.Fecha))
            {
                dtRequisicionesAbiertas.Rows.Add(
                    _Requisicion.Id,
                    _Requisicion.Fecha.ToShortDateString(),
                    _Requisicion.Correlativo,
                    _usuarios.First(usu => usu.UserName ==  _Requisicion.Solicitante).Nombre,
                    _Requisicion.Aprobado);
            }
            grvRequisiciones.DataSource = dtRequisicionesAbiertas;
            grvRequisiciones.DataBind();

            drpPrioridad.DataSource = MetodosPrioridadRequisicionDeCompra.ObtenerTodos(conZupla);
            drpPrioridad.DataTextField = "codigoDePrioridad";
            drpPrioridad.DataValueField = "id";
            drpPrioridad.DataBind();
            drpPrioridad.Items.Insert(0, "");

            drpSolicitante.DataSource = MetodosUsuario.ObtenerTodos(conZupla).Where(usu => usu.Activo);
            drpSolicitante.DataTextField = "nombre";
            drpSolicitante.DataValueField = "username";
            drpSolicitante.DataBind();
            drpSolicitante.Items.Insert(0, "");

            foreach (sgcProceso _proceso in MetodosProceso.ObtenerTodos(conZupla))
            {
                drpProceso.Items.Add(new ListItem(_proceso.CodigoProceso, _proceso.Id.ToString()));
            }
            drpProceso.Items.Insert(0, "");

            _dt.Rows.Add("", "", "", "");
            grvItems.DataSource = _dt;
            grvItems.DataBind();

        }

        if (Request.QueryString["req"] != null && (Request.QueryString["req"].Split('-').ElementAt(0) != "" && Request.QueryString["req"].Split('-').ElementAt(1) != ""))
            btnFecha_Click(new LinkButton { Text = Request.QueryString["req"].Split('-').ElementAt(0), ToolTip = Request.QueryString["req"].Split('-').ElementAt(1) }, new EventArgs());
    }

    protected void btnFecha_Click(object sender, EventArgs e)
    {
        int _indiceDeLinea = -1;
        foreach (GridViewRow _linea in grvRequisiciones.Rows)
        {
            if (((LinkButton)_linea.Cells[0].Controls[1]).ToolTip == ((LinkButton)sender).ToolTip)
            {
                _indiceDeLinea = _linea.RowIndex;
                break;
            }
        }
        grvRequisiciones.SelectedIndex = _indiceDeLinea;
        grvRequisiciones.SelectedRow.Focus();

        //// cargar Requisicion seleccionada
        string _idRequisicionCompra = ((LinkButton)sender).ToolTip;
        comRequisicionDeCompra _RequisicionCompra = MetodosRequisicionDeCompra.Buscar(int.Parse(_idRequisicionCompra), conZupla);
        List<comRequisicionDeCompraDetalle> _detallesRequisicionCompra = MetodosRequisicionDeCompraDetalle.BuscarPorIdRequisicionDeCompra(_RequisicionCompra.Id, conZupla);

        lnkNumeroDeRequisicion.Text = _RequisicionCompra.Correlativo.ToString();
        lnkNumeroDeRequisicion.Visible = true;
        txtFecha.Text = _RequisicionCompra.Fecha.ToShortDateString();
        drpSolicitante.SelectedIndex = drpSolicitante.Items.IndexOf(drpSolicitante.Items.FindByValue(_RequisicionCompra.Solicitante));
        drpPrioridad.SelectedIndex = drpPrioridad.Items.IndexOf(drpPrioridad.Items.FindByValue(_RequisicionCompra.IdPrioridad.ToString()));
        drpProceso.SelectedIndex = drpProceso.Items.IndexOf(drpProceso.Items.FindByValue(_RequisicionCompra.IdProceso.ToString()));
        txtUso.Text = _RequisicionCompra.Uso;
        drpSolicitante.SelectedIndex = drpSolicitante.Items.IndexOf(drpSolicitante.Items.FindByValue(_RequisicionCompra.Solicitante));
        //// detalle
        _dt.Clear();
        foreach (comRequisicionDeCompraDetalle _detalle in MetodosRequisicionDeCompraDetalle.BuscarPorIdRequisicionDeCompra(_RequisicionCompra.Id, conZupla))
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

        pnlRequisicion.Visible = true;
    }

    protected void chkAprobarRequisicion_CheckedChanged(object sender, EventArgs e)
    {
        string _idRequisicionCompra = ((LinkButton)((GridViewRow)((Control)((Control)sender).Parent).Parent).Cells[0].Controls[1]).ToolTip;
        if (((CheckBox)sender).Checked)
        {
            ServicioComCompra.AprobarRequisicionDeCompra(_idRequisicionCompra, User.Identity.Name.Split('\\').ElementAt(1));

            DataTable dtRequisicionesAbiertas = new DataTable();
            dtRequisicionesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroRequisicionDeCompra" },
                new DataColumn { ColumnName = "solicitante" },
                new DataColumn { ColumnName = "aprobada" }
            });

            List<genUsuario> _usuarios = MetodosUsuario.ObtenerTodos(conZupla);
            foreach (comRequisicionDeCompra _Requisicion in MetodosRequisicionDeCompra.BuscarRequisicionesPorAprobar(conZupla).OrderBy(oc => oc.Fecha))
            {
                dtRequisicionesAbiertas.Rows.Add(
                    _Requisicion.Id,
                    _Requisicion.Fecha.ToShortDateString(),
                    _Requisicion.Correlativo,
                    _usuarios.First(usu => usu.UserName == _Requisicion.Solicitante).Nombre,
                    _Requisicion.Aprobado);
            }
            grvRequisiciones.DataSource = dtRequisicionesAbiertas;
            grvRequisiciones.DataBind();
        }

        Response.Redirect("https://intranet.zupla.com.ve/Intranet/Compras/RequisicionesCompra/AprobarRequisicionDeCompra.aspx");
    }
}