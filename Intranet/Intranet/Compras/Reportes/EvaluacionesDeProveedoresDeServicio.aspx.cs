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

public partial class Compras_Reportes_EvaluacionesDeProveedoresDeServicio : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    List<comProveedorTipoProveedor> _provedoresTipos;

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte de evaluaciones a proveedores de servicio" });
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

        _provedoresTipos = MetodosProveedorTipoProveedor.BuscarPorIdGrupoProveedor(2, conZupla);
        if (!IsPostBack)
        {
            drpProveedores.DataSource =
                MetodosProveedor.ObtenerActivos(conZupla)
                .Where(prov => _provedoresTipos.Any(pro => pro.IdProveedor == prov.Id))
                .OrderBy(prov => prov.NombreProveedor);
            drpProveedores.DataTextField = "NombreProveedor";
            drpProveedores.DataValueField = "id";
            drpProveedores.DataBind();
            drpProveedores.Items.Insert(0, "Seleccione...");

            DateTime _hoy = DateTime.Today;
            txtFechaDesde.Text = "01/09/" + (_hoy.Year - 1).ToString();
            txtFechaHasta.Text = "31/08/" + _hoy.Year.ToString();
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla)
            .Where(asp => asp.IdTipoProveedor.HasValue && new List<int> { 5, 6, 7, 8, 9, 10, 11, 12, 13 }.Contains(asp.IdTipoProveedor.Value))
            .ToList();
        List<int> _idsArticulos = _articulos.Select(art => art.Id).ToList();
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        List<comEvaluacion> _evaluaciones = MetodosEvaluacion.BuscarPorRangoDeFecha
            (DateTime.Parse(txtFechaDesde.Text), DateTime.Parse(txtFechaHasta.Text), conZupla);
        List<comOrdenCompra> _ocs = MetodosOrdenCompra.BuscarPorIds(
            _evaluaciones.Where(eva => eva.IdOrdenCompra.HasValue).Select(eva => eva.IdOrdenCompra.Value).Distinct().ToList(),
            conZupla);
        List<comOrdenCompraDetalle> _detalles = MetodosOrdenCompraDetalle.BuscarPorIdsOrdenCompra
            (_ocs.Select(oc => oc.Id).ToList(), conZupla)
            .Where(det => _idsArticulos.Contains(det.IdArticulo))
            .ToList();
        List<int> _idsOcs = _detalles.Select(det => det.IdOrdenCompra).Distinct().ToList();
        _ocs = _ocs.Where(oc => _idsOcs.Contains(oc.Id)).ToList();

        if (drpProveedores.SelectedIndex > 0)
            _proveedores = _proveedores.Where(prov => prov.Id.ToString() == drpProveedores.SelectedValue).ToList();

        List<comAspectoTipoProveedor> _aspectosTipoProveedor = MetodosAspectoTipoProveedor.ObtenerTodos(conZupla);
        List<int> _idsAspectosAUtilizarEnLaEvaluacion = _aspectosTipoProveedor
            .Where(asp => new List<int> { 5, 6, 7, 8, 9, 10, 11, 12, 13 }.Contains(asp.IdTipoProveedor))
            .Select(asp => asp.IdAspecto)
            .ToList();
        List<comAspecto> _aspectos = MetodosAspecto.ObtenerTodos(conZupla)
            .Where(asp => _idsAspectosAUtilizarEnLaEvaluacion.Contains(asp.Id)).ToList();

        //// escribe la cabecera del reporte
        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de evaluaciones de proveedores de servicio<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtFechaDesde.Text + " - Hasta: " + txtFechaHasta.Text + "</p><br /><br />" });

        Table tblEvaluaciones = new Table { CellSpacing = 0 };
        tblEvaluaciones.Font.Size = new FontUnit(9);
        TableRow trCabecera = new TableRow { };
        trCabecera.Style.Add("border-bottom-style", "double");
        trCabecera.Style.Add("border-bottom-width", "1px");
        trCabecera.Cells.Add(new TableCell { Text = "Proveedor", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) });
        _aspectos.ForEach(asp =>
            {
                if (asp.Id != 1 && asp.Id != 8)
                    trCabecera.Cells.Add(new TableCell { Text = asp.CodigoAspecto, ToolTip = asp.Id.ToString(), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) });
            });
        trCabecera.Font.Size = new FontUnit(8);
        tblEvaluaciones.Rows.Add(trCabecera);

        bool _sombrearLinea = false;
        foreach (comProveedor _proveedor in _proveedores.OrderBy(prov => prov.RazonSocial))
        {
            if(!_ocs.Any(com => com.IdProveedor == _proveedor.Id))
                continue;

            int _idOc = _ocs.Where(com => com.IdProveedor == _proveedor.Id).Select(oc => oc.Id).First();
            List<int> _idsAspectosQueAplican = new List<int>();
            _idsAspectosQueAplican.AddRange(_aspectosTipoProveedor.Where(asp => asp.IdTipoProveedor ==
                _articulos.Where(art => art.Id == _detalles.Where(det => det.IdOrdenCompra == _idOc).First().IdArticulo).First().IdTipoProveedor).Select(asp => asp.IdAspecto)
                .ToList());

            TableRow trProveedor = new TableRow { BackColor = _sombrearLinea ? Color.LightGray : Color.Transparent };
            trProveedor.Font.Size = new FontUnit(8);
            _sombrearLinea = !_sombrearLinea;
            trProveedor.Cells.Add(new TableCell { Text = _proveedor.NombreProveedor.ToUpper(), Width = new Unit(500) });
            for (int _columna = 1; _columna < trCabecera.Cells.Count; _columna++)
            {
                trProveedor.Cells.Add(
                new TableCell
                {
                    Text = _idsAspectosQueAplican.Contains(int.Parse(trCabecera.Cells[_columna].ToolTip)) ?
                           _evaluaciones.Where(eva => eva.IdOrdenCompra == _idOc && trCabecera.Cells[_columna].ToolTip == eva.IdAspecto.ToString())
                           .Select(eva => eva.Calificacion.ToString()).FirstOrDefault() :
                           "N/A",
                    Width = new Unit(500),
                    HorizontalAlign = HorizontalAlign.Center
                });
            }
            tblEvaluaciones.Rows.Add(trProveedor);
        }

        divReporte.Controls.Add(tblEvaluaciones);
    }
}