using Aplicacion.Produccion;
using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.ProduccionTemporal;
using Datos.RRHH;
using Dominio.General;
using Dominio.Produccion;
using Dominio.ProduccionTemporal;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Polipropileno2_Reportes_IndicadoresAnualesPP2 : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte comportamiento de producción mensual de PP2" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ReportesPP2.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else if (Environment.MachineName == "ELVISNAVA")
        {
            //Response.Redirect("~/Login.aspx");
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        DateTime hoy = DateTime.Now;
        if (!IsPostBack)
        {
            for (int _ano = 2014; _ano <= hoy.Year; _ano++)
            {
                drpAno.Items.Add(new ListItem { Text = _ano.ToString(), Value = _ano.ToString() });
            }
            drpAno.SelectedIndex = drpAno.Items.Count - 1;

            CargarDatos(hoy);
        }
    }

    protected void drpAno_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos(new DateTime(int.Parse(drpAno.SelectedValue), 12, 31));
    }

    private void CargarDatos(DateTime pFecha)
    {
        decimal _sumaProgramado = 0;
        decimal _sumaFabricado = 0;
        decimal _sumaHHDisponibles = 0;
        decimal _sumaAusenciasSinVacaciones = 0;
        decimal _sumaHorasPermisoPerPostNatal = 0;
        decimal _sumaKgPPProcesados = 0;
        decimal _sumaDesperdicio = 0;
        decimal _sumaDiasHabiles = 0;
        decimal _meses = 0;

        pFecha = pFecha.AddMonths(-1);

        for (int _mes = 1; _mes <= 12; _mes++)
        {
            //if (_mes == DateTime.Now.Month)
            //    break;

            _meses += 1;
            DateTime _mesAno = new DateTime(pFecha.Year, _mes, 1);
            List<proProduccion> _produccionDelMes = MetodosProduccion.BuscarPorMesPlanta((Mes)_mesAno.Month, _mesAno.Year, 5, conZupla);
            if (_produccionDelMes.Count > 0)
            {
                List<proProduccionFunparm> _produccionFunparmDelMes = MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_mesAno, _mesAno.AddDays(DateTime.DaysInMonth(_mesAno.Year, _mesAno.Month) - 1), 5, conZupla);
                //List<proProduccionEmpacador> _produccionDelMesPorEmpacador = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_produccionDelMes.Select(pro => pro.Id).ToList(), conZupla);
                //List<proProgramaProduccionMensual> _programaDelMes = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(_mesAno.Month, _mesAno.Year, 5, conZupla);
                List<proProgramaProduccionDiaria> _programaDelMes = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(_mesAno.Month, _mesAno.Year, 5, conZupla);
                List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorMesPlanta(_mesAno.Month, _mesAno.Year, 5, conZupla);
                List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
                List<proProgramaProduccionMensual> _programaProduccion = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(_mesAno.Month, _mesAno.Year, 5, conZupla);
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
                List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla);
                List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos(conZupla);
                List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 5).ToList();
                List<proMaquinaProducto> _maquinasProducto = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla);
                List<proProduccionTemporal> _produccionTemporal = MetodosProduccionTemporal.BuscarPorRangoDeFechasPlanta(_mesAno, _mesAno.AddDays(DateTime.DaysInMonth(_mesAno.Year, _mesAno.Month) - 1), 5, conZupla);

                decimal _Programado = _programaDelMes.Sum(pro => pro.Cajas);
                decimal _Fabricado = _produccionDelMes.Sum(pro => pro.CajasBulto);
                decimal _HHDisponibles = 0;
                decimal _AusenciasSinVacaciones = _ausencias.Where(aus => aus.IdTipoAusencia != 4).Sum(aus => 8);//aus.IdTurno == 1 ? 9 : (aus.IdTurno == 3 ? 8 : (aus.IdTurno == 4 ? 7 : 0)));
                decimal _HorasPermisoPerPostNatal = _ausencias.Where(aus => aus.IdTipoAusencia == 3).Sum(aus => 8);//aus.IdTurno == 1 ? 9 : (aus.IdTurno == 3 ? 8 : (aus.IdTurno == 4 ? 7 : 0)));
                int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
                DateTime _inicioMes = new DateTime(pFecha.Year, _mes, 1);
                ServicioProCalendario.CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
                decimal _sumaFechas = _diasSemana1 + _diasSemana2 + _diasSemana3 +_diasSemana4 + _diasSemana5;
                //decimal _sumaFechas = _produccionDelMes.GroupBy(pro => pro.Fecha).Count();
                //_produccionDelMes.GroupBy(pro => pro.Fecha).ToList().ForEach(pro => {
                //    _sumaEmpacadores += _produccionDelMesPorEmpacador.Where(proEmp => pro.Select(prod => prod.Id).Contains(proEmp.IdProduccion)).Select(proEmp => proEmp.IdTrabajador).Distinct().Count();
                //});
                _sumaDiasHabiles += _sumaFechas;
                //decimal _promedioEmpacadoresPorDia = _sumaEmpacadores / _sumaFechas;
                //decimal _promedioCajasDiaEmpacadoras = (_produccionDelMes.Sum(pro => pro.CajasBulto) / _produccionDelMes.GroupBy(pro => pro.Fecha).Count()) /
                  //                                                                       _promedioEmpacadoresPorDia;
                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMes)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosProm = new List<proPesoProm>();
                    decimal k = (decimal)0.001;

                    if (new DateTime(pFecha.Year, _mes, 1) < DateTime.Parse("01/02/2016"))
                        _pesosProm = MetodosPesoProm.BuscarPorProduccion(_pro.Id, conZupla);
                    else
                        _pesosProm = MetodosPesoPromEstuche.BuscarPorProduccion(_pro.Id, conZupla)
                            .Select(pro => new proPesoProm
                            {
                                Id = pro.Id,
                                IdProduccion = pro.IdProduccion,
                                FechaCreacion = pro.FechaCreacion,
                                FechaModificacion = pro.FechaModificacion,
                                Funparm = pro.Funparm,
                                Pesaje1 = pro.Pesaje1 * k,
                                Pesaje2 = pro.Pesaje2 * k,
                                Pesaje3 = pro.Pesaje3 * k,
                                Pesaje4 = pro.Pesaje4 * k,
                                Pesaje5 = pro.Pesaje5 * k,
                                Pesaje6 = pro.Pesaje6 * k,
                                Pesaje7 = pro.Pesaje7 * k,
                                Pesaje8 = pro.Pesaje8 * k,
                                Pesaje9 = pro.Pesaje9 * k,
                                Pesaje10 = pro.Pesaje10 * k
                            }).ToList();

                    foreach (proPesoProm _peso in _pesosProm)
                    {
                        //// si la fecha es mayor al 01/02/2016 se utiliza la cantidad de estuches por caja de lo contrario se deja en 1 
                        decimal _estuchesPorCaja = 1;
                        if (new DateTime(pFecha.Year, _mes, 1) >= DateTime.Parse("01/02/2016"))
                            _estuchesPorCaja = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                                   decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                              .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.EstucheCaja)
                                                              .Last().ToString()) :
                                   1;
                        //// si la fecha es menor al 01/02/2016 se utiliza el peso del carton mas la bolsa de lo contrario se deja en cero 
                        decimal _pesoCajaBolsa = 0;
                        if (new DateTime(pFecha.Year, _mes, 1) < DateTime.Parse("01/02/2016"))
                            _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                                   decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                              .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                              .Last().ToString()) :
                                   0;

                        if (_peso.Pesaje1.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje1.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                        if (_peso.Pesaje2.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje2.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                        if (_peso.Pesaje3.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje3.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                        if (_peso.Pesaje4.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje4.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                        if (_peso.Pesaje5.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje5.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                        if (_peso.Pesaje6.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje6.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                        if (_peso.Pesaje7.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje7.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                        if (_peso.Pesaje8.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje8.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                        if (_peso.Pesaje9.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje9.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                        if (_peso.Pesaje10.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje10.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                    }

                    _DtoPesoPromDiario.Add(_dtoPesoProm);
                }
                foreach (proProduccionFunparm _pro in _produccionFunparmDelMes)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasProducidas;

                    List<proPesoProm> _pesosProm = MetodosPesoProm.BuscarPorProduccionFunparm(_pro.Id, conZupla);
                    foreach (proPesoProm _peso in _pesosProm)
                    {
                        decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _mesAno >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                           decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _mesAno >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                      .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                      .Last().ToString()) :
                           0;
                        //decimal _pesoCajaBolsa = _productos.Any(pro => pro.Id == _pro.IdProducto && pro.KgCajaBolsa.HasValue) ? 
                        //decimal.Parse(_productos.Where(pro => pro.Id == _pro.IdProducto).Select(pro => pro.KgCajaBolsa).Single().Value.ToString()) : 0;
                        if (_peso.Pesaje1.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje1.Value - _pesoCajaBolsa, 2); }
                        if (_peso.Pesaje2.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje2.Value - _pesoCajaBolsa, 2); }
                        if (_peso.Pesaje3.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje3.Value - _pesoCajaBolsa, 2); }
                        if (_peso.Pesaje4.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje4.Value - _pesoCajaBolsa, 2); }
                        if (_peso.Pesaje5.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje5.Value - _pesoCajaBolsa, 2); }
                        if (_peso.Pesaje6.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje6.Value - _pesoCajaBolsa, 2); }
                        if (_peso.Pesaje7.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje7.Value - _pesoCajaBolsa, 2); }
                        if (_peso.Pesaje8.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje8.Value - _pesoCajaBolsa, 2); }
                        if (_peso.Pesaje9.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje9.Value - _pesoCajaBolsa, 2); }
                        if (_peso.Pesaje10.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += Math.Round(_peso.Pesaje10.Value - _pesoCajaBolsa, 2); }
                    }

                    _DtoPesoPromDiario.Add(_dtoPesoProm);
                }
                decimal _totalEntregadoPP = 0;
                foreach (proCategoria _categoria in _categorias)
                {
                    decimal _totalKGReal = 0;
                    var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        //proProgramaProduccionMensual _programa = _programaProduccion.Where(prog => prog.IdProducto == _producto.Id).FirstOrDefault();
                        //decimal _cajasProgramadas = _programa != null ?
                        //                            ((_programa.CajasSemana1.HasValue ? _programa.CajasSemana1.Value : 0) +
                        //                            (_programa.CajasSemana2.HasValue ? _programa.CajasSemana2.Value : 0) +
                        //                            (_programa.CajasSemana3.HasValue ? _programa.CajasSemana3.Value : 0) +
                        //                            (_programa.CajasSemana4.HasValue ? _programa.CajasSemana4.Value : 0) +
                        //                            (_programa.CajasSemana5.HasValue ? _programa.CajasSemana5.Value : 0)) :
                        //                            0;
                        //decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto) + _produccionFunparmDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
                        //decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
                        //decimal _eficaciaProducto = _cajasProgramadas > 0 ? _cajasFabricadas / _cajasProgramadas : 1;

                        var _Dtos = _DtoPesoPromDiario.Where(pes => pes.IdProducto == _producto.Id).GroupBy(pes => pes.Fecha).ToList();
                        decimal _totalPeso = 0;
                        int _cantidadPesos = 0;
                        decimal _totalFecha = 0;
                        int _cajasFabricadasFecha = 0;
                        foreach (var _dto in _Dtos)
                        {
                            _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.SumaDePesosProm);
                            _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CantidadPesos);
                            _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                            _totalFecha += _cantidadPesos > 0 ? Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha : 0;
                        }
                        _totalKGReal += _totalFecha;
                    }
                    _totalEntregadoPP += new string[] { "VASOS", "HELADERIA", "TAPAS" }.Contains(_categoria.CodigoCategoria) ? _totalKGReal : 0;
                }

                tblIndicadoresAnuales.Rows[1].Cells[_mes].Text = string.Format("{0:n0}", _Programado);
                tblIndicadoresAnuales.Rows[2].Cells[_mes].Text = string.Format("{0:n0}", _Fabricado);
                tblIndicadoresAnuales.Rows[3].Cells[_mes].Text = _Programado > 0 ? string.Format("{0:p}", _Fabricado /
                                                                                        _Programado) : "";
                tblIndicadoresAnuales.Rows[4].Cells[_mes].Text = string.Format("{0:n0}", _Fabricado -
                                                                                         _Programado);
                tblIndicadoresAnuales.Rows[5].Cells[_mes].Text = string.Format("{0:n2}", _produccionDelMes.Sum(pro => pro.CajasBulto) / _produccionDelMes.GroupBy(pro => pro.Fecha).Count());
                //tblIndicadoresAnuales.Rows[8].Cells[_mes].Text = string.Format("{0:n2}", _promedioCajasDiaEmpacadoras);
                ////tblIndicadoresAnuales.Rows[8].Cells[_mes].Text = string.Format("{0:n2}", 
                //tblIndicadoresAnuales.Rows[6].Cells[_mes].Text = string.Format("{0:n0}", _AusenciasSinVacaciones);
                ////tblIndicadoresAnuales.Rows[9].Cells[_mes].Text = string.Format("{0:p}", 
                //tblIndicadoresAnuales.Rows[10].Cells[_mes].Text = string.Format("{0:n0}", _HorasPermisoPerPostNatal);
                tblIndicadoresAnuales.Rows[6].Cells[_mes].Text = string.Format("{0:n2}", _totalEntregadoPP);
                tblIndicadoresAnuales.Rows[7].Cells[_mes].Text = string.Format("{0:n2}", + _produccionTemporal.Sum(pro => pro.DesperdicioKgDeMateriaPrimaLamina + pro.DesperdicioKgDeMateriaPrimaTorta + pro.DesperdicioKgDeMateriaPrimaVasos));
                tblIndicadoresAnuales.Rows[8].Cells[_mes].Text = string.Format("{0:p2}", _totalEntregadoPP / (_totalEntregadoPP + _produccionTemporal.Sum(pro => pro.DesperdicioKgDeMateriaPrimaLamina + pro.DesperdicioKgDeMateriaPrimaTorta + pro.DesperdicioKgDeMateriaPrimaVasos)));
                tblIndicadoresAnuales.Rows[9].Cells[_mes].Text = string.Format("{0:n0}", _sumaFechas);
                
                _sumaProgramado += _Programado;
                _sumaFabricado += _Fabricado;
                //_sumaCajasDiaEmpacadoras += _promedioCajasDiaEmpacadoras;
                _sumaHHDisponibles += _HHDisponibles;
                _sumaAusenciasSinVacaciones += _AusenciasSinVacaciones;
                _sumaHorasPermisoPerPostNatal += _HorasPermisoPerPostNatal;
                _sumaKgPPProcesados += _totalEntregadoPP;
                _sumaDesperdicio += (decimal)_produccionTemporal.Sum(pro => pro.DesperdicioKgDeMateriaPrimaLamina + pro.DesperdicioKgDeMateriaPrimaTorta + pro.DesperdicioKgDeMateriaPrimaVasos);

                //// datos para la gráfica
                graEficienciaEnTransformacion.Series[0].Points.AddXY(string.Format("{0}", (Mes)_mes), _totalEntregadoPP);
                graEficienciaEnTransformacion.Series[1].Points.AddXY(string.Format("{0}", (Mes)_mes), _produccionTemporal.Sum(pro => pro.DesperdicioKgDeMateriaPrimaLamina + pro.DesperdicioKgDeMateriaPrimaTorta + pro.DesperdicioKgDeMateriaPrimaVasos));
                graEficienciaEnTransformacion.Series[2].Points.AddXY(string.Format("{0}", (Mes)_mes), _totalEntregadoPP / (_totalEntregadoPP + _produccionTemporal.Sum(pro => pro.DesperdicioKgDeMateriaPrimaLamina + pro.DesperdicioKgDeMateriaPrimaTorta + pro.DesperdicioKgDeMateriaPrimaVasos)));
            }
            else
            {
                for (int _linea = 1; _linea < tblIndicadoresAnuales.Rows.Count; _linea++)
                {
                    tblIndicadoresAnuales.Rows[_linea].Cells[_mes].Text = "";
                }
            }
        }

        tblIndicadoresAnuales.Rows[1].Cells[13].Text = string.Format("{0:n0}", _sumaProgramado);
        tblIndicadoresAnuales.Rows[2].Cells[13].Text = string.Format("{0:n0}", _sumaFabricado);
        tblIndicadoresAnuales.Rows[3].Cells[13].Text = string.Format("{0:p}", _sumaFabricado / _sumaProgramado);
        tblIndicadoresAnuales.Rows[4].Cells[13].Text = string.Format("{0:n0}", _sumaFabricado - _sumaProgramado);
        tblIndicadoresAnuales.Rows[5].Cells[13].Text = string.Format("{0:n2}", _sumaFabricado / _sumaDiasHabiles);
        //tblIndicadoresAnuales.Rows[8].Cells[13].Text = string.Format("{0:n2}", _sumaCajasDiaEmpacadoras / _meses);
        ////tblIndicadoresAnuales.Rows[8].Cells[13].Text = string.Format("{0:n2}", _sumaHHDisponibles);
        //tblIndicadoresAnuales.Rows[6].Cells[13].Text = string.Format("{0:n0}", _sumaAusenciasSinVacaciones);
        ////tblIndicadoresAnuales.Rows[9].Cells[13].Text = string.Format("{0:n0}", 
        //tblIndicadoresAnuales.Rows[10].Cells[13].Text = string.Format("{0:n0}", _sumaHorasPermisoPerPostNatal);
        tblIndicadoresAnuales.Rows[6].Cells[13].Text = string.Format("{0:n2}", _sumaKgPPProcesados);
        tblIndicadoresAnuales.Rows[7].Cells[13].Text = string.Format("{0:n2}", _sumaDesperdicio);
        tblIndicadoresAnuales.Rows[8].Cells[13].Text = string.Format("{0:p2}", _sumaKgPPProcesados / (_sumaKgPPProcesados + _sumaDesperdicio));
        tblIndicadoresAnuales.Rows[9].Cells[13].Text = string.Format("{0:n0}", _sumaDiasHabiles);
    }
}