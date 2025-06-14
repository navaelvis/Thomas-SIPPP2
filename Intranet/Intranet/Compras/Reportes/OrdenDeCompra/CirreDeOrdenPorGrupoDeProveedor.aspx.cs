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

public partial class Compras_Reportes_OrdenDeCompra_CirreDeOrdenPorGrupoDeProveedor : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte de cierre de ordenes de compra<br/>por grupo de proveedor" });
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
            DateTime _hoy = DateTime.Now;

            txtFechaDesde.Text = "01/09/" + (_hoy.Month >= 9 ? _hoy.Year.ToString() : (_hoy.Year - 1).ToString());
            txtFechaHasta.Text = "31/08/" + (_hoy.Month >= 9 ? (_hoy.Year + 1).ToString() : _hoy.Year.ToString());

            List<comGrupoProveedor> _gruposDeProveedor = MetodosGrupoProveedor.ObtenerTodos(conZupla);
            drpGrupoDeProveedor.DataSource = _gruposDeProveedor;
            drpGrupoDeProveedor.DataTextField = "codigoGrupoProveedor";
            drpGrupoDeProveedor.DataValueField = "id";
            drpGrupoDeProveedor.DataBind();
            drpGrupoDeProveedor.Items.Insert(0, "Todos");
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        List<comOrdenCompra> _ocs = MetodosOrdenCompra.BuscarOrdenesAprobadasPorRangoDeFecha(DateTime.Parse(txtFechaDesde.Text), DateTime.Parse(txtFechaHasta.Text), conZupla);
        List<comGrupoProveedor> _gruposDeProveedor = MetodosGrupoProveedor.ObtenerTodos(conZupla);
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        List<genUsuario> _solicitantes = MetodosUsuario.ObtenerTodos(conZupla);
        List<comRecepcion> _recepciones = MetodosRecepcion.BuscarPorIdsOrdenCompra(_ocs.Select(oc => oc.Id).ToList(), conZupla);
        List<comEvaluacion> _evaluaciones = MetodosEvaluacion.BuscarPorIdsOrdenCompra(_ocs.Select(oc => oc.Id).ToList(), conZupla);

        //// escribe la cabecera del reporte
        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de cierre de ordenes de compra<br/>por tipo de proveedor<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtFechaDesde.Text + " - Hasta: " + txtFechaHasta.Text + "</p><br />" });

        Panel pnlOcs = new Panel { };
        pnlOcs.ScrollBars = ScrollBars.Auto;
        pnlOcs.Width = new Unit(1000);
        Table tblOCs = new Table { };
        tblOCs.Font.Size = new FontUnit(9);

        foreach (comGrupoProveedor _grupo in _gruposDeProveedor)
        {
            if(drpGrupoDeProveedor.SelectedIndex > 0)
            {
                if (_grupo.Id.ToString() != drpGrupoDeProveedor.SelectedValue)
                    continue;
            }

            TableRow trCabecera = new TableRow { };
            trCabecera.Font.Size = new FontUnit(12);
            trCabecera.Font.Bold = true;
            trCabecera.Font.Underline = true;
            trCabecera.Style.Add("border-bottom-style", "double");
            trCabecera.Style.Add("border-bottom-width", "1px");
            trCabecera.Style.Add("border-bottom-color", "black");
            trCabecera.Cells.Add(new TableCell { Text = _grupo.CodigoGrupoProveedor, ColumnSpan = 6 });

            tblOCs.Rows.Add(trCabecera);

            TableRow trCabeceraDetalle = new TableRow { };
            trCabeceraDetalle.Style.Add("border-bottom-style", "double");
            trCabeceraDetalle.Style.Add("border-bottom-width", "1px");
            trCabeceraDetalle.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = "N° de OC", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(50) },
                    new TableCell { Text = "Proveedor", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(400) },
                    new TableCell { Text = "Solicitante", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(170) },
                    new TableCell { Text = "Creada", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(70) },
                    new TableCell { Text = "Aprobada", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(70) },
                    new TableCell { Text = "Dif.<br />Creada-Aprob.<br />(días)", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(150) },
                    new TableCell { Text = "Recibida", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(70) },
                    new TableCell { Text = "Dif.<br />Aprob.-Rec.<br />(días)", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(150) },
                    new TableCell { Text = "Cerrada", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(70) },
                    new TableCell { Text = "Dif.<br />Rec.-Cerrada<br />(días)", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(150) }
                });
            tblOCs.Rows.Add(trCabeceraDetalle);

            int _totalDiasCreadaAprobada = 0;
            int _conteoDiasCreadaAprobada = 0;
            int _totalDiasAprobadaRecibida = 0;
            int _conteoDiasAprobadaRecibida = 0;
            int _totalDiasRecibidaCerrada = 0;
            int _conteoDiasRecibidaCerrada = 0;
            foreach (comOrdenCompra _oc in _ocs.Where(oc => oc.IdGrupoProveedor == _grupo.Id))
            {
                int _diasCreadaAprobada = _oc.FechaAprobada.HasValue ? _oc.FechaAprobada.Value.Subtract(_oc.FechaCreada).Days : 0;
                int _diasAprobadaRecibida = _oc.FechaAprobada.HasValue && _recepciones.Any(rec => rec.IdOrdenCompra == _oc.Id) ? _recepciones.Where(rec => rec.IdOrdenCompra == _oc.Id).OrderByDescending(rec => rec.Fecha).First()
                            .Fecha.Subtract(_oc.FechaAprobada.Value).Days : 0;
                int _diasRecibidaCerrada = _oc.FechaCerrada.HasValue && _recepciones.Any(rec => rec.IdOrdenCompra == _oc.Id) ?
                            _oc.FechaCerrada.Value.Subtract(_recepciones.Where(rec => rec.IdOrdenCompra == _oc.Id).OrderByDescending(rec => rec.Fecha).First()
                            .Fecha).Days : 0;


                TableRow trOc = new TableRow { };
                trOc.Cells.AddRange(new TableCell[]
                    {
                        new TableCell { Text = _oc.NumeroOrdenCompra, HorizontalAlign = HorizontalAlign.Left },
                        new TableCell { Text = _proveedores.Where(pro => pro.Id == _oc.IdProveedor).First().RazonSocial, HorizontalAlign = HorizontalAlign.Left },
                        new TableCell { Text = !string.IsNullOrEmpty(_oc.Solictante) ? _solicitantes.Where(sol => sol.UserName == _oc.Solictante).First().Nombre : "", HorizontalAlign = HorizontalAlign.Left },
                        new TableCell { Text = _oc.FechaCreada.ToShortDateString(), HorizontalAlign = HorizontalAlign.Left },
                        new TableCell { Text = _oc.FechaAprobada.HasValue ? _oc.FechaAprobada.Value.ToShortDateString() : "", HorizontalAlign = HorizontalAlign.Left },
                        new TableCell { Text = _oc.FechaAprobada.HasValue ? _diasCreadaAprobada.ToString() : "", HorizontalAlign = HorizontalAlign.Center },
                        new TableCell {
                            Text = _recepciones.Any(rec => rec.IdOrdenCompra == _oc.Id) ? _recepciones.Where(rec => rec.IdOrdenCompra == _oc.Id).OrderByDescending(rec => rec.Fecha).First()
                            .Fecha.ToShortDateString() : "",
                            HorizontalAlign = HorizontalAlign.Left
                        },
                        new TableCell {
                            Text = _oc.FechaAprobada.HasValue && _recepciones.Any(rec => rec.IdOrdenCompra == _oc.Id) ?
                            _diasAprobadaRecibida.ToString() : "",
                            HorizontalAlign = HorizontalAlign.Center
                        },
                        new TableCell { Text = _oc.FechaCerrada.HasValue ? _oc.FechaCerrada.Value.ToShortDateString() : "", HorizontalAlign = HorizontalAlign.Left },
                        new TableCell {
                            Text = _oc.FechaCerrada.HasValue && _recepciones.Any(rec => rec.IdOrdenCompra == _oc.Id) ?
                            _diasRecibidaCerrada.ToString() : "", HorizontalAlign = HorizontalAlign.Center }
                    });
                tblOCs.Rows.Add(trOc);

                _conteoDiasCreadaAprobada += _diasCreadaAprobada != 0 ? 1 : 0;
                _conteoDiasAprobadaRecibida += _diasAprobadaRecibida != 0 ? 1 : 0;
                _conteoDiasRecibidaCerrada += _diasRecibidaCerrada != 0 ? 1 : 0;

                _totalDiasCreadaAprobada += _diasCreadaAprobada;
                _totalDiasAprobadaRecibida += _diasAprobadaRecibida;
                _totalDiasRecibidaCerrada += _diasRecibidaCerrada;
            }

            TableRow trTotales = new TableRow { };
            trTotales.Font.Size = new FontUnit(12);
            trTotales.Font.Bold = true;
            trTotales.Cells.AddRange(new TableCell[]
                {
                    new TableCell { },
                    new TableCell { },
                    new TableCell { },
                    new TableCell { },
                    new TableCell { },
                    new TableCell { Text = _conteoDiasCreadaAprobada > 0 ? string.Format("{0:n2}", (decimal)_totalDiasCreadaAprobada / (decimal)_conteoDiasCreadaAprobada) : "", HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { },
                    new TableCell { Text = _conteoDiasAprobadaRecibida > 0 ? string.Format("{0:n2}", (decimal)_totalDiasAprobadaRecibida / (decimal)_conteoDiasAprobadaRecibida) : "", HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { },
                    new TableCell { Text = _conteoDiasRecibidaCerrada > 0 ? string.Format("{0:n2}", (decimal)_totalDiasRecibidaCerrada / (decimal)_conteoDiasRecibidaCerrada) : "", HorizontalAlign = HorizontalAlign.Center },
                });

            tblOCs.Rows.AddRange(new TableRow[]
            {
                trTotales,
                new TableRow { }
            });
        }

        pnlOcs.Controls.Add(tblOCs);
        divReporte.Controls.Add(pnlOcs);
    }
}