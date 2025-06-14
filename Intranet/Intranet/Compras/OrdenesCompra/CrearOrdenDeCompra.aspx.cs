using Aplicacion.Compras;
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
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;
using Transversal.Utilidades;

public partial class Compras_OrdenesCompra_CrearOrdenDeCompra : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable _dt = new DataTable();
    private static List<invArticulo> _articulos = new List<invArticulo>();
    public static List<invArticulo> Articulos
    {
        get { return _articulos; }
        set { _articulos = value; }
    }
    private static List<comProveedor> _proveedores = new List<comProveedor>();
    private static List<comContacto> _contactos = new List<comContacto>();
    public static List<comProveedor> Proveedores
    {
        get { return _proveedores; }
        set { _proveedores = value; }
    }
    private static int _idDeProveedor;
    public static int IdDeProveedor
    {
        get { return _idDeProveedor; }
        set { _idDeProveedor = value; }
    }

    private static string _idGrupoDeProveedor = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Crear Orden de Compra" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComOrdenCompra.Substring(0, 1) == "1")
            {
                ((Label)Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idArticulo"),
            new DataColumn("articulo"),
            new DataColumn("cantidad"),
            new DataColumn("precio"),
            new DataColumn("precioTotal"),
            new DataColumn("mutiplicadorDePrecio"),
            new DataColumn("id")
        });

        _proveedores = MetodosProveedor.ObtenerTodos(conZupla).Where(prov => prov.Activo).OrderBy(prov => prov.NombreProveedor).ToList();
        _contactos = MetodosContacto.ObtenerTodos(conZupla);
        _articulos = MetodosArticulo.ObtenerTodos(conZupla).Where(art => art.Activo).ToList();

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

            drpSolicitante.DataSource = MetodosUsuario.ObtenerTodos(conZupla).Where(usu => usu.Activo);
            drpSolicitante.DataTextField = "nombre";
            drpSolicitante.DataValueField = "username";
            drpSolicitante.DataBind();
            drpSolicitante.Items.Insert(0, "Seleccione...");
        }
    }

    [ScriptMethod()][WebMethod]
    public static List<string> BuscarCoincidenciaDeProveedor(string prefixText, int count)
    {
        Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
        List<string> _resultado = new List<string>();

        _resultado.AddRange(Proveedores.Where(prov => prov.NombreProveedor.ToLower().Contains(prefixText.ToLower())).Select(prov => prov.NombreProveedor));

        return _resultado;
    }

    [ScriptMethod()][WebMethod]
    public static List<string> BuscarCoincidenciaDeArticulo(string prefixText, int count)
    {
        Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
        List<string> _resultado = new List<string>();

        var x1 = Articulos.Where(art => art.CodigoArticulo.StartsWith("Caj")).ToList();

        List<invArticulo> _articulosTemporal = Articulos.Where(art => art.CodigoArticulo.ToLower().Contains(prefixText.ToLower()) ||
                                                                      art.CodigoArticulo.ToLower().StartsWith(prefixText.ToLower()) ||
                                                                      art.CodigoArticulo.ToLower().EndsWith(prefixText.ToLower()) ||
                                                                      art.Descripcion.ToLower().Contains(prefixText.ToLower()) ||
                                                                      art.Descripcion.ToLower().StartsWith(prefixText.ToLower()) ||
                                                                      art.Descripcion.ToLower().EndsWith(prefixText.ToLower())
                                                                      )
                                                        .ToList();
        if (_idGrupoDeProveedor != "")
        {
            List<comProveedorTipoProveedor> _gruposProveedor = MetodosProveedorTipoProveedor.BuscarPorIdProveedor(IdDeProveedor, conZupla);
            List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla).Where(tip => _gruposProveedor.Select(gru => gru.IdGrupoProveedor).Contains(tip.IdGrupoProveedor.Value)).ToList();

            _articulosTemporal = _articulosTemporal.Where(art => art.IdTipoProveedor.HasValue &&
                                                 _tiposProveedor.Where(gru => gru.IdGrupoProveedor.HasValue && gru.IdGrupoProveedor.Value.ToString() == _idGrupoDeProveedor).Select(tip => tip.Id).Contains(art.IdTipoProveedor.Value))
                                   .ToList();
        }

        _resultado.AddRange(_articulosTemporal.Select(art => art.Id + " || " + art.CodigoArticulo + " || " + art.Descripcion));

        return _resultado;
    }

    protected void txtRazonSocial_TextChanged(object sender, EventArgs e)
    {
        foreach (ListItem _item in drpGrupoDeProveedor.Items)
            _item.Enabled = true;

        comProveedor _proveedor = _proveedores.FirstOrDefault(prov => prov.NombreProveedor == txtRazonSocial.Text);

        if (_proveedor != null)
        {
            _idDeProveedor = _proveedor.Id;
            lnkNombreProveedor.ToolTip = _proveedor.Id.ToString();
            lnkNombreProveedor.Text = _proveedor.RazonSocial;
            txtRIF.Text = _proveedor.Rif;
            txtDireccion.Text = _proveedor.Direccion;
            txtPersonaDeContacto.Text = _contactos.Any(con => con.IdProveedor.ToString() == lnkNombreProveedor.ToolTip) ?
                _contactos.Where(con => con.IdProveedor.ToString() == lnkNombreProveedor.ToolTip).First().NombreContacto : "";
            txtTelefonoDeContacto.Text = _contactos.Any(con => con.IdProveedor.ToString() == txtRazonSocial.ToolTip) ?
                _contactos.Where(con => con.IdProveedor.ToString() == txtRazonSocial.ToolTip).First().Telefonos : _proveedor.Telefonos;


            foreach (comProveedorTipoProveedor _grupo in MetodosProveedorTipoProveedor.BuscarPorIdProveedor(_proveedor.Id, conZupla))
            {
                foreach (ListItem _item in drpGrupoDeProveedor.Items)
                {
                    if (drpGrupoDeProveedor.Items.IndexOf(_item) == 0)
                        continue;

                    if (_item.Value != _grupo.IdGrupoProveedor.ToString())
                        _item.Enabled = false;
                    else
                        _item.Enabled = true;
                }
            }

            lnkNombreProveedor.Visible = true;
            txtRazonSocial.Visible = false;
        }
        else
        {
            lnkNombreProveedor.Visible = false;
            txtRazonSocial.Visible = true;
        }
    }

    protected void btnAgregarDetalle_Click(object sender, EventArgs e)
    {
        _dt.Rows.Clear();

        foreach (GridViewRow _linea in grvDetalle.Rows)
        {
            _dt.Rows.Add(
                ((TextBox)_linea.Cells[0].Controls[1]).ToolTip,
                ((TextBox)_linea.Cells[0].Controls[1]).Text,
                ((TextBox)_linea.Cells[1].Controls[1]).Text,
                ((TextBox)_linea.Cells[2].Controls[1]).Text,
                ((TextBox)_linea.Cells[3].Controls[1]).Text,
                ((TextBox)_linea.Cells[2].Controls[1]).ToolTip
                );
        }
        _dt.Rows.Add("", "", "", "");

        grvDetalle.DataSource = _dt;
        grvDetalle.DataBind();

        grvDetalle.Rows[grvDetalle.Rows.Count - 1].Cells[0].Controls[1].Focus();
    }

    protected void txtArticulo_TextChanged(object sender, EventArgs e)
    {
        string[] _articulo = ((TextBox)sender).Text.Split(new string[] {" || "}, StringSplitOptions.None);
        if (_articulo.Count() > 0)
        {
            ((TextBox)sender).ToolTip = _articulo[0];
            ((TextBox)sender).Text = _articulo[1] + " || " + _articulo[2];
        }

        GridViewRow _linea = (GridViewRow)((Control)((TextBox)sender).Parent).Parent;
        ((TextBox)_linea.Cells[2].Controls[1]).Text = _articulos.Any(art => art.Id.ToString() == ((TextBox)sender).ToolTip) ?
            string.Format("{0:n2}", _articulos.Where(art => art.Id.ToString() == ((TextBox)sender).ToolTip).First().PrecioReferencia) : "";
        ((TextBox)_linea.Cells[2].Controls[1]).ToolTip = _articulos.Any(art => art.Id.ToString() == ((TextBox)sender).ToolTip) ?
            string.Format("{0:n2}", _articulos.Where(art => art.Id.ToString() == ((TextBox)sender).ToolTip).First().MultiplicadorDePrecio) : "";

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
            decimal _multiplicadorDePrecio = decimal.Parse(((TextBox)pLinea.Cells[2].Controls[1]).ToolTip);

            ((TextBox)pLinea.Cells[3].Controls[1]).Text = string.Format("{0:n2}", Math.Round(_cantidad * (_precio / _multiplicadorDePrecio), 2));
        }
    }

    private void CalcularTotalOrden()
    {
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla).Where(art => art.Activo).ToList();
        decimal _impuesto = MetodosImpuesto.ObtenerTodos(conZupla).Where(imp => imp.Vigencia <= DateTime.Now).OrderByDescending(imp => imp.Vigencia).Select(imp => imp.Valor).First();

        decimal _subTotal = 0;
        decimal _subTotalParaIVA = 0;
        foreach (GridViewRow _linea in grvDetalle.Rows)
        {
            decimal _totalLinea = 0;
            decimal.TryParse(((TextBox)_linea.Cells[3].Controls[1]).Text, out _totalLinea);
            bool _excento = _articulos.Any(art => art.Id.ToString() == ((TextBox)_linea.Cells[0].Controls[1]).ToolTip) ?
                _articulos.Where(art => art.Id.ToString() == ((TextBox)_linea.Cells[0].Controls[1]).ToolTip).First().Excento : false;

            _subTotal += _totalLinea;
            _subTotalParaIVA += _excento ? 0 : _totalLinea;
        }

        DateTime _hoy = DateTime.Now;
        lblSubTotal.Text = _subTotal > 0 ? string.Format("{0:c}", _subTotal) : "";
        lblIVAMonto.Text = _hoy >= new DateTime(2017, 09, 27) && _hoy <= new DateTime(2017, 12, 31) ?
            (_subTotalParaIVA > 0 ? string.Format("{0:c}", _subTotalParaIVA * ((_impuesto - (_subTotalParaIVA <= 2000000 ? 3 : 5)) / (decimal)100)) : "") :
            (_subTotalParaIVA > 0 ? string.Format("{0:c}", _subTotalParaIVA * (_impuesto / (decimal)100)) : "");
        lblTotal.Text = _hoy >= new DateTime(2017, 09, 27) && _hoy <= new DateTime(2017, 12, 31) ?
            (_subTotal > 0 ? string.Format("{0:c}", _subTotal + (_subTotalParaIVA * (_impuesto - (_subTotalParaIVA <= 2000000 ? 3 : 5)) / (decimal)100)) : "") :
            (_subTotal > 0 ? string.Format("{0:c}", _subTotal + (_subTotalParaIVA * _impuesto / (decimal)100)) : "");

        lblIVA.Text = _hoy >= new DateTime(2017, 09, 27) && _hoy <= new DateTime(2017, 12, 31) ? (_impuesto - (_subTotalParaIVA <= 2000000 ? 3 : 5)).ToString() : _impuesto.ToString();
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

        txtRazonSocial.Text = "";
        txtRazonSocial.Focus();
    }

    private void LimpiarControles()
    {
        lnkNumeroOC.ToolTip = "";
        lnkNumeroOC.Text = "";
        lnkNumeroOC.Visible = false;
        txtCriterioDeBusqueda.Text = "";
        txtCriterioDeBusqueda.Visible = true;
        lnkNombreProveedor.ToolTip = "";
        lnkNombreProveedor.Text = "";
        lnkNombreProveedor.Visible = false;
        txtRazonSocial.Text = "";
        txtRazonSocial.Visible = true;
        txtRIF.Text = "";
        txtDireccion.Text = "";
        txtPersonaDeContacto.Text = "";
        txtTelefonoDeContacto.Text = "";
        txtObservacion.Text = "";
        drpGrupoDeProveedor.SelectedIndex = 0;
        _dt.Rows.Clear();
        _dt.Rows.Add("");
        grvDetalle.DataSource = _dt;
        grvDetalle.DataBind();
        lblSubTotal.Text = "";
        lblIVAMonto.Text = "";
        lblTotal.Text = "";
        txtObservacion.Text = "";
        drpSolicitante.SelectedIndex = 0;
        lblInfo.Text = "";

        //// habilita para edición
        lnkNombreProveedor.Enabled = true;
        drpGrupoDeProveedor.Enabled = true;
        txtRIF.Enabled = true;
        grvDetalle.Enabled = true;
        btnAgregarDetalle.Enabled = true;
        txtObservacion.Enabled = true;
        drpSolicitante.Enabled = true;
        btnGuardarOC.Enabled = true;
    }

    protected void btnBuscarOC_Click(object sender, ImageClickEventArgs e)
    {
        //LimpiarControles();

        comOrdenCompra _oc = MetodosOrdenCompra.BuscarPorNumeroOrdenCompra(txtCriterioDeBusqueda.Text, conZupla);
        if (_oc != null)
        {
            //// cabecera
            lnkNombreProveedor.ToolTip = _proveedores.Where(prov => prov.Id == _oc.IdProveedor).First().Id.ToString();
            lnkNombreProveedor.Text = _proveedores.Where(prov => prov.Id == _oc.IdProveedor).First().RazonSocial;
            lnkNombreProveedor.Visible = true;
            txtRazonSocial.Visible = false;
            lnkNumeroOC.ToolTip = _oc.Id.ToString();
            lnkNumeroOC.Text = _oc.NumeroOrdenCompra;
            lnkNumeroOC.Visible = true;
            txtCriterioDeBusqueda.Visible = false;
            txtRIF.Text = _proveedores.Where(prov => prov.Id == _oc.IdProveedor).First().Rif;
            txtDireccion.Text = _proveedores.Where(prov => prov.Id == _oc.IdProveedor).First().Direccion;
            txtPersonaDeContacto.Text = _contactos.FirstOrDefault(con => con.IdProveedor == _oc.IdProveedor) != null ?
                _contactos.Where(con => con.IdProveedor == _oc.IdProveedor).First().NombreContacto : "";
            txtTelefonoDeContacto.Text = _contactos.FirstOrDefault(con => con.IdProveedor == _oc.IdProveedor) != null ?
                _contactos.Where(con => con.IdProveedor == _oc.IdProveedor).First().Telefonos : "";
            drpGrupoDeProveedor.SelectedIndex = drpGrupoDeProveedor.Items.IndexOf(drpGrupoDeProveedor.Items.FindByValue(_oc.IdGrupoProveedor.Value.ToString()));
            txtObservacion.Text = _oc.Observacion;
            drpSolicitante.SelectedIndex = drpSolicitante.Items.IndexOf(drpSolicitante.Items.FindByText(_oc.Solictante)) > 0 ?
                drpSolicitante.Items.IndexOf(drpSolicitante.Items.FindByText(_oc.Solictante)) :
                (drpSolicitante.Items.IndexOf(drpSolicitante.Items.FindByValue(_oc.Solictante)) > 0 ?
                drpSolicitante.Items.IndexOf(drpSolicitante.Items.FindByValue(_oc.Solictante)) : 0);
            radLstCompleta.SelectedIndex = _oc.Completa ? 0 : 1;
            btnGuardarOC.Enabled = !_oc.Aprobada;
            
            //// detalle
            _dt.Clear();
            foreach (comOrdenCompraDetalle _detalle in MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_oc.Id, conZupla))
            {
                _dt.Rows.Add(
                    _detalle.IdArticulo,
                    _articulos.Where(art => art.Id == _detalle.IdArticulo).Select(art => art.CodigoArticulo + " || " + art.Descripcion).Single(),
                    _detalle.Cantidad,
                    string.Format("{0:n}", _detalle.PrecioUnitario),
                    string.Format("{0:n}", (double)_detalle.Cantidad * (_detalle.PrecioUnitario / (double)_detalle.MultiplicadorDePrecio)),
                    _detalle.MultiplicadorDePrecio,
                    _detalle.Id
                    );
            }
            grvDetalle.DataSource = _dt;
            grvDetalle.DataBind();

            CalcularTotalOrden();

            //// si aprobada bloquea la edición
            if (_oc.Aprobada)
            {
                lnkNombreProveedor.Enabled = false;
                drpGrupoDeProveedor.Enabled = false;
                txtRIF.Enabled = false;
                txtDireccion.Enabled = false;
                txtPersonaDeContacto.Enabled = false;
                txtTelefonoDeContacto.Enabled = false;
                radLstCompleta.Enabled = false;
                grvDetalle.Enabled = false;
                btnAgregarDetalle.Enabled = false;
                txtObservacion.Enabled = false;
                drpSolicitante.Enabled = false;

            }
            //else
            //{
            //    lnkNombreProveedor.Enabled = true;
            //    drpGrupoDeProveedor.Enabled = true;
            //    txtRIF.Enabled = true;
            //    grvDetalle.Enabled = true;
            //    btnAgregarDetalle.Enabled = true;
            //    txtObservacion.Enabled = true;
            //    drpSolicitante.Enabled = true;
            //}
        }
    }

    protected void lnkNumeroOC_Click(object sender, EventArgs e)
    {
        LimpiarControles();
    }

    protected void btnGuardarOC_Click(object sender, EventArgs e)
    {
        if (!FormularioEsValido())
        {
            lblInfo.Text = Recursos.NoSePuedeGenerarOC;
            lblInfo.ForeColor = Color.Red;

            return;
        }

        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComOrdenCompra.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        int _correlativo = MetodosOrdenCompra.BuscarCorrelativoSiguiente(conZupla);
        DateTime _hoy = DateTime.Now;
        comOrdenCompra _oc = new comOrdenCompra
        {
            Id = lnkNumeroOC.ToolTip != "" ? int.Parse(lnkNumeroOC.ToolTip) : 0,
            CodigoOrdenCompra = _hoy.ToString("yyyyMMddHHmmss") + int.Parse(lnkNombreProveedor.ToolTip),
            Fecha = DateTime.Parse(_hoy.ToString("yyyy-MM-dd")),
            IdProveedor = int.Parse(lnkNombreProveedor.ToolTip),
            IdGrupoProveedor = int.Parse(drpGrupoDeProveedor.SelectedValue),
            IdCondicionPago = 1,
            Cerrada = false,
            Completa = radLstCompleta.SelectedIndex == 0,
            Usuario = User.Identity.Name.Split('\\').ElementAt(1),
            Observacion = txtObservacion.Text,
            Solictante = drpSolicitante.Text,
            NumeroOrdenCompra = lnkNumeroOC.Text != "" ? lnkNumeroOC.Text : _correlativo.ToString().PadLeft(6, '0'),
            Correlativo = _correlativo,
            FechaCreacion = DateTime.Now
        };

        List<comOrdenCompraDetalle> _detalles = new List<comOrdenCompraDetalle>();
        foreach (GridViewRow _linea in grvDetalle.Rows)
        {
            if (((TextBox)_linea.Cells[0].Controls[1]).Text != "")
            {
                comOrdenCompraDetalle _detalle = new comOrdenCompraDetalle
                {
                    NumeroItem = _linea.RowIndex + 1,
                    IdArticulo = int.Parse(((TextBox)_linea.Cells[0].Controls[1]).ToolTip),
                    CodigoArticulo = ((TextBox)_linea.Cells[0].Controls[1]).Text.Split(new string[] { " || " }, StringSplitOptions.None).ElementAt(1),
                    Cantidad = decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text),
                    PrecioUnitario = double.Parse(((TextBox)_linea.Cells[2].Controls[1]).Text),
                    MultiplicadorDePrecio = _articulos.Where(art => art.Id.ToString() == ((TextBox)_linea.Cells[0].Controls[1]).ToolTip).First().MultiplicadorDePrecio,
                    Usuario = _oc.Usuario
                };
                _detalles.Add(_detalle);
            }
        }

        if (ServicioComCompra.GenerarActualizarOrdenDeCompra(ref _oc, _detalles))
        {
            lnkNumeroOC.Text = _oc.NumeroOrdenCompra;
            lnkNumeroOC.Visible = true;
            txtCriterioDeBusqueda.Visible = false;

            lblInfo.Text = Recursos.ExitoGenerandoRegistro;
            lblInfo.ForeColor = System.Drawing.Color.Green;

            decimal _iva = MetodosImpuesto.ObtenerTodos(conZupla).OrderByDescending(fec => fec.Vigencia).First().Valor;
            double _total = 0;
            _detalles.ForEach(det =>
                {
                    if (_articulos.First(art => art.Id == det.IdArticulo).Excento)
                        _total += det.PrecioUnitario * (double)det.Cantidad;
                    else
                        _total += (det.PrecioUnitario * (double)det.Cantidad) * (double)_iva;
                });
        }
        btnGuardarOC.Enabled = false;
    }

    private bool FormularioEsValido()
    {
        return (lnkNombreProveedor.ToolTip != "" && lnkNombreProveedor.Text != "") &&
               txtRIF.Text != "" &&
               drpGrupoDeProveedor.SelectedIndex > 0 &&
               drpSolicitante.SelectedIndex > 0 &&
               radLstCompleta.SelectedIndex >= 0;
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        LimpiarControles();
    }

    protected void btnEliminarDetalle_Click(object sender, EventArgs e)
    {
        MetodosOrdenCompraDetalle.Borrar(int.Parse(((LinkButton)sender).ToolTip), conZupla);
        btnBuscarOC_Click(sender, new ImageClickEventArgs(0, 0));
    }
}