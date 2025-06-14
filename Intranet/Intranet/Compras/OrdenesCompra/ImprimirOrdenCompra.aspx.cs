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

public partial class Compras_OrdenesCompra_ImprimirOrdenCompra : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Imprimir Orden de Compra" });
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
        else
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        if (!Page.IsPostBack)
        {
            DateTime hoy = DateTime.Now;

            DataTable dtOrdenesAbiertas = new DataTable();
            dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" },
                new DataColumn { ColumnName = "impresa" }
            });
            List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
            foreach (comOrdenCompra _orden in MetodosOrdenCompra.BuscarOrdenesAprobadas(conZupla).OrderBy(oc => oc.Impresa).ThenBy(oc => oc.Fecha))
            //foreach (comOrdenCompra _orden in MetodosOrdenCompra.ObtenerTodos(conZupla).Where(oc => oc.Id == 24))
            {
                dtOrdenesAbiertas.Rows.Add(
                    _orden.Id,
                    _orden.Fecha.ToShortDateString(),
                    _orden.NumeroOrdenCompra,
                    _proveedores.Where(prov => prov.Id == _orden.IdProveedor).Select(prov => prov.NombreProveedor).Single(),
                    _orden.Impresa);
            }
            grvOrdenes.DataSource = dtOrdenesAbiertas;
            grvOrdenes.DataBind();
        }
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
                _articulos.Where(art => art.Id.ToString() == ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).SelectedValue).First().Excento : false;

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

        #region Para borrar
        //tblDetalle.Rows[18].Cells[3].Text = "Sub-total: " + (_subTotal > 0 ?
        //    string.Format("{0:n2}", 192164.19) :
        //    "");
        ////tblDetalle.Rows[19].Cells[3].Text = _subTotal > 0 ?
        ////    string.Format("{0:n2}", _subTotal * (_impuesto / (decimal)100)) + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" :
        ////    "";
        //tblDetalle.Rows[20].Cells[3].Text = "Total:   "  + (_subTotal > 0 ?
        //    string.Format("{0:n2}", 192164.19) :
        //    "");
        #endregion
    }

    private void LimpiarFormulario()
    {
        lblDia.Text = "";
        lblMes.Text = "";
        lblAno.Text = "";
        lblProveedor.Text = "";
        lblRif.Text = "";
        lblDir.Text = "";
        lblCondicionPago.Text = "";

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

    private void MarcarLineaComoSeleccionada(string pId)
    {
        foreach (GridViewRow fila in grvOrdenes.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).ToolTip == pId)
                grvOrdenes.SelectedIndex = fila.RowIndex;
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
        
        List<comCondicionPago> _condicionesPago = MetodosCondicionPago.ObtenerTodos(conZupla);
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        comOrdenCompra _ordenCompra = MetodosOrdenCompra.Buscar(int.Parse(_idOrdenCompra), conZupla);
        List<comOrdenCompraDetalle> _detallesOrdenCompra = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla);
        lblDia.Text = _ordenCompra.Fecha.ToString("dd");
        lblMes.Text = _ordenCompra.Fecha.ToString("MMMM");
        lblAno.Text = _ordenCompra.Fecha.ToString("yy");
        lblProveedor.Text = _proveedores.Where(prov => prov.Id == _ordenCompra.IdProveedor).Select(prov => prov.RazonSocial).Single();
        lblProveedor.ToolTip = _ordenCompra.IdProveedor.ToString();
        lblRif.Text = _proveedores.Where(prov => prov.Id == _ordenCompra.IdProveedor).Select(prov => prov.Rif).Single();
        lblDir.Text = _proveedores.Where(prov => prov.Id == _ordenCompra.IdProveedor).Select(prov => prov.Direccion).Single();
        lblCondicionPago.Text = _condicionesPago.Where(con => con.Id == _ordenCompra.IdCondicionPago).Select(con => con.CodigoCondicionPago).Single().ToString();
        List<comArticuloProveedor> _articulosProveedor = MetodosArticuloProveedor.BuscarPorIdProveedor(_ordenCompra.IdProveedor, conZupla);

        for (int i = 0; i < _detallesOrdenCompra.Count; i++)
        //for (int i = 0; i < 1; i++)
        {
            ((Label)tblDetalle.Rows[i + 1].Cells[0].Controls[0]).Text = _detallesOrdenCompra[i].Cantidad.ToString();
            //((Label)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(art => art.CodigoArticulo).Single() + " -";
            ((Label)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Text = _articulosProveedor.Where(artPro => artPro.IdArticulo == _detallesOrdenCompra[i].IdArticulo).Select(artPro => artPro.CodigoProveedor + " -").SingleOrDefault();
            ((Label)tblDetalle.Rows[i + 1].Cells[1].Controls[2]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(art => art.Descripcion).Single();
            ((Label)tblDetalle.Rows[i + 1].Cells[2].Controls[0]).Text = string.Format("{0:n2}", _detallesOrdenCompra[i].PrecioUnitario);
            ((Label)tblDetalle.Rows[i + 1].Cells[3].Controls[0]).Text = string.Format("{0:n2}", (double)_detallesOrdenCompra[i].Cantidad * _detallesOrdenCompra[i].PrecioUnitario / (double)_detallesOrdenCompra[i].MultiplicadorDePrecio);

            //CalcularTotalDetalle(tblDetalle.Rows[i + 1]);
        }

        #region Para borrar
        //for (int i = 0; i < 17; i++)
        //{
        //    tblDetalle.Rows[i - 0 + 1].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 0 + 1].BorderWidth = new Unit(2);
        //    tblDetalle.Rows[i - 0 + 1].Cells[0].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 0 + 1].Cells[0].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 0 + 1].Cells[1].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 0 + 1].Cells[1].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 0 + 1].Cells[2].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 0 + 1].Cells[2].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 0 + 1].Cells[3].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 0 + 1].Cells[3].BorderStyle = BorderStyle.Groove;

        //    ((Label)tblDetalle.Rows[i - 0 + 1].Cells[0].Controls[0]).Text = _detallesOrdenCompra[i].Cantidad.ToString();
        //    ((Label)tblDetalle.Rows[i - 0 + 1].Cells[1].Controls[0]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(artPro => artPro.CodigoArticulo + " -").SingleOrDefault();
        //    ((Label)tblDetalle.Rows[i - 0 + 1].Cells[1].Controls[2]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(art => art.Descripcion).Single();
        //    ((Label)tblDetalle.Rows[i - 0 + 1].Cells[1].Controls[2]).Font.Size = new FontUnit(8);
        //    ((Label)tblDetalle.Rows[i - 0 + 1].Cells[2].Controls[0]).Text = string.Format("{0:n2}", _detallesOrdenCompra[i].PrecioUnitario);
        //    ((Label)tblDetalle.Rows[i - 0 + 1].Cells[3].Controls[0]).Text = string.Format("{0:n2}", (decimal)_detallesOrdenCompra[i].Cantidad * _detallesOrdenCompra[i].PrecioUnitario);

        //    //CalcularTotalDetalle(tblDetalle.Rows[i + 1]);
        //}

        //for (int i = 17; i < 34; i++)
        //{
        //    tblDetalle.Rows[i - 17 + 1].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 17 + 1].BorderWidth = new Unit(2);
        //    tblDetalle.Rows[i - 17 + 1].Cells[0].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 17 + 1].Cells[0].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 17 + 1].Cells[1].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 17 + 1].Cells[1].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 17 + 1].Cells[2].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 17 + 1].Cells[2].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 17 + 1].Cells[3].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 17 + 1].Cells[3].BorderStyle = BorderStyle.Groove;

        //    ((Label)tblDetalle.Rows[i - 17 + 1].Cells[0].Controls[0]).Text = _detallesOrdenCompra[i].Cantidad.ToString();
        //    ((Label)tblDetalle.Rows[i - 17 + 1].Cells[1].Controls[0]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(artPro => artPro.CodigoArticulo + " -").SingleOrDefault();
        //    ((Label)tblDetalle.Rows[i - 17 + 1].Cells[1].Controls[2]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(art => art.Descripcion).Single();
        //    ((Label)tblDetalle.Rows[i - 17 + 1].Cells[1].Controls[2]).Font.Size = new FontUnit(8);
        //    ((Label)tblDetalle.Rows[i - 17 + 1].Cells[2].Controls[0]).Text = string.Format("{0:n2}", _detallesOrdenCompra[i].PrecioUnitario);
        //    ((Label)tblDetalle.Rows[i - 17 + 1].Cells[3].Controls[0]).Text = string.Format("{0:n2}", (decimal)_detallesOrdenCompra[i].Cantidad * _detallesOrdenCompra[i].PrecioUnitario);

        //    //CalcularTotalDetalle(tblDetalle.Rows[i + 1]);
        //}

        //for (int i = 34; i < 51; i++)
        //{
        //    tblDetalle.Rows[i - 34 + 1].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 34 + 1].BorderWidth = new Unit(2);
        //    tblDetalle.Rows[i - 34 + 1].Cells[0].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 34 + 1].Cells[0].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 34 + 1].Cells[1].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 34 + 1].Cells[1].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 34 + 1].Cells[2].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 34 + 1].Cells[2].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 34 + 1].Cells[3].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 34 + 1].Cells[3].BorderStyle = BorderStyle.Groove;

        //    ((Label)tblDetalle.Rows[i - 34 + 1].Cells[0].Controls[0]).Text = _detallesOrdenCompra[i].Cantidad.ToString();
        //    ((Label)tblDetalle.Rows[i - 34 + 1].Cells[1].Controls[0]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(artPro => artPro.CodigoArticulo + " -").SingleOrDefault();
        //    ((Label)tblDetalle.Rows[i - 34 + 1].Cells[1].Controls[2]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(art => art.Descripcion).Single();
        //    ((Label)tblDetalle.Rows[i - 34 + 1].Cells[1].Controls[2]).Font.Size = new FontUnit(8);
        //    ((Label)tblDetalle.Rows[i - 34 + 1].Cells[2].Controls[0]).Text = string.Format("{0:n2}", _detallesOrdenCompra[i].PrecioUnitario);
        //    ((Label)tblDetalle.Rows[i - 34 + 1].Cells[3].Controls[0]).Text = string.Format("{0:n2}", (decimal)_detallesOrdenCompra[i].Cantidad * _detallesOrdenCompra[i].PrecioUnitario);

        //    //CalcularTotalDetalle(tblDetalle.Rows[i + 1]);
        //}

        //for (int i = 51; i < 68; i++)
        //{
        //    tblDetalle.Rows[i - 51 + 1].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 51 + 1].BorderWidth = new Unit(2);
        //    tblDetalle.Rows[i - 51 + 1].Cells[0].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 51 + 1].Cells[0].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 51 + 1].Cells[1].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 51 + 1].Cells[1].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 51 + 1].Cells[2].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 51 + 1].Cells[2].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 51 + 1].Cells[3].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 51 + 1].Cells[3].BorderStyle = BorderStyle.Groove;

        //    ((Label)tblDetalle.Rows[i - 51 + 1].Cells[0].Controls[0]).Text = _detallesOrdenCompra[i].Cantidad.ToString();
        //    ((Label)tblDetalle.Rows[i - 51 + 1].Cells[1].Controls[0]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(artPro => artPro.CodigoArticulo + " -").SingleOrDefault();
        //    ((Label)tblDetalle.Rows[i - 51 + 1].Cells[1].Controls[2]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(art => art.Descripcion).Single();
        //    ((Label)tblDetalle.Rows[i - 51 + 1].Cells[1].Controls[2]).Font.Size = new FontUnit(8);
        //    ((Label)tblDetalle.Rows[i - 51 + 1].Cells[2].Controls[0]).Text = string.Format("{0:n2}", _detallesOrdenCompra[i].PrecioUnitario);
        //    ((Label)tblDetalle.Rows[i - 51 + 1].Cells[3].Controls[0]).Text = string.Format("{0:n2}", (decimal)_detallesOrdenCompra[i].Cantidad * _detallesOrdenCompra[i].PrecioUnitario);

        //    //CalcularTotalDetalle(tblDetalle.Rows[i + 1]);
        //}

        //for (int i = 68; i < 85; i++)
        //{
        //    tblDetalle.Rows[i - 68 + 1].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 68 + 1].BorderWidth = new Unit(2);
        //    tblDetalle.Rows[i - 68 + 1].Cells[0].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 68 + 1].Cells[0].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 68 + 1].Cells[1].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 68 + 1].Cells[1].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 68 + 1].Cells[2].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 68 + 1].Cells[2].BorderStyle = BorderStyle.Groove;
        //    tblDetalle.Rows[i - 68 + 1].Cells[3].BorderWidth = new Unit(1);
        //    tblDetalle.Rows[i - 68 + 1].Cells[3].BorderStyle = BorderStyle.Groove;

        //    ((Label)tblDetalle.Rows[i - 68 + 1].Cells[0].Controls[0]).Text = _detallesOrdenCompra[i].Cantidad.ToString();
        //    ((Label)tblDetalle.Rows[i - 68 + 1].Cells[1].Controls[0]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(artPro => artPro.CodigoArticulo + " -").SingleOrDefault();
        //    ((Label)tblDetalle.Rows[i - 68 + 1].Cells[1].Controls[2]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(art => art.Descripcion).Single();
        //    ((Label)tblDetalle.Rows[i - 68 + 1].Cells[1].Controls[2]).Font.Size = new FontUnit(8);
        //    ((Label)tblDetalle.Rows[i - 68 + 1].Cells[2].Controls[0]).Text = string.Format("{0:n2}", _detallesOrdenCompra[i].PrecioUnitario);
        //    ((Label)tblDetalle.Rows[i - 68 + 1].Cells[3].Controls[0]).Text = string.Format("{0:n2}", (decimal)_detallesOrdenCompra[i].Cantidad * _detallesOrdenCompra[i].PrecioUnitario);

        //    //CalcularTotalDetalle(tblDetalle.Rows[i + 1]);
        //}

        //for (int i = 85; i < 87; i++)
        //{
        //    //tblDetalle.Rows[i - 85 + 1].BorderStyle = BorderStyle.Groove;
        //    //tblDetalle.Rows[i - 85 + 1].BorderWidth = new Unit(2);
        //    //tblDetalle.Rows[i - 85 + 1].Cells[0].BorderWidth = new Unit(1);
        //    //tblDetalle.Rows[i - 85 + 1].Cells[0].BorderStyle = BorderStyle.Groove;
        //    //tblDetalle.Rows[i - 85 + 1].Cells[1].BorderWidth = new Unit(1);
        //    //tblDetalle.Rows[i - 85 + 1].Cells[1].BorderStyle = BorderStyle.Groove;
        //    //tblDetalle.Rows[i - 85 + 1].Cells[2].BorderWidth = new Unit(1);
        //    //tblDetalle.Rows[i - 85 + 1].Cells[2].BorderStyle = BorderStyle.Groove;
        //    //tblDetalle.Rows[i - 85 + 1].Cells[3].BorderWidth = new Unit(1);
        //    //tblDetalle.Rows[i - 85 + 1].Cells[3].BorderStyle = BorderStyle.Groove;

        //    ((Label)tblDetalle.Rows[i - 85 + 1].Cells[0].Controls[0]).Text = _detallesOrdenCompra[i].Cantidad.ToString();
        //    ((Label)tblDetalle.Rows[i - 85 + 1].Cells[1].Controls[0]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(artPro => artPro.CodigoArticulo + " -").SingleOrDefault();
        //    ((Label)tblDetalle.Rows[i - 85 + 1].Cells[1].Controls[2]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(art => art.Descripcion).Single();
        //    ((Label)tblDetalle.Rows[i - 85 + 1].Cells[1].Controls[2]).Font.Size = new FontUnit(8);
        //    ((Label)tblDetalle.Rows[i - 85 + 1].Cells[2].Controls[0]).Text = string.Format("{0:n2}", _detallesOrdenCompra[i].PrecioUnitario);
        //    ((Label)tblDetalle.Rows[i - 85 + 1].Cells[3].Controls[0]).Text = string.Format("{0:n2}", (decimal)_detallesOrdenCompra[i].Cantidad * _detallesOrdenCompra[i].PrecioUnitario);

        //    //CalcularTotalDetalle(tblDetalle.Rows[i + 1]);
        //}
        #endregion

        lblImpuesto.Text = MetodosImpuesto.ObtenerTodos(conZupla).Where(imp => imp.Vigencia <= _ordenCompra.Fecha).OrderByDescending(imp => imp.Vigencia).Select(imp => imp.Valor.ToString()).First();

        CalcularTotalOrden();
    }

    protected void btnBuscarOrden_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();

        DateTime _fecha;
        DateTime? _fechaConsulta;
        if (DateTime.TryParse(txtFecha.Text, out _fecha))
            _fechaConsulta = _fecha;
        else
            _fechaConsulta = (DateTime?)null;
        
        List<comOrdenCompra> _ordenes = MetodosOrdenCompra.BuscarAprobadasPorFechaNumeroProveedor(_fechaConsulta, txtNumeroOrdenCompra.Text, txtProveedor.Text, conZupla);

        DataTable dtOrdenesAbiertas = new DataTable();
        dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" },
                new DataColumn { ColumnName = "impresa" }
            });
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        foreach (comOrdenCompra _orden in _ordenes)
        {
            dtOrdenesAbiertas.Rows.Add(
                _orden.Id,
                _orden.Fecha.ToShortDateString(),
                _orden.NumeroOrdenCompra,
                _proveedores.Where(prov => prov.Id == _orden.IdProveedor).Select(prov => prov.NombreProveedor).Single(),
                _orden.Impresa);
        }
        grvOrdenes.DataSource = dtOrdenesAbiertas;
        grvOrdenes.DataBind();
    }

    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        //// valida si ya existe alguna orden con el número indicado
        if (!MetodosOrdenCompra.ExisteNumeroOrdenCompra(txtNumeroOrdenCompraImpreso.Text, conZupla))
        {
            comOrdenCompra _oc = MetodosOrdenCompra.Buscar(int.Parse(((LinkButton)grvOrdenes.Rows[grvOrdenes.SelectedIndex].Cells[0].Controls[1]).ToolTip), conZupla);
            _oc.NumeroOrdenCompra = txtNumeroOrdenCompraImpreso.Text;
            _oc.Impresa = true;
            _oc.Usuario = User.Identity.Name.Split('\\').ElementAt(1);
            MetodosOrdenCompra.Actualizar(_oc, conZupla);

            DataTable dtOrdenesAbiertas = new DataTable();
            dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" },
                new DataColumn { ColumnName = "impresa" }
            });
            List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
            foreach (comOrdenCompra _orden in MetodosOrdenCompra.BuscarOrdenesAprobadas(conZupla).OrderBy(oc => oc.Impresa).ThenBy(oc => oc.Fecha))
            {
                dtOrdenesAbiertas.Rows.Add(
                    _orden.Id,
                    _orden.Fecha.ToShortDateString(),
                    _orden.NumeroOrdenCompra,
                    _proveedores.Where(prov => prov.Id == _orden.IdProveedor).Select(prov => prov.NombreProveedor).Single(),
                    _orden.Impresa);
            }
            grvOrdenes.DataSource = dtOrdenesAbiertas;
            grvOrdenes.DataBind();
        }
        else
        {
            lblInfoNumeroOrdenCompra.Text = "Existe otra orden con el número indicado";
            lblInfoNumeroOrdenCompra.ForeColor = Color.Red;

            modNumeroOrdenCompra.Show();
        }
    }

    protected void grvOrdenes_RowCreated(object sender, GridViewRowEventArgs e)
    {
        
    }

    protected void grvOrdenes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        if (((Label)e.Row.Cells[3].Controls[1]).Text == "Si")
            e.Row.BackColor = Color.LightGreen;
        //else
        //{
        //    if(grvOrdenes.SelectedRow != e.Row)
        //        e.Row.BackColor = Color.Transparent;
        //}
    }
}