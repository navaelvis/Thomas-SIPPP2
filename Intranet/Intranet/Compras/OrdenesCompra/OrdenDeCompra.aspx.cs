using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Inventario;
using Dominio.Compras;
using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_OrdenesCompra_OrdenDeCompra : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable _dt = new DataTable();
    public static string _idGrupoDeProveedor = "";

    protected void Page_Load(object sender, EventArgs e)
    {

        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("articulo"),
            new DataColumn("cantidad"),
            new DataColumn("precio"),
            new DataColumn("precioTotal")
        });

        if (!IsPostBack)
        {
            drpGrupoDeProveedor.DataSource = MetodosGrupoProveedor.ObtenerTodos(conZupla);
            drpGrupoDeProveedor.DataTextField = "codigoGrupoProveedor";
            drpGrupoDeProveedor.DataValueField = "id";
            drpGrupoDeProveedor.DataBind();
            drpGrupoDeProveedor.Items.Insert(0, "Seleccione...");

            _dt.Rows.Add("", "", "", "");
            grvDetalle.DataSource = _dt;
            grvDetalle.DataBind();

            lblIVA.Text = MetodosImpuesto.ObtenerTodos(conZupla).Where(imp => imp.Vigencia <= DateTime.Now).OrderByDescending(imp => imp.Vigencia).Select(imp => imp.Valor.ToString()).First();

            drpSolicitante.DataSource = MetodosUsuario.ObtenerTodos(conZupla);
            drpSolicitante.DataTextField = "username";
            drpSolicitante.DataValueField = "username";
            drpSolicitante.DataBind();
            drpSolicitante.Items.Insert(0, "Seleccione...");
        }
    }

    [ScriptMethod()]
    [WebMethod]
    public static List<string> BuscarCoincidenciaDeProveedor(string prefixText, int count)
    {
        Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
        List<string> _resultado = new List<string>();

        List<comProveedor> _proveedores = MetodosProveedor.BuscarCoincidenciasPorNombre(prefixText, conZupla);

        _resultado.AddRange(_proveedores.Select(prov => prov.RazonSocial));

        return _resultado;
    }

    [ScriptMethod()]
    [WebMethod]
    public static List<string> BuscarCoincidenciaDeArticulo(string prefixText, int count)
    {
        Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
        List<string> _resultado = new List<string>();

        List<invArticulo> _articulos = MetodosArticulo.BuscarPorCoincidencia(prefixText, conZupla);
        if (_idGrupoDeProveedor != "")
        {
            List<comProveedorTipoProveedor> _gruposProveedor = MetodosProveedorTipoProveedor.BuscarPorIdProveedor(int.Parse(_idGrupoDeProveedor), conZupla);
            List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla).Where(tip => _gruposProveedor.Select(gru => gru.IdGrupoProveedor).Contains(tip.IdGrupoProveedor.Value)).ToList();

            _articulos = _articulos.Where(art => art.IdTipoProveedor.HasValue &&
                                                 _tiposProveedor.Where(gru => gru.IdGrupoProveedor.HasValue && gru.IdGrupoProveedor.Value.ToString() == _idGrupoDeProveedor).Select(tip => tip.Id).Contains(art.IdTipoProveedor.Value))
                                   .ToList();
        }

        _resultado.AddRange(_articulos.Select(art => art.CodigoArticulo));

        return _resultado;
    }

    protected void txtRazonSocial_TextChanged(object sender, EventArgs e)
    {
        foreach (ListItem _item in drpGrupoDeProveedor.Items)
            _item.Enabled = true;

        comProveedor _proveedor = MetodosProveedor.BuscarPorNombre(txtRazonSocial.ToolTip, conZupla);

        if (_proveedor != null)
        {
            txtRIF.Text = _proveedor.Rif;

            foreach (comProveedorTipoProveedor _grupo in MetodosProveedorTipoProveedor.BuscarPorIdProveedor(_proveedor.Id, conZupla))
            {
                foreach (ListItem _item in drpGrupoDeProveedor.Items)
                {
                    if (_item.Value == _grupo.IdGrupoProveedor.ToString())
                        _item.Enabled = false;
                }
            }
        }
    }

    protected void btnAgregarDetalle_Click(object sender, EventArgs e)
    {
        _dt.Rows.Clear();

        foreach (GridViewRow _linea in grvDetalle.Rows)
        {
            _dt.Rows.Add(
                ((TextBox)_linea.Cells[0].Controls[1]).Text,
                ((TextBox)_linea.Cells[1].Controls[1]).Text,
                ((TextBox)_linea.Cells[2].Controls[1]).Text,
                ((TextBox)_linea.Cells[3].Controls[1]).Text
                );
        }
        _dt.Rows.Add("", "", "", "");

        grvDetalle.DataSource = _dt;
        grvDetalle.DataBind();
    }

    protected void txtArticulo_TextChanged(object sender, EventArgs e)
    {
        EstablecerFocoEnSiguienteColumna(sender);
    }

    private void EstablecerFocoEnSiguienteColumna(object sender)
    {
        GridViewRow _linea = (GridViewRow)((TextBox)sender).Parent.Parent;
        if (((TextBox)sender).ID == "txtArticulo")
            _linea.Cells[1].Controls[1].Focus();
        else if (((TextBox)sender).ID == "txtCantidad")
            _linea.Cells[2].Controls[1].Focus();
        else if (((TextBox)sender).ID == "txtPrecio")
            _linea.Cells[3].Controls[1].Focus();

        CalcularPrecioTotal(_linea);
        CalcularTotalOrden();
    }

    protected void txtPrecio_TextChanged(object sender, EventArgs e)
    {
        ((TextBox)sender).Text = string.Format("{0:n2}", Math.Round(decimal.Parse(((TextBox)sender).Text), 2));

        EstablecerFocoEnSiguienteColumna(sender);
    }

    protected void txtCantidad_TextChanged(object sender, EventArgs e)
    {
        EstablecerFocoEnSiguienteColumna(sender);
    }

    private void CalcularPrecioTotal(GridViewRow pLinea)
    {
        if (((TextBox)pLinea.Cells[1].Controls[1]).Text != "" &&
            ((TextBox)pLinea.Cells[2].Controls[1]).Text != "")
        {
            decimal _cantidad = decimal.Parse(((TextBox)pLinea.Cells[1].Controls[1]).Text);
            decimal _precio = decimal.Parse(((TextBox)pLinea.Cells[2].Controls[1]).Text);

            ((TextBox)pLinea.Cells[3].Controls[1]).Text = string.Format("{0:n2}", Math.Round(_cantidad * _precio, 2));
        }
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

        lblSubTotal.Text = _subTotal > 0 ? string.Format("{0:c}", _subTotal) : "";
        lblIVAMonto.Text = _subTotalParaIVA > 0 ? string.Format("{0:c}", _subTotalParaIVA * (_impuesto / (decimal)100)) : "";
        lblTotal.Text = _subTotal > 0 ? string.Format("{0:c}", _subTotal + (_subTotalParaIVA * (_impuesto / (decimal)100))) : "";
    }

    protected void drpGrupoDeProveedor_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(drpGrupoDeProveedor.SelectedIndex > 0)
            _idGrupoDeProveedor = drpGrupoDeProveedor.SelectedValue;
        else
            _idGrupoDeProveedor = "";
    }

    protected void lnkNombreProveedor_Click(object sender, EventArgs e)
    {
        LimpiarControles();

        txtRazonSocial.Visible = true;
        lnkNombreProveedor.Visible = false;
    }

    private void LimpiarControles()
    {

    }
}