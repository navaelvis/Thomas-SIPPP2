using Datos;
using Datos.Compras;
using Datos.General;
using Dominio.Compras;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Reportes_ProveedoresActivos : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Proveedores activos" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComReporte.Substring(0, 1) == "1")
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
            DateTime _hoy = DateTime.Now;

            if(_hoy.Month <= 8)
            {
                DateTime _desde = new DateTime(_hoy.Year - 1, 9, 1);
                DateTime _hasta = new DateTime(_hoy.Year, 8, 31);

                txtDesde.Text = _desde.ToShortDateString();
                txtHasta.Text = _hasta.ToShortDateString();
            }
            else
            {
                DateTime _desde = new DateTime(_hoy.Year, 9, 1);
                DateTime _hasta = new DateTime(_hoy.Year + 1, 8, 31);

                txtDesde.Text = _desde.ToShortDateString();
                txtHasta.Text = _hasta.ToShortDateString();
            }
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComReporte.Substring(0, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        List<comOrdenCompra> _ocs = MetodosOrdenCompra.BuscarOrdenesAprobadasPorRangoDeFecha(DateTime.Parse(txtDesde.Text), DateTime.Parse(txtHasta.Text), conZupla);
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);

        _proveedores = _proveedores.Where(pro => _ocs.Any(oc => oc.IdProveedor == pro.Id)).ToList();
        _proveedores = chkCritico.Checked ? _proveedores.Where(pro => pro.Critico).ToList() : _proveedores;

        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de evaluaciones por proveedor<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtDesde.Text + " - Hasta: " + txtHasta.Text + "</p><br />" });

        Table tblOCs = new Table { };
        tblOCs.Font.Size = new FontUnit(9);
        TableRow trCabecera = new TableRow { };
        trCabecera.Style.Add("border-bottom-style", "double");
        trCabecera.Style.Add("border-bottom-width", "1px");
        trCabecera.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Proveedor", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(400) }
            });
        tblOCs.Rows.Add(trCabecera);

        foreach (comProveedor _proveedor in _proveedores.OrderBy(prov => prov.RazonSocial))
        {
            TableRow trOc = new TableRow { };
            trOc.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = _proveedor.RazonSocial, HorizontalAlign = HorizontalAlign.Left, Wrap = false }
                });
            tblOCs.Rows.Add(trOc);
        }

        divReporte.Controls.Add(tblOCs);
    }

    protected void txtDesde_TextChanged(object sender, EventArgs e)
    {

    }

    protected void txtHasta_TextChanged(object sender, EventArgs e)
    {

    }
}