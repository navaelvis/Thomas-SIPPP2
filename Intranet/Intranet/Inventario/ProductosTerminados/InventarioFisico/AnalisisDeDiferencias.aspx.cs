using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_ProductosTerminados_InventarioFisico_AnalisisDeDiferencias : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte teórico de inventario físico" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvProductoTerminadoMovimiento.Substring(0, 1) == "1")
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

        }

        GenerarReporte();
    }

    private void GenerarReporte()
    {
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<invTeorico> _teoricos = MetodosTeorico.ObtenerTodos(conZupla);

        //// escribe la cabecera del reporte
        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Analisis de diferencias<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Fecha: " + System.DateTime.Now.ToShortDateString() + "</p><br /><br />" });

        //// escribe el detalle por artículo
        Table tblExistenciaPorProducto = new Table { CellSpacing = 0 };
        tblExistenciaPorProducto.Font.Size = new FontUnit(9);
        TableRow trCabecera = new TableRow { };
        trCabecera.Style.Add("border-bottom-style", "double");
        trCabecera.Style.Add("border-bottom-width", "1px");
        trCabecera.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Ubicación teórica", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Width = new Unit(5) },
                new TableCell { Text = "Producto teórico", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Width = new Unit(5) },
                new TableCell { Text = "° de Lote teórico", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Width = new Unit(5) },
                new TableCell { Text = "Cantidad teórica", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Width = new Unit(5) },
                new TableCell { Text = "Producto físico", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Width = new Unit(5) },
                new TableCell { Text = "° de Lote físico", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Width = new Unit(5) },
                new TableCell { Text = "Cantidad física", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Width = new Unit(5) },
                new TableCell { Text = "Diferencia", HorizontalAlign = HorizontalAlign.Center }
            });
        tblExistenciaPorProducto.Rows.Add(trCabecera);

        bool _lineaSombreada = true;
        int _totalCajas = 0;
        //foreach (invTeorico _teorico in _teoricos.Where(teo => teo.CantidadFisico - teo.CantidadTeorico != 0))
        foreach (invTeorico _teorico in _teoricos)
        {
            if (_teorico.IdProductoTeorico == _teorico.IdProductoFisico &&
                _teorico.NumeroDeLoteTeorico == _teorico.NumeroDeLoteFisico &&
                _teorico.CantidadTeorico - _teorico.CantidadFisico == 0
                )
                continue;

            TableRow trMovimiento = new TableRow { BackColor = _lineaSombreada ? Color.LightGray : Color.Transparent };
            _lineaSombreada = !_lineaSombreada;
            trMovimiento.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = _teorico.CodigoDeUbicacionTeorico, HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Width = new Unit(5) },
                    new TableCell { Text = _productos.First(pro => pro.Id == _teorico.IdProductoTeorico).CodigoProducto, HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Width = new Unit(5) },
                    new TableCell { Text = _teorico.NumeroDeLoteTeorico, HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Width = new Unit(5) },
                    new TableCell { Text = string.Format("{0:n0}", _teorico.CantidadTeorico), HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Width = new Unit(5) },
                    new TableCell { Text = _teorico.IdProductoFisico.HasValue ? _productos.First(pro => pro.Id == _teorico.IdProductoFisico).CodigoProducto : "", HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Width = new Unit(5) },
                    new TableCell { Text = _teorico.IdProductoFisico.HasValue ? _teorico.NumeroDeLoteFisico : "", HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Width = new Unit(5) },
                    new TableCell { Text = _teorico.IdProductoFisico.HasValue ? string.Format("{0:n0}", _teorico.CantidadFisico) : "", HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Width = new Unit(3) },
                    new TableCell {
                        Text = string.Format("{0:n0}",
                            _teorico.IdProductoTeorico != _teorico.IdProductoFisico || _teorico.NumeroDeLoteTeorico != _teorico.NumeroDeLoteFisico ?
                            _teorico.CantidadTeorico * (-1) :
                            _teorico.CantidadFisico - _teorico.CantidadTeorico),
                        HorizontalAlign = HorizontalAlign.Center }
                });

            tblExistenciaPorProducto.Rows.Add(trMovimiento);

            _totalCajas += _teorico.CantidadFisico - _teorico.CantidadTeorico;
        }

        divReporte.Controls.Add(tblExistenciaPorProducto);
    }
}