using Datos;
using Datos.General;
using Datos.Ventas;
using Dominio.General;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_EvaluacionClienteTrasnportista_ResultadoDeEvaluacionClienteTransportista : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo y ventas";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Resumen de evaluación de clientes a transportistas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.VenEvaluacionClienteTransportista.Substring(0, 1) == "1")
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
            txtDesde.Text = new DateTime(_hoy.Year, _hoy.Month, 1).ToShortDateString();

            drpTransporte.DataSource = MetodosTransporte.ObtenerTodos(conZupla).OrderBy(desp => desp.CodigoDeTransporte);
            drpTransporte.DataTextField = "CodigoDeTransporte";
            drpTransporte.DataValueField = "id";
            drpTransporte.DataBind();
            drpTransporte.Items.Insert(0, "Todos");
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        DateTime _hoy = DateTime.Today;
        List<venDespachador> _ocs = MetodosDespachador.ObtenerTodos(conZupla);
        List<venTransporte> _transportes = MetodosTransporte.ObtenerTodos(conZupla);
        List<venTransporteDespachador> _transporteDespachadores = MetodosTransporteDespachador.ObtenerTodos(conZupla);
        if(drpTransporte.SelectedIndex > 0)
        {
            _transportes = _transportes.Where(tra => tra.Id == int.Parse(drpTransporte.SelectedItem.Value)).ToList();
            _transporteDespachadores = _transporteDespachadores.Where(tra => tra.IdTransporte == int.Parse(drpTransporte.SelectedItem.Value)).ToList();
        }
        List<venGuia> _guias = MetodosGuia.BuscarPorRangoDeFecha(DateTime.Parse(txtDesde.Text), DateTime.Parse(txtHasta.Text), conZupla)
            .Where(guia => _transporteDespachadores.Select(tra => tra.CodiDesp).Contains(guia.Choferes)).ToList();
        List<venFactura> _facturas = new List<venFactura>();
        foreach (venGuia _guia in _guias)
            _facturas.AddRange(MetodosFactura.BuscarPorNumeGuia(_guia.NumeGuia, conZupla));
        List<venAspecto> _aspectos = MetodosAspecto.ObtenerTodos(conZupla);
        List<venEvaluacionClienteTransportista> _evaluaciones = MetodosEvaluacionClienteTransportista.ObtenerTodos(conZupla)
            .Where(eva => _guias.Select(guia => guia.NumeGuia).Contains(eva.Guia)).ToList();

        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de evaluaciones por transporte<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtDesde.Text + " - Hasta: " + txtHasta.Text + "</p><br />" });

        Table _tblAspectos = new Table();
        TableRow _trCabeceraDeAspectos = new TableRow { };
        _trCabeceraDeAspectos.Font.Size = new FontUnit(10);
        _trCabeceraDeAspectos.Cells.Add(new TableCell { Width = new Unit(200) });
        foreach (venAspecto _aspecto in _aspectos)
        {
            _trCabeceraDeAspectos.Cells.Add(new TableCell { Text = _aspecto.Descripcion, Wrap = true, Width = new Unit(150), VerticalAlign = VerticalAlign.Bottom });
        }
        _tblAspectos.Rows.Add(_trCabeceraDeAspectos);
        divReporte.Controls.Add(_tblAspectos);

        foreach (venTransporte _transporte in _transportes.OrderBy(prov => prov.CodigoDeTransporte))
        {
            int _sumaDeCalificaciones = 0;
            int _cuentaDeCalificaciones = 0;

            Table tblTransportes = new Table { CellSpacing = 0 };
            TableRow trTransporte = new TableRow { };
            trTransporte.Style.Add("border-bottom-style", "double");
            trTransporte.Style.Add("border-bottom-width", "1px");
            trTransporte.Cells.Add(new TableCell { Text = "Proveedor: ", HorizontalAlign = HorizontalAlign.Left });
            trTransporte.Cells.Add(new TableCell { Text = "<b>" + _transporte.CodigoDeTransporte + "</b>", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(750) });
            
            tblTransportes.Rows.Add(trTransporte);
            divReporte.Controls.Add(tblTransportes);

            List<venGuia> _guiasParaTransporte = _guias.Where(guia => _transporteDespachadores.Where(traDes => traDes.IdTransporte == _transporte.Id).Select(traDes => traDes.CodiDesp).Contains(guia.Choferes)).ToList();
            foreach (venGuia _guia in _guiasParaTransporte)
            {
                //if (_guia.NumeGuia != "000007019")
                //    continue;
                    Table tblGuia = new Table { };
                            TableRow _trGuia = new TableRow { };
                _trGuia.Style.Add("border-bottom-style", "double");
                _trGuia.Style.Add("border-bottom-width", "1px");
                _trGuia.Cells.Add(new TableCell { Text = "&nbsp;Guia: ", HorizontalAlign = HorizontalAlign.Left });
                _trGuia.Cells.Add(new TableCell { Text = "<b>" + _guia.NumeGuia + "</b>", HorizontalAlign = HorizontalAlign.Left });
                            tblGuia.Rows.Add(_trGuia);
                            divReporte.Controls.Add(tblGuia);

                foreach (venFactura _factura in _facturas.Where(fact => fact.NumeGuia == _guia.NumeGuia))
                {
                    Table tblFActura = new Table { };
                    TableRow _trFActura = new TableRow { };
                    _trFActura.Font.Size = new FontUnit(10);
                    _trFActura.Style.Add("border-bottom-style", "double");
                    _trFActura.Style.Add("border-bottom-width", "1px");
                    _trFActura.Cells.Add(new TableCell { Text = "&nbsp;&nbsp;Factura: ", HorizontalAlign = HorizontalAlign.Left });
                    _trFActura.Cells.Add(new TableCell { Text = "<b>" + _factura.NumeDocu + "</b>", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(130) });
                    _trFActura.Cells.Add(new TableCell { Text = _evaluaciones.Any(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu && eva.IdAspecto == 1) ?
                                                                _evaluaciones.First(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu && eva.IdAspecto == 1).Calificacion.ToString() : "", HorizontalAlign = HorizontalAlign.Center,
                        Width = new Unit(150)
                    });
                    _trFActura.Cells.Add(new TableCell
                    {
                        Text = _evaluaciones.Any(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu && eva.IdAspecto == 2) ?
                                                                _evaluaciones.First(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu && eva.IdAspecto == 2).Calificacion.ToString() : "",
                        HorizontalAlign = HorizontalAlign.Center,
                        Width = new Unit(150)
                    });
                    _trFActura.Cells.Add(new TableCell
                    {
                        Text = _evaluaciones.Any(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu && eva.IdAspecto == 3) ?
                                                                _evaluaciones.First(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu && eva.IdAspecto == 3).Calificacion.ToString() : "",
                        HorizontalAlign = HorizontalAlign.Center,
                        Width = new Unit(150)
                    });
                    _trFActura.Cells.Add(new TableCell
                    {
                        Text = _evaluaciones.Any(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu && eva.IdAspecto == 4) ?
                                                                _evaluaciones.First(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu && eva.IdAspecto == 4).Calificacion.ToString() : "",
                        HorizontalAlign = HorizontalAlign.Center,
                        Width = new Unit(150)
                    });

                    if(_evaluaciones.Any(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu))
                    {
                        _cuentaDeCalificaciones += _evaluaciones.Count(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu);
                        _sumaDeCalificaciones += _evaluaciones.Where(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu).Sum(eva => eva.Calificacion);
                    }

                    tblFActura.Rows.Add(_trFActura);
                    divReporte.Controls.Add(tblFActura);

                    //Table tblAspecto = new Table { };
                    //foreach (venAspecto _aspecto in _aspectos)
                    //{
                    //    int _calificacion = _evaluaciones.Any(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id) ?
                    //                               _evaluaciones.First(eva => eva.Guia == _guia.NumeGuia && eva.Factura == _factura.NumeDocu && eva.IdAspecto == _aspecto.Id).Calificacion :
                    //                               0;
                    //    _sumaDeCalificaciones += _calificacion;
                    //    _cuentaDeCalificaciones += 1;

                    //    TableRow _trAspecto = new TableRow { };
                    //    _trAspecto.Font.Size = new FontUnit(10);
                    //    _trAspecto.Cells.AddRange(new TableCell[]
                    //    {
                    //        new TableCell { Text = _aspecto.Descripcion },
                    //        new TableCell { Text = _calificacion.ToString(), Width = new Unit(50), HorizontalAlign = HorizontalAlign.Right }
                    //    });
                    //    tblAspecto.Rows.Add(_trAspecto);
                    //}
                    //divReporte.Controls.Add(tblAspecto);
                }
            }
            trTransporte.Cells.Add(new TableCell { Text = _cuentaDeCalificaciones > 0 ? string.Format("{0:n2}", (decimal)_sumaDeCalificaciones / (decimal)_cuentaDeCalificaciones) : "", HorizontalAlign = HorizontalAlign.Center });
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
}