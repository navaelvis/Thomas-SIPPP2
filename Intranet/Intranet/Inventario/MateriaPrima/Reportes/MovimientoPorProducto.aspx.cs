using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Inventario;
using Dominio.Compras;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_MateriaPrima_Reportes_MovimientoPorProducto : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private static List<invLote> _lotes = new List<invLote>();
    public static List<invLote> Lotes
    {
        get { return _lotes; }
        set { _lotes = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte de movimientos de Materia Prima" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvMovimiento.Substring(0, 1) == "1")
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

        if (!Page.IsPostBack)
        {
            drpAlmacenes.DataSource = MetodosAlmacen.ObtenerTodos(conZupla);
            drpAlmacenes.DataTextField = "codigoAlmacen";
            drpAlmacenes.DataValueField = "id";
            drpAlmacenes.DataBind();
            drpAlmacenes.Items.Insert(0, new ListItem("Todos", "0"));

            drpArticulos.DataSource = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
            drpArticulos.DataTextField = "codigoTipoMateriaPrima";
            drpArticulos.DataValueField = "id";
            drpArticulos.DataBind();
            drpArticulos.Items.Insert(0, new ListItem("Todos", "0"));

            txtFechaDesde.Text = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).ToShortDateString();
            txtFechaHasta.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        _lotes = MetodosLote.ObtenerTodos(conZupla);
    }

    [ScriptMethod()][WebMethod]
    public static List<string> BuscarCoincidenciaDeNumeroDeLote(string prefixText, int count)
    {
        Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
        List<string> _resultado = new List<string>();

        _resultado.AddRange(Lotes.Where(lot => lot.NumeroLote.ToLower().Contains(prefixText.ToLower())).Select(lot => lot.NumeroLote));

        return _resultado;
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        //List<invArticulo> _articulos = new List<invArticulo>();
        //if (drpArticulos.SelectedIndex == 0)
        //    _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        //else
        //    _articulos.Add(MetodosArticulo.Buscar(int.Parse(drpArticulos.SelectedValue), conZupla));

        List<invTipoMateriaPrima> _articulos = new List<invTipoMateriaPrima>();
        if (drpArticulos.SelectedIndex == 0)
            _articulos = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
        else
            _articulos.Add(MetodosTipoMateriaPrima.Buscar(int.Parse(drpArticulos.SelectedValue), conZupla));

        List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);
        List<invTipoMovimiento> _tiposMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);
        List<invMovimientoMateriaPrima> _movimientos = MetodosMovimientoMateriaPrima.BuscarAprobados(conZupla)
            .Where(mov => mov.Fecha >= DateTime.Parse(txtFechaDesde.Text) && mov.Fecha <= DateTime.Parse(txtFechaHasta.Text)).ToList();
        if (txtNumeroDeLote.Text != "")
            _movimientos = _movimientos.Where(mov => mov.IdLote.HasValue && mov.IdLote.Value == _lotes.First(lot => lot.NumeroLote == txtNumeroDeLote.Text).Id).ToList();
        if (drpAlmacenes.SelectedIndex > 0)
            _movimientos = _movimientos.Where(mov => mov.IdAlmacen.ToString() == drpAlmacenes.SelectedValue).ToList();
        if (drpArticulos.SelectedIndex > 0)
            _movimientos = _movimientos.Where(mov => mov.IdTipoMateriaPrima.ToString() == drpArticulos.SelectedValue).ToList();

        //// escribe la cabecera del reporte
        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de movimientos por artículos<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtFechaDesde.Text + " - Hasta: " + txtFechaHasta.Text + "</p><br /><br />" });

        //// escribe el detalle por artículo
        foreach (var _movimientosPorArticulo in _movimientos.GroupBy(mov => mov.IdTipoMateriaPrima))
        {
            if (_movimientosPorArticulo.Count() == 0)
                continue;

            decimal _totalEntrada = 0;
            decimal _totalSalida = 0;

            Label lblArticulo = new Label { Text = _articulos.Where(art => art.Id == _movimientosPorArticulo.Key).Select(art => art.CodigoTipoMateriaPrima).Single() };
            lblArticulo.Font.Bold = true;
            lblArticulo.Font.Size = new FontUnit(10);
            lblArticulo.Font.Underline = true;

            Table tblMovimientosPorArticulo = new Table { };
            tblMovimientosPorArticulo.Font.Size = new FontUnit(9);
            TableRow trCabecera = new TableRow { };
            trCabecera.Style.Add("border-bottom-style", "double");
            trCabecera.Style.Add("border-bottom-width", "1px");
            trCabecera.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Día", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "N° de lote", HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "Referencia", HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "Almacén", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "Tipo de movmiento", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(300) },
                new TableCell { Text = "E", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "S", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
            });
            tblMovimientosPorArticulo.Rows.Add(trCabecera);

            //foreach (invMovimientoMateriaPrima _movimiento in _movimientos.OrderBy(mov => mov.Fecha))
            foreach (invMovimientoMateriaPrima _movimiento in _movimientosPorArticulo.OrderBy(mov => mov.Fecha))
            {
                if(_tiposMovimientos.Where(tip => tip.Id == _movimiento.IdTipoMovimiento).Select(tip => tip.EntradaSalida).Single())
                    _totalEntrada += _movimiento.Cantidad;
                else
                    _totalSalida += _movimiento.Cantidad;

                TableRow trMovimiento = new TableRow { };
                trMovimiento.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = _movimiento.Fecha.ToString("dd/MM/yyyy") },
                    new TableCell { Text = _movimiento.IdLote.HasValue ? _lotes.First(lot => lot.Id == _movimiento.IdLote.Value).NumeroLote : "" },
                    new TableCell { Text = _movimiento.Referencia },
                    new TableCell { Text = _almacenes.Where(alm => alm.Id == _movimiento.IdAlmacen).Select(alm => alm.CodigoAlmacen).Single(), Width = new Unit(150) },
                    new TableCell { Text = _tiposMovimientos.Where(tip => tip.Id == _movimiento.IdTipoMovimiento).Select(tip => tip.CodigoTipoMovimiento).Single() },
                    new TableCell { Text = _tiposMovimientos.Where(tip => tip.Id == _movimiento.IdTipoMovimiento).Select(tip => tip.EntradaSalida).Single() ? string.Format("{0:n2}", _movimiento.Cantidad) : "", HorizontalAlign = HorizontalAlign.Right },
                    new TableCell { Text = !_tiposMovimientos.Where(tip => tip.Id == _movimiento.IdTipoMovimiento).Select(tip => tip.EntradaSalida).Single() ? string.Format("{0:n2}", _movimiento.Cantidad) : "", HorizontalAlign = HorizontalAlign.Right }
                });
                tblMovimientosPorArticulo.Rows.Add(trMovimiento);
            }

            TableRow _trTotales = new TableRow { };
            _trTotales.Font.Bold = true;
            _trTotales.Cells.AddRange(new TableCell[]
            {
                new TableCell { },
                new TableCell { },
                new TableCell { },
                new TableCell { },
                new TableCell { },
                new TableCell { Text = _totalEntrada > 0 ? string.Format("{0:n2}", _totalEntrada) : "", HorizontalAlign = HorizontalAlign.Right },
                new TableCell { Text = _totalSalida > 0 ? string.Format("{0:n2}", _totalSalida) : "", HorizontalAlign = HorizontalAlign.Right }
            });
            tblMovimientosPorArticulo.Rows.Add(_trTotales);
            
            divReporte.Controls.Add(lblArticulo);
            divReporte.Controls.Add(tblMovimientosPorArticulo);
        }
    }
}