using Datos;
using Datos.Compras;
using Datos.General;
using Dominio.Compras;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Reportes_HistoricoResultadoDeEvaluaciones : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    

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

        if (!IsPostBack)
        {
            drpProveedores.DataSource =
                MetodosProveedor.ObtenerActivos(conZupla)
                .Where(prov => prov.Critico)
                .OrderBy(prov => prov.RazonSocial);
            drpProveedores.DataTextField = "NombreProveedor";
            drpProveedores.DataValueField = "id";
            drpProveedores.DataBind();
            drpProveedores.Items.Insert(0, "Seleccione...");

            //DateTime _hoy = DateTime.Today;
            //txtFechaDesde.Text = "01/09/" + (_hoy.Year - 1).ToString();
            //txtFechaHasta.Text = "31/08/" + _hoy.Year.ToString();
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        //List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla)
        //    .Where(asp => asp.IdTipoProveedor.HasValue && new List<int> { 5, 6, 7, 8, 9, 10, 11, 12, 13 }.Contains(asp.IdTipoProveedor.Value))
        //    .ToList();
        //List<int> _idsArticulos = _articulos.Select(art => art.Id).ToList();
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        List<comGrupoProveedor> _gruposDeProveedor = MetodosGrupoProveedor.ObtenerTodos(conZupla);
        List<comProveedorTipoProveedor> _provedoresTipos = MetodosProveedorTipoProveedor.ObtenerTodos(conZupla);

        List<comHistoricoDeEvaluacion> _historicoDeEvaluaciones = MetodosHistoricoDeEvaluacion.ObtenerTodos(conZupla)
            .OrderBy(his => his.Ano).ToList();
        
        if (drpProveedores.SelectedIndex > 0)
            _proveedores = _proveedores.Where(prov => prov.Id.ToString() == drpProveedores.SelectedValue).ToList();

        //List<comAspectoTipoProveedor> _aspectosTipoProveedor = MetodosAspectoTipoProveedor.ObtenerTodos(conZupla);
        //List<int> _idsAspectosAUtilizarEnLaEvaluacion = _aspectosTipoProveedor
        //    .Where(asp => new List<int> { 5, 6, 7, 8, 9, 10, 11, 12, 13 }.Contains(asp.IdTipoProveedor))
        //    .Select(asp => asp.IdAspecto)
        //    .ToList();
        //List<comAspecto> _aspectos = MetodosAspecto.ObtenerTodos(conZupla)
        //    .Where(asp => _idsAspectosAUtilizarEnLaEvaluacion.Contains(asp.Id)).ToList();

        //// escribe la cabecera del reporte
        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de evaluaciones de proveedores de servicio<br />" });
        //divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtFechaDesde.Text + " - Hasta: " + txtFechaHasta.Text + "</p><br /><br />" });

        Table tblEvaluaciones = new Table { CellSpacing = 0 };
        tblEvaluaciones.Font.Size = new FontUnit(9);
        TableRow trCabecera = new TableRow { };
        trCabecera.Style.Add("border-bottom-style", "double");
        trCabecera.Style.Add("border-bottom-width", "1px");
        trCabecera.Cells.Add(new TableCell { Text = "Proveedor", HorizontalAlign = HorizontalAlign.Center });
        trCabecera.Cells.Add(new TableCell { Text = "Tipo de proveedor", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(150) });
        foreach (var _ano in _historicoDeEvaluaciones.GroupBy(his => his.Ano))
        {
            trCabecera.Cells.Add(new TableCell { Text = _ano.Key.ToString(), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(50) });
        }

        trCabecera.Font.Size = new FontUnit(8);
        tblEvaluaciones.Rows.Add(trCabecera);

        bool _sombrearLinea = false;
        foreach (comProveedor _proveedor in _proveedores.OrderBy(prov => prov.NombreProveedor))
        {
            foreach (var _grupo in _provedoresTipos.Where(proTip => proTip.IdProveedor == _proveedor.Id))
            {
                if (!_historicoDeEvaluaciones.Any(his => his.IdProveedor == _proveedor.Id && his.IdTipoProveedor == _grupo.IdGrupoProveedor))
                    continue;

                TableRow trProveedor = new TableRow { BackColor = _sombrearLinea ? Color.LightGray : Color.Transparent };
                trProveedor.Font.Size = new FontUnit(8);
                _sombrearLinea = !_sombrearLinea;
                trProveedor.Cells.Add(new TableCell { Text = _proveedor.NombreProveedor, Width = new Unit(500) });
                trProveedor.Cells.Add(new TableCell { Text = _gruposDeProveedor.Where(gru => gru.Id == _grupo.IdGrupoProveedor).First().CodigoGrupoProveedor });
                for (int _columna = 2; _columna < trCabecera.Cells.Count; _columna++)
                {
                    trProveedor.Cells.Add(
                    new TableCell
                    {
                        Text = _historicoDeEvaluaciones.Any(his => his.IdProveedor == _proveedor.Id && his.IdTipoProveedor == _grupo.IdGrupoProveedor && his.Ano.ToString() == trCabecera.Cells[_columna].Text) ?
                               string.Format("{0:n2}", _historicoDeEvaluaciones.Where(his => his.IdProveedor == _proveedor.Id && his.IdTipoProveedor == _grupo.IdGrupoProveedor && his.Ano.ToString() == trCabecera.Cells[_columna].Text).First().Evaluacion) :
                               "",
                        HorizontalAlign = HorizontalAlign.Right
                    });
                }
                //// agrega la columna de valor cualitativo
                decimal _evaluacionMasReciente = 0;
                decimal.TryParse(trProveedor.Cells[trProveedor.Cells.Count - 1].Text, out _evaluacionMasReciente);
                trProveedor.Cells.Add(
                    new TableCell
                    {
                        Text =  _evaluacionMasReciente != 0 ?
                               (_evaluacionMasReciente <= (decimal)59.9 ? "Deficiente" :
                                    (_evaluacionMasReciente >= 60 && _evaluacionMasReciente <= (decimal)82.9 ? "Aceptable" :
                                        (_evaluacionMasReciente >= 83 ? "Excelente" : ""))) :
                               "",
                        HorizontalAlign = HorizontalAlign.Right,
                        Width = new Unit(80)
                    });

                tblEvaluaciones.Rows.Add(trProveedor);
            }
        }

        divReporte.Controls.Add(tblEvaluaciones);
    }
}