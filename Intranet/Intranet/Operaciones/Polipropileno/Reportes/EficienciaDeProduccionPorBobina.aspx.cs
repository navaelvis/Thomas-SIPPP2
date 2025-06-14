using Aplicacion.Produccion;
using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Reportes_DiarioIndicadoresProduccionPP_EficienciaDeProduccionPorBobina : Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Producción de PP";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Eficiencia de producción por bobina" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProduccionPP.Substring(0, 1) == "1")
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
            txtDesde.Text = _hoy.ToShortDateString(); //_hoy.AddDays(-1 * ((int)_hoy.DayOfWeek - 1)).ToShortDateString();

            drpProductos.DataSource = MetodosProducto.ObtenerTodos(conZupla).OrderBy(prov => prov.CodigoProducto);
            drpProductos.DataTextField = "codigoProducto";
            drpProductos.DataValueField = "id";
            drpProductos.DataBind();
            drpProductos.Items.Insert(0, "Seleccione...");
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        DateTime _desde = DateTime.Parse(txtDesde.Text);
        DateTime _hasta = DateTime.Parse(txtHasta.Text);

        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proProduccion> _producciones = MetodosProduccion.BuscarPorRangoFechaPlanta(_desde, _hasta, 4, conZupla);
        List<proPesoProm> _pesosProm = MetodosPesoProm.BuscarPorIdsProduccion(_producciones.Select(pro => pro.Id).ToList(), conZupla);
        List<proBobinaUtilizada> _bobinasUtilizadas = MetodosBobinaUtilizada.BuscarPorRangoFecha(_desde, _hasta.AddDays(1), 4, conZupla)
            .Where(bob => _producciones.Select(pro => pro.IdMaquina).Contains(bob.IdMaquina)).ToList();
        List<proProduccionBobinas> _laminaciones = _bobinasUtilizadas.Count > 0 ? MetodosProduccionBobinas.BuscarPorRangoFechaLaminadora(
            _bobinasUtilizadas.Min(bob => bob.FechaDeBobina), _bobinasUtilizadas.Max(bob => bob.FechaDeBobina).AddDays(1), 5, conZupla) :
            new List<proProduccionBobinas>();
        List<proProduccionBobinasDetalle> _laminacionDetalles = MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(
            _laminaciones.Select(lam => lam.Id).ToList(), conZupla);

        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de eficiencia por bobina<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtDesde.Text + " - Hasta: " + txtHasta.Text + "</p><br />" });

        _productos = drpProductos.SelectedIndex > 0 ? _productos.Where(pro => pro.Id.ToString() == drpProductos.SelectedValue).ToList() : _productos;
        foreach (proProducto _producto in _productos.OrderBy(pro => pro.CodigoProducto))
        {
            if (!_producciones.Any(pro => pro.IdProducto == _producto.Id))
                continue;

            List<proProductoEspecificacion> _productoEspecificaciones =
                MetodosProductoEspecificacion.ObtenerTodos(conZupla).Where(pro => pro.FechaVigencia <= _hasta &&
                                                                                  pro.IdProducto == _producto.Id)
                                                                    .ToList();

            Table tblProductos = new Table { CellSpacing = 0 };
            //tblProductos.Font.Size = new FontUnit(9);
            TableRow trProducto = new TableRow { };
            trProducto.Style.Add("border-bottom-style", "double");
            trProducto.Style.Add("border-bottom-width", "1px");
            trProducto.Cells.Add(new TableCell { Text = "Producto: ", HorizontalAlign = HorizontalAlign.Left });
            trProducto.Cells.Add(new TableCell { Text = "<b>" + _producto.CodigoProducto + "</b>", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(900) });

            tblProductos.Rows.Add(trProducto);
            divReporte.Controls.Add(tblProductos);

            Table tblDetalles = new Table { CellSpacing = 0 };
            TableRow _trCabeceraDeDetalle = new TableRow { };
            _trCabeceraDeDetalle.Font.Bold = true;
            _trCabeceraDeDetalle.Font.Size = new FontUnit(10);
            _trCabeceraDeDetalle.Style.Add("border-bottom-style", "double");
            _trCabeceraDeDetalle.Style.Add("border-bottom-width", "1px");
            _trCabeceraDeDetalle.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Fecha", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(100) },
                new TableCell { Text = "Bobina", HorizontalAlign = HorizontalAlign.Center, Width = new Unit(120) },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(80) },
                new TableCell { Text = "Peso de bobina", HorizontalAlign = HorizontalAlign.Left },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(80) },
                new TableCell { Text = "Peso utilizable", HorizontalAlign = HorizontalAlign.Left },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(80) },
                new TableCell { Text = "Producción", HorizontalAlign = HorizontalAlign.Left },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(80) },
                new TableCell { Text = "Eficiencia", HorizontalAlign = HorizontalAlign.Left },
            });
            tblDetalles.Rows.Add(_trCabeceraDeDetalle);
            divReporte.Controls.Add(tblDetalles);

            bool _sombrearLinea = true;
            List<proProduccion> _produccionesParaElProducto = _producciones.Where(pro => pro.IdProducto == _producto.Id).ToList();
            List<proBobinaUtilizada> _bobinasUtilizadasParaProduccionesParaElProducto = _bobinasUtilizadas
                .Where(bob => _produccionesParaElProducto.Any(pro => pro.Fecha == bob.Fecha &&
                                                                     pro.IdMaquina == bob.IdMaquina))// &&
                              //int.Parse(bob.NumeroBobina) == 0)
                .ToList();
            //foreach (var _bobinaUtilizadaAgrupadaPorNumeroDeBobina in _bobinasUtilizadas.GroupBy(bob => bob.NumeroBobina + bob.FechaDeBobina.ToShortDateString()))
            foreach (var _bobinaUtilizadaAgrupadaPorNumeroDeBobina in _bobinasUtilizadasParaProduccionesParaElProducto
                .GroupBy(bob => bob.NumeroBobina + bob.FechaDeBobina.ToShortDateString()))
            {
                
                DateTime _fechaDeBobina = _bobinaUtilizadaAgrupadaPorNumeroDeBobina.First().FechaDeBobina;
                int _numeroDeBobina = int.Parse(_bobinaUtilizadaAgrupadaPorNumeroDeBobina.First().NumeroBobina);
                List<proProduccionBobinas> _laminacion = _laminaciones.Where(lam => lam.Fecha == _fechaDeBobina).ToList();
                List<proProduccionBobinasDetalle> _bobinasProducidas = _laminacionDetalles
                    .Where(lamDet => _laminacion.Select(lam => lam.Id).Contains(lamDet.IdProduccionBobina)).ToList();
                proProduccionBobinasDetalle _bobinaProducida = new proProduccionBobinasDetalle();
                try
                {
                    _bobinaProducida = _bobinasProducidas
                    //.First(lamDet => lamDet.NumeroBobina.Value == int.Parse(_bobinaUtilizadaAgrupadaPorNumeroDeBobina.Key) &&
                    .First(lamDet => lamDet.NumeroBobina.Value == _numeroDeBobina);// &&
                                                                                   //_laminacion.Select(lam => lam.Id).Contains(lamDet.IdProduccionBobina));
                                                                                   //proProduccionBobinasDetalle _bobinaProducida = _laminacionDetalles
                                                                                   //    .First(lamDet => lamDet.NumeroBobina.Value == int.Parse(_bobinaUtilizadaAgrupadaPorNumeroDeBobina.Key) &&
                                                                                   //                     _laminacion.Select(lam => lam.Id).Contains(lamDet.IdProduccionBobina));
                }
                catch
                {
                    lblNumeroDeBobina.Text = _numeroDeBobina.ToString();
                    lblFechaDeBobina.Text = _fechaDeBobina.ToShortDateString();
                    modErrorInfo.Show();
                    return;
                }
                
                List<proPesoProm> _pesosPromedioParaProduccionDelProducto = _pesosProm
                    .Where(pes => _produccionesParaElProducto.Any(pro => pro.Fecha == _bobinaUtilizadaAgrupadaPorNumeroDeBobina.First().Fecha &&
                                                                         pro.IdMaquina == _bobinaUtilizadaAgrupadaPorNumeroDeBobina.First().IdMaquina &&
                                                                         pro.IdTurno == _bobinaUtilizadaAgrupadaPorNumeroDeBobina.First().IdTurno &&
                                                                         pro.Id == pes.IdProduccion))
                    .ToList();
                decimal _totalDePesos = 0;
                decimal _totalEnPesos = 0;
                _pesosPromedioParaProduccionDelProducto.ForEach(pes =>
                {
                    if (pes.Pesaje1.HasValue)
                    {
                        _totalDePesos += 1;
                        _totalEnPesos += pes.Pesaje1.Value;
                    }
                    if (pes.Pesaje2.HasValue)
                    {
                        _totalDePesos += 1;
                        _totalEnPesos += pes.Pesaje2.Value;
                    }
                    if (pes.Pesaje3.HasValue)
                    {
                        _totalDePesos += 1;
                        _totalEnPesos += pes.Pesaje3.Value;
                    }
                    if (pes.Pesaje4.HasValue)
                    {
                        _totalDePesos += 1;
                        _totalEnPesos += pes.Pesaje4.Value;
                    }
                    if (pes.Pesaje5.HasValue)
                    {
                        _totalDePesos += 1;
                        _totalEnPesos += pes.Pesaje5.Value;
                    }
                    if (pes.Pesaje6.HasValue)
                    {
                        _totalDePesos += 1;
                        _totalEnPesos += pes.Pesaje6.Value;
                    }
                    if (pes.Pesaje7.HasValue)
                    {
                        _totalDePesos += 1;
                        _totalEnPesos += pes.Pesaje7.Value;
                    }
                    if (pes.Pesaje8.HasValue)
                    {
                        _totalDePesos += 1;
                        _totalEnPesos += pes.Pesaje8.Value;
                    }
                    if (pes.Pesaje9.HasValue)
                    {
                        _totalDePesos += 1;
                        _totalEnPesos += pes.Pesaje9.Value;
                    }
                    if (pes.Pesaje10.HasValue)
                    {
                        _totalDePesos += 1;
                        _totalEnPesos += pes.Pesaje10.Value;
                    }
                });
                decimal _pesoPromedio = _totalEnPesos != 0 && _totalDePesos != 0 ? _totalEnPesos / _totalDePesos : 0;

                decimal? _pesoDeBobina = _bobinaProducida.Diametro.HasValue && _bobinaProducida.Ancho.HasValue ?
                    ServicioProLaminacion.CalcularPesoBobinaPP(_bobinaProducida.Diametro.Value, _bobinaProducida.Ancho.Value) :
                    (decimal?)null;
                decimal? _porcentajeUtilizable = _pesoDeBobina.HasValue && _productoEspecificaciones.Count > 0 ?
                    _pesoDeBobina * _productoEspecificaciones.OrderByDescending(pro => pro.FechaVigencia).First().AprovechamientoDeBobina / 100 :
                    (decimal?)null;
                TableRow _trDetalle = new TableRow { };
                _trDetalle.BackColor = _sombrearLinea ? Color.LightGray : Color.Transparent;
                _sombrearLinea = !_sombrearLinea;
                _trDetalle.Font.Size = new FontUnit(10);
                _trDetalle.Cells.Add(new TableCell { Text = _bobinaUtilizadaAgrupadaPorNumeroDeBobina.First().Fecha.ToShortDateString(), HorizontalAlign = HorizontalAlign.Center });
                _trDetalle.Cells.Add(new TableCell
                {
                    //Text = int.Parse(_bobinaUtilizadaAgrupadaPorNumeroDeBobina.Key).ToString().PadLeft(3, ' ') + " - " + _bobinaUtilizadaAgrupadaPorNumeroDeBobina.First().FechaDeBobina.ToShortDateString(),
                    Text = int.Parse(_bobinaUtilizadaAgrupadaPorNumeroDeBobina.First().NumeroBobina).ToString().PadLeft(3, ' ') + " - " + _bobinaUtilizadaAgrupadaPorNumeroDeBobina.First().FechaDeBobina.ToShortDateString(),
                    HorizontalAlign = HorizontalAlign.Right
                });
                _trDetalle.Cells.Add(new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Center });
                _trDetalle.Cells.Add(new TableCell
                {
                    Text = _pesoDeBobina.HasValue ? string.Format("{0:n2}", _pesoDeBobina) : "",
                    HorizontalAlign = HorizontalAlign.Center
                });
                _trDetalle.Cells.Add(new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Center });
                _trDetalle.Cells.Add(new TableCell
                {
                    Text = _porcentajeUtilizable.HasValue ? string.Format("{0:n2}", _porcentajeUtilizable) : "",
                    HorizontalAlign = HorizontalAlign.Center
                });
                _trDetalle.Cells.Add(new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Center });
                _trDetalle.Cells.Add(new TableCell
                {
                    Text = _bobinaUtilizadaAgrupadaPorNumeroDeBobina.Sum(bob => bob.ProduccionDeRollo).ToString(),
                    HorizontalAlign = HorizontalAlign.Center
                });
                _trDetalle.Cells.Add(new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Center });
                _trDetalle.Cells.Add(new TableCell
                {
                    Text = _pesoDeBobina.HasValue ? string.Format("{0:p}", (_bobinaUtilizadaAgrupadaPorNumeroDeBobina.Sum(bob => bob.ProduccionDeRollo) * _pesoPromedio) / _porcentajeUtilizable) : "",
                    HorizontalAlign = HorizontalAlign.Right
                });
                tblDetalles.Rows.Add(_trDetalle);
            }
        }
    }
}