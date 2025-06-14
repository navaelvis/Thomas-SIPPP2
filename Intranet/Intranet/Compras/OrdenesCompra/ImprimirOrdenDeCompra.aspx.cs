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

public partial class Compras_OrdenesCompra_ImprimirOrdenDeCompra : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable _dt = new DataTable();
    private List<invArticulo> _articulos = new List<invArticulo>();
    private List<comProveedor> _proveedores = new List<comProveedor>();
    private static List<comContacto> _contactos = new List<comContacto>();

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

        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idArticulo"),
            new DataColumn("articulo"),
            new DataColumn("cantidad"),
            new DataColumn("precio"),
            new DataColumn("precioTotal")
        });

        _proveedores = MetodosProveedor.ObtenerTodos(conZupla).OrderBy(prov => prov.NombreProveedor).ToList();
        _contactos = MetodosContacto.ObtenerTodos(conZupla);
        _articulos = MetodosArticulo.ObtenerTodos(conZupla);

        if (!Page.IsPostBack)
        {
            
        }
    }

    protected void btnBuscarOC_Click(object sender, ImageClickEventArgs e)
    {
        //LimpiarControles();

        comOrdenCompra _oc = MetodosOrdenCompra.BuscarAprobadaPorNumeroOrdenCompra(txtCriterioDeBusqueda.Text, conZupla);
        if (_oc != null)
        {
            //// cabecera
            lnkNombreProveedor.ToolTip = _proveedores.Where(prov => prov.Id == _oc.IdProveedor).First().Id.ToString();
            lnkNombreProveedor.Text = _proveedores.Where(prov => prov.Id == _oc.IdProveedor).First().RazonSocial;
            lnkNombreProveedor.Visible = true;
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
            //drpGrupoDeProveedor.SelectedIndex = drpGrupoDeProveedor.Items.IndexOf(drpGrupoDeProveedor.Items.FindByValue(_oc.IdGrupoProveedor.Value.ToString()));
            txtObservacion.Text = _oc.Observacion;
            lblSolicitante.Text = _oc.Solictante;
            lblAprobante.Text = _oc.AprobadoPor;
            imaFirma.ImageUrl = "~/images/" + MetodosUsuario.ObtenerTodos(conZupla).Where(usu => usu.Nombre == _oc.AprobadoPor || usu.UserName == _oc.AprobadoPor).First().UserName + ".jpg";

            //// detalle
            _dt.Clear();
            foreach (comOrdenCompraDetalle _detalle in MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(_oc.Id, conZupla))
            {
                _dt.Rows.Add(
                    _detalle.IdArticulo,
                    _articulos.Where(art => art.Id == _detalle.IdArticulo).Select(art => art.Descripcion).Single(),
                    _detalle.Cantidad,
                    string.Format("{0:n}", _detalle.PrecioUnitario),
                    string.Format("{0:n}", (double)_detalle.Cantidad * (_detalle.PrecioUnitario / (double)_detalle.MultiplicadorDePrecio)));
            }
            grvDetalle.DataSource = _dt;
            grvDetalle.DataBind();

            btnBuscarOC.Visible = false;

            lblIVA.Text = MetodosImpuesto.ObtenerTodos(conZupla).Where(imp => imp.Vigencia <= _oc.Fecha).OrderByDescending(imp => imp.Vigencia).Select(imp => imp.Valor.ToString()).First();

            CalcularTotalOrden();
        }
    }

    protected void lnkNumeroOC_Click(object sender, EventArgs e)
    {
        LimpiarControles();
    }

    private void LimpiarControles()
    {
        lnkNumeroOC.ToolTip = "";
        lnkNumeroOC.Text = "";
        lnkNumeroOC.Visible = false;
        btnBuscarOC.Visible = true;
        txtCriterioDeBusqueda.Text = "";
        txtCriterioDeBusqueda.Visible = true;
        lnkNombreProveedor.ToolTip = "";
        lnkNombreProveedor.Text = "";
        lnkNombreProveedor.Visible = false;
        txtRIF.Text = "";
        txtDireccion.Text = "";
        txtPersonaDeContacto.Text = "";
        txtTelefonoDeContacto.Text = "";
        txtObservacion.Text = "";
        //drpGrupoDeProveedor.SelectedIndex = 0;
        _dt.Rows.Clear();
        _dt.Rows.Add("");
        grvDetalle.DataSource = _dt;
        grvDetalle.DataBind();
        lblSubTotal.Text = "";
        lblIVAMonto.Text = "";
        lblTotal.Text = "";
        txtObservacion.Text = "";
        lblSolicitante.Text = "";
        lblAprobante.Text = "";
        lblInfo.Text = "";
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
            bool _excento = _articulos.Any(art => art.Id.ToString() == ((Label)_linea.Cells[0].Controls[1]).ToolTip) ?
                _articulos.Where(art => art.Id.ToString() == ((Label)_linea.Cells[0].Controls[1]).ToolTip).First().Excento : false;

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
}