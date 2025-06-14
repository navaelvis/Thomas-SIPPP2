using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_Bobinas_Reportes_MovimientoPorProducto : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte de movimientos de Bobinas" });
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

            drpProductos.DataSource = MetodosProducto.ObtenerTodos(conZupla);
            drpProductos.DataTextField = "codigoProducto";
            drpProductos.DataValueField = "id";
            drpProductos.DataBind();
            drpProductos.Items.Insert(0, new ListItem("Todos", "0"));

            txtFechaDesde.Text = "01/01/2014";
            txtFechaHasta.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        if (drpProductos.SelectedIndex != 0)
            _productos = _productos.Where(pro => pro.Id.ToString() == drpProductos.SelectedValue).ToList();

        List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);
        List<invTipoMovimiento> _tiposMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);
        //List<invMovimiento> _movimientos = MetodosMovimiento.BuscarAprobados(conZupla).Where(mov => mov.Fecha >= DateTime.Parse(txtFechaDesde.Text) && mov.Fecha <= DateTime.Parse(txtFechaHasta.Text)).ToList();
        List<invMovimientoBobina> _movimientos = MetodosMovimientoBobina.BuscarAprobados(conZupla)
            .Where(mov => mov.Fecha >= DateTime.Parse(txtFechaDesde.Text) && mov.Fecha <= DateTime.Parse(txtFechaHasta.Text)).ToList();
        if (drpAlmacenes.SelectedIndex > 0)
            _movimientos = _movimientos.Where(mov => mov.IdAlmacen.ToString() == drpAlmacenes.SelectedValue).ToList();
        if (drpProductos.SelectedIndex > 0)
            _movimientos = _movimientos.Where(mov => mov.IdProducto.ToString() == drpProductos.SelectedValue).ToList();

        //// escribe la cabecera del reporte
        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de movimientos por artículos<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtFechaDesde.Text + " - Hasta: " + txtFechaHasta.Text + "</p><br /><br />" });

        //// escribe el detalle por artículo
        foreach (var _movimientosPorArticulo in _movimientos.GroupBy(mov => mov.IdProducto))
        {
            if (_movimientosPorArticulo.Count() == 0)
                continue;

            Label lblArticulo = new Label { Text = _productos.Where(art => art.Id == _movimientosPorArticulo.Key).Select(art => art.CodigoProducto).Single() };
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

            foreach (invMovimientoBobina _movimiento in _movimientosPorArticulo.OrderBy(mov => mov.Fecha))
            {
                TableRow trMovimiento = new TableRow { };
                trMovimiento.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = _movimiento.Fecha.ToString("dd/MM/yyyy") },
                    new TableCell { Text = _almacenes.Where(alm => alm.Id == _movimiento.IdAlmacen).Select(alm => alm.CodigoAlmacen).Single(), Width = new Unit(150) },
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