using AjaxControlToolkit;
using Datos;
using Datos.General;
using Datos.Ventas;
using Dominio.General;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_CuotasPorRutaPorCategoria : System.Web.UI.Page
{
    private Conexion conVentor = new Conexion(TipoBaseDatos.MySql);
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Cuotas y resultados por rutas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conVentor);

            if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\enava", "ZUPLA\\rtorrealba", "ZUPLA\\jferrer", "ZUPLA\\mbracho", "ZUPLA\\juzcategui", "ZUPLA\\kgutierrez", "ZUPLA\\kpaz" }.Contains(User.Identity.Name))
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (_usuario != null && _usuario.ResultadosRutas.Substring(0, 1) == "1")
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

        CrearPlantillasPorRuta();

        DateTime hoy = DateTime.Now;
        if (!Page.IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;
        }
    }

    private void CrearPlantillasPorRuta()
    {
        List<venRuta> _rutas = MetodosRuta.ObtenerTodos(conVentor);
        _rutas = _rutas.Any(rut => User.Identity.Name.Split('\\').ElementAt(1).Contains(rut.CodigoRuta)) ?
            _rutas.Where(rut => User.Identity.Name.Split('\\').ElementAt(1).Contains(rut.CodigoRuta)).ToList() :
            _rutas;
        List<venUsuarioRuta> _usuarioRutas = MetodosUsuarioRuta.BuscarPorUsuario(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

        foreach (venRuta _ruta in _rutas)
        {
            ////// esconde la ruta 17 a petición de Roscybel Torrealba
            //if (_ruta.CodigoRuta == "17")
            //    continue;

            if (!_usuarioRutas.Any(usu => usu.CodigoRuta == _ruta.CodigoRuta))
                continue;

            AjaxControlToolkit.TabPanel tabRuta = new AjaxControlToolkit.TabPanel { ID = "Ruta" + _ruta.CodigoRuta, HeaderText = "Ruta" + _ruta.CodigoRuta };
            string ruta = "Ruta" + _ruta.CodigoRuta;
            Button btnConsultar = new Button { ID = "btnConsultar" + ruta, Text = "Consultar" };
            btnConsultar.Click += btnConsultar_Click;

            // construir tabla
            Table tblRuta = new Table { ID = "tbl" + ruta, CellSpacing = 0 };
            tblRuta.Font.Size = new FontUnit(8);

            TableRow trHeader = new TableRow { HorizontalAlign = HorizontalAlign.Center };
            TableCell tc2 = new TableCell { };
            TableCell tc3 = new TableCell { Text = "Ventas", BackColor = System.Drawing.Color.FromArgb(146, 208, 80), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc4 = new TableCell { Text = "Activación", BackColor = System.Drawing.Color.FromArgb(255, 192, 0), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            trHeader.Cells.Add(tc2);
            trHeader.Cells.Add(tc3);
            trHeader.Cells.Add(tc4);

            TableRow trCategoria = new TableRow { HorizontalAlign = HorizontalAlign.Center };
            TableCell tc5 = new TableCell { Text = "Categorías", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tcVentasPorCategoria = new TableCell { ID = "tcVentasPorCategoria" + ruta, BorderStyle = BorderStyle.Groove, BorderWidth = 1, VerticalAlign = VerticalAlign.Top };
            TableCell tcActivacionPorCategoria = new TableCell { ID = "tcActivacionPorCategoria" + ruta, BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            trCategoria.Cells.Add(tc5);
            trCategoria.Cells.Add(tcVentasPorCategoria);
            trCategoria.Cells.Add(tcActivacionPorCategoria);

            //// tabla para ventas por categoria
            Table tblVentasPorCategoria = new Table { CellSpacing = 0 };
            TableRow trVentasPorCategoriaHeader = new TableRow { BackColor = System.Drawing.Color.FromArgb(141, 180, 227) };
            trVentasPorCategoriaHeader.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Canal", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Cajas vendidas", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "%", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
            });
            tblVentasPorCategoria.Rows.Add(trVentasPorCategoriaHeader);
            tcVentasPorCategoria.Controls.Add(tblVentasPorCategoria);
            //// tabla para activación por categoria
            Table tblActivacionPorCategoria = new Table { CellSpacing = 0 };
            TableRow trActivacionPorCategoriaHeader = new TableRow { BackColor = System.Drawing.Color.FromArgb(141, 180, 227) };
            trActivacionPorCategoriaHeader.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Canal", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Clientes", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Activación", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "%", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
            });
            tblActivacionPorCategoria.Rows.Add(trActivacionPorCategoriaHeader);
            tcActivacionPorCategoria.Controls.Add(tblActivacionPorCategoria);

            TableRow trEstado = new TableRow { HorizontalAlign = HorizontalAlign.Center };
            TableCell tc8 = new TableCell { Text = "Estado", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tcVentasPorEstado = new TableCell { ID = "tcVentasPorEstado" + ruta, BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tcActivacionPorEstado = new TableCell { ID = "tcActivacionPorEstado" + ruta, BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            trEstado.Cells.Add(tc8);
            trEstado.Cells.Add(tcVentasPorEstado);
            trEstado.Cells.Add(tcActivacionPorEstado);

            //// tabla para ventas por categoria
            Table tblVentasPorEstado = new Table { CellSpacing = 0 };
            TableRow trVentasPorEstadoHeader = new TableRow { BackColor = System.Drawing.Color.FromArgb(141, 180, 227) };
            trVentasPorEstadoHeader.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Canal", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Cajas vendidas", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "%", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
            });
            tblVentasPorEstado.Rows.Add(trVentasPorEstadoHeader);
            tcVentasPorEstado.Controls.Add(tblVentasPorEstado);

            tblRuta.Rows.Add(trHeader);
            tblRuta.Rows.Add(trCategoria);
            tblRuta.Rows.Add(trEstado);

            // agrega el botón y la tabla al tab
            tabRuta.Controls.Add(btnConsultar);
            tabRuta.Controls.Add(new LiteralControl("<br />"));
            tabRuta.Controls.Add(new LiteralControl("<br />"));
            tabRuta.Controls.Add(tblRuta);

            // agrega el tab a tabContainer
            tabRutas.Tabs.Add(tabRuta);
        }
    }

    void btnConsultar_Click(object sender, EventArgs e)
    {
        Table tblRuta = (Table)((TabPanel)((Button)sender).Parent).Controls[3];
        string _idRuta = ((Button)sender).ID.Substring(12);
        string _codiRuta = ((Button)sender).ID.Substring(16);

        List<venFactura> _facturaParaRutaEnMes = MetodosFactura.BuscarPorMesRuta(
            int.Parse(txtAno.Text),
            drpMes.SelectedIndex + 1,
            _codiRuta,
            conVentor);
        List<venCliente> _clientes = MetodosCliente.BuscarPorRuta(_codiRuta, conVentor).OrderBy(cli => cli.CodigoCliente).ToList();
        DataTable _DtCliente = new DataTable();
        _DtCliente.Columns.Add("Cliente");
        _DtCliente.Columns.Add("GrupoCliente");

        #region Mariangela
        if (txtAno.Text == "2017" && drpMes.Text == "Abril" ||
            txtAno.Text == "2017" && drpMes.Text == "Julio")
            //_facturaParaRutaEnMes = _facturaParaRutaEnMes.Where(fac => fac.NumeDocu != "000053946").ToList();
            _facturaParaRutaEnMes = _facturaParaRutaEnMes.Where(fac => !new string[] { "000053946", "000054464" }.Contains(fac.NumeDocu)).ToList();
        #endregion


        List<venTipoCliente> _tiposCliente = MetodosTipoCliente.ObtenerTodos(conVentor);
        List<venGrupoCliente> _gruposCliente = MetodosGrupoCliente.ObtenerTodos(conVentor);
        List<venEstado> _estados = MetodosEstado.ObtenerTodos(conVentor);
        
        int _sumaCajasVendidas = 0;
        foreach (venFactura _factura in _facturaParaRutaEnMes)
        {
            foreach (venFacturaDetalle _detalle in _factura.Detalles)
            {
                if (_factura.TipoDocu == "FA")
                    _sumaCajasVendidas += (_detalle.Cajas);
                else if (_factura.TipoDocu == "DV")
                    _sumaCajasVendidas += (_detalle.Cajas * -1);
            }
        }
        int _sumaClientesActivados = _facturaParaRutaEnMes.Where(fac => fac.TipoDocu == "FA").GroupBy(fac => fac.CodiClie).Count();
        int _sumaDevolucionesCompletas = 0;
        _facturaParaRutaEnMes.Where(doc => doc.TipoDocu == "DV").ToList().ForEach(dev =>
        {
            decimal _cajasDevolucion = dev.Detalles.Sum(facDet => facDet.Cajas);

            if (_facturaParaRutaEnMes.Any(fac => fac.TipoDocu == "FA" && fac.NumeDocu == dev.NumeFact))
            {
                decimal _cajasFactura = _facturaParaRutaEnMes.Where(fac => fac.TipoDocu == "FA" && fac.NumeDocu == dev.NumeFact).Sum(fac => fac.Detalles.Sum(facDet => facDet.Cajas));

                int _facturasParaElCliente = _facturaParaRutaEnMes.Count(fac => fac.CodiClie == dev.CodiClie && fac.TipoDocu == "FA");
                int _devolucionesParaElCliente = _facturaParaRutaEnMes.Count(fac => fac.CodiClie == dev.CodiClie && fac.TipoDocu == "DV");
                if (_cajasDevolucion >= _cajasFactura &&
                        _facturasParaElCliente <= _devolucionesParaElCliente
                        )
                    _sumaDevolucionesCompletas += 1;
            }
            else
            {
                venFactura _factura = MetodosFactura.BuscarPorNumeDocuRuta(dev.NumeFact, _codiRuta, conVentor);

                ////// para depurar
                //if (_clientes.Any(cli => _gruposCliente.Where(gcli => gcli.GrupClie.Contains("MAY")).Select(gcli => gcli.CodiGcli).Contains(cli.CodiGcli)))
                //{

                //}
                //int _facturasParaElCliente = _facturaParaRutaEnMes.Count(fac => fac.CodiClie == dev.CodiClie && fac.TipoDocu == "FA");
                //int _devolucionesParaElCliente = _facturaParaRutaEnMes.Count(fac => fac.CodiClie == dev.CodiClie && fac.TipoDocu == "DV");
                //decimal _cajasFactura = _factura.Detalles.Sum(facDet => facDet.Cajas);
                //if (_cajasDevolucion >= _cajasFactura &&
                //    _facturasParaElCliente <= _devolucionesParaElCliente
                //    )
                //    _sumaDevolucionesCompletas += 1;
            }
        });
            

        #region Ventas por categoría
        foreach (venGrupoCliente _grupoCliente in _gruposCliente)//.Where(gru => gru.CodiGcli == "014"))
        {
            ////// salta categorias con ventas cero
            //if (!_facturaParaRutaEnMes.Any(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiGcli).Contains(_grupoCliente.CodiGcli)))
            //    continue;
            if (!_clientes.Any(cli => cli.CodiGcli == _grupoCliente.CodiGcli && cli.Rutas.Any(cliRut => cliRut.CodigoRuta == _codiRuta)))
                continue;

            _clientes.Where(x => x.CodiGcli == _grupoCliente.CodiGcli).ToList().ForEach(x => _DtCliente.Rows.Add(x.NombreCliente, _grupoCliente.GrupClie));
            var x1 = _clientes.Where(cli => cli.CodiGcli == _grupoCliente.CodiGcli && cli.Rutas.Any(cliRut => cliRut.CodigoRuta == _codiRuta)).Select(cli => cli.CodigoCliente).ToList();
            var x2 = _facturaParaRutaEnMes.Where(fac => x1.Contains(fac.CodiClie)).ToList();
            var x3 = _facturaParaRutaEnMes.Where(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiGcli).Contains(_grupoCliente.CodiGcli)).ToList();
            var x4 = x3.Where(fac => fac.TipoDocu == "FA").Sum(fac => fac.Detalles.Sum(det => det.Cajas) * (fac.TipoDocu == "DV" ? -1 : 1));
            TableRow trTipoCliente = new TableRow { };
            trTipoCliente.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = _grupoCliente.GrupClie, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = string.Format("{0:n0}", _facturaParaRutaEnMes.Where(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiGcli).Contains(_grupoCliente.CodiGcli))
                                                                                    .Sum(fac => fac.Detalles.Sum(det => det.Cajas) * (fac.TipoDocu == "DV" ? -1 : 1))),
                                BorderWidth = new Unit(1),
                                HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = string.Format("{0:p}", _facturaParaRutaEnMes.Where(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiGcli).Contains(_grupoCliente.CodiGcli))
                                                                                    .Sum(fac => fac.Detalles.Sum(det => det.Cajas) * (fac.TipoDocu == "DV" ? -1 : 1)) / (decimal)_sumaCajasVendidas),
                                BorderWidth = new Unit(1),
                                HorizontalAlign = HorizontalAlign.Center }
            });
            ((Table)tblRuta.Rows[1].Cells[1].Controls[0]).Rows.Add(trTipoCliente);
        }
        TableRow trTotalVentas = new TableRow { BackColor = System.Drawing.Color.FromArgb(141, 180, 227) };
        trTotalVentas.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _sumaCajasVendidas.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });
        ((Table)tblRuta.Rows[1].Cells[1].Controls[0]).Rows.Add(trTotalVentas);
        #endregion
        #region Activación por categoría
        foreach (var _grupoCliente in _gruposCliente)
        {
            //// para depurar
            if (_grupoCliente.GrupClie.Contains("MAY"))
            {

            }
            //if (!_facturaParaRutaEnMes.Any(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiGcli).Contains(_grupoCliente.CodiGcli)))
            //    continue;
            if (_clientes.Count(cli => cli.CodiGcli == _grupoCliente.CodiGcli) <= 0)
                continue;

            //// busca devoluciones completas para el grupo
            int _sumaDevolucionesCompletasParaElGrupo = 0;
            List<venFactura> _devolucionesParaElGrupo = _facturaParaRutaEnMes.Where(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie && fac.TipoDocu == "DV").Select(cli => cli.CodiGcli).Contains(_grupoCliente.CodiGcli))
                //.OrderBy(fac => fac.CodiClie)
                                                                                    //.Select(fac => new { Codigo = fac.CodiClie + "-" + fac.TipoDocu })
                                                                                    .ToList();
            _devolucionesParaElGrupo.ForEach(dev =>
            {
                decimal _cajasDevolucion = dev.Detalles.Sum(facDet => facDet.Cajas);

                if (_facturaParaRutaEnMes.Any(fac => fac.TipoDocu == "FA" && fac.NumeDocu == dev.NumeFact))
                {
                    decimal _cajasFactura = _facturaParaRutaEnMes.Where(fac => fac.TipoDocu == "FA" && fac.NumeDocu == dev.NumeFact).Sum(fac => fac.Detalles.Sum(facDet => facDet.Cajas));

                    int _facturasParaElCliente = _facturaParaRutaEnMes.Count(fac => fac.CodiClie == dev.CodiClie && fac.TipoDocu == "FA");
                    int _devolucionesParaElCliente = _facturaParaRutaEnMes.Count(fac => fac.CodiClie == dev.CodiClie && fac.TipoDocu == "DV");
                    if (_cajasDevolucion >= _cajasFactura &&
                        _facturasParaElCliente <= _devolucionesParaElCliente
                        )
                    {
                        _sumaDevolucionesCompletasParaElGrupo += 1;
                        _sumaDevolucionesCompletas += _sumaDevolucionesCompletasParaElGrupo;
                    }
                }
                else
                {
                    venFactura _factura = MetodosFactura.BuscarPorNumeDocuRuta(dev.NumeFact, _codiRuta, conVentor);

                    decimal _cajasFactura = _factura.Detalles.Sum(facDet => facDet.Cajas);
                    if (_cajasDevolucion >= _cajasFactura)
                        _sumaDevolucionesCompletasParaElGrupo += 1;
                }
            });

            int x = _facturaParaRutaEnMes.Any(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiGcli).Contains(_grupoCliente.CodiGcli)) ?
                    _facturaParaRutaEnMes.Where(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiGcli).Contains(_grupoCliente.CodiGcli) && fac.TipoDocu == "FA")
                                                                                    .Select(fac => fac.CodiClie).Distinct().Count() :
                                                                                    0;
            TableRow trTipoCliente = new TableRow { };
            trTipoCliente.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = _grupoCliente.GrupClie, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = string.Format("{0:n0}", _clientes.Count(cli => cli.CodiGcli == _grupoCliente.CodiGcli)), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = _facturaParaRutaEnMes.Any(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiGcli).Contains(_grupoCliente.CodiGcli)) ?
                    string.Format("{0:n0}", _facturaParaRutaEnMes.Where(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiGcli).Contains(_grupoCliente.CodiGcli) && fac.TipoDocu == "FA")
                                                                                    .Select(fac => fac.CodiClie).Distinct().Count() - _sumaDevolucionesCompletasParaElGrupo) :
                                                                                    "0",
                                BorderWidth = new Unit(1),
                                HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = _facturaParaRutaEnMes.Any(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiGcli).Contains(_grupoCliente.CodiGcli)) ? 
                    string.Format("{0:p}", (_facturaParaRutaEnMes.Where(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiGcli).Contains(_grupoCliente.CodiGcli) && fac.TipoDocu == "FA")
                                                                                    .Select(fac => fac.CodiClie).Distinct().Count()  - _sumaDevolucionesCompletasParaElGrupo) / (decimal)_clientes.Count(cli => cli.CodiGcli == _grupoCliente.CodiGcli)  /*_sumaClientesActivados*/) :
                                                                                    "0",
                                BorderWidth = new Unit(1),
                                HorizontalAlign = HorizontalAlign.Center }
            });
            ((Table)tblRuta.Rows[1].Cells[2].Controls[0]).Rows.Add(trTipoCliente);
        }
        TableRow trTotalActivacion = new TableRow { BackColor = System.Drawing.Color.FromArgb(141, 180, 227) };
        trTotalActivacion.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _clientes.Count().ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = (_sumaClientesActivados - _sumaDevolucionesCompletas).ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = string.Format("{0:p}", (decimal)(_sumaClientesActivados - _sumaDevolucionesCompletas) / _clientes.Count()), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });
        ((Table)tblRuta.Rows[1].Cells[2].Controls[0]).Rows.Add(trTotalActivacion);
        #endregion
        #region Ventas por estado
        int _sumaCajasVendidasPorEstados = 0;
        _facturaParaRutaEnMes.ForEach(x =>
            {
                 _sumaCajasVendidasPorEstados += x.TipoDocu == "FA" ? x.Detalles.Sum(det => det.Cajas) : x.Detalles.Sum(det => det.Cajas * -1);
            });
        foreach (venEstado _estado in _estados)
        {
            if (!_facturaParaRutaEnMes.Any(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiEsta).Contains(_estado.CodiEsta)))
                continue;

            TableRow trTipoCliente = new TableRow { };
            trTipoCliente.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = _estado.NombEsta, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = string.Format("{0:n0}", _facturaParaRutaEnMes.Where(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiEsta).Contains(_estado.CodiEsta))
                                                                                    .Sum(fac => fac.Detalles.Sum(det => det.Cajas) * (fac.TipoDocu == "DV" ? -1 : 1))),
                                BorderWidth = new Unit(1),
                                HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = string.Format("{0:p}", _facturaParaRutaEnMes.Where(fac => _clientes.Where(cli => cli.CodigoCliente == fac.CodiClie).Select(cli => cli.CodiEsta).Contains(_estado.CodiEsta))
                                                                                    .Sum(fac => fac.Detalles.Sum(det => det.Cajas) * (fac.TipoDocu == "DV" ? -1 : 1)) / (decimal)_sumaCajasVendidas),
                                BorderWidth = new Unit(1),
                                HorizontalAlign = HorizontalAlign.Center }
            });
            ((Table)tblRuta.Rows[2].Cells[1].Controls[0]).Rows.Add(trTipoCliente);
        }
        TableRow trTotalVentasPorEstado = new TableRow { BackColor = System.Drawing.Color.FromArgb(141, 180, 227) };
        trTotalVentasPorEstado.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _sumaCajasVendidas.ToString(),
                            BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });
        ((Table)tblRuta.Rows[2].Cells[1].Controls[0]).Rows.Add(trTotalVentasPorEstado);
        #endregion
    }

    protected void btnResumen_Click(object sender, EventArgs e)
    {

        //tcResumenTotalCumplimientoActivacion.Text = "0";
        //tcResumenTotalCumplimientoVolumen.Text = "0";
        //tcResumenTotalCuotaActivacion.Text = "0";
        //tcResumenTotalCuotaVolumen.Text = "0";
        //tcResumenTotalResultadoActivacion.Text = "0";
        //tcResumenTotalResultadoVolumen.Text = "0";

        ////MySqlDataAdapter daSubGrupo = new MySqlDataAdapter("select codisubg, descsubg from tprof", ventorCon);
        ////daSubGrupo.Fill(dsVentor.Tables["SubGrupo"]);
        //dtSubGrupos = conVentor.ObtenerSubGrupos();

        ////MySqlDataAdapter daSupervisor = new MySqlDataAdapter("select codisupe, nombsupe from tsupa", ventorCon);
        ////daSupervisor.Fill(dsVentor.Tables["Supervisores"]);
        //dtSupervisores = conVentor.ObtenerSupervisores();

        //foreach (AjaxControlToolkit.TabPanel tab in tabRutas.Tabs)
        //{
        //    if (tab.ID != "tabResumen")
        //    {
        //        btnConsultar_Click(tab.Controls[0], e);

        //        Table tbl = (Table)tab.Controls[3].Controls[0].Controls[0];
        //        foreach (TableRow fila in tbl.Rows)
        //        {
        //            if (fila.Cells[0].Text != "" && fila.Cells[0].Text != "Código")
        //            {
        //                //DataView dvProducto = new DataView(dsVentor.Tables["Productos"]);
        //                //DataView dvSubGrupo = new DataView(dsVentor.Tables["SubGrupo"]);
        //                //DataView dvRuta = new DataView(dsVentor.Tables["truta"]);
        //                //DataView dvSupervisor = new DataView(dsVentor.Tables["Supervisores"]);
        //                DataView dvProducto = new DataView(dtProductos);
        //                dvProducto.RowFilter = "codiprod = '" + fila.Cells[0].Text + "'";
        //                DataView dvSubGrupo = new DataView(dtSubGrupos);
        //                dvSubGrupo.RowFilter = "codisubg = '" + dvProducto[0][4].ToString() + "'";
        //                DataView dvRuta = new DataView(dtRutas);
        //                dvRuta.RowFilter = "codiruta = '" + tab.HeaderText.Substring(4) + "'";
        //                DataView dvSupervisor = new DataView(dtSupervisores);
        //                dvSupervisor.RowFilter = "codisupe = '" + dvRuta[0][1].ToString() + "'";

        //                TableRow tr = new TableRow();
        //                tr.Cells.AddRange(new TableCell[] {
        //                new TableCell { Text = fila.Cells[0].Text, HorizontalAlign = fila.Cells[0].HorizontalAlign, BorderStyle = fila.Cells[0].BorderStyle, BorderWidth = fila.Cells[0].BorderWidth },
        //                new TableCell { Text = fila.Cells[1].Text, HorizontalAlign = fila.Cells[1].HorizontalAlign, BorderStyle = fila.Cells[1].BorderStyle, BorderWidth = fila.Cells[1].BorderWidth },
        //                new TableCell { Text = dvSubGrupo[0][1].ToString(), HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
        //                new TableCell { Text = tab.HeaderText.Substring(4), HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), Width = new Unit(30) },
        //                new TableCell { Text = dvSupervisor[0][0].ToString(), HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), Width = new Unit(50) },
        //                new TableCell { Text = fila.Cells[2].Text, HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[2].BorderStyle, BorderWidth = fila.Cells[2].BorderWidth, Width = new Unit(120) },
        //                new TableCell { Text = fila.Cells[3].Text, HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[3].BorderStyle, BorderWidth = fila.Cells[3].BorderWidth, Width = new Unit(120) },
        //                new TableCell { Text = fila.Cells[5].Text, HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[5].BorderStyle, BorderWidth = fila.Cells[5].BorderWidth, Width = new Unit(120) },
        //                new TableCell { Text = fila.Cells[7].Text, HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[7].BorderStyle, BorderWidth = fila.Cells[7].BorderWidth, Width = new Unit(120) },
        //                new TableCell { Text = fila.Cells[8].Text, HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[8].BorderStyle, BorderWidth = fila.Cells[8].BorderWidth, Width = new Unit(120) },
        //                new TableCell { Text = fila.Cells[10].Text, HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[10].BorderStyle, BorderWidth = fila.Cells[10].BorderWidth, Width = new Unit(120) },
        //                new TableCell { Text = txtAno.Text + "." + (drpMes.SelectedIndex + 1).ToString("D2"), HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[10].BorderStyle, BorderWidth = fila.Cells[10].BorderWidth, Width = new Unit(50) }});

        //                // formato de la celda
        //                if (tr.Cells[7].Text != "S/I" && Double.Parse(tr.Cells[7].Text.Replace("%", "")) >= 100)
        //                    tr.Cells[7].BackColor = System.Drawing.Color.FromArgb(0, 176, 80);
        //                else if (tr.Cells[7].Text != "S/I" && Double.Parse(tr.Cells[7].Text.Replace("%", "")) >= 70 && Double.Parse(tr.Cells[7].Text.Replace("%", "")) < 100)
        //                    tr.Cells[7].BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
        //                else if (tr.Cells[7].Text != "S/I" && Double.Parse(tr.Cells[7].Text.Replace("%", "")) < 70)
        //                    tr.Cells[7].BackColor = System.Drawing.Color.FromArgb(255, 0, 0);
        //                if (tr.Cells[10].Text != "S/I" && Double.Parse(tr.Cells[10].Text.Replace("%", "")) >= 100)
        //                    tr.Cells[10].BackColor = System.Drawing.Color.FromArgb(0, 176, 80);
        //                else if (tr.Cells[10].Text != "S/I" && Double.Parse(tr.Cells[10].Text.Replace("%", "")) >= 70 && Double.Parse(tr.Cells[10].Text.Replace("%", "")) < 100)
        //                    tr.Cells[10].BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
        //                else if (tr.Cells[10].Text != "S/I" && Double.Parse(tr.Cells[10].Text.Replace("%", "")) < 70)
        //                    tr.Cells[10].BackColor = System.Drawing.Color.FromArgb(255, 0, 0);

        //                tblResumen.Rows.Add(tr);

        //                // totales
        //                int suma = 0;
        //                tcResumenTotalCuotaVolumen.Text = Int32.TryParse(tr.Cells[5].Text, out suma) ? (Int32.Parse(tcResumenTotalCuotaVolumen.Text) + suma).ToString() : tcResumenTotalCuotaVolumen.Text;
        //                tcResumenTotalResultadoVolumen.Text = Int32.TryParse(tr.Cells[6].Text, out suma) ? (Int32.Parse(tcResumenTotalResultadoVolumen.Text) + suma).ToString() : tcResumenTotalResultadoVolumen.Text;
        //                tcResumenTotalCumplimientoVolumen.Text = Int32.TryParse(tcResumenTotalCuotaVolumen.Text, out suma) && suma > 0 &&
        //                                                         Int32.TryParse(tcResumenTotalResultadoVolumen.Text, out suma) && suma > 0 ?
        //                                                         (Math.Round(Double.Parse((Decimal.Parse(tcResumenTotalResultadoVolumen.Text) / Decimal.Parse(tcResumenTotalCuotaVolumen.Text) * 100).ToString()), 2)).ToString() :
        //                                                         tcResumenTotalCumplimientoVolumen.Text;
        //                tcResumenTotalCuotaActivacion.Text = Int32.TryParse(tr.Cells[8].Text, out suma) ? (Int32.Parse(tcResumenTotalCuotaActivacion.Text) + suma).ToString() : tcResumenTotalCuotaActivacion.Text;
        //                tcResumenTotalResultadoActivacion.Text = Int32.TryParse(tr.Cells[9].Text, out suma) ? (Int32.Parse(tcResumenTotalResultadoActivacion.Text) + suma).ToString() : tcResumenTotalResultadoActivacion.Text;
        //                tcResumenTotalCumplimientoActivacion.Text = Int32.TryParse(tcResumenTotalCuotaActivacion.Text, out suma) && suma > 0 &&
        //                                                            Int32.TryParse(tcResumenTotalResultadoActivacion.Text, out suma) && suma > 0 ?
        //                                                            (Math.Round(Double.Parse((Decimal.Parse(tcResumenTotalResultadoActivacion.Text) / Decimal.Parse(tcResumenTotalCuotaActivacion.Text) * 100).ToString()), 2)).ToString() :
        //                                                         tcResumenTotalCumplimientoActivacion.Text;
        //            }
        //        }
        //    }
        //}
        //tcResumenTotalCumplimientoVolumen.Text += "%";
        //tcResumenTotalCumplimientoActivacion.Text += "%";

        //// prepara la tabla como string para pegarla en en el portapapeles
        //System.IO.StringWriter sw = new System.IO.StringWriter();
        //HtmlTextWriter htmlTextWriter = new HtmlTextWriter(sw);
        //string tabla = "";
        //string tabChar = "\t";
        //foreach (TableRow fila in tblResumen.Rows)
        //{
        //    if (fila.Cells[0].Text != "" && fila.Cells[0].Text != "Código")
        //    {
        //        //foreach (TableCell celda in fila.Cells)
        //        //{
        //        //    tabla += celda.Text + tabChar;
        //        //}
        //        for (int i = 0; i < fila.Cells.Count; i++)
        //        {
        //            tabla += fila.Cells[i].Text + tabChar;
        //        }
        //        tabla += "[r]";
        //    }
        //}
        //btnCopy.OnClientClick = "show('" + tabla + "');";
    }
}