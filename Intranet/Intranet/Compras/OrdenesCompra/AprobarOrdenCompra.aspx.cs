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
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_OrdenesCompra_AprobarOrdenCompra : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Aprobar Orden de Compra" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComAprobarOrdenCompra.Substring(0, 1) == "1")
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
            DataTable dtOrdenesAbiertas = new DataTable();
            dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" },
                new DataColumn { ColumnName = "condicionPago" },
                new DataColumn { ColumnName = "totalOrden" },
                new DataColumn { ColumnName = "aprobada" },
                new DataColumn { ColumnName = "aprobacionTecnica" }
            });
            List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
            List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
            List<comCondicionPago> _condicionesPago = MetodosCondicionPago.ObtenerTodos(conZupla);
            foreach (comOrdenCompra _orden in MetodosOrdenCompra.BuscarOrdenesPorAprobar(conZupla))
            {
                //// TODO: modificar este calculo para halar el impuesto desde la base de datos considerando la fecha de la orden
                var x = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_orden.Id, conZupla).Select(det => det.IdArticulo).ToList();
                var _totalOrden = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_orden.Id, conZupla)
                    .Sum(det => (double)det.Cantidad * det.PrecioUnitario / (double)_articulos.Where(art => art.Id == det.IdArticulo).First().MultiplicadorDePrecio) * (double)1.12;
                dtOrdenesAbiertas.Rows.Add(
                    _orden.Id,
                    _orden.Fecha.ToShortDateString(),
                    _orden.NumeroOrdenCompra,
                    _proveedores.Where(prov => prov.Id == _orden.IdProveedor).Select(prov => prov.NombreProveedor).Single(),
                    _condicionesPago.Where(con => con.Id == _orden.IdCondicionPago).Select(con => con.CodigoCondicionPago).Single(),
                    string.Format("{0:n2}", _totalOrden),
                    _orden.Aprobada,
                    _orden.AprobacionTecnica);
            }
            grvOrdenes.DataSource = dtOrdenesAbiertas;
            grvOrdenes.DataBind();
        }
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        //lblNumeroCompra.ToolTip = pId;
        foreach (GridViewRow fila in grvOrdenes.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).ToolTip == pId)
            {
                //fila.BackColor = Color.FromName("AliceBlue");
                grvOrdenes.SelectedIndex = fila.RowIndex;
                break;
            }
        }
    }

    protected void btnOrden_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
        MarcarLineaComoSeleccionada(((LinkButton)sender).ToolTip);

        if (grvOrdenes.SelectedIndex > 0)
            grvOrdenes.SelectedRow.Focus();

        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);

        string _idOrdenCompra = ((LinkButton)sender).ToolTip;
        
        comOrdenCompra _ordenCompra = MetodosOrdenCompra.Buscar(int.Parse(_idOrdenCompra), conZupla);
        List<comOrdenCompraDetalle> _detallesOrdenCompra = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla);
        //lblDia.Text = _ordenCompra.Fecha.Day.ToString();
        //lblMes.Text = _ordenCompra.Fecha.ToString("MMMM");
        //lblAno.Text = _ordenCompra.Fecha.Year.ToString();
        //lblNumeroCompra.Text = _ordenCompra.NumeroOrdenCompra;
        //lblNumeroCompra.ToolTip = _ordenCompra.Id.ToString();
        //lblProveedor.Text = _proveedores.Where(prov => prov.Id == _ordenCompra.IdProveedor).Select(prov => prov.NombreProveedor).Single();
        //lblProveedor.ToolTip = _ordenCompra.IdProveedor.ToString();
        //lblRif.Text = _proveedores.Where(prov => prov.Id == _ordenCompra.IdProveedor).Select(prov => prov.Rif).Single();
        //lblDir.Text = _proveedores.Where(prov => prov.Id == _ordenCompra.IdProveedor).Select(prov => prov.Direccion).Single();
        //lblCondicionPago.Text = MetodosCondicionPago.Buscar(int.Parse(_ordenCompra.IdCondicionPago.ToString()), conZupla).CodigoCondicionPago;

        for (int i = 0; i < _detallesOrdenCompra.Count; i++)
        {
            invArticulo _articulo = MetodosArticulo.Buscar(int.Parse(_detallesOrdenCompra[i].IdArticulo.ToString()), conZupla);
            ((Label)tblDetalle.Rows[i + 1].Cells[0].Controls[0]).Text = _detallesOrdenCompra[i].Cantidad.ToString();
            ((Label)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Text = _articulo.CodigoArticulo;
            ((Label)tblDetalle.Rows[i + 1].Cells[1].Controls[2]).Text = _articulo.Descripcion;
            int _cerosAlFinal = 0;
            for (int _lugarDecimal = _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').Length > 1 ? _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').ElementAt(1).Length : 0;
                _lugarDecimal > 0; _lugarDecimal--)
            {
                if (_detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').ElementAt(1)[_lugarDecimal - 1] == '0')
                    _cerosAlFinal += 1;
                else
                    break;
            }
            ((Label)tblDetalle.Rows[i + 1].Cells[2].Controls[0]).Text = _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').Length > 1 &&
                _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').ElementAt(1).Length > 2 ?
                string.Format("{0:n" + (_detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').ElementAt(1).Length - _cerosAlFinal).ToString() + "}", _detallesOrdenCompra[i].PrecioUnitario) :
                string.Format("{0:n2}", _detallesOrdenCompra[i].PrecioUnitario);
            ((Label)tblDetalle.Rows[i + 1].Cells[2].Controls[0]).ToolTip = string.Format("{0:n2}", _articulo.MultiplicadorDePrecio);

            //((Label)tblDetalle.Rows[i + 1].Cells[2].Controls[0]).Text = _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').Length > 1 &&
            //    _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').ElementAt(1).Length > 2 ?
            //    string.Format("{0:n" + _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').ElementAt(1).Length.ToString() + "}", _detallesOrdenCompra[i].PrecioUnitario) :
            //    string.Format("{0:n2}", _detallesOrdenCompra[i].PrecioUnitario);

            CalcularTotalDetalle(tblDetalle.Rows[i + 1]);
        }
        lblImpuesto.Text = MetodosImpuesto.ObtenerTodos(conZupla).Where(imp => imp.Vigencia <= _ordenCompra.Fecha).OrderByDescending(imp => imp.Vigencia).Select(imp => imp.Valor.ToString()).First();
        CalcularTotalOrden();
    }

    private void CalcularTotalOrden()
    {
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        decimal _impuesto = MetodosImpuesto.ObtenerTodos(conZupla).Where(imp => imp.Vigencia <= DateTime.Now).OrderByDescending(imp => imp.Vigencia).Select(imp => imp.Valor).First();

        decimal _subTotal = 0;
        decimal _subTotalParaIVA = 0;
        for (int i = 1; i < 18; i++)
        {
            decimal _totalLinea = 0;
            decimal.TryParse(((Label)tblDetalle.Rows[i].Cells[3].Controls[0]).Text, out _totalLinea);
            bool _excento = _articulos.Any(art => art.Id.ToString() == ((Label)tblDetalle.Rows[i].Cells[1].Controls[0]).ToolTip) ?
                _articulos.Where(art => art.Id.ToString() == ((Label)tblDetalle.Rows[i].Cells[1].Controls[0]).ToolTip).First().Excento : false;

            _subTotal += _totalLinea;
            _subTotalParaIVA += _excento ? 0 : _totalLinea;
        }

        tblDetalle.Rows[18].Cells[3].Text = _subTotal > 0 ?
            string.Format("{0:c}", _subTotal) :
            "";
        tblDetalle.Rows[19].Cells[3].Text = _subTotalParaIVA > 0 ?
            string.Format("{0:c}", _subTotalParaIVA * (_impuesto / (decimal)100)) :
            "";
        tblDetalle.Rows[20].Cells[3].Text = _subTotal > 0 ?
            string.Format("{0:c}", _subTotal + (_subTotalParaIVA * (_impuesto / (decimal)100))) :
            "";
    }

    private void CalcularTotalDetalle(TableRow pLinea)
    {
        decimal _cantidad = 0;
        decimal _precioUnitario = 0;
        decimal _multiplicadorDePrecio = 1;

        decimal.TryParse(((Label)pLinea.Cells[0].Controls[0]).Text, out _cantidad);
        decimal.TryParse(((Label)pLinea.Cells[2].Controls[0]).Text, out _precioUnitario);
        if (!decimal.TryParse(((Label)pLinea.Cells[2].Controls[0]).ToolTip, out _multiplicadorDePrecio))
            _multiplicadorDePrecio = 1;

        ((Label)pLinea.Cells[3].Controls[0]).Text =
            _cantidad > 0 && _precioUnitario > 0 && ((Label)pLinea.Cells[1].Controls[0]).Text != "" ?
            string.Format("{0:n2}", _cantidad * _precioUnitario / _multiplicadorDePrecio) :
            "";
    }

    private void LimpiarFormulario()
    {
        //lblNumeroCompra.Text = "";
        //lblDia.Text = "";
        //lblMes.Text = "";
        //lblAno.Text = "";
        //lblProveedor.Text = "";
        //lblRif.Text = "";
        //lblDir.Text = "";
        //lblCondicionPago.Text = "";
        //chkAprobada.Checked = false;
        lblInfo.Text = "";

        for (int i = 1; i < 18; i++)
        {
            ((Label)tblDetalle.Rows[i].Cells[0].Controls[0]).Text = "";
            ((Label)tblDetalle.Rows[i].Cells[1].Controls[0]).Text = "";
            ((Label)tblDetalle.Rows[i].Cells[1].Controls[2]).Text = "";
            ((Label)tblDetalle.Rows[i].Cells[2].Controls[0]).Text = "";
            ((Label)tblDetalle.Rows[i].Cells[3].Controls[0]).Text = "";
        }
        tblDetalle.Rows[18].Cells[3].Text = "";
        tblDetalle.Rows[19].Cells[3].Text = "";
        tblDetalle.Rows[20].Cells[3].Text = "";
    }

    protected void chkAprobarOrden_CheckedChanged(object sender, EventArgs e)
    {
        string _idOrdenCompra = ((LinkButton)((GridViewRow)((Control)((Control)sender).Parent).Parent).Cells[0].Controls[1]).ToolTip;
        if (((CheckBox)sender).Checked)
        {
            MetodosOrdenCompra.Aprobar(_idOrdenCompra, conZupla);
            
            //// actualiza el precio de referencia de los artículos de la orden
            foreach(comOrdenCompraDetalle _detallesOrdenCompra in MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(int.Parse(_idOrdenCompra), conZupla))
            {
                MetodosArticulo.ActualizarPrecioRefecencia(_detallesOrdenCompra.IdArticulo, _detallesOrdenCompra.PrecioUnitario, conZupla);
            }
            
            DataTable dtOrdenesAbiertas = new DataTable();
            dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" },
                new DataColumn { ColumnName = "condicionPago" },
                new DataColumn { ColumnName = "totalOrden" },
                new DataColumn { ColumnName = "aprobada" },
                new DataColumn { ColumnName = "aprobacionTecnica" }
            });
            List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
            List<comCondicionPago> _condicionesPago = MetodosCondicionPago.ObtenerTodos(conZupla);
            foreach (comOrdenCompra _orden in MetodosOrdenCompra.BuscarOrdenesPorAprobar(conZupla))
            {
                var _totalOrden = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_orden.Id, conZupla).Sum(det => (double)det.Cantidad * det.PrecioUnitario) * (double)1.12;
                dtOrdenesAbiertas.Rows.Add(
                    _orden.Id,
                    _orden.Fecha.ToShortDateString(),
                    _orden.NumeroOrdenCompra,
                    _proveedores.Where(prov => prov.Id == _orden.IdProveedor).Select(prov => prov.NombreProveedor).Single(),
                    _condicionesPago.Where(con => con.Id == _orden.IdCondicionPago).Select(con => con.CodigoCondicionPago).Single(),
                    string.Format("{0:n2}", _totalOrden),
                    _orden.Aprobada,
                    _orden.AprobacionTecnica);
            }
            grvOrdenes.DataSource = dtOrdenesAbiertas;
            grvOrdenes.DataBind();
            grvOrdenes.SelectedIndex = -1;

            LimpiarFormulario();
        }
    }
}