using Datos;
using Datos.General;
using Datos.Ventas;
using Dominio.General;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_Cobranza_Cobranza : System.Web.UI.Page
{
    private Conexion conVentor = new Conexion(TipoBaseDatos.MySql);
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Cobranza" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conVentor);

            if (_usuario != null && _usuario.VenCobranza.Substring(0, 1) == "1")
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

        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            //txtAno.Text = hoy.Year.ToString();
            //drpMes.SelectedIndex = hoy.Month - 1;

            txtFechaDesde.Text = new DateTime(hoy.Month == 1 ? hoy.Year - 1 : hoy.Year, hoy.Month == 1 ? 12 : hoy.Month - 1, 2).ToShortDateString();
            txtFechaHasta.Text = new DateTime(hoy.Year, hoy.Month, 1).ToShortDateString();
        }
        else
        {
            
        }

        CargarRutasEnTabContainer();
        CargarDatosDeCobranza();
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {

    }

    private void CargarDatosDeCobranza()
    {
        //DateTime _inicioDeMes = new DateTime(int.Parse(txtAno.Text), int.Parse(drpMes.SelectedValue), 2);
        //DateTime _finDeMes = new DateTime(int.Parse(drpMes.SelectedValue) == 12 ? int.Parse(txtAno.Text) + 1 : int.Parse(txtAno.Text), drpMes.SelectedValue == "12" ? 1 : int.Parse(drpMes.SelectedValue) + 1, 1);

        DateTime _inicioDeMes = DateTime.Parse(txtFechaDesde.Text);
        DateTime _finDeMes = DateTime.Parse(txtFechaHasta.Text);

        //List<venCobro> _cobranzas = MetodosCobro.ObtenerRutasDeCobranzaParaMes(_inicioDeMes.Year, _inicioDeMes.Month, conVentor);
        List<venCobro> _cobranzas = MetodosCobro.ObtenerRutasDeCobranzaEntreFechas(_inicioDeMes, _finDeMes, conVentor);
        List<venCliente> _clientes = MetodosCliente.ObtenerTodos(conVentor);
        List<venDetalleReciboCobro> _detalleReciboCobro = MetodosDetalleReciboCobro.ObtenerTodos(conVentor);

        foreach (AjaxControlToolkit.TabPanel _tab in tabRutas.Tabs)
        {
            //// crea la línea en la tabla de resumen
            TableRow trResumenRuta = new TableRow { };
            trResumenRuta.Cells.Add(new TableCell { Text = ((CabeceraDeTabRuta)_tab.HeaderTemplate).CodigoRuta, HorizontalAlign = HorizontalAlign.Center, Width = new Unit(80), BorderWidth = new Unit(1) });
            tblResumenCobranza.Rows.Add(trResumenRuta);

            decimal _totalCuota = 0;
            decimal _totalAbono = 0;
            decimal _totalDiasCalle = 0;
            decimal _totalDiasCalleSinCadenas = 0;
            decimal _totalDiasCalleSoloCadenas = 0;
            decimal _cantidadFacturas = 0;
            decimal _cantidadFacturasSinCadenas = 0;
            decimal _cantidadFacturasSoloCadenas = 0;

            List<venCobro> _cobranzaDeRuta = _cobranzas.Where(cob => cob.CodiRuta.Trim() == _tab.ToolTip).OrderByDescending(cob => cob.NumeDocu).ToList();
            List<venCobro> _facturasParaRuta = _cobranzaDeRuta.Where(cob => cob.TipoDocu == "FA").ToList();
            List<venCobro> _otrosDocumentosParaRuta = _cobranzaDeRuta.Where(cob => cob.TipoDocu != "FA").ToList();
            List<venDetalleReciboCobro> _detalleReciboCobroParaRuta = _detalleReciboCobro.Where(detRec => detRec.CodiRuta.Trim() == _tab.ToolTip).ToList();

            try
            {
                //var x1 = _cobranzaDeRuta.Where(cob => cob.NumeDocu == "000071849").First();
                if (_tab.ToolTip == "04")
                {
                    var x2 = _cobranzas.Where(cob => cob.NumeDocu == "000071849").First();
                }
            }
            catch (Exception ex)
            {

            }
            //Table tblTotales = new Table { };
            //tblTotales.Font.Size = new FontUnit(8);
            //TableRow trTotales = new TableRow { };
            //TableCell tcTotalCuota = new TableCell { HorizontalAlign = HorizontalAlign.Center };
            //TableCell tcTotalAbonos = new TableCell { HorizontalAlign = HorizontalAlign.Center };
            //trTotales.Cells.AddRange(new TableCell[]
            //{
            //    new TableCell { Width = new Unit(460) },
            //    new TableCell { Text = "Totales:", Width = new Unit(100) },
            //    tcTotalCuota,
            //    tcTotalAbonos
            //});
            //tblTotales.Rows.Add(trTotales);

            Panel pnlFacturas = new Panel { BorderStyle = BorderStyle.None, ScrollBars = ScrollBars.Both, Height = new Unit(700) };
            Table tblFacturas = new Table { CellSpacing = 0, Width = new Unit(1150) };
            
            tblFacturas.Font.Size = new FontUnit(8);
            TableRow trEncabezado = new TableRow { BackColor = Color.FromName("#8db4e3") };
            trEncabezado.Font.Size = new FontUnit(8);
            trEncabezado.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Cliente", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Factura", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Fecha", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Cobrado", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Fecha de<br />recepción", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Fecha de<br />pago", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Días calle", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Días calle<br />sin cadenas", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Días calle<br />solo cadenas", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
            });
            tblFacturas.Rows.Add(trEncabezado);
            pnlFacturas.Controls.Add(tblFacturas);

            List<string> _idsMakro = _clientes.Where(cli => cli.NombreCliente.Contains("MAKRO")).Select(cli => cli.CodigoCliente).ToList();
            foreach (venCobro _factura in _facturasParaRuta.OrderBy(fact => fact.NumeDocu))
            {
                if (_factura.Fecha > _inicioDeMes)
                {

                }

                if (
                    //// si pertenece a makro no la muestra en el reporte
                    _idsMakro.Contains(_factura.CodiClie) ||
                    //// si esta pagada y no tiene fecha de cancelacion, tampoco la muestra en el reporte
                    (_factura.Monto - _factura.Abonos == 0 && _factura.FCancel.Value.Year == 1) ||
                    //// si la fecha de la factura es posterior al periodo solicitado, tampoco la muestra en el reporte
                    _factura.Fecha > _finDeMes
                    
                    )
                    continue;

                if(_factura.NumeDocu.Contains("71849"))
                {

                }

                if (true)
                {
                    List<venDetalleReciboCobro> _detalleReciboCobroParaRutaParaFactura =
                        _detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == _factura.NumeDocu && detRec.FCheque < _inicioDeMes).ToList();

                    TableRow trFactura = new TableRow {
                        BackColor = _detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == _factura.NumeDocu && detRec.FCheque < _inicioDeMes) ?
                                    Color.LightGray :
                                    Color.Transparent
                    };
                    trFactura.ForeColor = _factura.Abonos > 0 && _factura.Monto - _factura.Abonos > 80 ? Color.Red : Color.Black;

                    trFactura.Cells.Add(new TableCell
                    {
                        Text = _clientes.Where(cli => cli.CodigoCliente == _factura.CodiClie).Select(cli => cli.CodigoCliente + " - " + cli.NombreCliente).First(),
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Left,
                        Wrap = false,
                        //RowSpan = _otrosDocumentosParaRuta.Where(cob => cob.NumeAfec == _factura.NumeDocu).Count()
                    });
                    trFactura.Cells.Add(new TableCell { Text = _factura.NumeDocu, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(75), Wrap = false,
                        //RowSpan = _otrosDocumentosParaRuta.Where(cob => cob.NumeAfec == _factura.NumeDocu).Count()
                    });
                    trFactura.Cells.Add(new TableCell { Text = _factura.Fecha.ToShortDateString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center,
                        //RowSpan = _otrosDocumentosParaRuta.Where(cob => cob.NumeAfec == _factura.NumeDocu).Count()
                    });
                    trFactura.Cells.Add(new TableCell { Text = string.Format("{0:n2}", _factura.Monto), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right,
                        //RowSpan = _otrosDocumentosParaRuta.Where(cob => cob.NumeAfec == _factura.NumeDocu).Count()
                    });
                    trFactura.Cells.Add(new TableCell { Text = string.Format("{0:n2}", _factura.Abonos), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right,
                        //RowSpan = _otrosDocumentosParaRuta.Where(cob => cob.NumeAfec == _factura.NumeDocu).Count()
                    });
                    trFactura.Cells.Add(new TableCell {
                        Text = _factura.FechaCGS.Year > 1 ? _factura.FechaCGS.ToShortDateString() : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Width = new Unit(75),
                        //RowSpan = _otrosDocumentosParaRuta.Where(cob => cob.NumeAfec == _factura.NumeDocu).Count()
                    });
                    trFactura.Cells.Add(new TableCell {
                        Text = _detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == _factura.NumeDocu) ?
                               _detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == _factura.NumeDocu).Last().FCheque.Value.ToString("dd/MM/yyyy") :
                               "",
                        BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center,
                        //RowSpan = _otrosDocumentosParaRuta.Where(cob => cob.NumeAfec == _factura.NumeDocu).Count()
                    });
                    if (_factura.NumeDocu == "000080161")
                    {

                    }
                    trFactura.Cells.Add(new TableCell {
                        Text = _detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == _factura.NumeDocu) && _factura.FechaCGS.Year > 1 ?
                               _detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == _factura.NumeDocu).Last().FCheque.Value.Subtract(_factura.FechaCGS).ToString("dd") :
                               "",
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                        //RowSpan = _otrosDocumentosParaRuta.Where(cob => cob.NumeAfec == _factura.NumeDocu).Count()
                    });
                    trFactura.Cells.Add(new TableCell
                    {
                        Text = !(new string[] { "002", "003", "004", "005", "006", "007", "012", "015", "018", "019", "020", "021", "022", "023", "024", "025", "026" }.Contains(_clientes.Where(cli => cli.CodigoCliente == _factura.CodiClie).Select(cli => cli.CodiGcli).Last())) &&
                               _detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == _factura.NumeDocu) && _factura.FechaCGS.Year > 1 ?
                               _detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == _factura.NumeDocu).Last().FCheque.Value.Subtract(_factura.FechaCGS).ToString("dd") :
                               "",
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                        //RowSpan = _otrosDocumentosParaRuta.Where(cob => cob.NumeAfec == _factura.NumeDocu).Count()
                    });
                    trFactura.Cells.Add(new TableCell
                    {
                        Text = (new string[] { "002", "003", "004", "005", "006", "007", "012", "015", "018", "019", "020", "021", "022", "023", "024", "025", "026" }.Contains(_clientes.Where(cli => cli.CodigoCliente == _factura.CodiClie).Select(cli => cli.CodiGcli).Last())) &&
                               _detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == _factura.NumeDocu) && _factura.FechaCGS.Year > 1 ?
                               _detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == _factura.NumeDocu).Last().FCheque.Value.Subtract(_factura.FechaCGS).ToString("dd") :
                               "",
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                        //RowSpan = _otrosDocumentosParaRuta.Where(cob => cob.NumeAfec == _factura.NumeDocu).Count()
                    });

                    _totalCuota += _factura.Fecha < _inicioDeMes ? _factura.Monto : 0;
                    _totalAbono += //_factura.Monto - _factura.Abonos <= 80 &&
                                   _factura.Fecha < _finDeMes &&
                                   trFactura.BackColor == Color.Transparent ?
                                   _factura.Abonos : 0;
                    if (_detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == _factura.NumeDocu) && _factura.FechaCGS.Year > 1)
                    {
                        _totalDiasCalle += trFactura.BackColor == Color.Transparent ? decimal.Parse(_detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == _factura.NumeDocu).Last().FCheque.Value.Subtract(_factura.FechaCGS).ToString("dd")) : 0;
                        if (!(new string[] { "002", "003", "004", "005", "006", "007", "012", "015", "018", "019", "020", "021", "022", "023", "024", "025", "026" }.Contains(_clientes.Where(cli => cli.CodigoCliente == _factura.CodiClie).Select(cli => cli.CodiGcli).Last())))
                            _totalDiasCalleSinCadenas += trFactura.BackColor == Color.Transparent ? decimal.Parse(_detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == _factura.NumeDocu).Last().FCheque.Value.Subtract(_factura.FechaCGS).ToString("dd")) : 0;
                        else
                            _totalDiasCalleSoloCadenas += trFactura.BackColor == Color.Transparent ? decimal.Parse(_detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == _factura.NumeDocu).Last().FCheque.Value.Subtract(_factura.FechaCGS).ToString("dd")) : 0;
                    }
                    if (trFactura.BackColor == Color.Transparent && trFactura.Cells[7].Text != "")
                    {
                        _cantidadFacturas += 1;
                        if (!(new string[] { "002", "003", "004", "005", "006", "007", "012", "015", "018", "019", "020", "021", "022", "023", "024", "025", "026" }.Contains(_clientes.Where(cli => cli.CodigoCliente == _factura.CodiClie).Select(cli => cli.CodiGcli).Last())))
                            _cantidadFacturasSinCadenas += 1;
                        else
                            _cantidadFacturasSoloCadenas += 1;
                    }

                    tblFacturas.Rows.Add(trFactura);
                }
            }
            //tcTotalCuota.Text = string.Format("{0:n2}", _totalCuota);
            //tcTotalAbonos.Text = string.Format("{0:n2}", _totalAbono);

            //_tab.Controls.Add(tblTotales);
            _tab.Controls.Add(pnlFacturas);

            //// agrega la info a la tabla resumen
            trResumenRuta.Cells.Add(new TableCell { Text = string.Format("{0:n2}", _totalCuota), HorizontalAlign = HorizontalAlign.Right, Width = new Unit(80), BorderWidth = new Unit(1) });
            trResumenRuta.Cells.Add(new TableCell { Text = string.Format("{0:n2}", _totalAbono), HorizontalAlign = HorizontalAlign.Right, Width = new Unit(80), BorderWidth = new Unit(1) });
            trResumenRuta.Cells.Add(new TableCell { Text = _totalCuota > 0 ? string.Format("{0:p}", _totalAbono / _totalCuota) : "", HorizontalAlign = HorizontalAlign.Right, Width = new Unit(80), BorderWidth = new Unit(1) });
            trResumenRuta.Cells.Add(new TableCell { Text = _cantidadFacturas > 0 ? string.Format("{0:n2}", _totalDiasCalle / _cantidadFacturas) : "", HorizontalAlign = HorizontalAlign.Right, Width = new Unit(80), BorderWidth = new Unit(1) });
            trResumenRuta.Cells.Add(new TableCell { Text = _cantidadFacturasSinCadenas > 0 ? string.Format("{0:n2}", _totalDiasCalleSinCadenas / _cantidadFacturasSinCadenas) : "", HorizontalAlign = HorizontalAlign.Right, Width = new Unit(80), BorderWidth = new Unit(1) });
            trResumenRuta.Cells.Add(new TableCell { Text = _cantidadFacturasSoloCadenas > 0 ? string.Format("{0:n2}", _totalDiasCalleSoloCadenas / _cantidadFacturasSoloCadenas) : "", HorizontalAlign = HorizontalAlign.Right, Width = new Unit(80), BorderWidth = new Unit(1) });
        }
    }

    private void CargarRutasEnTabContainer()
    {
        List<venRuta> _rutas = MetodosRuta.ObtenerTodos(conVentor)
            //.Where(rut => new string[] { "01", "02", "03", "04", "05", "06", "07", "09", "15", "16", "17", "18", "19", "20" }.Contains(rut.CodigoRuta)).ToList();
            .Where(rut => new string[] { "01", "02", "03", "04", "05", "06", "07", "09", "13", "15", "16", "17", "18", "19", "20" }.Contains(rut.CodigoRuta)).ToList();

        if (User.Identity.Name.Split('\\').ElementAt(1).StartsWith("ruta"))
            _rutas = _rutas.Where(rut => User.Identity.Name.Split('\\').ElementAt(1).Contains(rut.CodigoRuta)).ToList();

        int _cantidadRutas = _rutas.Count;

        List<venUsuarioRuta> _usuarioRutas = MetodosUsuarioRuta.BuscarPorUsuario(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

        foreach (venRuta _ruta in _rutas)
        {
            if (!_usuarioRutas.Any(usu => usu.CodigoRuta == _ruta.CodigoRuta))
                continue;

            AjaxControlToolkit.TabPanel _tabRuta = new AjaxControlToolkit.TabPanel { ToolTip = _ruta.CodigoRuta };//HeaderText = "Ruta " + _ruta.CoditoRuta };
            CabeceraDeTabRuta _cabecera = new CabeceraDeTabRuta { CodigoRuta = "Ruta " + _ruta.CodigoRuta, Ancho = (1000 - (_cantidadRutas * 13)) / _cantidadRutas };
            _tabRuta.HeaderTemplate = _cabecera;
            tabRutas.Tabs.Add(_tabRuta);
        }
    }

    private class CabeceraDeTabRuta : ITemplate
    {
        public string CodigoRuta;
        public double Ancho;
        public void InstantiateIn(Control container)
        {
            Label lblHeader = new Label { Text = CodigoRuta, Width = new Unit(Ancho) };
            container.Controls.Add(lblHeader);
        }
    }
}