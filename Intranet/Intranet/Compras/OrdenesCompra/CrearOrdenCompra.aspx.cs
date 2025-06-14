using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Inventario;
using Dominio.Compras;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Compras_OrdenesCompra_CrearOrdenCompra : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Crear Orden de Compra" });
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
            lblDia.Text = hoy.Day.ToString();
            lblMes.Text = hoy.ToString("MMMM");
            lblMes.ToolTip = hoy.Month.ToString();
            lblAno.Text = hoy.Year.ToString();

            drpProveedor.DataSource = MetodosProveedor.ObtenerActivos(conZupla).Where(pro => pro.RazonSocial != "").OrderBy(pro => pro.RazonSocial).ToList(); ; ;
            drpProveedor.DataTextField = "razonSocial";
            drpProveedor.DataValueField = "id";
            drpProveedor.DataBind();
            drpProveedor.Items.Insert(0, "");

            drpCondicionesPago.DataSource = MetodosCondicionPago.ObtenerTodos(conZupla);
            drpCondicionesPago.DataTextField = "codigoCondicionPago";
            drpCondicionesPago.DataValueField = "id";
            drpCondicionesPago.DataBind();
            drpCondicionesPago.Items.Insert(0, "");

            drpSolicitantes.DataSource = MetodosUsuario.ObtenerTodos(conZupla).OrderBy(usr => usr.Nombre);
            drpSolicitantes.DataTextField = "nombre";
            drpSolicitantes.DataValueField = "userName";
            drpSolicitantes.DataBind();
            drpSolicitantes.Items.Insert(0, "");

            List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla).OrderBy(art => art.CodigoArticulo).ToList(); ;
            for (int i = 1; i < 18; i++)
            {
                ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).DataSource = _articulos;
                ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).DataTextField = "codigoArticulo";
                ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).DataValueField = "id";
                ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).DataBind();
                ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).Items.Insert(0, "");
            }
        }

        lblImpuesto.Text = MetodosImpuesto.ObtenerTodos(conZupla).Where(imp => imp.Vigencia <= DateTime.Now).OrderByDescending(imp => imp.Vigencia).Select(imp => imp.Valor.ToString()).First();
    }

    protected void drpProveedor_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProveedor.SelectedIndex <= 0)
        {
            LimpiarFormulario();
            return;
        }

        comProveedor _proveedor = MetodosProveedor.Buscar(int.Parse(drpProveedor.SelectedValue), conZupla);
        lblRif.Text = _proveedor.Rif;
        lblDir.Text = _proveedor.Direccion;

        List<comProveedorTipoProveedor> _gruposProveedor = MetodosProveedorTipoProveedor.BuscarPorIdProveedor(_proveedor.Id, conZupla);
        List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla).Where(tip => _gruposProveedor.Select(gru => gru.IdGrupoProveedor).Contains(tip.IdGrupoProveedor.Value)).ToList();
        drpGrupoProveedor.DataSource = MetodosGrupoProveedor.ObtenerTodos(conZupla).Where(tip => _gruposProveedor.Select(tips => tips.IdGrupoProveedor).Contains(tip.Id)).ToList();
        drpGrupoProveedor.DataTextField = "codigoGrupoProveedor";
        drpGrupoProveedor.DataValueField = "id";
        drpGrupoProveedor.DataBind();
        drpGrupoProveedor.Items.Insert(0, "");

        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla).OrderBy(art => art.CodigoArticulo).ToList();
        for (int i = 1; i < 18; i++)
        {
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).DataSource = drpGrupoProveedor.SelectedIndex > 0 ?
                                                                                 _articulos.Where(art => art.IdTipoProveedor.HasValue && _tiposProveedor.Select(tip => tip.Id).Contains(art.IdTipoProveedor.Value)).ToList() :
                                                                                 _articulos;
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).DataTextField = "codigoArticulo";
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).DataValueField = "id";
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).DataBind();
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).Items.Insert(0, "");
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).SelectedIndex = 0;
        }
    }

    protected void drpArticulo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (((DropDownList)sender).SelectedIndex > 0)
        {
            TableRow tr = (TableRow)((TableCell)((Control)sender).Parent).Parent;
            invArticulo _articulo = MetodosArticulo.Buscar(int.Parse(((DropDownList)sender).SelectedValue), conZupla);
            ((Label)((TableCell)((Control)sender).Parent).Controls[2]).Text = _articulo.Descripcion;
            //((DropDownList)tr.Cells[1].Controls[3]).SelectedIndex = ((DropDownList)tr.Cells[1].Controls[3]).Items.IndexOf(((DropDownList)tr.Cells[1].Controls[3]).Items.FindByValue(((DropDownList)sender).SelectedValue));
            ((TextBox)tr.Cells[2].Controls[0]).Text = _articulo.PrecioReferencia.HasValue ? _articulo.PrecioReferencia.Value.ToString() : "";
            ((TextBox)tr.Cells[2].Controls[0]).ToolTip = string.Format("{0:n2}", _articulo.MultiplicadorDePrecio);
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

        if (!decimal.TryParse(((TextBox)pLinea.Cells[0].Controls[0]).Text, out _cantidad) ||
            !decimal.TryParse(((TextBox)pLinea.Cells[2].Controls[0]).Text, out _precioUnitario) ||
            !(((DropDownList)pLinea.Cells[1].Controls[0]).SelectedIndex > 0))
            return;
        if (!decimal.TryParse(((TextBox)pLinea.Cells[2].Controls[0]).ToolTip, out _multiplicadorDePrecio))
            _multiplicadorDePrecio = 1;

        invArticulo _articulo = MetodosArticulo.Buscar(int.Parse(((DropDownList)pLinea.Cells[1].Controls[0]).SelectedValue), conZupla);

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
    
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        lblNumeroCompra.Text = "";
        drpProveedor.SelectedIndex = 0;
        lblRif.Text = "";
        lblDir.Text = "";
        drpCondicionesPago.SelectedIndex = -1;
        btnGuardar.Enabled = true;
        lblInfo.Text = "";

        LimpiarDetalle();
    }

    private void LimpiarDetalle()
    {
        for (int i = 1; i < 18; i++)
        {
            ((TextBox)tblDetalle.Rows[i].Cells[0].Controls[0]).Text = "";
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).SelectedIndex = -1;
            ((Label)tblDetalle.Rows[i].Cells[1].Controls[2]).Text = "";
            ((TextBox)tblDetalle.Rows[i].Cells[2].Controls[0]).Text = "";
            tblDetalle.Rows[i].Cells[3].Text = "";
        }
        tblDetalle.Rows[18].Cells[3].Text = "";
        tblDetalle.Rows[19].Cells[3].Text = "";
        tblDetalle.Rows[20].Cells[3].Text = "";
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        var x = decimal.Parse(((TextBox)tblDetalle.Rows[1].Cells[2].Controls[0]).ToolTip);
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComOrdenCompra.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        DateTime _hoy = DateTime.Now;
        comOrdenCompra _oc = new comOrdenCompra
        {
            CodigoOrdenCompra = _hoy.ToString("yyyyMMddHHmmss") + int.Parse(drpProveedor.SelectedValue),
            Fecha = new DateTime(
                int.Parse(lblAno.Text),
                int.Parse(lblMes.ToolTip),
                int.Parse(lblDia.Text)),
            //Fecha = new DateTime(2014, 9, 30),
            IdProveedor = int.Parse(drpProveedor.SelectedValue),
            IdGrupoProveedor = drpGrupoProveedor.SelectedIndex > 0 ? int.Parse(drpGrupoProveedor.SelectedValue) : (int?)null,
            IdCondicionPago = int.Parse(drpCondicionesPago.SelectedValue),
            Cerrada = false,
            Usuario = User.Identity.Name.Split('\\').ElementAt(1),
            Solictante = drpSolicitantes.SelectedValue
        };
        if (MetodosOrdenCompra.Insertar(_oc, conZupla))
        {
            int _idOrdenCompra = MetodosOrdenCompra.BuscarPorCodigoOrdenCompra(_oc.CodigoOrdenCompra, conZupla).Id;
            _oc.Id = _idOrdenCompra;
            //_oc.NumeroOrdenCompra = "00000".Substring(0, 5 - _idOrdenCompra.ToString().Length) + _idOrdenCompra.ToString();
            MetodosOrdenCompra.Actualizar(_oc, conZupla);
            for (int i = 1; i < 18; i++)
            {
                if (((Label)tblDetalle.Rows[i].Cells[3].Controls[0]).Text != "")
                {
                    comOrdenCompraDetalle _detalle = new comOrdenCompraDetalle
                    {
                        Cantidad = int.Parse(((TextBox)tblDetalle.Rows[i].Cells[0].Controls[0]).Text),
                        IdOrdenCompra = _idOrdenCompra,
                        NumeroItem = i,
                        IdArticulo = int.Parse(((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).SelectedValue),
                        PrecioUnitario = double.Parse(((TextBox)tblDetalle.Rows[i].Cells[2].Controls[0]).Text),
                        MultiplicadorDePrecio = decimal.Parse(((TextBox)tblDetalle.Rows[i].Cells[2].Controls[0]).ToolTip)
                    };
                    MetodosOrdenCompraDetalle.Insertar(_detalle, conZupla);
                }
            }

            lblInfo.Text = Recursos.ExitoGenerandoRegistro;
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }

        btnGuardar.Enabled = false;
    }

    protected void drpGrupoProveedor_SelectedIndexChanged(object sender, EventArgs e)
    {
        LimpiarDetalle();

        List<comProveedorTipoProveedor> _gruposProveedor = MetodosProveedorTipoProveedor.BuscarPorIdProveedor(int.Parse(drpProveedor.SelectedValue), conZupla);
        List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla).Where(tip => _gruposProveedor.Select(gru => gru.IdGrupoProveedor).Contains(tip.IdGrupoProveedor.Value)).ToList();
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla).OrderBy(art => art.CodigoArticulo).ToList();
        for (int i = 1; i < 18; i++)
        {
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).DataSource = drpGrupoProveedor.SelectedIndex > 0 ?
                                                                                 _articulos.Where(art => art.IdTipoProveedor.HasValue && _tiposProveedor.Where(gru => gru.IdGrupoProveedor.HasValue &&
                                                                                                                                                                      gru.IdGrupoProveedor.Value.ToString() == drpGrupoProveedor.SelectedValue)
                                                                                                                                                        .Select(tip => tip.Id).Contains(art.IdTipoProveedor.Value)).ToList() :
                                                                                 _articulos;
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).DataTextField = "codigoArticulo";
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).DataValueField = "id";
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).DataBind();
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).Items.Insert(0, "");
            ((DropDownList)tblDetalle.Rows[i].Cells[1].Controls[0]).SelectedIndex = 0;
        }
    }
}