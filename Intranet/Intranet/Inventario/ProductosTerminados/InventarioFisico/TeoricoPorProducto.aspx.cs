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

public partial class Inventario_ProductosTerminados_InventarioFisico_TeoricoPorProducto : System.Web.UI.Page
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
        List<invExistencia> _existencias = MetodosExistencia.ObtenerTodos(conZupla);
        List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);

        //// escribe la cabecera del reporte
        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de inventario teórico<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Fecha: " + System.DateTime.Now.ToShortDateString() + "</p><br /><br />" });

        //// escribe el detalle por artículo
        foreach (invAlmacen _almacen in _almacenes.Where(alm => alm.IdTipoAlmacen == 4))
        {
            Label lblAlmacen = new Label { Text = _almacen.CodigoAlmacen };
            lblAlmacen.Font.Bold = true;
            lblAlmacen.Font.Size = new FontUnit(10);
            lblAlmacen.Font.Underline = true;

            Table tblExistenciaPorProducto = new Table { };
            tblExistenciaPorProducto.Font.Size = new FontUnit(9);
            TableRow trCabecera = new TableRow { };
            trCabecera.Style.Add("border-bottom-style", "double");
            trCabecera.Style.Add("border-bottom-width", "1px");
            trCabecera.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Producto", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(200) },
                new TableCell { Text = "Cantidad teórica", HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, Width = new Unit(100) }
            });
            tblExistenciaPorProducto.Rows.Add(trCabecera);

            int _totalCajas = 0;
            foreach (proProducto _producto in _productos)
            {
                if (!_existencias.Any(exi => exi.IdProducto == _producto.Id && exi.Ubicacion.StartsWith(_almacen.CodigoAlmacen)))
                    continue;

                TableRow trMovimiento = new TableRow { };
                trMovimiento.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = _producto.CodigoProducto },
                    new TableCell { Text = string.Format("{0:n0}", _existencias.Where(exi => exi.IdProducto == _producto.Id && exi.Ubicacion.StartsWith(_almacen.CodigoAlmacen)).Sum(exi => exi.Cantidad)), HorizontalAlign = HorizontalAlign.Right }
                });

                tblExistenciaPorProducto.Rows.Add(trMovimiento);

                _totalCajas += _existencias.Where(exi => exi.IdProducto == _producto.Id && exi.Ubicacion.StartsWith(_almacen.CodigoAlmacen)).Sum(exi => exi.Cantidad);
            }

            Label lblTotalAlmacen = new Label { Text = "Total en " + _almacen.CodigoAlmacen + ": " + string.Format("{0:n0}", _totalCajas) + " <br /><br />" };
            lblAlmacen.Font.Bold = true;
            lblAlmacen.Font.Size = new FontUnit(10);
            lblAlmacen.Font.Underline = true;

            divReporte.Controls.Add(lblAlmacen);
            divReporte.Controls.Add(tblExistenciaPorProducto);
            divReporte.Controls.Add(lblTotalAlmacen);
        }
    }
}