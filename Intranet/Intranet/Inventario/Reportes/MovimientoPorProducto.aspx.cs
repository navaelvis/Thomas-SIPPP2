using Datos;
using Datos.General;
using Datos.Inventario;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_Reportes_MovimientoPorProducto : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte de movimientos por artículo" });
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

            drpArticulos.DataSource = MetodosArticulo.ObtenerTodos(conZupla).OrderBy(art => art.CodigoArticulo);
            drpArticulos.DataTextField = "codigoArticulo";
            drpArticulos.DataValueField = "id";
            drpArticulos.DataBind();
            drpArticulos.Items.Insert(0, new ListItem("Todos", "0"));

            txtFechaDesde.Text = "01/01/2014";
            txtFechaHasta.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        List<invArticulo> _articulos = new List<invArticulo>();
        if (drpArticulos.SelectedIndex == 0)
            _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        else
            _articulos.Add(MetodosArticulo.Buscar(int.Parse(drpArticulos.SelectedValue), conZupla));

        List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);
        List<invTipoMovimiento> _tiposMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);
        List<invMovimiento> _movimientos = MetodosMovimiento.BuscarAprobados(conZupla).Where(mov => mov.Fecha >= DateTime.Parse(txtFechaDesde.Text) && mov.Fecha <= DateTime.Parse(txtFechaHasta.Text)).ToList();
        if (drpAlmacenes.SelectedIndex > 0)
            _movimientos = _movimientos.Where(mov => mov.IdAlmacen.ToString() == drpAlmacenes.SelectedValue).ToList();
        if (drpArticulos.SelectedIndex > 0)
            _movimientos = _movimientos.Where(mov => mov.IdArticulo.ToString() == drpArticulos.SelectedValue).ToList();

        //// escribe la cabecera del reporte
        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de movimientos por artículos<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtFechaDesde.Text + " - Hasta: " + txtFechaHasta.Text + "</p><br /><br />" });

        //// escribe el detalle por artículo
        foreach (var _movimientosPorArticulo in _movimientos.GroupBy(mov => mov.IdArticulo))
        {
            if (_movimientosPorArticulo.Count() == 0)
                continue;

            Label lblArticulo = new Label { Text = _articulos.Where(art => art.Id == _movimientosPorArticulo.Key).Select(art => art.CodigoArticulo).Single() };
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
                new TableCell { Text = "Almacén", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "Tipo de movmiento", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(300) },
                new TableCell { Text = "E", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "S", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
            });
            tblMovimientosPorArticulo.Rows.Add(trCabecera);

            foreach (invMovimiento _movimiento in _movimientosPorArticulo.OrderBy(mov => mov.Fecha))
            {
                TableRow trMovimiento = new TableRow { };
                trMovimiento.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = _movimiento.Fecha.ToString("dd/MM/yyyy") },
                    new TableCell { Text = _almacenes.Where(alm => alm.Id == _movimiento.IdAlmacen).Select(alm => alm.CodigoAlmacen).Single() },
                    new TableCell { Text = _tiposMovimientos.Where(tip => tip.Id == _movimiento.IdTipoMovimiento).Select(tip => tip.CodigoTipoMovimiento).Single() },
                    new TableCell { Text = _tiposMovimientos.Where(tip => tip.Id == _movimiento.IdTipoMovimiento).Select(tip => tip.EntradaSalida).Single() ? string.Format("{0:n2}", _movimiento.Cantidad) : "", HorizontalAlign = HorizontalAlign.Right },
                    new TableCell { Text = !_tiposMovimientos.Where(tip => tip.Id == _movimiento.IdTipoMovimiento).Select(tip => tip.EntradaSalida).Single() ? string.Format("{0:n2}", _movimiento.Cantidad) : "", HorizontalAlign = HorizontalAlign.Right }
                });
                tblMovimientosPorArticulo.Rows.Add(trMovimiento);
            }
            
            divReporte.Controls.Add(lblArticulo);
            divReporte.Controls.Add(tblMovimientosPorArticulo);
        }
    }
}