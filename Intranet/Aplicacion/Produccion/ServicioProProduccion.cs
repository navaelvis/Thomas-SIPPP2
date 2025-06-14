using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Transversal.DTOs.Operaciones;
using Transversal.Enums;
using Transversal.Excepciones;

namespace Aplicacion.Produccion
{
    /// <summary>
    /// Descripción breve de ServicioProProduccion
    /// </summary>
    public partial class ServicioProProduccion
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static List<DTOProducto> ObtenerTodosLosProductos()
        {
            return MetodosProducto.ObtenerTodos().Select(p => new DTOProducto { Id = p.Id, Nombre = p.CodigoProducto }).ToList();
        }

        public static bool AprobarProgramaDeProduccionDiaria(int pAno, int pMes, int pIdPlanta, string pUsuarioQueAprueba, bool pEnTransaccion)
        {
            //// verifica si tiene permisos para guardar
            genUsuario _usuario = MetodosUsuario.Buscar(pUsuarioQueAprueba, conZupla);
            if (_usuario != null && _usuario.OpeAprobarProgramaDeProduccion.Substring(1, 1) != "1")
            {
                throw ExcepcionesDeAplicacion.UsuarioNoTienePermisosParaEstaAccion();
            }

            IEnumerable<int> _idsProgramaDeProduccionDiaria = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(pMes, pAno, pIdPlanta, conZupla).Select(pro => pro.Id);

            if (pEnTransaccion) conZupla.IniciarTransaccionZupla();
            foreach (int _idProgramaDiario in _idsProgramaDeProduccionDiaria)
            {
                proProgramaProduccionDiaria _programa = MetodosProgramaProduccionDiaria.Buscar(_idProgramaDiario, conZupla, pEnTransaccion);
                _programa.UsuarioQueAprueba = pUsuarioQueAprueba;
                _programa.Usuario = pUsuarioQueAprueba;
                if (!MetodosProgramaProduccionDiaria.Aprobar(_programa, conZupla, pEnTransaccion))
                    return false;
            }

            conZupla.CerrarTrasaccionZupla();
            return true;
        }

        public static bool BorrarDetalleDeProduccionDeBobina(int pIdProduccionBobina, bool pEnTransaccion)
        {
            List<int> _idsMovimientosBobina = new List<int>();
            List<proProduccionBobinasDetalle> _detalles = MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(new List<int>() { pIdProduccionBobina }, conZupla);
            foreach (proProduccionBobinasDetalle _detalle in _detalles)
            {
                invMovimientoBobina _movimiento = MetodosMovimientoBobina.BuscarPorCodigoTipoDeMovimiento(_detalle.CodigoBobina, 15, conZupla);
                if (_movimiento != null)
                    _idsMovimientosBobina.Add(_movimiento.Id);
            }

            foreach (int _id in _idsMovimientosBobina)
            {
                MetodosMovimientoBobina.Borrar(_id, conZupla);
            }
            MetodosProduccionBobinasDetalle.BorrarPorIdProduccionBobina(pIdProduccionBobina, conZupla);

            return true;
        }

        public static void CargarProduccionDePP2(DateTime pFechaSeleccionada, DateTime pInicioMes,
            List<proProduccion> pProduccionDelAno, List<proProduccionFunparm> pProduccionFunparmDelAno, List<proProgramaProduccionDiaria> pProgramaDiarioProduccionDelAno, List<proProduccionEmpacador> pProduccionEmpacadoresDelAno,
            List<proMaquina> pMaquinas, List<proMaquinaProducto> pMaquinasProducto, List<proProducto> pProductos, List<proCategoria> pCategorias,
            List<proProductoEspecificacion> pEspecificaciones, List<proCalendario> pCalendario, List<rrhhAusencia> pAusencias, List<rrhhTrabajador> pTrabajadores,
            ref decimal pTotalProgramadasPP2AHoy, ref decimal pTotalResinaPP,
            ref string pCajasProgramadasMesPP2, ref string pCajasFabricadasMesPP2, ref string pPromedioCajasDiaPP2,
            ref string pKgTransformadosPP2, ref string pDiferenciaPorcentualPP2, ref string pPesoPromedioCajaKgPP2,
            ref string pCajaHoraPP2, ref string pResinaPPPP2
            )
        {
            //// busca la producción del mes /////
            List<proProduccion> _produccionDelMes = pProduccionDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month && pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 5).ToList();
            List<proProduccionFunparm> _produccionFunparmDelMes = pProduccionFunparmDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month && pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 5).ToList();
            List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
            //List<proProgramaProduccionMensual> _programaProduccion = _programaProduccionDelAno.Where(pro => pro.Mes == pFechaSeleccionada.Month && pro.Ano == pFechaSeleccionada.Year && pro.IdPlanta == 5).ToList();
            List<proProgramaProduccionDiaria> _programaDiarioProduccionDelMesPlanta = pProgramaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month &&
                pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
            List<proMaquina> _maquinasEnPlanta = pMaquinas.Where(maq => maq.IdPlanta == 5).ToList();
            List<proMaquinaProducto> pMaquinasProductoPlanta = pMaquinasProducto.Where(maqPro => _maquinasEnPlanta.Select(maq => maq.Id).Contains(maqPro.IdMaquina)).ToList();
            List<proProgramaProduccionDiaria> _programaProduccionDiara = pProgramaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month && pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 5).ToList();

            if (_produccionDelMes.Count > 0 && _programaProduccionDiara.Count > 0)
            {
                int _turnos1 = _produccionDelMes.Where(pro => pro.IdTurno == 1).GroupBy(pro => pro.Fecha).Count();
                int _turnos2 = _produccionDelMes.Where(pro => pro.IdTurno == 3).GroupBy(pro => pro.Fecha).Count();
                int _turnos3 = _produccionDelMes.Where(pro => pro.IdTurno == 4).GroupBy(pro => pro.Fecha).Count();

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

                    if (new DateTime(pFechaSeleccionada.Year, pFechaSeleccionada.Month, 1) < DateTime.Parse("01/02/2016"))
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
                        if (new DateTime(pFechaSeleccionada.Year, pFechaSeleccionada.Month, 1) >= DateTime.Parse("01/02/2016"))
                            _estuchesPorCaja = pEspecificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && pInicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                                   decimal.Parse(pEspecificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && pInicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                              .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.EstucheCaja)
                                                              .Last().ToString()) :
                                   1;
                        //// si la fecha es menor al 01/02/2016 se utiliza el peso del carton mas la bolsa de lo contrario se deja en cero 
                        decimal _pesoCajaBolsa = 0;
                        if (new DateTime(pFechaSeleccionada.Year, pFechaSeleccionada.Month, 1) < DateTime.Parse("01/02/2016"))
                            _pesoCajaBolsa = pEspecificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && pInicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                                   decimal.Parse(pEspecificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && pInicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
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

                decimal _totalProgramadoMes = 0;
                decimal _totalProgramadoAl = 0;
                decimal _totalFabricadasAl = _produccionDelMes.Where(pro => pro.Fecha.Date <= pFechaSeleccionada.Date).Sum(pro => pro.CajasBulto);
                decimal _totalKGRealTransformado = 0;
                decimal _totalKGReferencialTransformado = 0;
                foreach (proCategoria _categoria in pCategorias)
                {
                    decimal _totalProgramado = 0;
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    var _productosEnCategoria = pProductos.Where(pro => pro.IdCategoria == _categoria.Id && pMaquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        List<proProgramaProduccionDiaria> _programaDiarioPorProducto = _programaDiarioProduccionDelMesPlanta.Where(prog => prog.IdProducto == _producto.Id).ToList();

                        decimal _cajasProgramadas = _programaDiarioProduccionDelMesPlanta != null ? _programaDiarioProduccionDelMesPlanta.Sum(pro => pro.Cajas) : 0;
                        decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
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
                            _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(pEspecificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());
                        _totalProgramado += _cajasProgramadas;
                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;
                    }

                    _totalProgramadoMes = _programaProduccionDiara.Sum(pro => pro.Cajas);
                    _totalKGRealTransformado += _totalKGReal;
                    _totalKGReferencialTransformado += _totalKGReferencia;
                }

                //// determina los dias hábiles del mes hasta hoy
                int _diasHabiles = 0;
                for (int i = 0; pInicioMes.AddDays(i).Month == pInicioMes.Month && pInicioMes.AddDays(i) <= pFechaSeleccionada; i++)
                {
                    if (pCalendario.Any(cal => cal.Fecha == pInicioMes.AddDays(i) && cal.Laborable == true))
                        _diasHabiles += 1;
                    else if (!pCalendario.Any(cal => cal.Fecha == pInicioMes.AddDays(i)) && ((int)pInicioMes.AddDays(i).DayOfWeek > 0 && (int)pInicioMes.AddDays(i).DayOfWeek < 6))
                        _diasHabiles += 1;
                }
                _totalProgramadoAl = _programaProduccionDiara.Where(pro => pro.Fecha.Date <= pFechaSeleccionada.Date && pro.Fecha.Date <= DateTime.Now.AddDays(-1)).Sum(pro => pro.Cajas);
                pTotalProgramadasPP2AHoy = _totalProgramadoAl;

                //// determina el promedio diario de empacadoras
                List<proProduccionEmpacador> _produccionEmpacadoresPlanta = pProduccionEmpacadoresDelAno.Where(proEmp => _produccionDelMes.Select(pro => pro.Id).Contains(proEmp.IdProduccion)).ToList();
                int _empacadorasDia = 0;
                var _prods = _produccionDelMes.GroupBy(pro => pro.Fecha, (pro) => new { Id = pro.Id });
                foreach (var _prod in _prods)
                {
                    _empacadorasDia += _produccionEmpacadoresPlanta.Where(prodEmp => _prod.Select(pro => pro.Id).Contains(prodEmp.IdProduccion)).GroupBy(proEmp => proEmp.IdTrabajador).Count();
                }

                //// determina la relación de ausencias
                List<rrhhAusencia> _ausenciasPlanta = pAusencias.Where(aus => aus.IdPlanta == 5).ToList();
                int _empacadoresAusentes = _ausenciasPlanta.Where(aus => pTrabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
                int _operadoresAusentes = _ausenciasPlanta.Where(aus => pTrabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

                //// producción
                pCajasProgramadasMesPP2 = string.Format("{0:n0}", _totalProgramadoMes);
                pCajasFabricadasMesPP2 = string.Format("{0:n0}", _totalFabricadasAl);// - _produccionFunparm.Sum(pro => pro.CajasProducidas));
                pPromedioCajasDiaPP2 = _diasHabiles > 0 ? string.Format("{0:n2}", (_totalFabricadasAl / _diasHabiles)) : "";// - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles);
                                                                                                    //// materia prima
                pKgTransformadosPP2 = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado) : "";
                pDiferenciaPorcentualPP2 = _totalKGReferencialTransformado > 0 ?
                    string.Format("{0:p}", (_totalKGRealTransformado / _totalKGReferencialTransformado) - 1) : "";
                pPesoPromedioCajaKgPP2 = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado / (_totalFabricadasAl)) : "";
                ////// relación de ausencias
                pCajaHoraPP2 = string.Format("{0:n2}", (_totalFabricadasAl) / //_diasHabiles /
                    ((_turnos1 * 9) + (_turnos2 * 8) + (_turnos3 * 7)));
                pResinaPPPP2 = string.Format("{0:n2}", _totalKGRealTransformado);

                pTotalResinaPP += _totalKGRealTransformado;
            }
        }

        public static void CargarProduccionDePP(DateTime pFechaSeleccionada, DateTime pInicioMes,
            List<proProduccion> pProduccionDelAno, List<proProduccionFunparm> pProduccionFunparmDelAno, List<proProgramaProduccionDiaria> pProgramaDiarioProduccionDelAno, List<proProduccionEmpacador> pProduccionEmpacadoresDelAno,
            List<proMaquina> pMaquinas, List<proMaquinaProducto> pMaquinasProducto, List<proProducto> pProductos, List<proCategoria> pCategorias, List<proProduccionBobinas> pProduccionBobinas, List<proProduccionBobinasDetalle> pProduccionBobinasDetalle,
            List<proPesoProm> pPesosProm,
            List<proProductoEspecificacion> pEspecificaciones, List<proCalendario> pCalendario, List<rrhhAusencia> pAusencias, List<rrhhTrabajador> pTrabajadores,
            ref decimal pTotalProgramadasPPAHoy, ref decimal pTotalResinaPP,
            ref string pCajasProgramadasMesPP, ref string pCajasFabricadasMesPP, ref string pPromedioCajasDiaPP,
            ref string pPromedioCajasDiaEmpacadorPP, ref string pKgTransformadosPP, ref string pDiferenciaPorcentualPP, ref string pPesoPromedioCajaKgPP,
            ref string pCajaHoraPP, ref string pResinaPPPP
            )
        {
            List<proProduccion> _produccionDelMes = pProduccionDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month && pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 4).ToList();
            List<proProduccionFunparm> _produccionFunparmDelMes = pProduccionFunparmDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month && pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 4).ToList();
            List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
            //List<proProgramaProduccionMensual> _programaProduccion = _programaProduccionDelAno.Where(pro => pro.Mes == drpMes.SelectedIndex + 1 && pro.Ano == int.Parse(txtAno.Text) && pro.IdPlanta == 4).ToList();
            List<proProgramaProduccionDiaria> _programaDiarioProduccionDelMesPlanta = pProgramaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month &&
                pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 4 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
            List<proMaquina> _maquinasEnPlanta = pMaquinas.Where(maq => maq.IdPlanta == 4).ToList();
            List<proMaquinaProducto> _maquinasProductoPlanta = pMaquinasProducto.Where(maqPro => _maquinasEnPlanta.Select(maq => maq.Id).Contains(maqPro.IdMaquina)).ToList();
            List<proProgramaProduccionDiaria> _programaProduccionDiara = pProgramaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month && pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 4).ToList();
            List<proProduccionBobinas> _produccionBobinasPlanta = pProduccionBobinas.Where(pro => pro.IdLaminadora == 5).ToList();
            List<proProduccionBobinasDetalle> _produccionBobinasDetallePlanta = pProduccionBobinasDetalle.Where(proDet => _produccionBobinasPlanta.Select(pro => pro.Id).Contains(proDet.IdProduccionBobina)).ToList();

            if (_produccionDelMes.Count() > 0 && _programaDiarioProduccionDelMesPlanta.Count > 0)
            {
                decimal _cajasProgramadas = _programaDiarioProduccionDelMesPlanta != null ? _programaDiarioProduccionDelMesPlanta.Sum(pro => pro.Cajas) : 0;
                decimal _cajasFabricadasDelMes = _produccionDelMes.Sum(pro => pro.CajasBulto);
                int _turnos1 = _produccionDelMes.Where(pro => pro.IdTurno == 1).GroupBy(pro => pro.Fecha).Count();
                int _turnos2 = _produccionDelMes.Where(pro => pro.IdTurno == 3).GroupBy(pro => pro.Fecha).Count();
                int _turnos3 = _produccionDelMes.Where(pro => pro.IdTurno == 4).GroupBy(pro => pro.Fecha).Count();

                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMes)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosPromPlanta = pPesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
                    {
                        decimal _pesoCajaBolsa = pEspecificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && pInicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                                decimal.Parse(pEspecificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && pInicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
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
                decimal _totalKGReferencialTransformado = 0;
                decimal _totalBobinasAl = _produccionBobinasDetallePlanta.Count();
                decimal _totalKGProcesados = _produccionBobinasDetallePlanta.Where(pro => pro.Ancho.HasValue && pro.Diametro.HasValue)
                                                                      .Sum(pro => ServicioProLaminacion.CalcularPesoBobinaPP(pro.Diametro.Value, pro.Ancho.Value));
                foreach (proCategoria _categoria in pCategorias)
                {
                    decimal _totalProgramado = 0;
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    List<proProducto> _productosEnCategoria = pProductos.Where(pro => pro.IdCategoria == _categoria.Id && pMaquinasProducto.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria)
                    {
                        List<proProgramaProduccionDiaria> _programaDiarioPorProducto = _programaDiarioProduccionDelMesPlanta.Where(prog => prog.IdProducto == _producto.Id).ToList();

                        decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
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
                            _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(pEspecificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());
                        _totalProgramado += _cajasProgramadas;
                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;
                    }

                    _totalProgramadoMes += _totalProgramado;
                    _totalFabricadasAl += _totalFabricadas;
                    _totalKGRealTransformado += _totalKGReal;
                    _totalKGReferencialTransformado += _totalKGReferencia;
                    //switch (_categoria.CodigoCategoria)
                    //{
                    //    case "VASOS":
                    //        tcVasos.Text = string.Format("{0:n0}", _totalFabricadas);
                    //        break;
                    //    case "TAPAS":
                    //        tcTapas.Text = string.Format("{0:n0}", _totalFabricadas - _produccionFunparm.Sum(pro => pro.CajasProducidas));
                    //        break;
                    //    case "PITILLOS":
                    //        tcPitillos.Text = string.Format("{0:n0}", _totalFabricadas);
                    //        break;
                    //    case "HELADERÍA":
                    //        tcHeladeria.Text = string.Format("{0:n0}", _totalFabricadas);
                    //        break;
                    //}
                }

                //// determina los dias hábiles del mes hasta hoy
                int _diasHabiles = 0;
                List<proCalendario> _calendarioPlanta = pCalendario.Where(cal => cal.Fecha >= pInicioMes && cal.Fecha <= DateTime.Now.AddDays(-1)).ToList();
                for (int i = 0; pInicioMes.AddDays(i).Month == pInicioMes.Month && pInicioMes.AddDays(i) <= DateTime.Now.AddDays(-1); i++)
                {
                    if (_calendarioPlanta.Any(cal => cal.Fecha == pInicioMes.AddDays(i) && cal.Laborable == true))
                        _diasHabiles += 1;
                    else if (!_calendarioPlanta.Any(cal => cal.Fecha == pInicioMes.AddDays(i)) && ((int)pInicioMes.AddDays(i).DayOfWeek > 0 && (int)pInicioMes.AddDays(i).DayOfWeek < 6))
                        _diasHabiles += 1;
                }
                //for (int i = 0; _inicioMes.AddDays(i).Month == _inicioMes.Month && _inicioMes.AddDays(i) <= _fechaSeleccionada; i++)
                //{
                //    if (_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i) && cal.Laborable == true))
                //        _diasHabiles += 1;
                //    else if (!_calendario.Any(cal => cal.Fecha == _inicioMes.AddDays(i)) && ((int)_inicioMes.AddDays(i).DayOfWeek > 0 && (int)_inicioMes.AddDays(i).DayOfWeek < 6))
                //        _diasHabiles += 1;
                //}

                _totalProgramadoAl = _programaProduccionDiara.Where(pro => pro.Fecha.Date <= pFechaSeleccionada.Date && pro.Fecha.Date <= DateTime.Now.AddDays(-1).Date).Sum(pro => pro.Cajas);
                pTotalProgramadasPPAHoy = _totalProgramadoAl;

                //// determina el promedio diario de empacadoras
                List<proProduccionEmpacador> _produccionEmpacadoresPlanta = pProduccionEmpacadoresDelAno.Where(proEmp => _produccionDelMes.Select(pro => pro.Id).Contains(proEmp.IdProduccion)).ToList();
                int _empacadorasDia = 0;
                var _prods = _produccionDelMes.GroupBy(pro => pro.Fecha, (pro) => new { Id = pro.Id });
                foreach (var _prod in _prods)
                {
                    _empacadorasDia += _produccionEmpacadoresPlanta.Where(prodEmp => _prod.Select(pro => pro.Id).Contains(prodEmp.IdProduccion)).GroupBy(proEmp => proEmp.IdTrabajador).Count();
                }

                //// determina la velocidad promédio de fabricación de bobina
                decimal _totalFechas = 0;
                decimal _totalPromedios = 0;
                decimal _totalHorasDeTrabajo = 0;
                var _idsProduccionBobinasPorFecha = _produccionBobinasPlanta.GroupBy(pro => pro.Fecha);
                foreach (var _fecha in _idsProduccionBobinasPorFecha)
                {
                    decimal _totalVelocidadFecha = _produccionBobinasDetallePlanta.Where(pro => _fecha.Select(fecha => fecha.Id).Contains(pro.IdProduccionBobina) && pro.VelocidadPromedio.HasValue)
                                                                            .Sum(pro => pro.VelocidadPromedio.Value);
                    decimal _totalBobinas = _produccionBobinasDetallePlanta.Where(pro => _fecha.Select(fecha => fecha.Id).Contains(pro.IdProduccionBobina)).Count();

                    _totalFechas += 1;
                    if (_totalVelocidadFecha > 0 && _totalBobinas > 0)
                        _totalPromedios += _totalVelocidadFecha / _totalBobinas;
                    var _horasProduccion = _produccionBobinasDetallePlanta.Where(pro => _fecha.Select(fecha => fecha.Id).Contains(pro.IdProduccionBobina) &&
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
                List<rrhhAusencia> _ausenciasPlanta = pAusencias.Where(aus => aus.IdPlanta == 4).ToList();
                int _empacadoresAusentes = pAusencias.Where(aus => pTrabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
                int _operadoresAusentes = pAusencias.Where(aus => pTrabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

                _totalProgramadoMes = _totalProgramadoMes == 0 ? _programaProduccionDiara.Sum(pro => pro.Cajas) : _totalProgramadoMes;

                //// producción
                pCajasProgramadasMesPP = string.Format("{0:n0}", _cajasProgramadas);
                pCajasFabricadasMesPP = string.Format("{0:n0}", _cajasFabricadasDelMes);// - _produccionFunparm.Sum(pro => pro.CajasProducidas));
                pPromedioCajasDiaPP = _diasHabiles > 0 ? string.Format("{0:n2}", (_cajasFabricadasDelMes / _diasHabiles)) : "";// - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles);
                pPromedioCajasDiaEmpacadorPP = _diasHabiles > 0 ? string.Format("{0:n2}", (((decimal)_totalFabricadasAl / (decimal)_diasHabiles) / // - _produccionFunparm.Sum(pro => pro.CajasProducidas)) / _diasHabiles) /
                                                                             ((decimal)_empacadorasDia / (decimal)_prods.Count()))) : "";
                //// materia prima
                pKgTransformadosPP = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado) : "";
                pDiferenciaPorcentualPP = _totalKGReferencialTransformado > 0 ?
                    string.Format("{0:p}", ((_totalKGRealTransformado) / (_totalKGReferencialTransformado)) - 1) :
                    "";
                pPesoPromedioCajaKgPP = _totalKGRealTransformado > 0 ? string.Format("{0:n2}", _totalKGRealTransformado / (decimal.Parse(pCajasFabricadasMesPP))) : "";
                //// relación de ausencias
                pCajaHoraPP = string.Format("{0:n2}", (_totalFabricadasAl) / //_diasHabiles /
                    ((_turnos1 * 9) + (_turnos2 * 8) + (_turnos3 * 7)));
                pResinaPPPP = string.Format("{0:n2}", _totalKGRealTransformado);

                pTotalResinaPP += _totalKGRealTransformado;
            }
        }

        public static void CargarProduccionDePS(DateTime pFechaSeleccionada, DateTime pInicioMes,
            List<proProduccion> pProduccionDelAno, List<proProduccionFunparm> pProduccionFunparmDelAno, List<proProgramaProduccionDiaria> pProgramaDiarioProduccionDelAno, List<proProduccionEmpacador> pProduccionEmpacadoresDelAno,
            List<proMaquina> pMaquinas, List<proMaquinaProducto> pMaquinasProducto, List<proProducto> pProductos, List<proCategoria> pCategorias, List<proProduccionBobinas> pProduccionBobinas, List<proProduccionBobinasDetalle> pProduccionBobinasDetalle,
            List<proPesoProm> pPesosProm,
            List<proProductoEspecificacion> pEspecificaciones, List<proCalendario> pCalendario, List<rrhhAusencia> pAusencias, List<rrhhTrabajador> pTrabajadores,
            ref decimal pTotalProgramadasPSAHoy, ref decimal pTotalResinaPS,
            ref string pCajasProgramadasMesPS, ref string pCajasFabricadasMesPS, ref string pPromedioCajasDiaPS,
            ref string pPromedioCajasDiaEmpacadorPS, ref string pKgTransformadosPS, ref string pDiferenciaPorcentualPS, ref string pPesoPromedioCajaKgPS,
            ref string pCajaHoraPS, ref string pResinaPSPS)
        {
            //// busca la producción del mes /////
            List<proProduccion> _produccionDelMes = pProduccionDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month && pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto.Value))).ToList();
            List<proProduccionFunparm> _produccionFunparmDelMes = pProduccionFunparmDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month && pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
            List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
            List<proProgramaProduccionDiaria> _programaDiarioProduccionDelMesPlanta = pProgramaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month &&
                pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 1 && !(new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
            List<proMaquina> _maquinasEnPlanta = pMaquinas.Where(maq => maq.IdPlanta == 1).ToList();
            List<proMaquinaProducto> _maquinasProductoPlanta = pMaquinasProducto.Where(maqPro => _maquinasEnPlanta.Select(maq => maq.Id).Contains(maqPro.IdMaquina)).ToList();

            if (_produccionDelMes.Count() > 0 && _programaDiarioProduccionDelMesPlanta.Count > 0)
            {
                decimal _cajasProgramadas = _programaDiarioProduccionDelMesPlanta != null ? _programaDiarioProduccionDelMesPlanta.Sum(pro => pro.Cajas) : 0;
                decimal _cajasFabricadasDelMes = _produccionDelMes.Sum(pro => pro.CajasBulto) + _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas);
                int _turnos1 = _produccionDelMes.Where(pro => pro.IdTurno == 1).GroupBy(pro => pro.Fecha).Count();
                int _turnos2 = _produccionDelMes.Where(pro => pro.IdTurno == 3).GroupBy(pro => pro.Fecha).Count();
                int _turnos3 = _produccionDelMes.Where(pro => pro.IdTurno == 4).GroupBy(pro => pro.Fecha).Count();

                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMes)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosPromPlanta = pPesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
                    {
                        decimal _pesoCajaBolsa = pEspecificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && pInicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                            decimal.Parse(pEspecificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && pInicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                       .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                       .Last().ToString()) :
                            0;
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
                foreach (proProduccionFunparm _pro in _produccionFunparmDelMes)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasProducidas;

                    List<proPesoProm> _pesosPromPlanta = pPesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
                    {
                        decimal _pesoCajaBolsa = pEspecificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && pInicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                            decimal.Parse(pEspecificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && pInicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                       .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                       .Last().ToString()) :
                            0;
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

                decimal _totalProgramadoAl = 0;
                decimal _totalFabricadasAl = 0;
                decimal _totalKGRealEstireno = 0;
                decimal _totalKGReferencialEstireno = 0;
                decimal _totalVasosPS = 0;
                decimal _totalTapasPS = 0;
                decimal _totalHeladeriaPS = 0;

                foreach (proCategoria _categoria in pCategorias)
                {
                    decimal _totalProgramado = 0;
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    var _productosEnCategoria = pProductos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProductoPlanta.Any(maq => maq.IdProducto == pro.Id)).ToList();


                    foreach (proProducto _producto in _productosEnCategoria.Where(pro => !(new int[] { 32, 33, 62 }.Contains(pro.Id))))
                    {
                        List<proProgramaProduccionDiaria> _programaDiarioPorProducto = _programaDiarioProduccionDelMesPlanta.Where(prog => prog.IdProducto == _producto.Id).ToList();

                        decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto) + _produccionFunparmDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
                        decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
                        decimal _eficaciaProducto = _cajasProgramadas > 0 ? Math.Round(_cajasFabricadas / _cajasProgramadas, 2) : 1;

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
                            _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(pEspecificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());

                        _totalProgramado += _cajasProgramadas;
                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;
                    }

                    //_totalProgramadoMes += _totalProgramado;
                    _totalFabricadasAl += _totalFabricadas;
                    switch (_categoria.CodigoCategoria)
                    {
                        case "VASOS":
                            _totalVasosPS = _totalFabricadas;
                            _totalKGRealEstireno += _totalKGReal;
                            _totalKGReferencialEstireno += _totalKGReferencia;
                            break;
                        case "TAPAS":
                            //_totalTapasPS = _totalFabricadas - _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas);
                            _totalTapasPS = _totalFabricadas;
                            _totalKGRealEstireno += _totalKGReal;
                            _totalKGReferencialEstireno += _totalKGReferencia;
                            break;
                        case "HELADERIA":
                            //_totalHeladeriaPS = _totalFabricadas - _produccionDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasBulto)
                            //                                                            - _produccionFunparmDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas);
                            _totalHeladeriaPS = _totalFabricadas - _produccionDelMes.Where(pro => new int[] { 22, 23, 24 }.Contains(pro.IdProducto.Value)).Sum(pro => pro.CajasBulto);
                            _totalKGRealEstireno += _totalKGReal;
                            _totalKGReferencialEstireno += _totalKGReferencia;
                            break;
                    }
                }

                //// determina los dias hábiles del mes hasta hoy
                int _diasHabiles = 0;
                List<proCalendario> _calendarioPlanta = pCalendario.Where(cal => cal.Fecha >= pInicioMes && cal.Fecha <= DateTime.Now.AddDays(-1)).ToList();
                for (int i = 0; pInicioMes.AddDays(i).Month == pInicioMes.Month && pInicioMes.AddDays(i) <= DateTime.Now.AddDays(-1); i++)
                {
                    if (_calendarioPlanta.Any(cal => cal.Fecha == pInicioMes.AddDays(i) && cal.Laborable == true))
                        _diasHabiles += 1;
                    else if (!_calendarioPlanta.Any(cal => cal.Fecha == pInicioMes.AddDays(i)) && ((int)pInicioMes.AddDays(i).DayOfWeek > 0 && (int)pInicioMes.AddDays(i).DayOfWeek < 6))
                        _diasHabiles += 1;
                }

                //// determina las cajas programadas hasta hoy segun promedio diario por semana
                int _diasHabilesSemana = 0;
                int _semana = 1;
                DateTime _inicioSemana = pInicioMes;
                int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
                ServicioProCalendario.CalcularDiasHabilesPorSemana(pInicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
                for (int i = 0; _inicioSemana.AddDays(i) <= pFechaSeleccionada && _inicioSemana.AddDays(i) <= DateTime.Now.AddDays(-1); i++)
                {
                    DateTime _diaPorEvaluar = _inicioSemana.AddDays(i);
                    if (_calendarioPlanta.Any(cal => cal.Fecha == _diaPorEvaluar && cal.Laborable == true))
                        _diasHabilesSemana += 1;
                    else if (!_calendarioPlanta.Any(cal => cal.Fecha == _diaPorEvaluar) && ((int)_diaPorEvaluar.DayOfWeek > 0 && (int)_diaPorEvaluar.DayOfWeek < 6))
                        _diasHabilesSemana += 1;

                    //if ((int)_diaPorEvaluar.DayOfWeek == 6 && _diasHabilesSemana > 0)
                    //{
                    //    var _debug = _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).ToList();
                    //    if (_semana == 1 && _diasSemana1 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value) / _diasSemana1 * _diasHabilesSemana;
                    //    else if (_semana == 2 && _diasSemana2 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value) / _diasSemana2 * _diasHabilesSemana;
                    //    else if (_semana == 3 && _diasSemana3 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value) / _diasSemana3 * _diasHabilesSemana;
                    //    else if (_semana == 4 && _diasSemana4 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value) / _diasSemana4 * _diasHabilesSemana;
                    //    else if (_semana == 5 && _diasSemana5 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value) / _diasSemana5 * _diasHabilesSemana;
                    //}
                    //else if (_diaPorEvaluar.Date == DateTime.Now.AddDays(-1).Date)
                    //{
                    //    var _debug = _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).ToList();
                    //    if (_semana == 1 && _diasSemana1 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value) / _diasSemana1 * _diasHabilesSemana;
                    //    else if (_semana == 2 && _diasSemana2 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value) / _diasSemana2 * _diasHabilesSemana;
                    //    else if (_semana == 3 && _diasSemana3 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value) / _diasSemana3 * _diasHabilesSemana;
                    //    else if (_semana == 4 && _diasSemana4 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value) / _diasSemana4 * _diasHabilesSemana;
                    //    else if (_semana == 5 && _diasSemana5 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value) / _diasSemana5 * _diasHabilesSemana;
                    //}
                    _totalProgramadoAl = _programaDiarioProduccionDelMesPlanta.Where(pro => pro.Fecha <= DateTime.Now.AddDays(-1).Date).Sum(pro => pro.Cajas);

                    if ((int)_diaPorEvaluar.DayOfWeek == 6)
                    {
                        if (!(i == 0 && _inicioSemana.Day == 1))
                            _semana += 1;
                        _inicioSemana = _inicioSemana.AddDays(i + 2);
                        i = -1;
                        _diasHabilesSemana = 0;
                    }
                }
                pTotalProgramadasPSAHoy = _totalProgramadoAl;

                //// determina el promedio diario de empacadoras
                List<proProduccionEmpacador> _produccionEmpacadoresPlanta = pProduccionEmpacadoresDelAno.Where(proEmp => _produccionDelMes.Select(pro => pro.Id).Contains(proEmp.IdProduccion)).ToList();
                List<int> _empacadorasDia = new List<int>();
                var _prods = _produccionDelMes.GroupBy(pro => pro.Fecha, (pro) => new { Id = pro.Id });
                foreach (var _prod in _prods)
                {
                    List<proProduccionEmpacador> _prodsEmpacadores = _produccionEmpacadoresPlanta.Where(prodEmp => _prod.Select(pro => pro.Id).Contains(prodEmp.IdProduccion)).ToList();
                    _empacadorasDia.Add(_prodsEmpacadores.Select(prodEmp => prodEmp.IdTrabajador).Distinct().Count());
                }

                //// determina la relación de ausencias
                List<rrhhAusencia> _ausenciasPlanta = pAusencias.Where(aus => aus.IdPlanta == 1).ToList();
                int _empacadoresAusentes = _ausenciasPlanta.Where(aus => pTrabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
                int _operadoresAusentes = _ausenciasPlanta.Where(aus => pTrabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

                //// producción
                pCajasProgramadasMesPS = string.Format("{0:n0}", _cajasProgramadas);
                //btnCajasFabricadasMesPS = string.Format("{0:n0}", _totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas));
                //lblPromedioCajasDiaPS = string.Format("{0:n2}", (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) / _diasHabiles);
                pCajasFabricadasMesPS = string.Format("{0:n0}", _cajasFabricadasDelMes);
                pPromedioCajasDiaPS = _diasHabiles > 0 ? string.Format("{0:n2}", _cajasFabricadasDelMes / _diasHabiles) : "";
                pPromedioCajasDiaEmpacadorPS = string.Format("{0:n2}", ((decimal)_empacadorasDia.Sum() / (decimal)_empacadorasDia.Count()));
                ////// materia prima
                pKgTransformadosPS = _totalKGRealEstireno > 0 ? string.Format("{0:n2}", _totalKGRealEstireno) : "";
                pDiferenciaPorcentualPS = _totalKGReferencialEstireno > 0 ?
                    string.Format("{0:p}",
                        ((_totalKGRealEstireno) / (_totalKGReferencialEstireno)) - 1) :
                    "";
                //lblPesoPromedioCajaKgPS = (_totalKGRealEstireno > 0 ? string.Format("{0:n2}", _totalKGRealEstireno / (_totalHeladeriaPS + _totalVasosPS + _totalTapasPS + _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas))) : "");
                pPesoPromedioCajaKgPS = (_totalKGRealEstireno > 0 && _totalHeladeriaPS + _totalVasosPS + _totalTapasPS > 0 ? string.Format("{0:n2}", _totalKGRealEstireno / (_totalHeladeriaPS + _totalVasosPS + _totalTapasPS)) : "");
                ////// relación de ausencias
                //lblCajaHoraPS = string.Format("{0:n2}", (_totalFabricadasAl - _produccionFunparmDelMes.Sum(pro => pro.CajasProducidas)) / //_diasHabiles /
                //    ((_turnos1 * 9) + (_turnos2 * 8) + (_turnos3 * 7)));
                pCajaHoraPS = string.Format("{0:n2}", (_cajasFabricadasDelMes) / //_diasHabiles /
                    ((_turnos1 * 9) + (_turnos2 * 8) + (_turnos3 * 7)));
                pResinaPSPS = string.Format("{0:n2}", _totalKGRealEstireno);

                pTotalResinaPS += _totalKGRealEstireno;
            }
        }

        public static void CargarProduccionPITILLO(DateTime pFechaSeleccionada, DateTime pInicioMes,
            List<proProduccion> pProduccionDelAno, List<proProgramaProduccionDiaria> pProgramaDiarioProduccionDelAno, List<proProduccionEmpacador> pProduccionEmpacadoresDelAno,
            List<proMaquina> pMaquinas, List<proMaquinaProducto> pMaquinasProducto, List<proPesoProm> pPesosProm,
            List<proProductoEspecificacion> pEspecificaciones, List<proCalendario> pCalendario, List<proCategoria> pCategorias,
            List<proProducto> pProductos, List<rrhhAusencia> pAusencias, List<rrhhTrabajador> pTrabajadores,
            ref decimal pTotalProgramadasPITILLOAHoy, ref decimal pTotalResinaPP,
            ref string pCajasProgramadasMesPITILLO, ref string pCajasFabricadasMesPITILLO, ref string pPromedioCajasDiaPITILLO,
            ref string pPromedioCajasDiaEmpacadorPITILLO, ref string pKgTransformadosPITILLO, ref string pDiferenciaPorcentualPITILLO, ref string pPesoPromedioCajaKgPITILLO,
            ref string pCajaHoraPITILLO, ref string pResinaPP
            )
        {
            List<proProduccion> _produccionDelMes = pProduccionDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month && pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 1 && new int[] { 32, 33, 62 }.Contains(pro.IdProducto.Value)).ToList();
            List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
            List<proProgramaProduccionDiaria> _programaDiarioProduccionDelMesPlanta = pProgramaDiarioProduccionDelAno.Where(pro => pro.Fecha.Month == pFechaSeleccionada.Month &&
                pro.Fecha.Year == pFechaSeleccionada.Year && pro.IdPlanta == 1 && (new int[] { 32, 33, 62 }.Contains(pro.IdProducto))).ToList();
            List<proMaquina> _maquinasEnPlanta = pMaquinas.Where(maq => maq.IdPlanta == 1).ToList();
            List<proMaquinaProducto> _maquinasProductoPlanta = pMaquinasProducto.Where(maqPro => _maquinasEnPlanta.Select(maq => maq.Id).Contains(maqPro.IdMaquina)).ToList();

            if (_produccionDelMes.Count() > 0 && _programaDiarioProduccionDelMesPlanta.Count > 0)
            {
                int _turnos1 = _produccionDelMes.Where(pro => pro.IdTurno == 1).GroupBy(pro => pro.Fecha).Count();
                int _turnos2 = _produccionDelMes.Where(pro => pro.IdTurno == 3).GroupBy(pro => pro.Fecha).Count();
                int _turnos3 = _produccionDelMes.Where(pro => pro.IdTurno == 4).GroupBy(pro => pro.Fecha).Count();

                //// revisa los pesos promedio
                foreach (proProduccion _pro in _produccionDelMes)
                {
                    DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
                    _dtoPesoProm.IdProduccion = _pro.Id;
                    _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
                    _dtoPesoProm.Fecha = _pro.Fecha;
                    _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

                    List<proPesoProm> _pesosPromPlanta = pPesosProm.Where(pesPro => pesPro.IdProduccion == _pro.Id).ToList();
                    foreach (proPesoProm _peso in _pesosPromPlanta)
                    {
                        decimal _pesoCajaBolsa = pEspecificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && pInicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                            decimal.Parse(pEspecificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && pInicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                       .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                       .Last().ToString()) :
                            0;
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

                decimal _totalProgramadoMes = 0;
                decimal _totalProgramadoAl = 0;
                decimal _totalFabricadasAl = 0;
                decimal _totalKGRealJ600 = 0;
                decimal _totalKGReferencialJ600 = 0;
                decimal _totalPitillosPITILLO = 0;

                foreach (proCategoria _categoria in pCategorias)
                {
                    decimal _totalProgramado = 0;
                    decimal _totalFabricadas = 0;
                    decimal _totalKGReal = 0;
                    decimal _totalKGReferencia = 0;

                    var _productosEnCategoria = pProductos.Where(pro => pro.IdCategoria == _categoria.Id && _maquinasProductoPlanta.Any(maq => maq.IdProducto == pro.Id)).ToList();

                    foreach (proProducto _producto in _productosEnCategoria.Where(pro => new int[] { 32, 33, 62 }.Contains(pro.Id)))
                    {
                        List<proProgramaProduccionDiaria> _programaDiarioPorProducto = _programaDiarioProduccionDelMesPlanta.Where(prog => prog.IdProducto == _producto.Id).ToList();

                        decimal _cajasProgramadas = _programaDiarioProduccionDelMesPlanta != null ? _programaDiarioProduccionDelMesPlanta.Where(prog => prog.IdProducto == _producto.Id).Sum(pro => pro.Cajas) : 0;
                        decimal _cajasFabricadas = _produccionDelMes.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasBulto);
                        decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
                        decimal _eficaciaProducto = _cajasProgramadas > 0 ? Math.Round(_cajasFabricadas / _cajasProgramadas, 2) : 1;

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
                            _totalFecha += _cantidadPesos > 0 ? (Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha) : 0;
                        }
                        decimal _totalKgReal = _totalFecha;
                        decimal _totalKgReferencia = _cajasFabricadas * decimal.Parse(pEspecificaciones.Where(esp => esp.IdProducto == _producto.Id)
                                                                                                       .OrderBy(esp => esp.FechaVigencia)
                                                                                                       .Select(esp => esp.KgCaja.Value.ToString()).Last());

                        _totalProgramado += _cajasProgramadas;
                        _totalFabricadas += _cajasFabricadas;
                        _totalKGReal += _totalKgReal;
                        _totalKGReferencia += _totalKgReferencia;
                    }

                    _totalProgramadoMes += _totalProgramado;
                    _totalFabricadasAl += _totalFabricadas;
                    switch (_categoria.CodigoCategoria)
                    {
                        case "PITILLOS":
                            _totalPitillosPITILLO = _totalFabricadas;
                            _totalKGRealJ600 += _totalKGReal;
                            _totalKGReferencialJ600 += _totalKGReferencia;
                            break;
                    }
                }

                //// determina los dias hábiles del mes hasta hoy
                int _diasHabiles = 0;
                List<proCalendario> _calendarioPlanta = pCalendario.Where(cal => cal.Fecha >= pInicioMes && cal.Fecha <= DateTime.Now.AddDays(-1)).ToList();
                for (int i = 0; pInicioMes.AddDays(i).Month == pInicioMes.Month && pInicioMes.AddDays(i) <= DateTime.Now.AddDays(-1); i++)
                {
                    if (_calendarioPlanta.Any(cal => cal.Fecha == pInicioMes.AddDays(i) && cal.Laborable == true))
                        _diasHabiles += 1;
                    else if (!_calendarioPlanta.Any(cal => cal.Fecha == pInicioMes.AddDays(i)) && ((int)pInicioMes.AddDays(i).DayOfWeek > 0 && (int)pInicioMes.AddDays(i).DayOfWeek < 6))
                        _diasHabiles += 1;
                }

                //// determina las cajas programadas hasta hoy segun promedio diario por semana
                int _diasHabilesSemana = 0;
                int _semana = 1;
                DateTime _inicioSemana = pInicioMes;
                int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
                ServicioProCalendario.CalcularDiasHabilesPorSemana(pInicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
                for (int i = 0; _inicioSemana.AddDays(i) <= pFechaSeleccionada && _inicioSemana.AddDays(i) <= DateTime.Now.AddDays(-1); i++)
                {
                    DateTime _diaPorEvaluar = _inicioSemana.AddDays(i);
                    if (_calendarioPlanta.Any(cal => cal.Fecha == _diaPorEvaluar && cal.Laborable == true))
                        _diasHabilesSemana += 1;
                    else if (!_calendarioPlanta.Any(cal => cal.Fecha == _diaPorEvaluar) && ((int)_diaPorEvaluar.DayOfWeek > 0 && (int)_diaPorEvaluar.DayOfWeek < 6))
                        _diasHabilesSemana += 1;

                    //if ((int)_diaPorEvaluar.DayOfWeek == 6 && _diasHabilesSemana > 0)
                    //{
                    //    if (_semana == 1 && _diasSemana1 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value) / _diasSemana1 * _diasHabilesSemana;
                    //    else if (_semana == 2 && _diasSemana2 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value) / _diasSemana2 * _diasHabilesSemana;
                    //    else if (_semana == 3 && _diasSemana3 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value) / _diasSemana3 * _diasHabilesSemana;
                    //    else if (_semana == 4 && _diasSemana4 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value) / _diasSemana4 * _diasHabilesSemana;
                    //    else if (_semana == 5 && _diasSemana5 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value) / _diasSemana5 * _diasHabilesSemana;
                    //}
                    //else if (_diaPorEvaluar.Date == DateTime.Now.AddDays(-1).Date)
                    //{
                    //    if (_semana == 1 && _diasSemana1 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana1.HasValue).Sum(pro => pro.CajasSemana1.Value) / _diasSemana1 * _diasHabilesSemana;
                    //    else if (_semana == 2 && _diasSemana2 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana2.HasValue).Sum(pro => pro.CajasSemana2.Value) / _diasSemana2 * _diasHabilesSemana;
                    //    else if (_semana == 3 && _diasSemana3 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana3.HasValue).Sum(pro => pro.CajasSemana3.Value) / _diasSemana3 * _diasHabilesSemana;
                    //    else if (_semana == 4 && _diasSemana4 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana4.HasValue).Sum(pro => pro.CajasSemana4.Value) / _diasSemana4 * _diasHabilesSemana;
                    //    else if (_semana == 5 && _diasSemana5 > 0)
                    //        _totalProgramadoAl += _programaProduccion.Where(pro => pro.CajasSemana5.HasValue).Sum(pro => pro.CajasSemana5.Value) / _diasSemana5 * _diasHabilesSemana;
                    //}
                    _totalProgramadoAl = _programaDiarioProduccionDelMesPlanta.Where(pro => pro.Fecha <= DateTime.Now.AddDays(-1).Date).Sum(pro => pro.Cajas);

                    if ((int)_diaPorEvaluar.DayOfWeek == 6)
                    {
                        if (!(i == 0 && _inicioSemana.Day == 1))
                            _semana += 1;
                        _inicioSemana = _inicioSemana.AddDays(i + 2);
                        i = -1;
                        _diasHabilesSemana = 0;
                    }
                }
                pTotalProgramadasPITILLOAHoy = _totalProgramadoAl;

                //// determina el promedio diario de empacadoras
                List<proProduccionEmpacador> _produccionEmpacadoresPlanta = pProduccionEmpacadoresDelAno.Where(proEmp => _produccionDelMes.Select(pro => pro.Id).Contains(proEmp.IdProduccion)).ToList();
                List<int> _empacadorasDia = new List<int>();
                var _prods = _produccionDelMes.GroupBy(pro => pro.Fecha, (pro) => new { Id = pro.Id });
                foreach (var _prod in _prods)
                {
                    List<proProduccionEmpacador> _prodsEmpacadores = _produccionEmpacadoresPlanta.Where(prodEmp => _prod.Select(pro => pro.Id).Contains(prodEmp.IdProduccion)).ToList();
                    _empacadorasDia.Add(_prodsEmpacadores.Select(prodEmp => prodEmp.IdTrabajador).Distinct().Count());
                }

                //// determina la relación de ausencias
                List<rrhhAusencia> _ausenciasPlanta = pAusencias.Where(aus => aus.IdPlanta == 1).ToList();
                int _empacadoresAusentes = _ausenciasPlanta.Where(aus => pTrabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 1)).Count();
                int _operadoresAusentes = _ausenciasPlanta.Where(aus => pTrabajadores.Any(tra => tra.id == aus.IdTrabajador && tra.IdRol.HasValue && tra.IdRol.Value == 2)).Count();

                //// producción
                pCajasProgramadasMesPITILLO = string.Format("{0:n0}", _totalProgramadoMes);
                pCajasFabricadasMesPITILLO = string.Format("{0:n0}", _totalFabricadasAl);
                pPromedioCajasDiaPITILLO = _diasHabiles > 0 ? string.Format("{0:n2}", _totalFabricadasAl / _diasHabiles) : "";
                pPromedioCajasDiaEmpacadorPITILLO = (decimal)_diasHabiles > 0 && (decimal)_empacadorasDia.Sum() > 0 && (decimal)_empacadorasDia.Count() > 0 ? string.Format("{0:n2}", ((decimal)_totalFabricadasAl / (decimal)_diasHabiles) / ((decimal)_empacadorasDia.Sum() / (decimal)_empacadorasDia.Count())) : "";
                ////// materia prima
                pKgTransformadosPITILLO = _totalKGRealJ600 > 0 ? string.Format("{0:n2}", _totalKGRealJ600) : "";
                pDiferenciaPorcentualPITILLO = _totalKGReferencialJ600 > 0 ?
                    string.Format("{0:p}",
                        ((_totalKGRealJ600) / (_totalKGReferencialJ600)) - 1) :
                    "";
                pPesoPromedioCajaKgPITILLO = //(_totalKGRealEstireno > 0 ? string.Format("{0:n2}", _totalKGRealEstireno / (_totalHeladeriaPITILLO + _totalVasosPITILLO + _totalTapasPITILLO + _produccionFunparmDelMes.Where(pro => new int[] { 25 }.Contains(pro.IdProducto)).Sum(pro => pro.CajasProducidas))) : "") +
                                                    //" / " +
                    (_totalKGRealJ600 > 0 ? string.Format("{0:n2}", _totalKGRealJ600 / (_totalPitillosPITILLO)) : "");
                ////// relación de ausencias
                pCajaHoraPITILLO = string.Format("{0:n2}", (_totalFabricadasAl) / //_diasHabiles /
                    ((_turnos1 * 9) + (_turnos2 * 8) + (_turnos3 * 7)));
                pResinaPP = string.Format("{0:n2}", _totalKGRealJ600);

                pTotalResinaPP += _totalKGRealJ600;
            }
        }

        public static bool ValidarProduccionDePPPorRangoDeFechas(DateTime pDesde, DateTime pHasta)
        {
            int dias = pHasta.Subtract(pDesde).Days;
            for (int dia = 0; dia < dias; dia++)
            {
            }
            return true;
        }

        public static void DatosParaGraficaDeProduccionPP2()
        {
        }
    }
}