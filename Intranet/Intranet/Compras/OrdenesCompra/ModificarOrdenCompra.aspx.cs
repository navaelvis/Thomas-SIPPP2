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

public partial class Compras_OrdenesCompra_ModificarOrdenCompra : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Modificar Orden de Compra" });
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
            drpProveedor.DataSource = MetodosProveedor.ObtenerTodos(conZupla).OrderBy(pro => pro.RazonSocial).ToList();
            drpProveedor.DataTextField = "razonSocial";
            drpProveedor.DataValueField = "id";
            drpProveedor.DataBind();
            drpProveedor.Items.Insert(0, "");

            drpCondicionesPago.DataSource = MetodosCondicionPago.ObtenerTodos(conZupla);
            drpCondicionesPago.DataTextField = "codigoCondicionPago";
            drpCondicionesPago.DataValueField = "id";
            drpCondicionesPago.DataBind();
            drpCondicionesPago.Items.Insert(0, "");

            DataTable dtOrdenesAbiertas = new DataTable();
            dtOrdenesAbiertas.Columns.AddRange(new DataColumn[]
            {
                new DataColumn { ColumnName = "id" },
                new DataColumn { ColumnName = "fecha" },
                new DataColumn { ColumnName = "numeroOrdenCompra" },
                new DataColumn { ColumnName = "nombreProveedor" }
            });
            List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
            foreach (var _orden in MetodosOrdenCompra.BuscarOrdenesAbiertasSinAprobar(conZupla)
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

    protected void drpProveedor_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProveedor.SelectedIndex > 0)
        {
            comProveedor _proveedor = MetodosProveedor.Buscar(int.Parse(drpProveedor.SelectedValue), conZupla);
            lblRif.Text = _proveedor.Rif;
            lblDir.Text = _proveedor.Direccion;
        }
        else
        {
            lblRif.Text = "";
            lblDir.Text = "";
        }
    }

    protected void drpArticulo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (((DropDownList)sender).SelectedIndex > 0)
        {
            invArticulo _articulo = MetodosArticulo.Buscar(int.Parse(((DropDownList)sender).SelectedValue), conZupla);
            ((Label)((TableCell)((Control)sender).Parent).Controls[2]).Text = _articulo.Descripcion;
            ((TextBox)((TableRow)((TableCell)((Control)sender).Parent).Parent).Cells[2].Controls[0]).ToolTip = string.Format("{0:n2}", _articulo.MultiplicadorDePrecio);
        }
        else
        {
            TableRow _linea = (TableRow)((Control)((DropDownList)sender).Parent).Parent;
            ((TextBox)_linea.Cells[0].Controls[0]).Text = "";
            ((Label)_linea.Cells[1].Controls[2]).Text = "";
            ((TextBox)_linea.Cells[2].Controls[0]).Text = "";
            ((Label)_linea.Cells[3].Controls[0]).Text = "";
        }
        CalcularTotalDetalle((TableRow)((TableCell)((Control)sender).Parent).Parent);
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
            bool _excento = _articulos.Any(art => art.Id.ToString() == ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).SelectedValue) ?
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

        decimal.TryParse(((TextBox)pLinea.Cells[0].Controls[0]).Text, out _cantidad);
        decimal.TryParse(((TextBox)pLinea.Cells[2].Controls[0]).Text, out _precioUnitario);
        if(!decimal.TryParse(((TextBox)pLinea.Cells[2].Controls[0]).ToolTip, out _multiplicadorDePrecio))
            _multiplicadorDePrecio = 1;

        ((Label)pLinea.Cells[3].Controls[0]).Text =
            _cantidad > 0 && _precioUnitario > 0 && ((DropDownList)pLinea.Cells[1].Controls[0]).SelectedIndex > 0 ?
            string.Format("{0:n2}", _cantidad * _precioUnitario / _multiplicadorDePrecio) :
            "";
    }

    protected void txtCantidad_TextChanged(object sender, EventArgs e)
    {
        CalcularTotalDetalle((TableRow)((TableCell)((Control)sender).Parent).Parent);
        CalcularTotalOrden();
    }

    protected void txtPrecioUnitario_TextChanged(object sender, EventArgs e)
    {
        CalcularTotalDetalle((TableRow)((TableCell)((Control)sender).Parent).Parent);
        CalcularTotalOrden();
    }

    private void LimpiarFormulario()
    {
        drpProveedor.SelectedIndex = 0;
        lblRif.Text = "";
        lblGrupoProveedor.Text = "";
        lblGrupoProveedor.ToolTip = "";
        lblDir.Text = "";
        drpCondicionesPago.SelectedIndex = 0;
        btnGuardar.Enabled = true;
        lblInfo.Text = "";

        for (int i = 1; i < 18; i++)
        {
            ((TextBox)tblDetalle.Rows[i].Cells[0].Controls[0]).Text = "";
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).SelectedIndex = -1;
            ((Label)tblDetalle.Rows[i].Cells[1].Controls[2]).Text = "";
            ((TextBox)tblDetalle.Rows[i].Cells[2].Controls[0]).Text = "";
            ((Label)tblDetalle.Rows[i].Cells[3].Controls[0]).Text = "";
        }
        tblDetalle.Rows[18].Cells[3].Text = "";
        tblDetalle.Rows[19].Cells[3].Text = "";
        tblDetalle.Rows[20].Cells[3].Text = "";
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComOrdenCompra.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (grvOrdenes.SelectedIndex < 0)
        {
            lblInfo.Text = "Se debe seleccionar al menos una orden a modificar.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        comOrdenCompra _oc = MetodosOrdenCompra.Buscar(int.Parse(((LinkButton)grvOrdenes.Rows[grvOrdenes.SelectedIndex].Cells[0].Controls[1]).ToolTip), conZupla);
        _oc.IdCondicionPago = int.Parse(drpCondicionesPago.SelectedValue);
        _oc.Fecha = DateTime.Parse(btn.Text);
        _oc.IdProveedor = int.Parse(drpProveedor.SelectedValue);
        _oc.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

        if (MetodosOrdenCompra.Actualizar(_oc, conZupla))
        {
            MetodosOrdenCompraDetalle.BorrarPorIdOrdenCompra(_oc.Id, conZupla);
            for (int i = 1; i < 18; i++)
            {
                if (((Label)tblDetalle.Rows[i].Cells[3].Controls[0]).Text != "")
                {
                    comOrdenCompraDetalle _detalle = new comOrdenCompraDetalle
                    {
                        Cantidad = decimal.Parse(((TextBox)tblDetalle.Rows[i].Cells[0].Controls[0]).Text),
                        IdOrdenCompra = _oc.Id,
                        NumeroItem = i,
                        IdArticulo = int.Parse(((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).SelectedValue),
                        PrecioUnitario = double.Parse(((TextBox)tblDetalle.Rows[i].Cells[2].Controls[0]).Text),
                        MultiplicadorDePrecio = decimal.Parse(((TextBox)tblDetalle.Rows[i].Cells[2].Controls[0]).ToolTip)
                    };
                    MetodosOrdenCompraDetalle.Insertar(_detalle, conZupla);
                }
            }

            lblInfo.Text = "Registro actualizado con éxito.";
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }
        btnGuardar.Enabled = false;

        HacerFocoEnOrdenSeleccionada();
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
        string _idOrdenCompra = ((LinkButton)sender).ToolTip;

        comOrdenCompra _ordenCompra = MetodosOrdenCompra.Buscar(int.Parse(_idOrdenCompra), conZupla);
        List<comOrdenCompraDetalle> _detallesOrdenCompra = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_ordenCompra.Id, conZupla);

        drpProveedor.SelectedIndex = drpProveedor.Items.IndexOf(drpProveedor.Items.FindByValue(_ordenCompra.IdProveedor.ToString()));
        lblRif.Text = _proveedores.Where(prov => prov.Id == _ordenCompra.IdProveedor).Select(prov => prov.Rif).Single();
        lblGrupoProveedor.Text = _ordenCompra.IdGrupoProveedor.HasValue ? MetodosGrupoProveedor.Buscar(_ordenCompra.IdGrupoProveedor.Value, conZupla).CodigoGrupoProveedor.ToString() : "";
        lblGrupoProveedor.ToolTip = _ordenCompra.IdGrupoProveedor.HasValue ? MetodosGrupoProveedor.Buscar(_ordenCompra.IdGrupoProveedor.Value, conZupla).Id.ToString() : "";
        lblDir.Text = _proveedores.Where(prov => prov.Id == _ordenCompra.IdProveedor).Select(prov => prov.Direccion).Single();
        drpCondicionesPago.SelectedIndex = drpCondicionesPago.Items.IndexOf(
            drpCondicionesPago.Items.FindByValue(_ordenCompra.IdCondicionPago.ToString()));

        CargarDatos(_detallesOrdenCompra);
    }

    private void CargarDatos(List<comOrdenCompraDetalle> _detallesOrdenCompra)
    {
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla);//.Where(tip => tip.IdGrupoProveedor.Value.ToString() == lblGrupoProveedor.ToolTip).ToList();

        if (lblGrupoProveedor.Text != "")
        {
            _tiposProveedor = _tiposProveedor.Where(tip => tip.IdGrupoProveedor.ToString() == lblGrupoProveedor.ToolTip).ToList();
            _articulos = _articulos.Where(art => _tiposProveedor.Any(tip => tip.Id == art.IdTipoProveedor)).OrderBy(art => art.CodigoArticulo).ToList();
        }

        for (int i = 0; i < _detallesOrdenCompra.Count; i++)
        {
            ((TextBox)tblDetalle.Rows[i + 1].Cells[0].Controls[0]).Text = _detallesOrdenCompra[i].Cantidad.ToString();
            ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).DataSource = _articulos;
            ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).DataTextField = "codigoArticulo";
            ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).DataValueField = "id";
            ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).DataBind();
            ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Items.Insert(0, "");
            ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).SelectedIndex = ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Items.IndexOf(
                ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Items.FindByValue(_detallesOrdenCompra[i].IdArticulo.ToString()));
            //((Label)tblDetalle.Rows[i + 1].Cells[1].Controls[2]).Text = MetodosArticulo.Buscar(int.Parse(((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).SelectedValue), conZupla).Descripcion;
            ((Label)tblDetalle.Rows[i + 1].Cells[1].Controls[2]).Text = _articulos.Where(art => art.Id == int.Parse(((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).SelectedValue)).First().Descripcion;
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
            ((TextBox)tblDetalle.Rows[i + 1].Cells[2].Controls[0]).Text = _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').Length > 1 &&
                _detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').ElementAt(1).Length > 2 ?
                string.Format("{0:n" + (_detallesOrdenCompra[i].PrecioUnitario.ToString().Split(',').ElementAt(1).Length - _cerosAlFinal).ToString() + "}", _detallesOrdenCompra[i].PrecioUnitario) :
                string.Format("{0:n2}", _detallesOrdenCompra[i].PrecioUnitario);
            ((TextBox)tblDetalle.Rows[i + 1].Cells[2].Controls[0]).ToolTip = string.Format("{0:n2}", _articulos.Where(art => art.Id == int.Parse(((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).SelectedValue)).First().MultiplicadorDePrecio);

            CalcularTotalDetalle(tblDetalle.Rows[i + 1]);
        }
        for (int i = _detallesOrdenCompra.Count; i < 17; i++)
        {
            ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).DataSource = _articulos;
            ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).DataTextField = "codigoArticulo";
            ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).DataValueField = "id";
            ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).DataBind();
            ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Items.Insert(0, "");
            //((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).SelectedIndex = ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Items.IndexOf(
              //  ((DropDownList)tblDetalle.Rows[i + 1].Cells[1].Controls[0]).Items.FindByValue(_detallesOrdenCompra[i].IdArticulo.ToString()));
        }

        CalcularTotalOrden();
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
            _ordenes = MetodosOrdenCompra.BuscarOrdenesAbiertasSinAprobar(conZupla);
        else
            _ordenes = MetodosOrdenCompra.BuscarOrdenesAbiertasSinAprobarPorFechaNumeroProveedor(_fechaConsulta, txtNumeroOrdenCompra.Text, txtProveedor.Text, conZupla);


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

    protected void btn_Click(object sender, EventArgs e)
    {
        decimal _totalOrden = 0;
        for (int i = 0; i < tblItems.Rows.Count; i++)
        {
            decimal _cantidad = 0;
            decimal _precioUnit = 0;

            if (decimal.TryParse(((TextBox)tblItems.Rows[i].Cells[0].Controls[0]).Text, out _cantidad) &&
                decimal.TryParse(((TextBox)tblItems.Rows[i].Cells[2].Controls[0]).Text, out _precioUnit))
            {
                ((TextBox)tblItems.Rows[i].Cells[3].Controls[0]).Text = string.Format("{0:n2}", _cantidad * _precioUnit);

                _totalOrden += _cantidad * _precioUnit;
            }
        }

        ((TextBox)tblItems.Rows[tblItems.Rows.Count - 1].Cells[3].Controls[0]).Text = string.Format("{0:n2}", _totalOrden);
    }

    protected void btn2_Click(object sender, EventArgs e)
    {
        foreach (TableRow _linea in tblItems.Rows)
        {
            if (((TextBox)_linea.Cells[0].Controls[0]).Text != "")
            {
                comOrdenCompraDetalle _detalle = new comOrdenCompraDetalle
                {
                    IdOrdenCompra = 24,
                    NumeroItem = int.Parse(((TextBox)_linea.Cells[0].Controls[0]).ToolTip),
                    PrecioUnitario = double.Parse(((TextBox)_linea.Cells[2].Controls[0]).Text),
                    Cantidad = decimal.Parse(((TextBox)_linea.Cells[0].Controls[0]).Text),
                    CantidadRecibida = 0,
                    IdArticulo = int.Parse(((DropDownList)_linea.Cells[1].Controls[0]).SelectedItem.Value)
                };

                MetodosOrdenCompraDetalle.Actualizar(_detalle, conZupla, false);
            }
        }
    }
}