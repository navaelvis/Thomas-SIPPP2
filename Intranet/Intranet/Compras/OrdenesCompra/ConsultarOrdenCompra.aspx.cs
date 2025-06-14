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

public partial class Compras_OrdenesCompra_ConsultarOrdenCompra : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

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
        else
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        DateTime hoy = DateTime.Now;
        lblDia.Text = hoy.Day.ToString();
        lblMes.Text = hoy.ToString("MMMM");
        lblMes.ToolTip = hoy.Month.ToString();
        lblAno.Text = hoy.Year.ToString();
        if (!Page.IsPostBack)
        {
            DataTable dtOrdenesAbiertas = new DataTable();
            dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" }
            });
            List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
            foreach (var _orden in MetodosOrdenCompra.ObtenerTodos(conZupla)
                .Select(ocs =>
                    new
                    {
                        Id = ocs.Id,
                        Fecha = ocs.Fecha,
                        NumeroOrdenCompra = ocs.NumeroOrdenCompra,
                        NombreProveedor = _proveedores.Where(prov => prov.Id == ocs.IdProveedor).Select(prov => prov.NombreProveedor).Single()
                    })
                .OrderBy(ocs => ocs.NombreProveedor))
            {
                dtOrdenesAbiertas.Rows.Add(
                    _orden.Id,
                    _orden.Fecha.ToShortDateString(),
                    _orden.NumeroOrdenCompra,
                    //_proveedores.Where(prov => prov.Id == _orden.IdProveedor).Select(prov => prov.NombreProveedor).Single()
                    _orden.NombreProveedor
                    );
            }
            grvOrdenes.DataSource = dtOrdenesAbiertas;
            grvOrdenes.DataBind();
        }
        lblImpuesto.Text = MetodosImpuesto.ObtenerTodos(conZupla).Where(imp => imp.Vigencia <= DateTime.Now).OrderByDescending(imp => imp.Vigencia).Select(imp => imp.Valor.ToString()).First();
    }

    private void LimpiarFormulario()
    {
        lblProveedor.Text = "";
        lblRif.Text = "";
        lblGrupoProveedor.Text = "";
        lblGrupoProveedor.ToolTip = "";
        lblDir.Text = "";
        lblCondicionesPago.Text = "";
        btnGuardar.Enabled = true;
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

    private void HacerFocoEnOrdenSeleccionada()
    {
        if (grvOrdenes.SelectedIndex > 0)
            grvOrdenes.SelectedRow.Focus();
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        foreach (GridViewRow fila in grvOrdenes.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).ToolTip == pId)
            {
                grvOrdenes.SelectedIndex = fila.RowIndex;
                grvOrdenes.SelectedRow.Focus();
            }
        }
    }

    protected void btnOrden_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
        MarcarLineaComoSeleccionada(((LinkButton)sender).ToolTip);

        HacerFocoEnOrdenSeleccionada();

        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        List<comCondicionPago> _condicionDePago = MetodosCondicionPago.ObtenerTodos(conZupla);
        string _idOrdenCompra = ((LinkButton)sender).ToolTip;

        comOrdenCompra _ordenCompra = MetodosOrdenCompra.Buscar(int.Parse(_idOrdenCompra), conZupla);
        List<comOrdenCompraDetalle> _detallesOrdenCompra = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla);
        //List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        //List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla);//.Where(tip => tip.IdGrupoProveedor.Value.ToString() == lblGrupoProveedor.ToolTip).ToList();
        ////lblDia.Text = _ordenCompra.Fecha.ToString("dd");
        ////lblMes.Text = _ordenCompra.Fecha.ToString("MMMM");
        ////lblAno.Text = _ordenCompra.Fecha.ToString("yyyy");
        lblProveedor.Text = _proveedores.Where(pro => pro.Id == _ordenCompra.IdProveedor).Select(pro => pro.NombreProveedor).First();
        lblRif.Text = _proveedores.Where(prov => prov.Id == _ordenCompra.IdProveedor).Select(prov => prov.Rif).Single();
        lblGrupoProveedor.Text = _ordenCompra.IdGrupoProveedor.HasValue ? MetodosGrupoProveedor.Buscar(_ordenCompra.IdGrupoProveedor.Value, conZupla).CodigoGrupoProveedor.ToString() : "";
        lblGrupoProveedor.ToolTip = _ordenCompra.IdGrupoProveedor.HasValue ? MetodosGrupoProveedor.Buscar(_ordenCompra.IdGrupoProveedor.Value, conZupla).Id.ToString() : "";
        lblDir.Text = _proveedores.Where(prov => prov.Id == _ordenCompra.IdProveedor).Select(prov => prov.Direccion).Single();
        lblCondicionesPago.Text = _condicionDePago.Where(con => con.Id == _ordenCompra.IdCondicionPago).Select(con => con.CodigoCondicionPago).First();

        //for (int i = 0; i < _detallesOrdenCompra.Count; i++)
        //{
        //    ((TextBox)tblDetalle.Rows[i + 1].Cells[0].Controls[0]).Text = _detallesOrdenCompra[i].Cantidad.ToString();
        //    ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).DataSource = lblGrupoProveedor.Text != "" ?
        //                                                                         _articulos.Where(art => art.IdTipoProveedor.HasValue && _tiposProveedor.Any(tip => tip.Id == art.IdTipoProveedor)).ToList() :
        //                                                                         _articulos;
        //    ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).DataTextField = "codigoArticulo";
        //    ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).DataValueField = "id";
        //    ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).DataBind();
        //    ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Items.Insert(0, "");
        //    ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).SelectedIndex = ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Items.IndexOf(
        //        ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Items.FindByValue(_detallesOrdenCompra[i].IdArticulo.ToString()));
        //    //((Label)tblDetalle.Rows[i + 1].Cells[1].Controls[2]).Text = MetodosArticulo.Buscar(int.Parse(((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).SelectedValue), conZupla).Descripcion;
        //    ((Label)tblDetalle.Rows[i + 1].Cells[1].Controls[2]).Text = _articulos.Where(art => art.Id == int.Parse(((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).SelectedValue)).First().Descripcion;
        //    //((TextBox)tblDetalle.Rows[i + 1].Cells[2].Controls[0]).Text = string.Format("{0:n6}", _detallesOrdenCompra[i].PrecioUnitario);
        //    int _cerosAlFinal = 0;
        //    for (int _lugarDecimal = _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').Length > 1 ? _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').ElementAt(1).Length : 0;
        //        _lugarDecimal > 0; _lugarDecimal--)
        //    {
        //        if (_detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').ElementAt(1)[_lugarDecimal - 1] == '0')
        //            _cerosAlFinal += 1;
        //        else
        //            break;
        //    }
        //    ((TextBox)tblDetalle.Rows[i + 1].Cells[2].Controls[0]).Text = _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').Length > 1 &&
        //        _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').ElementAt(1).Length > 2 ?
        //        string.Format("{0:n" + (_detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').ElementAt(1).Length - _cerosAlFinal).ToString() + "}", _detallesOrdenCompra[i].PrecioUnitario) :
        //        string.Format("{0:n2}", _detallesOrdenCompra[i].PrecioUnitario);
        //    ((TextBox)tblDetalle.Rows[i + 1].Cells[2].Controls[0]).ToolTip = string.Format("{0:n2}", _articulos.Where(art => art.Id == int.Parse(((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).SelectedValue)).First().MultiplicadorDePrecio);

        //    CalcularTotalDetalle(tblDetalle.Rows[i + 1]);
        //}
        //CalcularTotalOrden();

        CargarDatos(_detallesOrdenCompra);
    }

    private void CargarDatos(List<comOrdenCompraDetalle> _detallesOrdenCompra)
    {
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla);//.Where(tip => tip.IdGrupoProveedor.Value.ToString() == lblGrupoProveedor.ToolTip).ToList();

        for (int i = 0; i < _detallesOrdenCompra.Count; i++)
        {
            ((Label)tblDetalle.Rows[i + 1].Cells[0].Controls[0]).Text = _detallesOrdenCompra[i].Cantidad.ToString();
            ((Label)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(art => art.CodigoArticulo).First();
            ((Label)tblDetalle.Rows[i + 1].Cells[1].Controls[2]).Text = _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).Select(art => art.Descripcion).First(); ;
            //((TextBox)tblDetalle.Rows[i + 1].Cells[2].Controls[0]).Text = string.Format("{0:n6}", _detallesOrdenCompra[i].PrecioUnitario);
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
            ((Label)tblDetalle.Rows[i + 1].Cells[2].Controls[0]).ToolTip = string.Format("{0:n2}", _articulos.Where(art => art.Id == _detallesOrdenCompra[i].IdArticulo).First().MultiplicadorDePrecio);

            CalcularTotalDetalle(tblDetalle.Rows[i + 1]);
        }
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
                new DataColumn { ColumnName = "nombreProveedor" }
            });
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        foreach (comOrdenCompra _orden in _ordenes)
        {
            dtOrdenesAbiertas.Rows.Add(
                _orden.Id,
                _orden.Fecha.ToShortDateString(),
                _orden.NumeroOrdenCompra,
                _proveedores.Where(prov => prov.Id == _orden.IdProveedor).Select(prov => prov.NombreProveedor).Single());
        }
        grvOrdenes.DataSource = dtOrdenesAbiertas;
        grvOrdenes.DataBind();
    }
}