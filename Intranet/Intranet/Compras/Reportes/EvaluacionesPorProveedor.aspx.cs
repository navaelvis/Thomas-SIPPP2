using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Inventario;
using Dominio.Compras;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Reportes_Evaluaciones : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Evaluación de proveedor" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComEvaluaciones.Substring(0, 1) == "1")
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
            DateTime _hoy = DateTime.Today;
            txtHasta.Text = _hoy.ToShortDateString();
            txtDesde.Text = _hoy.AddDays(-1 * ((int)_hoy.DayOfWeek - 1)).ToShortDateString();

            drpProveedores.DataSource = MetodosProveedor.ObtenerTodos(conZupla).OrderBy(prov => prov.NombreProveedor);
            drpProveedores.DataTextField = "nombreProveedor";
            drpProveedores.DataValueField = "id";
            drpProveedores.DataBind();
            drpProveedores.Items.Insert(0, "Seleccione...");
        }
    }

    protected void txtDesde_TextChanged(object sender, EventArgs e)
    {
        if (txtHasta.Text != "")
            return;
        DateTime _fechaDesde;
        if (DateTime.TryParse(txtDesde.Text, out _fechaDesde))
        {
            txtDesde.Text = _fechaDesde.ToShortDateString();
            txtHasta.Text = _fechaDesde.AddDays(4).ToShortDateString();
        }
    }

    protected void txtHasta_TextChanged(object sender, EventArgs e)
    {
        if (txtDesde.Text != "")
            return;
        DateTime _fechaHasta;
        if (DateTime.TryParse(txtHasta.Text, out _fechaHasta))
        {
            txtDesde.Text = _fechaHasta.AddDays(-4).ToShortDateString();
            txtHasta.Text = _fechaHasta.ToShortDateString();
        }
    }

    protected void btnEvaluarProveedor_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComEvaluaciones.Substring(0, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        DateTime _hoy = DateTime.Today;
        List<comOrdenCompra> _ocs = MetodosOrdenCompra.BuscarOrdenesAprobadasPorRangoDeFecha(
            DateTime.Parse(txtDesde.Text), DateTime.Parse(txtHasta.Text), conZupla);
        List<comOrdenCompraDetalle> _detalles = MetodosOrdenCompraDetalle.BuscarPorIdsOrdenCompra(_ocs.Select(oc => oc.Id).ToList(), conZupla);
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        if (drpProveedores.SelectedIndex > 0)
            _proveedores = _proveedores.Where(prov => prov.Id.ToString() == drpProveedores.SelectedValue).ToList();
        List<comAspecto> _aspectos = MetodosAspecto.ObtenerTodos(conZupla);
        List<comAspectoTipoProveedor> _aspectosTipoProveedor = MetodosAspectoTipoProveedor.ObtenerTodos(conZupla);
        List<comEvaluacion> _evaluaciones = MetodosEvaluacion.BuscarPorIdsOrdenCompra(_ocs.Select(oc => oc.Id).ToList(), conZupla);

        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de evaluaciones por proveedor<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtDesde.Text + " - Hasta: " + txtHasta.Text + "</p><br />" });
        
        foreach (comProveedor _proveedor in _proveedores.OrderBy(prov => prov.NombreProveedor))
        {
            List<int> _idsOcParaElProveedor = _ocs.Where(oc => oc.IdProveedor == _proveedor.Id).Select(oc => oc.Id).ToList();
            if(!_evaluaciones.Any(eva => eva.IdOrdenCompra.HasValue && _idsOcParaElProveedor.Contains(eva.IdOrdenCompra.Value)))
                continue;

            Table tblProveedores = new Table { CellSpacing = 0 };
            //tblProveedores.Font.Size = new FontUnit(9);
            TableRow trProveedor = new TableRow { };
            trProveedor.Style.Add("border-bottom-style", "double");
            trProveedor.Style.Add("border-bottom-width", "1px");
            trProveedor.Cells.Add(new TableCell { Text = "Proveedor: ", HorizontalAlign = HorizontalAlign.Left });
            trProveedor.Cells.Add(new TableCell { Text = "<b>" + _proveedor.NombreProveedor + "</b>", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(900) });

            tblProveedores.Rows.Add(trProveedor);
            divReporte.Controls.Add(tblProveedores);
            
            //// Ocs para el proveedor
            if (_ocs.Any(oc => oc.IdProveedor == _proveedor.Id))
            {
                foreach (comOrdenCompra _oc in _ocs.Where(oc => oc.IdProveedor == _proveedor.Id))
                {
                    Table tblOc = new Table { };
                    TableRow _trOc = new TableRow { };
                    _trOc.Style.Add("border-bottom-style", "double");
                    _trOc.Style.Add("border-bottom-width", "1px");
                    _trOc.Cells.Add(new TableCell { Text = "&nbsp;Oc: ", HorizontalAlign = HorizontalAlign.Left });
                    _trOc.Cells.Add(new TableCell { Text = "<b>" + _oc.NumeroOrdenCompra + "</b>", HorizontalAlign = HorizontalAlign.Left });
                    tblOc.Rows.Add(_trOc);
                    divReporte.Controls.Add(tblOc);

                    Table tblDetalles = new Table { CellSpacing = 0 };
                    TableRow _trCabeceraDeDetalle = new TableRow { };
                    _trCabeceraDeDetalle.Font.Bold = true;
                    _trCabeceraDeDetalle.Font.Size = new FontUnit(8);
                    _trCabeceraDeDetalle.Style.Add("border-bottom-style", "double");
                    _trCabeceraDeDetalle.Style.Add("border-bottom-width", "1px");
                    _trCabeceraDeDetalle.Cells.Add(new TableCell { Text = "&nbsp;&nbsp;Artículo", HorizontalAlign = HorizontalAlign.Left });
                    List<int> _idsTiposDeProveedor = _articulos.Where(art => _detalles.Where(det => det.IdOrdenCompra == _oc.Id).Select(det => det.IdArticulo).Contains(art.Id) && art.IdTipoProveedor.HasValue)
                        .Select(art => art.IdTipoProveedor.Value).ToList();
                    List<int> _idsAspectosEnDetalles = _aspectosTipoProveedor.Where(asp => _idsTiposDeProveedor.Contains(asp.IdTipoProveedor)).Select(asp => asp.IdAspecto).Distinct().ToList();
                    foreach (int _id in _idsAspectosEnDetalles.Where(x => !new List<int>() { 1, 8 }.Contains(x)))
                    {
                        _trCabeceraDeDetalle.Cells.Add(new TableCell { Text = _aspectos.Where(asp => asp.Id == _id).First().CodigoAspecto, ToolTip = _aspectos.Where(asp => asp.Id == _id).First().Id.ToString(), HorizontalAlign = HorizontalAlign.Center });
                    }
                    tblDetalles.Rows.Add(_trCabeceraDeDetalle);
                    bool _sombrearLinea = true;
                    foreach (comOrdenCompraDetalle _detalle in _detalles.Where(det => det.IdOrdenCompra == _oc.Id).OrderBy(det => det.NumeroItem))
                    {
                        TableRow _trDetalle = new TableRow { };
                        _trDetalle.BackColor = _sombrearLinea ? Color.LightGray : Color.Transparent;
                        _sombrearLinea = !_sombrearLinea;
                        _trDetalle.Font.Size = new FontUnit(10);
                        _trDetalle.Cells.Add(new TableCell { Text = _articulos.Where(art => art.Id == _detalle.IdArticulo).First().CodigoArticulo, HorizontalAlign = HorizontalAlign.Left });
                        for (int _columna = 1; _columna < tblDetalles.Rows[0].Cells.Count; _columna++)
                        {
                            string _calificacion = _evaluaciones.Any(eva => eva.IdOrdenCompra == _oc.Id && eva.NumeroItem == _detalle.NumeroItem && eva.IdAspecto.ToString() == tblDetalles.Rows[0].Cells[_columna].ToolTip) ?
                                _evaluaciones.Where(eva => eva.IdOrdenCompra == _oc.Id && eva.NumeroItem == _detalle.NumeroItem && eva.IdAspecto.ToString() == tblDetalles.Rows[0].Cells[_columna].ToolTip).First().Calificacion.ToString() :
                                "";
                            _trDetalle.Cells.Add(new TableCell { Text = _calificacion == "5" ? "Excelente" : (_calificacion == "4" ? "Muy bueno" : (_calificacion == "3" ? "Bueno" : (_calificacion == "2" ? "Regular" : (_calificacion == "1" ? "Deficiente" : "")))), HorizontalAlign = HorizontalAlign.Center });
                        }
                        tblDetalles.Rows.Add(_trDetalle);
                    }
                    divReporte.Controls.Add(tblDetalles);
                }
                
            }
        }
        

        
    }
}