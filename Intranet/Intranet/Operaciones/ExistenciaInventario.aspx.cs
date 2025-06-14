using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Ventas;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_ExistenciaInventario : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de tipos de almacen" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.OpeExistenciaInventario.Substring(0, 1) == "1")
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
            //// código basado en movimientos históricos
            //DateTime _ahora = DateTime.Now;
            //txtFecha.Text = _ahora.ToShortDateString();
            //List<venMovimiento> _movimientos = new List<venMovimiento>();
            //for (int _ano = 2012; _ano <= _ahora.Year; _ano++)
            //{
            //    for (int _mes = 1; _mes <= 12; _mes++)
            //    {
            //        if (_ano == _ahora.Year && _mes > _ahora.Month)
            //            break;

            //        try
            //        {
            //            _movimientos.AddRange(Datos.Ventas.MetodosMovimiento.ObtenerTodosMes("00".Substring(0, "00".Length - _mes.ToString().Length) + _mes.ToString(),
            //                _ano.ToString(), conZupla).Where(mov => mov.CodiProd != "PÍTBOL").ToList());
            //        }
            //        catch { }
            //    }
            //}

            ////foreach (var _movimiento in _movimientos.Where(mov => mov.CodiProd == "0077SS"))
            ////{
            ////    TableRow trProducto = new TableRow { };
            ////    trProducto.Cells.AddRange(new TableCell[]
            ////    {
            ////        new TableCell { Text = _movimiento.CodiProd, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Left },
            ////        new TableCell { Text = string.Format("{0:n0}", _movimiento.TipoMovi == "E" ? _movimiento.Cantidad : _movimiento.Cantidad * -1), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right }
            ////    });
            ////    tblExistencia.Rows.Add(trProducto);
            ////}
            ////var x = _movimientos.OrderBy(mov => mov.CodiProd).ToList();
            //grvExistencia.DataSource = _movimientos.Where(mov => mov.FechaMovimiento <= DateTime.Parse(txtFecha.Text)).GroupBy(mov => mov.CodiProd)
            //    .Select(mov => new { CodiProd = mov.Key, Cantidad = string.Format("{0:n0}", mov.Where(movi => movi.FechaMovimiento <= DateTime.Parse(txtFecha.Text)).Sum(movi => movi.TipoMovi == "E" ? movi.Cantidad : movi.Cantidad * -1)) })
            //    .ToList();
            //grvExistencia.DataBind();
            //grvExistencia.FooterRow.Cells[0].Text = "Total";
            //grvExistencia.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Right;
            //grvExistencia.FooterRow.Cells[1].Text = string.Format("{0:n0}", _movimientos.Where(mov => mov.FechaMovimiento <= DateTime.Parse(txtFecha.Text)).Sum(mov => mov.TipoMovi == "E" ? mov.Cantidad : mov.Cantidad * -1));

            CargarDatosOrdenadosPor(null, null);
        }
    }

    private void CargarDatosOrdenadosPor(string pColumna, string pOrden)
    {
        List<venInventarioDeposito> _existencias = MetodosInventarioDeposito.ObtenerExistenciaEnDeposito(conZupla);
        var resultado = new object();

        if (pColumna == null)
        {
            resultado = _existencias.GroupBy(mov => mov.CodiProd)
                .Select(mov => new { CodiProd = mov.Key, Cantidad = string.Format("{0:n0}", mov.Sum(movi => movi.Cantidad)) })
                .ToList();
        }
        else
        {
            if(pColumna == "Producto")
            {
                if (pOrden == "A")
                {
                    resultado = _existencias.GroupBy(mov => mov.CodiProd)
                        .Select(mov => new { CodiProd = mov.Key, Cantidad = string.Format("{0:n0}", mov.Sum(movi => movi.Cantidad)) })
                        .OrderBy(mov => mov.CodiProd)
                        .ToList();
                    lblOrdenadoPor.ToolTip = "Producto";
                }
                else if (pOrden == "D")
                {
                    resultado = _existencias.GroupBy(mov => mov.CodiProd)
                        .Select(mov => new { CodiProd = mov.Key, Cantidad = string.Format("{0:n0}", mov.Sum(movi => movi.Cantidad)) })
                        .OrderByDescending(mov => mov.CodiProd)
                        .ToList();
                    lblOrdenadoPor.ToolTip = "ProductoD";
                }
            }
            else if (pColumna == "Cantidad")
            {
                if (pOrden == "A")
                {
                    resultado = _existencias.GroupBy(mov => mov.CodiProd)
                        .Select(mov => new { CodiProd = mov.Key, Cantidad = string.Format("{0:n0}", mov.Sum(movi => movi.Cantidad)) })
                        .OrderBy(mov => mov.CodiProd)
                        .ToList();
                    lblOrdenadoPor.ToolTip = "Cantidad";
                }
                else if (pOrden == "D")
                {
                    resultado = _existencias.GroupBy(mov => mov.CodiProd)
                        .Select(mov => new { CodiProd = mov.Key, Cantidad = string.Format("{0:n0}", mov.Sum(movi => movi.Cantidad)) })
                        .OrderByDescending(mov => mov.CodiProd)
                        .ToList();
                    lblOrdenadoPor.ToolTip = "CantidadD";
                }
            }
        }

        grvExistencia.DataSource = resultado;
        grvExistencia.DataBind();
        grvExistencia.FooterRow.Cells[0].Text = "Total";
        grvExistencia.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Right;
        grvExistencia.FooterRow.Cells[1].Text = string.Format("{0:n0}", _existencias.Sum(mov => mov.Cantidad));
    }

    protected void btnOrdenarPorProducto_Click(object sender, EventArgs e)
    {
        //// código basado en movimientos históricos
        //DateTime _ahora = DateTime.Now;
        //txtFecha.Text = _ahora.ToShortDateString();
        //List<venMovimiento> _movimientos = new List<venMovimiento>();
        //for (int _ano = 2012; _ano <= _ahora.Year; _ano++)
        //{
        //    for (int _mes = 1; _mes <= 12; _mes++)
        //    {
        //        if (_ano == _ahora.Year && _mes > _ahora.Month)
        //            break;

        //        try
        //        {
        //            _movimientos.AddRange(Datos.Ventas.MetodosMovimiento.ObtenerTodosMes("00".Substring(0, "00".Length - _mes.ToString().Length) + _mes.ToString(),
        //                _ano.ToString(), conZupla).Where(mov => mov.CodiProd != "PÍTBOL").ToList());
        //        }
        //        catch { }
        //    }
        //}

        if (lblOrdenadoPor.ToolTip != "Producto")
            CargarDatosOrdenadosPor("Produto", "A");
        else
            CargarDatosOrdenadosPor("Produto", "D");
    }

    protected void btnOrdenarPorExistencia_Click(object sender, EventArgs e)
    {
        //// código basado en movimientos históricos
        //DateTime _ahora = DateTime.Now;
        //txtFecha.Text = _ahora.ToShortDateString();
        //List<venMovimiento> _movimientos = new List<venMovimiento>();
        //for (int _ano = 2012; _ano <= _ahora.Year; _ano++)
        //{
        //    for (int _mes = 1; _mes <= 12; _mes++)
        //    {
        //        if (_ano == _ahora.Year && _mes > _ahora.Month)
        //            break;

        //        try
        //        {
        //            _movimientos.AddRange(Datos.Ventas.MetodosMovimiento.ObtenerTodosMes("00".Substring(0, "00".Length - _mes.ToString().Length) + _mes.ToString(),
        //                _ano.ToString(), conZupla).Where(mov => mov.CodiProd != "PÍTBOL").ToList());
        //        }
        //        catch { }
        //    }
        //}

        if (lblOrdenadoPor.ToolTip != "Cantidad")
            CargarDatosOrdenadosPor("Cantidad", "A");
        else
            CargarDatosOrdenadosPor("Cantidad", "D");
    }
}