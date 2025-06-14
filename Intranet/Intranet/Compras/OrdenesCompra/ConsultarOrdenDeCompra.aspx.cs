using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Inventario;
using Dominio.Compras;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_OrdenesCompra_ConsultarOrdenDeCompra : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable _dt = new DataTable();
    private List<invArticulo> _articulos = new List<invArticulo>();  

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Consultar Orden de Compra" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComOrdenCompra.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idArticulo"),
            new DataColumn("articulo"),
            new DataColumn("cantidad"),
            new DataColumn("precio"),
            new DataColumn("precioTotal"),
            new DataColumn("descripcion")
        });
        _articulos = MetodosArticulo.ObtenerTodos(conZupla);

        if (!Page.IsPostBack)
        {
            DataTable dtOrdenesDeCompra = new DataTable();
            dtOrdenesDeCompra.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" },
                new DataColumn { ColumnName = "aprobada" }
            });
            List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
            foreach (var _orden in MetodosOrdenCompra.ObtenerTodos(conZupla)
                .Select(ocs =>
                    new
                    {
                        Id = ocs.Id,
                        Fecha = ocs.Fecha,
                        NumeroOrdenCompra = ocs.NumeroOrdenCompra,
                        NombreProveedor = _proveedores.Where(prov => prov.Id == ocs.IdProveedor).Select(prov => prov.NombreProveedor).Single(),
                        Aprobada = ocs.Aprobada ? "True" : "False"
                    })
                .OrderByDescending(ocs => ocs.NumeroOrdenCompra))
            {
                dtOrdenesDeCompra.Rows.Add(
                    _orden.Id,
                    _orden.Fecha.ToShortDateString(),
                    _orden.NumeroOrdenCompra,
                    _orden.NombreProveedor,
                    _orden.Aprobada
                    );
            }
            grvOrdenes.DataSource = dtOrdenesDeCompra;
            grvOrdenes.DataBind();

            drpGrupoDeProveedor.DataSource = MetodosGrupoProveedor.ObtenerTodos(conZupla);
            drpGrupoDeProveedor.DataTextField = "codigoGrupoProveedor";
            drpGrupoDeProveedor.DataValueField = "id";
            drpGrupoDeProveedor.DataBind();
            drpGrupoDeProveedor.Items.Insert(0, "Seleccione...");

            drpSolicitante.DataSource = MetodosUsuario.ObtenerTodos(conZupla);
            drpSolicitante.DataTextField = "username";
            drpSolicitante.DataValueField = "username";
            drpSolicitante.DataBind();
            drpSolicitante.Items.Insert(0, "Seleccione...");

            _dt.Rows.Add("", "", "", "");
            grvDetalle.DataSource = _dt;
            grvDetalle.DataBind();

            lblIVA.Text = MetodosImpuesto.ObtenerTodos(conZupla).Where(imp => imp.Vigencia <= DateTime.Now).OrderByDescending(imp => imp.Vigencia).Select(imp => imp.Valor.ToString()).First();
        }
        
    }

    protected void btnBuscarOrden_Click(object sender, EventArgs e)
    {
        DateTime _fecha;
        DateTime? _fechaConsulta;
        if (DateTime.TryParse(txtFecha.Text, out _fecha))
            _fechaConsulta = _fecha;
        else
            _fechaConsulta = (DateTime?)null;

        List<comOrdenCompra> _ordenes = new List<comOrdenCompra>();
        if (!_fechaConsulta.HasValue && txtNumeroOrdenCompra.Text == "" && txtProveedor.Text == "")
            _ordenes = MetodosOrdenCompra.ObtenerTodos(conZupla);
        else
            _ordenes = MetodosOrdenCompra.BuscarOrdenesPorFechaNumeroProveedor(_fechaConsulta, txtNumeroOrdenCompra.Text, txtProveedor.Text, conZupla);


        DataTable dtOrdenesAbiertas = new DataTable();
        dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" },
                new DataColumn { ColumnName = "aprobada" }
            });
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        foreach (comOrdenCompra _orden in _ordenes)
        {
            dtOrdenesAbiertas.Rows.Add(
                _orden.Id,
                _orden.Fecha.ToShortDateString(),
                _orden.NumeroOrdenCompra,
                _proveedores.Where(prov => prov.Id == _orden.IdProveedor).Select(prov => prov.NombreProveedor).Single(),
                _orden.Aprobada
                );
        }
        grvOrdenes.DataSource = dtOrdenesAbiertas;
        grvOrdenes.DataBind();
    }

    protected void btnFecha_Click(object sender, EventArgs e)
    {
        LimpiarControles();

        int _indiceDeLinea = -1;
        foreach (GridViewRow _linea in grvOrdenes.Rows)
        {
            if (((LinkButton)_linea.Cells[0].Controls[1]).ToolTip == ((LinkButton)sender).ToolTip)
            {
                _indiceDeLinea = _linea.RowIndex;
                break;
            }
        }
        grvOrdenes.SelectedIndex = _indiceDeLinea;
        grvOrdenes.SelectedRow.Focus();


        //// cargar orden seleccionada
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        string _idOrdenCompra = ((LinkButton)sender).ToolTip;
        comOrdenCompra _ordenCompra = MetodosOrdenCompra.Buscar(int.Parse(_idOrdenCompra), conZupla);
        List<comOrdenCompraDetalle> _detallesOrdenCompra = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla);
        List<invArticulo> articulos = MetodosArticulo.ObtenerTodos(conZupla);

        lnkNumeroOC.Text = _ordenCompra.NumeroOrdenCompra;
        lnkNombreProveedor.Text = _proveedores.Where(prov => prov.Id == _ordenCompra.IdProveedor).First().RazonSocial;
        txtRIF.Text = _proveedores.Where(prov => prov.Id == _ordenCompra.IdProveedor).First().Rif;
        drpGrupoDeProveedor.SelectedIndex = drpGrupoDeProveedor.Items.IndexOf(drpGrupoDeProveedor.Items.FindByValue(_ordenCompra.IdGrupoProveedor.Value.ToString()));
        txtObservacion.Text = _ordenCompra.Observacion;
        drpSolicitante.SelectedIndex = drpSolicitante.Items.IndexOf(drpSolicitante.Items.FindByText(_ordenCompra.Solictante));
        //// detalle
        _dt.Clear();
        foreach (comOrdenCompraDetalle _detalle in MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla))
        {
            _dt.Rows.Add(
                _detalle.IdArticulo,
                _articulos.Where(art => art.Id == _detalle.IdArticulo).First().CodigoArticulo,
                _detalle.Cantidad,
                string.Format("{0:n}", _detalle.PrecioUnitario),
                string.Format("{0:n}", (double)_detalle.Cantidad * (_detalle.PrecioUnitario / (double)_detalle.MultiplicadorDePrecio)),
                _articulos.Where(art => art.Id == _detalle.IdArticulo).First().Descripcion);
        }
        grvDetalle.DataSource = _dt;
        grvDetalle.DataBind();

        CalcularTotalOrden();

        pnlOrdenDeCompra.Visible = true;
    }

    private void LimpiarControles()
    {
        lnkNumeroOC.Text = "";
        lnkNombreProveedor.Text = "";
        txtRIF.Text = "";
        txtObservacion.Text = "";
        drpGrupoDeProveedor.SelectedIndex = 0;
        _dt.Rows.Clear();
        _dt.Rows.Add("");
        grvDetalle.DataSource = _dt;
        grvDetalle.DataBind();
        lblSubTotal.Text = "";
        lblIVAMonto.Text = "";
        lblTotal.Text = "";
        txtObservacion.Text = "";
        drpSolicitante.SelectedIndex = 0;
    }

    private void CalcularTotalOrden()
    {
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        decimal _impuesto = MetodosImpuesto.ObtenerTodos(conZupla).Where(imp => imp.Vigencia <= DateTime.Now).OrderByDescending(imp => imp.Vigencia).Select(imp => imp.Valor).First();

        decimal _subTotal = 0;
        decimal _subTotalParaIVA = 0;
        foreach (GridViewRow _linea in grvDetalle.Rows)
        {
            decimal _totalLinea = 0;
            decimal.TryParse(((TextBox)_linea.Cells[3].Controls[1]).Text, out _totalLinea);
            bool _excento = _articulos.Any(art => art.Id.ToString() == ((TextBox)_linea.Cells[1].Controls[1]).Text) ?
                _articulos.Where(art => art.Id.ToString() == ((TextBox)_linea.Cells[1].Controls[1]).Text).First().Excento : false;

            _subTotal += _totalLinea;
            _subTotalParaIVA += _excento ? 0 : _totalLinea;
        }

        DateTime _hoy = DateTime.Now;
        lblSubTotal.Text = _subTotal > 0 ? string.Format("{0:c}", _subTotal) : "";
        lblIVAMonto.Text = _hoy >= new DateTime(2017, 09, 27) && _hoy <= new DateTime(2017, 12, 31) ?
            (_subTotalParaIVA > 0 ? string.Format("{0:c}", _subTotalParaIVA * ((_impuesto - (_subTotalParaIVA <= 2000000 ? 3 : 5)) / (decimal)100)) : "") :
            (_subTotalParaIVA > 0 ? string.Format("{0:c}", _subTotalParaIVA * (_impuesto / (decimal)100)) : "");
        lblTotal.Text = _hoy >= new DateTime(2017, 09, 27) && _hoy <= new DateTime(2017, 12, 31) ?
            (_subTotal > 0 ? string.Format("{0:c}", _subTotal + (_subTotalParaIVA * (_impuesto - (_subTotalParaIVA <= 2000000 ? 3 : 5)) / (decimal)100)) : "") :
            "";

        lblIVA.Text = _hoy >= new DateTime(2017, 09, 27) && _hoy <= new DateTime(2017, 12, 31) ? (_impuesto - (_subTotalParaIVA <= 2000000 ? 3 : 5)).ToString() : _impuesto.ToString();
    }
}