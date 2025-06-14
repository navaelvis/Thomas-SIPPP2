using Datos;
using Datos.General;
using Datos.Ventas;
using Dominio.General;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;
using Transversal.Utilidades;

public partial class Ventas_Cobranza_AvisoDeCobranza : System.Web.UI.Page
{
    private Conexion conVentor = new Conexion(TipoBaseDatos.MySql);
    private List<string> _avisoDeCobroChksChecked = new List<string>();
    List<venRuta> _rutas = new List<venRuta>();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Aviso de cobro" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conVentor);

            if (_usuario != null && _usuario.VenAvisoDeCobro.Substring(1, 1) == "1")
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

        if (Session["_avisoDeCobroChksChecked"] == null)
            Session.Add("_avisoDeCobroChksChecked", _avisoDeCobroChksChecked);
        else
            _avisoDeCobroChksChecked = (List<string>)Session["_avisoDeCobroChksChecked"];

        //// Application state


        _rutas = MetodosRuta.ObtenerTodos(conVentor)
            //.Where(rut => new string[] { "01", "02", "03", "04", "05", "06", "07", "09", "14", "15", "16", "17", "18", "19", "20" }.Contains(rut.CodigoRuta)).ToList();
            .Where(rut => new string[] { "01", "02", "03", "04", "05", "06", "07", "09", "13", "14", "15", "16", "17", "18", "19", "20" }.Contains(rut.CodigoRuta)).ToList();

        CargarRutasEnTabContainer();

        if (!IsPostBack)
        {
            
        }

        CargarDatosDeCobranza();
        
        lblInfo.Text = "";
    }

    private void CargarRutasEnTabContainer()
    {
        
        int _cantidadRutas = _rutas.Count;

        foreach (venRuta _ruta in _rutas)
        {
            AjaxControlToolkit.TabPanel _tabRuta = new AjaxControlToolkit.TabPanel { ToolTip = _ruta.CodigoRuta };//HeaderText = "Ruta " + _ruta.CoditoRuta };
            //CabeceraDeTabRuta _cabecera = new CabeceraDeTabRuta { CodigoRuta = "Ruta " + _ruta.CodigoRuta, Ancho = (1000 - (_cantidadRutas * 13)) / _cantidadRutas };
            CabeceraDeTabRuta _cabecera = new CabeceraDeTabRuta { CodigoRuta = "Ruta " + _ruta.CodigoRuta, Ancho = (1000 - (_cantidadRutas * 10)) / _cantidadRutas };
            _tabRuta.HeaderTemplate = _cabecera;
            _tabRuta.Width = new Unit(1500);
            tabRutas.Tabs.Add(_tabRuta);
        }
    }

    private void CargarDatosDeCobranza()
    {
        //DateTime _inicioDeMes = DateTime.Parse(txtFechaDesde.Text);
        //DateTime _finDeMes = new DateTime(DateTime.Now.Month == 1 ? DateTime.Now.Year - 1 : DateTime.Now.Year,
        //                                  DateTime.Now.Month == 1 ? 12 : DateTime.Now.Month - 1,
        //                                  DateTime.DaysInMonth(DateTime.Now.Month == 1 ? DateTime.Now.Year - 1 : DateTime.Now.Year, DateTime.Now.Month == 1 ? 12 : DateTime.Now.Month - 1));
        DateTime _finDeMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));

        List<venCobro> _cobranzas = MetodosCobro.ObtenerTodosConPendientePoCobro(conVentor);
        List<venCliente> _clientes = MetodosCliente.ObtenerTodosConDiasCredito(conVentor);
        List<venDetalleReciboCobro> _detalleReciboCobro = MetodosDetalleReciboCobro.ObtenerTodos(conVentor);

        foreach (AjaxControlToolkit.TabPanel _tab in tabRutas.Tabs)
        {
            decimal _totalAbono = 0;

            List<venCobro> _cobranzaDeRuta = _cobranzas.Where(cob => cob.CodiRuta.Trim() == _tab.ToolTip).OrderByDescending(cob => cob.NumeDocu).ToList();
            List<venCobro> _facturasParaRuta = _cobranzaDeRuta.Where(cob => cob.TipoDocu == "FA").ToList();
            List<venCobro> _otrosDocumentosParaRuta = _cobranzaDeRuta.Where(cob => cob.TipoDocu != "FA").ToList();
            List<venDetalleReciboCobro> _detalleReciboCobroParaRuta = _detalleReciboCobro.Where(detRec => detRec.CodiRuta.Trim() == _tab.ToolTip).ToList();

            Panel pnlFacturas = new Panel { BorderStyle = BorderStyle.None, ScrollBars = ScrollBars.Vertical, Height = new Unit(700), Width = new Unit(1200), HorizontalAlign = HorizontalAlign.Left };
            Table tblFacturas = new Table { CellSpacing = 0, HorizontalAlign = HorizontalAlign.Left, Width = new Unit(1150) };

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
                new TableCell { Text = "Condición<br />de<br />pago", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Días de<br />crédito", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Fecha de<br />vencimiento", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
            });
            tblFacturas.Rows.Add(trEncabezado);
            pnlFacturas.Controls.Add(tblFacturas);
            
            List<string> _idsMakro = _clientes.Where(cli => cli.NombreCliente.Contains("MAKRO")).Select(cli => cli.CodigoCliente).ToList();
            foreach (venCobro _factura in _facturasParaRuta.OrderBy(fact => fact.NumeDocu))
            {
                /// TODO: Ocultar facturas con diferencias en pago al donle del monto
                ////if (_factura.Monto - _factura.Abonos < (_factura.Monto * (decimal)1.5 * -1))
                ///       Validar envio de correo con facturas sin fechaCGS
                ///       Guardar una semana los datos de envio de correo
                if (_factura.NumeDocu.Contains("69052"))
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
                
                if (true)//_factura.FechaCGS > new DateTime(1,1,1))
                {
                    venCliente _cliente = _clientes.Where(cli => cli.CodigoCliente == _factura.CodiClie && cli.CodigoRuta.Trim() == _factura.CodiRuta.Trim())
                        .Single();
                    TableRow trFactura = new TableRow
                    {
                        //BackColor = _detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == _factura.NumeDocu && detRec.FCheque < _inicioDeMes) ?
                        BackColor = _detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == _factura.NumeDocu) ?
                                    Color.LightGray :
                                    Color.Transparent
                    };
                    trFactura.ForeColor = _factura.Abonos > 0 && _factura.Monto - _factura.Abonos > 80 ? Color.Red : Color.Black;
                    trFactura.Font.Size = new FontUnit(8);

                    trFactura.Cells.Add(new TableCell
                    {
                        Text = _clientes.Where(cli => cli.CodigoCliente == _factura.CodiClie).Select(cli => cli.CodigoCliente + " - " + cli.NombreCliente.Trim(new char[] { ' ' })).First().Trim(),
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Left,
                        Wrap = false,
                        ToolTip = _clientes.Where(cli => cli.CodigoCliente == _factura.CodiClie).Select(cli => cli.Email1 + " - " + cli.Email2).First()
                    });
                    trFactura.Cells.Add(new TableCell
                    {
                        Text = _factura.NumeDocu,
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                        Width = new Unit(75),
                        Wrap = false
                    });
                    trFactura.Cells.Add(new TableCell
                    {
                        Text = _factura.Fecha.ToShortDateString(),
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                        Width = new Unit(75),
                    });
                    trFactura.Cells.Add(new TableCell
                    {
                        Text = string.Format("{0:n2}", _factura.Monto),
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Right,
                        Width = new Unit(80),
                    });
                    trFactura.Cells.Add(new TableCell
                    {
                        Text = string.Format("{0:n2}", _factura.Abonos),
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Right,
                        Width = new Unit(80),
                    });
                    trFactura.Cells.Add(new TableCell
                    {
                        Text = _factura.FechaCGS.Year > 1 ? _factura.FechaCGS.ToShortDateString() : "",
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                        Width = new Unit(80),
                    });
                    trFactura.Cells.Add(new TableCell
                    {
                        Text = _cliente.DiasCred > 0 ? "CRE" : "CON",
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                    });
                    trFactura.Cells.Add(new TableCell
                    {
                        Text = _cliente.DiasCred > 0 ?
                               _cliente.DiasCred.ToString() : "",
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                    });
                    trFactura.Cells.Add(new TableCell
                    {
                        Text = _cliente.DiasCred > 0 ?
                               _factura.FechaCGS.AddDays((double)_cliente.DiasCred).ToShortDateString() : "",
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                    });
                    //// crea el checkbox para enviar correo y lo inserta en la celda
                    CheckBox chkEnviarCorreo = new CheckBox { ID = "chkEnviarCorreo" + _factura.NumeDocu, ToolTip = _factura.CodiRuta.Trim() };//, AutoPostBack = true };
                    if ((IsPostBack && Request.Form[1].Contains(chkEnviarCorreo.ID)) || _avisoDeCobroChksChecked.Contains(chkEnviarCorreo.ID))
                        chkEnviarCorreo.Visible = false;
                    //chkEnviarCorreo.CheckedChanged += chkEnviarCorreo_CheckedChanged;
                    TableCell tcEnviarCorreo = new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center };
                    tcEnviarCorreo.Controls.Add(chkEnviarCorreo);
                    trFactura.Cells.Add(tcEnviarCorreo);

                    _totalAbono += _factura.Fecha < _finDeMes &&
                                   trFactura.BackColor == Color.Transparent ?
                                   _factura.Abonos : 0;
                    //if (_detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == _factura.NumeDocu) && _factura.FechaCGS.Year > 1)
                    //{
                    //    _totalDiasCalle += trFactura.BackColor == Color.Transparent ? decimal.Parse(_detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == _factura.NumeDocu).Last().FCheque.Value.Subtract(_factura.FechaCGS).ToString("dd")) : 0;
                    //    if (!(new string[] { "002", "003", "004", "005", "006", "007", "012", "015", "018", "019", "020", "021", "022", "023", "024", "025", "026" }.Contains(_clientes.Where(cli => cli.CodigoCliente == _factura.CodiClie).Select(cli => cli.CodiGcli).Last())))
                    //        _totalDiasCalleSinCadenas += trFactura.BackColor == Color.Transparent ? decimal.Parse(_detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == _factura.NumeDocu).Last().FCheque.Value.Subtract(_factura.FechaCGS).ToString("dd")) : 0;
                    //    else
                    //        _totalDiasCalleSoloCadenas += trFactura.BackColor == Color.Transparent ? decimal.Parse(_detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == _factura.NumeDocu).Last().FCheque.Value.Subtract(_factura.FechaCGS).ToString("dd")) : 0;
                    //}
                    //if (trFactura.BackColor == Color.Transparent && trFactura.Cells[7].Text != "")
                    //{
                    //    _cantidadFacturas += 1;
                    //    if (!(new string[] { "002", "003", "004", "005", "006", "007", "012", "015", "018", "019", "020", "021", "022", "023", "024", "025", "026" }.Contains(_clientes.Where(cli => cli.CodigoCliente == _factura.CodiClie).Select(cli => cli.CodiGcli).Last())))
                    //        _cantidadFacturasSinCadenas += 1;
                    //    else
                    //        _cantidadFacturasSoloCadenas += 1;
                    //}

                    tblFacturas.Rows.Add(trFactura);
                }
            }

            //TableRow tr = new TableRow { };
            //TableCell tc = new TableCell { HorizontalAlign = HorizontalAlign.Center };

            //
            //btnEnviarCorreos.Click += btnEnviarCorreos_Click;

            //tc.Controls.Add(
            //tr.Controls.Add(tc);
            //tblFacturas.Controls.Add(tr);

            _tab.Controls.Add(pnlFacturas);

            Button btnEnviarCorreos = new Button { ID = "btnEnviarCirreosDeRuta" + _tab.ToolTip, Text = "Enviar correos" };
            btnEnviarCorreos.Click += btnEnviarCorreos_Click;
            _tab.Controls.Add(new LiteralControl { Text = "<br />" });
            _tab.Controls.Add(btnEnviarCorreos);
        }
    }

    void btnEnviarCorreos_Click(object sender, EventArgs e)
    {
        Table tbl = (Table)(((Button)sender).Parent).Controls[1].Controls[0];

        foreach (TableRow _linea in tbl.Rows)
        {
            if (tbl.Rows.GetRowIndex(_linea) == 0)
                continue;

            if (((CheckBox)_linea.Cells[9].Controls[0]).Checked)
            {
                chkEnviarCorreo_CheckedChanged(_linea.Cells[9].Controls[0], e);
            }
        }
    }

    void chkEnviarCorreo_CheckedChanged(object sender, EventArgs e)
    {
        if (true)
        {
            _avisoDeCobroChksChecked.Add(((CheckBox)sender).ID);

            TableCell tcEnviarCorreo = (TableCell)((CheckBox)sender).Parent;
            tcEnviarCorreo.Text = "";
            

            TableRow trFactura = (TableRow)tcEnviarCorreo.Parent;
            try
            {
                Utilidades.EnviarCorreoDeCrobro(
                //EnviarCorreoDeCrobro(
                    trFactura.Cells[0].Text.Substring(9),
                    trFactura.Cells[0].ToolTip.Split('-').ElementAt(0),
                    trFactura.Cells[0].ToolTip.Split('-').ElementAt(1),
                    //"",
                    //"enava@zupla.com.ve",
                    trFactura.Cells[1].Text,
                    trFactura.Cells[2].Text,
                    trFactura.Cells[3].Text,
                    trFactura.Cells[8].Text,
                    "",
                    _rutas.Any(rut => rut.CodigoRuta == ((CheckBox)sender).ToolTip) ? _rutas.Where(rut => rut.CodigoRuta == ((CheckBox)sender).ToolTip).First().NombreVendedor : "",
                    _rutas.Any(rut => rut.CodigoRuta == ((CheckBox)sender).ToolTip) ? _rutas.Where(rut => rut.CodigoRuta == ((CheckBox)sender).ToolTip).First().Televend : "",
                    _rutas.FirstOrDefault(rut => rut.CodigoRuta == ((CheckBox)sender).ToolTip) != null && _rutas.Where(rut => rut.CodigoRuta == ((CheckBox)sender).ToolTip).First().Email != "" ?
                        _rutas.Where(rut => rut.CodigoRuta == ((CheckBox)sender).ToolTip).First().Email : "rtorrealba@zupla.com.ve"
                        );

                tcEnviarCorreo.BackColor = Color.Green;
            }
            catch (Exception ex)
            {
                tcEnviarCorreo.BackColor = Color.Orange;

                lblInfo.Text = ex.Message;
                lblInfo.ForeColor = Color.Red;
            }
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