using Datos;
using Datos.Compras;
using Datos.General;
using Datos.RRHH;
using Dominio.Compras;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Reportes_OrdenDeCompra_OrdenesDeCompraAbiertas : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte de ordenes de compra en proceso" });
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
            drpSolicitante.DataSource = MetodosUsuario.ObtenerTodos(conZupla).OrderBy(usr => usr.Nombre);
            drpSolicitante.DataTextField = "nombre";
            drpSolicitante.DataValueField = "userName";
            drpSolicitante.DataBind();
            drpSolicitante.Items.Insert(0, "Todos");

            //txtFechaDesde.Text = "01/01/2014";
            //txtFechaHasta.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        List<genUsuario> _solicitantes = MetodosUsuario.ObtenerTodos(conZupla);
        List<comOrdenCompra> _ocs = MetodosOrdenCompra.BuscarOrdenesAbiertas(conZupla);
        if (drpSolicitante.SelectedIndex > 0)
            _ocs = _ocs.Where(oc => oc.Solictante == drpSolicitante.SelectedValue).ToList();

        //// escribe la cabecera del reporte
        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de ordenes de compra en proceso<br /><br />" });
        //divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtFechaDesde.Text + " - Hasta: " + txtFechaHasta.Text + "</p><br /><br />" });

        Table tblOCs = new Table { };
        tblOCs.Font.Size = new FontUnit(9);
        TableRow trCabecera = new TableRow { };
        trCabecera.Style.Add("border-bottom-style", "double");
        trCabecera.Style.Add("border-bottom-width", "1px");
        trCabecera.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "N° de OC", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "Proveedor", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(400) },
                new TableCell { Text = "Fecha", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "Solicitante", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(150) },
            });
        tblOCs.Rows.Add(trCabecera);

        foreach (comOrdenCompra _oc in _ocs)
        {
            TableRow trOc = new TableRow { };
            trOc.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = _oc.NumeroOrdenCompra, HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Text = _proveedores.Where(pro => pro.Id == _oc.IdProveedor).First().RazonSocial, HorizontalAlign = HorizontalAlign.Left, Wrap = false },
                    new TableCell { Text = _oc.Fecha.ToShortDateString(), HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { Text = !string.IsNullOrEmpty(_oc.Solictante) ? _solicitantes.Where(sol => sol.UserName == _oc.Solictante).First().Nombre : "", HorizontalAlign = HorizontalAlign.Left }
                });
            tblOCs.Rows.Add(trOc);
        }

        divReporte.Controls.Add(tblOCs);
    }
}