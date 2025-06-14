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
using Transversal.Enums;

public partial class Compras_Reportes_OrdenDeCompra_AnalisisDeFechas : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte de cierre de ordenes de compra por período" });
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

            drpProveedores.DataSource = MetodosProveedor.ObtenerTodos(conZupla).OrderBy(pro => pro.NombreProveedor);
            drpProveedores.DataTextField = "nombreProveedor";
            drpProveedores.DataValueField = "id";
            drpProveedores.DataBind();
            drpProveedores.Items.Insert(0, "Todos");

            drpGruposDeProveedor.DataSource = MetodosGrupoProveedor.ObtenerTodos(conZupla).OrderBy(pro => pro.CodigoGrupoProveedor);
            drpGruposDeProveedor.DataTextField = "CodigoGrupoProveedor";
            drpGruposDeProveedor.DataValueField = "id";
            drpGruposDeProveedor.DataBind();
            drpGruposDeProveedor.Items.Insert(0, "Todos");
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        List<comOrdenCompra> _ocs = MetodosOrdenCompra.BuscarOrdenesAprobadasPorRangoDeFecha(DateTime.Parse(txtFechaDesde.Text), DateTime.Parse(txtFechaHasta.Text), conZupla);
        List<comOrdenCompraDetalle> _detallesDeOCs = MetodosOrdenCompraDetalle.BuscarPorIdsOrdenCompra(_ocs.Select(oc => oc.Id).ToList(), conZupla);
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        List<comGrupoProveedor> _gruposDeProveedores = MetodosGrupoProveedor.ObtenerTodos(conZupla);
        List<comTipoProveedor> _tiposDeProveedores = MetodosTipoProveedor.ObtenerTodos(conZupla);
        List<comProveedorTipoProveedor> _proveedoresTipos = MetodosProveedorTipoProveedor.ObtenerTodos(conZupla);
        List<genUsuario> _solicitantes = MetodosUsuario.ObtenerTodos(conZupla);
        List<comRecepcion> _recepciones = MetodosRecepcion.BuscarPorIdsOrdenCompra(_ocs.Select(oc => oc.Id).ToList(), conZupla);
        List<comEvaluacion> _evaluaciones = MetodosEvaluacion.BuscarPorIdsOrdenCompra(_ocs.Select(oc => oc.Id).ToList(), conZupla);
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);

        //// escribe la cabecera del reporte
        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de fechas de ordenes de compra por período<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtFechaDesde.Text + " - Hasta: " + txtFechaHasta.Text + "</p><br />" });

        Panel pnlOcs = new Panel { };
        pnlOcs.ScrollBars = ScrollBars.Auto;
        pnlOcs.Width = new Unit(1000);
        Table tblOCs = new Table { };
        tblOCs.Font.Size = new FontUnit(9);
        TableRow trCabecera = new TableRow { };
        trCabecera.Style.Add("border-bottom-style", "double");
        trCabecera.Style.Add("border-bottom-width", "1px");
        trCabecera.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "N° de OC", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(50) },
                new TableCell { Text = "Proveedor", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(650) },
                new TableCell { Text = "Solicitante", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(170) },
                new TableCell { Text = "Creada", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(70) },
                //new TableCell { Text = "Aprobada", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(70) },
                //new TableCell { Text = "Dif.<br />Creada-Aprob.<br />(días)", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(150) },
                //new TableCell { Text = "Recibida", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(70) },
                //new TableCell { Text = "Dif.<br />Aprob.-Rec.<br />(días)", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(150) },
                new TableCell { Text = "Cerrada", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(70) },
                new TableCell { Text = "Dif.<br />Creada.-Cerrada<br />(días)", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(150) }
            });
        tblOCs.Rows.Add(trCabecera);

        if (drpGruposDeProveedor.SelectedIndex > 0)
        {
            List<int> _idsTiposDeProveedores = _tiposDeProveedores.Where(tip => tip.IdGrupoProveedor.ToString() == drpGruposDeProveedor.SelectedValue).Select(tip => tip.Id).ToList();
            List<int> _idsProveedoresEnGrupo = _proveedoresTipos.Where(proTip => proTip.IdGrupoProveedor.ToString() == drpGruposDeProveedor.SelectedValue).Select(proTip => proTip.IdProveedor).ToList();
            List<int> _idArticulosEnTiposDeProveedor = _articulos.Where(art => art.IdTipoProveedor.HasValue && _idsTiposDeProveedores.Contains(art.IdTipoProveedor.Value)).Select(art => art.Id).ToList();

            _detallesDeOCs = _detallesDeOCs.Where(det => _idArticulosEnTiposDeProveedor.Contains(det.IdArticulo)).ToList();
            _ocs = _ocs.Where(oc => _detallesDeOCs.Any(det => det.IdOrdenCompra == oc.Id)).ToList();
            //_ocs = _ocs.Where(oc => _idsProveedoresEnTipos.Contains(oc.IdProveedor)).ToList();
        }

        //int _totalDiasCreadaAprobada = 0;
        //int _conteoDiasCreadaAprobada = 0;
        //int _totalDiasAprobadaRecibida = 0;
        //int _conteoDiasAprobadaRecibida = 0;
        //int _totalDiasRecibidaCerrada = 0;
        //int _conteoDiasRecibidaCerrada = 0;
        int _conteoDiasCreadaCerrada = 0;
        int _totalDiasCreadaCerrada = 0;
        foreach (comOrdenCompra _oc in drpProveedores.SelectedIndex > 0 ? _ocs.Where(oc => oc.IdProveedor.ToString() == drpProveedores.SelectedValue) : _ocs)
        {
            //int _diasCreadaAprobada = _oc.FechaAprobada.HasValue ? _oc.FechaAprobada.Value.Subtract(_oc.FechaCreada).Days : 0;
            //int _diasAprobadaRecibida = _oc.FechaAprobada.HasValue && _recepciones.Any(rec => rec.IdOrdenCompra == _oc.Id) ? _recepciones.Where(rec => rec.IdOrdenCompra == _oc.Id).OrderByDescending(rec => rec.Fecha).First()
            //            .Fecha.Subtract(_oc.FechaAprobada.Value).Days : 0;
            //int _diasRecibidaCerrada = _oc.FechaCerrada.HasValue && _recepciones.Any(rec => rec.IdOrdenCompra == _oc.Id) ?
            //            _oc.FechaCerrada.Value.Subtract(_recepciones.Where(rec => rec.IdOrdenCompra == _oc.Id).OrderByDescending(rec => rec.Fecha).First()
            //            .Fecha).Days : 0;
            int _diasCreadaCerrada = _oc.FechaCerrada.HasValue ?
                        _oc.FechaCerrada.Value.Subtract(_oc.Fecha).Days : 0;

            TableRow trOc = new TableRow { };
            trOc.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = _oc.NumeroOrdenCompra, HorizontalAlign = HorizontalAlign.Left },
                    new TableCell { Text = _proveedores.Where(pro => pro.Id == _oc.IdProveedor).First().RazonSocial, HorizontalAlign = HorizontalAlign.Left },
                    new TableCell { Text = !string.IsNullOrEmpty(_oc.Solictante) ? _solicitantes.Where(sol => sol.UserName == _oc.Solictante).First().Nombre : "", HorizontalAlign = HorizontalAlign.Left },
                    new TableCell { Text = _oc.FechaCreada.ToShortDateString(), HorizontalAlign = HorizontalAlign.Left },
                    //new TableCell { Text = _oc.FechaAprobada.HasValue ? _oc.FechaAprobada.Value.ToShortDateString() : "", HorizontalAlign = HorizontalAlign.Left },
                    //new TableCell { Text = _oc.FechaAprobada.HasValue ? _oc.FechaAprobada.Value.Subtract(_oc.FechaCreada).Days.ToString() : "", HorizontalAlign = HorizontalAlign.Center },
                    //new TableCell {
                    //    Text = _recepciones.Any(rec => rec.IdOrdenCompra == _oc.Id) ? _recepciones.Where(rec => rec.IdOrdenCompra == _oc.Id).OrderByDescending(rec => rec.Fecha).First()
                    //    .Fecha.ToShortDateString() : "",
                    //    HorizontalAlign = HorizontalAlign.Left
                    //},
                    //new TableCell {
                    //    Text = _oc.FechaAprobada.HasValue && _recepciones.Any(rec => rec.IdOrdenCompra == _oc.Id) ?
                    //    _recepciones.Where(rec => rec.IdOrdenCompra == _oc.Id).OrderByDescending(rec => rec.Fecha).First()
                    //    .Fecha.Subtract(_oc.FechaAprobada.Value).Days.ToString() : "",
                    //    HorizontalAlign = HorizontalAlign.Center
                    //},
                    new TableCell { Text = _oc.FechaCerrada.HasValue ? _oc.FechaCerrada.Value.ToShortDateString() : "", HorizontalAlign = HorizontalAlign.Left },
                    new TableCell {
                        Text = _oc.FechaCerrada.HasValue ?
                        _oc.FechaCerrada.Value.Subtract(_oc.Fecha).Days.ToString() : "", HorizontalAlign = HorizontalAlign.Center }
                });
            tblOCs.Rows.Add(trOc);

            //_conteoDiasCreadaAprobada += _diasCreadaAprobada != 0 ? 1 : 0;
            //_conteoDiasAprobadaRecibida += _diasAprobadaRecibida != 0 ? 1 : 0;
            //_conteoDiasRecibidaCerrada += _diasRecibidaCerrada != 0 ? 1 : 0;
            _conteoDiasCreadaCerrada += _diasCreadaCerrada != 0 ? 1 : 0;

            //_totalDiasCreadaAprobada += _diasCreadaAprobada;
            //_totalDiasAprobadaRecibida += _diasAprobadaRecibida;
            //_totalDiasRecibidaCerrada += _diasRecibidaCerrada;
            _totalDiasCreadaCerrada += _diasCreadaCerrada;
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
                    //new TableCell { },
                    //new TableCell { Text = _conteoDiasCreadaAprobada > 0 ? string.Format("{0:n2}", (decimal)_totalDiasCreadaAprobada / (decimal)_conteoDiasCreadaAprobada) : "", HorizontalAlign = HorizontalAlign.Center },
                    //new TableCell { },
                    //new TableCell { Text = _conteoDiasAprobadaRecibida > 0 ? string.Format("{0:n2}", (decimal)_totalDiasAprobadaRecibida / (decimal)_conteoDiasAprobadaRecibida) : "", HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { },
                    new TableCell { Text = _conteoDiasCreadaCerrada > 0 ? string.Format("{0:n2}", (decimal)_totalDiasCreadaCerrada / (decimal)_conteoDiasCreadaCerrada) : "", HorizontalAlign = HorizontalAlign.Center },
            });

        tblOCs.Rows.AddRange(new TableRow[]
        {
                trTotales,
                new TableRow { }
        });

        pnlOcs.Controls.Add(tblOCs);
        divReporte.Controls.Add(pnlOcs);
    }
}