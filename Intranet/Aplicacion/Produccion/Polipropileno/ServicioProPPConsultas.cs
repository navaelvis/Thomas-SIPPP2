using Datos.Produccion;
using Datos.RRHH;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.DTOs.Operaciones.Polipropileno.Consultas;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Aplicacion.Produccion.Polipropileno
{
    public partial class ServicioProPPConsultas
    {
        public static DTOIndicadoresDeGestionDePP GenerarIndicadoresDeGestionDePP(DateTime fechaSeleccionada)
        {
            DTOIndicadoresDeGestionDePP indicadores = new DTOIndicadoresDeGestionDePP();

            List<proProducto> _productos = MetodosProducto.ObtenerTodos();
            List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos();
            List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos();
            //// busca la producción del mes /////
            //DateTime _fechaSeleccionada = DateTime.Parse(txtFechaProgramadasAl.Text);
            DateTime _inicioMes = new DateTime(fechaSeleccionada.Year, fechaSeleccionada.Month, 1);
            List<proProduccion> _produccion = MetodosProduccion.BuscarPorRangoFechaPlanta(fechaSeleccionada.AddDays((-1 * fechaSeleccionada.Day) + 1), fechaSeleccionada, 4);
            List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
            List<proProgramaProduccionMensual> _programaProduccion = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 4);
            List<proProgramaProduccionDiaria> _programaProduccionDiara = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 4);
            List<proProduccionBobinas> _produccionBobinas = MetodosProduccionBobinas.BuscarPorMesLaminadora(_inicioMes.Year, _inicioMes.Month, 5).Where(pro => pro.Fecha.Date <= fechaSeleccionada.Date).ToList();
            List<proProduccionBobinasDetalle> _produccionBobinasDetalle = MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(_produccionBobinas.Select(pro => pro.Id).ToList());

            if (_produccion.Count() > 0 && _programaProduccion.Count > 0)
            {
                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccion)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosProm = MetodosPesoProm.BuscarPorProduccion(_pro.Id);
                    foreach (proPesoProm _peso in _pesosProm)
                    {
                        decimal _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                                decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                           .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                           .Last().ToString()) :
                                0;
                        if (_peso.Pesaje1.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje1.Value - _pesoCajaBolsa; }
                        if (_peso.Pesaje2.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje2.Value - _pesoCajaBolsa; }
                        if (_peso.Pesaje3.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje3.Value - _pesoCajaBolsa; }
                        if (_peso.Pesaje4.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje4.Value - _pesoCajaBolsa; }
                        if (_peso.Pesaje5.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje5.Value - _pesoCajaBolsa; }
                        if (_peso.Pesaje6.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje6.Value - _pesoCajaBolsa; }
                        if (_peso.Pesaje7.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje7.Value - _pesoCajaBolsa; }
                        if (_peso.Pesaje8.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje8.Value - _pesoCajaBolsa; }
                        if (_peso.Pesaje9.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje9.Value - _pesoCajaBolsa; }
                        if (_peso.Pesaje10.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += _peso.Pesaje10.Value - _pesoCajaBolsa; }
                    }

                    _DtoPesoPromDiario.Add(_dtoPesoProm);
                }

                decimal _totalProgramadoMes = 0;
                decimal _totalProgramadoAl = 0;
                decimal _totalFabricadasAl = 0;
                decimal _totalKGRealTransformado = 0;
                decimal _totalBobinasAl = _produccionBobinasDetalle.Count();
                decimal _totalKGTransformadosLaminacion = _produccionBobinasDetalle.Where(pro => pro.Ancho.HasValue && pro.Diametro.HasValue)
                                                                      .Sum(pro => ServicioProLaminacion.CalcularPesoBobinaPP(pro.Diametro.Value, pro.Ancho.Value));
                foreach (proCategoria _categoria in _categorias)
                {
                    decimal _totalProgramado = 0;
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos().Where(maq => maq.IdPlanta == 4).ToList();
                    List<proMaquinaProducto> _maquinasProducto = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList());
                    var _productosEnCategoria = _productos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        proProgramaProduccionMensual _programa = _programaProduccion.Where(prog => prog.IdProducto == _producto.Id).FirstOrDefault();
                        decimal _cajasProgramadas = _programa != null ?
                                                    ((_programa.CajasSemana1.HasValue ? _programa.CajasSemana1.Value : 0) +
                                                    (_programa.CajasSemana2.HasValue ? _programa.CajasSemana2.Value : 0) +
                                                    (_programa.CajasSemana3.HasValue ? _programa.CajasSemana3.Value : 0) +
                                                    (_programa.CajasSemana4.HasValue ? _programa.CajasSemana4.Value : 0) +
                                                    (_programa.CajasSemana5.HasValue ? _programa.CajasSemana5.Value : 0)) :
                                                    0;
                        decimal _cajasFabricadas = _produccion.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
                        decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
                        decimal _eficaciaProducto = _cajasProgramadas > 0 ? _cajasFabricadas / _cajasProgramadas : 1;

                        var _Dtos = _DtoPesoPromDiario.GroupBy(pes => pes.Fecha).ToList();
                        decimal _totalPeso = 0;
                        int _cantidadPesos = 0;
                        decimal _totalFecha = 0;
                        int _cajasFabricadasFecha = 0;
                        foreach (var _dto in _Dtos)
                        {
                            _totalPeso = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.SumaDePesosProm);
                            _cantidadPesos = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CantidadPesos);
                            _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto == _producto.Id).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                            _totalFecha += _cantidadPesos > 0 ? (_totalPeso / _cantidadPesos * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());

                        _totalProgramado += _cajasProgramadas;
                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;
                    }

                    _totalProgramadoMes = _programaProduccionDiara.Sum(pro => pro.Cajas);
                    _totalFabricadasAl += _totalFabricadas;
                    _totalKGRealTransformado += _totalKGReal;
                }

                //// determina los dias hábiles del mes hasta hoy
                int _diasHabiles = 0;
                List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos().Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= fechaSeleccionada).ToList();
                //List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos().Where(cal => cal.Fecha >= _inicioMes && cal.Fecha <= new DateTime(2014, 1, 13)).ToList();
                for (int i = 0; _inicioMes.AddDays(i).Month == _inicioMes.Month && _inicioMes.AddDays(i) <= fechaSeleccionada; i++)
                {
                    if (_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i) && cal.Laborable == true))
                        _diasHabiles += 1;
                    else if (!_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i)) && ((int)_inicioMes.AddDays(i).DayOfWeek > 0 && (int)_inicioMes.AddDays(i).DayOfWeek < 6))
                        _diasHabiles += 1;
                }

                _totalProgramadoAl = _programaProduccionDiara.Where(pro => pro.Fecha.Date <= fechaSeleccionada.Date).Sum(pro => pro.Cajas);

                //// determina el promedio diario de empacadoras
                List<proProduccionEmpacador> _produccionEmpacadores = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_produccion.Select(pro => pro.Id).ToList());
                int _empacadorasDia = 0;
                var _prods = _produccion.GroupBy(pro => pro.Fecha, (pro) => new { Id = pro.Id });
                foreach (var _prod in _prods)
                {
                    _empacadorasDia += _produccionEmpacadores.Where(prodEmp => _prod.Select(pro => pro.Id).Contains(prodEmp.IdProduccion)).GroupBy(proEmp => proEmp.IdTrabajador).Count();
                }

                //// determina la velocidad promédio de fabricación de bobina
                decimal _totalFechas = 0;
                decimal _totalPromedios = 0;
                decimal _totalHorasDeTrabajo = 0;
                //decimal _totalBobinasProducidas = 0;
                var _idsProduccionBobinasPorFecha = _produccionBobinas.GroupBy(pro => pro.Fecha);
                foreach (var _fecha in _idsProduccionBobinasPorFecha)
                {
                    decimal _totalVelocidadFecha = _produccionBobinasDetalle.Where(pro => _fecha.Select(fecha => fecha.Id).Contains(pro.IdProduccionBobina) && pro.VelocidadPromedio.HasValue)
                                                                            .Sum(pro => pro.VelocidadPromedio.Value);
                    decimal _totalBobinas = _produccionBobinasDetalle.Where(pro => _fecha.Select(fecha => fecha.Id).Contains(pro.IdProduccionBobina)).Count();

                    if (_totalBobinas == 0)
                        continue;

                    _totalFechas += 1;
                    _totalPromedios += _totalVelocidadFecha / _totalBobinas;
                    var _horasProduccion = _produccionBobinasDetalle.Where(pro => _fecha.Select(fecha => fecha.Id).Contains(pro.IdProduccionBobina) &&
                                                                                  pro.HoraInicio.HasValue && pro.HoraFin.HasValue)
                                                                    .GroupBy(pro => pro.HoraInicio.Value.ToString("HH:mm") + "-" + pro.HoraFin.Value.ToString("HH:mm")).ToList();

                    foreach (var _grupo in _horasProduccion)
                    {
                        DateTime _horaInicio = new DateTime(2014, 1, 1, int.Parse(_grupo.Key.Substring(0, 2)), int.Parse(_grupo.Key.Substring(3, 2)), 0);
                        DateTime _horaFin = new DateTime(2014, 1, 1, int.Parse(_grupo.Key.Substring(6, 2)), int.Parse(_grupo.Key.Substring(9, 2)), 0);
                        _totalHorasDeTrabajo += _horaFin.Hour <= 3 && _horaInicio.Hour > 21 ?
                                                (decimal)_horaFin.AddDays(1).Subtract(_horaInicio).TotalHours :
                                                (decimal)_horaFin.Subtract(_horaInicio).TotalHours;
                    }

                }

                //// determina la relación de ausencias
                List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorMesPlanta(_inicioMes.Month, _inicioMes.Year, 4).Where(aus => aus.Fecha.Date <= fechaSeleccionada.Date).ToList();
                List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos();
                int _empacadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
                int _operadoresAusentes = _ausencias.Where(aus => _trabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

                //// producción
                indicadores.ProgramadasAlMes = (int)_totalProgramadoMes;
                indicadores.ProgramadasAl = (int)_totalProgramadoAl;
                indicadores.ProducidasAl = (int)_totalFabricadasAl;
                indicadores.Eficacia = _totalProgramadoAl > 0 ? Math.Round(_totalFabricadasAl / _totalProgramadoAl, 4) : 0;
                indicadores.Saldo = (int)(_totalFabricadasAl - _totalProgramadoAl);
                indicadores.PromedioDeCajasPorDia = Math.Round(_totalFabricadasAl / _diasHabiles, 2);
                indicadores.PromedioDeEmpacadoresPorDia = Math.Round((decimal)_empacadorasDia / (decimal)_prods.Count(), 2);
                indicadores.PromedioDeCajasPorDiaPorEmpacadoras = Math.Round(((decimal)_totalFabricadasAl / (decimal)_diasHabiles) / ((decimal)_empacadorasDia / (decimal)_prods.Count()), 2);
                //// laminación
                indicadores.Bobinas = (int)_totalBobinasAl;
                indicadores.KgTransformados = Math.Round(_totalKGTransformadosLaminacion, 2);
                indicadores.VelocidadPromedioDeLaExtrusora = Math.Round(_totalPromedios / _totalFechas, 2);
                indicadores.TiempoDeFabricacionPromedioPorBobina = TimeSpan.FromHours((double)(_totalHorasDeTrabajo / _totalBobinasAl)).ToString().Substring(0, 5);
                indicadores.KgTransformadosPorHora = Math.Round(_totalKGTransformadosLaminacion / _totalHorasDeTrabajo, 2);
                //// materia prima
                indicadores.MateriaPrimaTransformada = Math.Round(_totalKGRealTransformado, 2);
                indicadores.PesoPromedioPorCaja = Math.Round(_totalKGRealTransformado / _totalFabricadasAl, 2);
                //// relación de ausencias
                indicadores.Empacadores = _empacadoresAusentes;
                indicadores.Operadores = _operadoresAusentes;
            }

            indicadores.Ano = fechaSeleccionada.Year;
            indicadores.Mes = fechaSeleccionada.Month;
            indicadores.FechaProgramadasAl = fechaSeleccionada.ToString("yyyy-MM-dd");

            return indicadores;
        }
    }
}
