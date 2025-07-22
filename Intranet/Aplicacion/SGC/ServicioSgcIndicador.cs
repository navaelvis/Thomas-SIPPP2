using Datos;
using Datos.Produccion;
using Datos.SGC;
using Dominio.Produccion;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Aplicacion.SGC
{
    /// <summary>
    /// Descripción breve de ServicioSgcIndicador
    /// </summary>
    public partial class ServicioSgcIndicador
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static decimal DeterminarValorDeControl(string pValorDeControl, ref Comparador pComparador)
        {
            pValorDeControl = pValorDeControl.Replace("Ʃ%peso ponderado", "");
            if ((pValorDeControl.Split('<').Count() > 1 && pValorDeControl.Split('>').Count() > 1) ||
                (pValorDeControl.Split('≤').Count() > 1 && pValorDeControl.Split('≥').Count() > 1)
                )
            {
                pComparador = Comparador.MenorIgualQue;
                return decimal.Parse(pValorDeControl.Replace("%", "").Replace("≤", ""));
            }
            else if (pValorDeControl.IndexOf("+ o -") >= 0 || pValorDeControl.IndexOf("≤ VC ≤") >= 0)
            {
                pComparador = Comparador.Diferencia;
                return pValorDeControl.Replace("%", "").Replace("+ o -", "").Replace("≤ VC ≤", "").Trim().Split(' ').Count() > 1 ?
                    (decimal.Parse(pValorDeControl.Replace("%", "").Replace("+ o -", "").Replace("≤ VC ≤", "").Trim().Split(' ').ElementAt(0)) + decimal.Parse(pValorDeControl.Replace("%", "").Replace("+ o -", "").Replace("≤ VC ≤", "").Split(' ').ElementAt(2))) / (decimal)2 :
                    decimal.Parse(pValorDeControl.Replace("%", "").Replace("+ o -", "").Replace("≤ VC ≤", ""));
            }
            else if (pValorDeControl.IndexOf('≤') >= 0 &&
                pValorDeControl.IndexOf('≥') >= 0)
            {
                throw new NotImplementedException();
            }
            else if (pValorDeControl.Count(x => x == '≤') > 1)
            {
                return 0;
            }
            else if (pValorDeControl.Count(x => x == '≥') > 1)
            {
                throw new NotImplementedException();
            }
            else if (pValorDeControl.IndexOf('<') >= 0 &&
                pValorDeControl.IndexOf('>') >= 0)
            {
                return 0;
            }
            else if (pValorDeControl.IndexOf('≤') >= 0)
            {
                pComparador = Comparador.MenorIgualQue;
                return decimal.Parse(pValorDeControl.Replace("%", "").Replace("≤", ""));
            }
            else if (pValorDeControl.IndexOf('≥') >= 0)
            {
                pComparador = Comparador.MayorIgualQue;
                return decimal.Parse(pValorDeControl.Replace("%", "").Replace("≥", ""));
            }
            else if (pValorDeControl.IndexOf('>') >= 0)
            {
                pComparador = Comparador.MayorQue;
                return decimal.Parse(pValorDeControl.Replace("%", "").Replace(">", "").Replace("=", ""));
            }
            else if (pValorDeControl.IndexOf('=') >= 0)
            {
                pComparador = Comparador.IgualQue;
                return decimal.Parse(pValorDeControl.Replace("%", "").Replace("=", ""));
            }
            else if (pValorDeControl.IndexOf("N/A") >= 0)
            {
                pComparador = Comparador.SinComparador;
                return 0;
            }
            else
                throw new NotImplementedException();
        }

        public static void CalcularConformidadDelIndicador(
            int pAno, int pMes, List<sgcIndicadorParametro> pIndicadoresParametros, sgcIndicador pIndicador,
            Comparador pComparador, decimal? pResultado, decimal? pPeso, decimal pValorDeControl,
            ref bool pEnControl, ref decimal? pAporteAlIndice)
        {
            if (pComparador == Comparador.MenorQue)
            {
                //throw new Exception("No implementado aun");
            }
            else if (pComparador == Comparador.MenorIgualQue)
            {
                if (pResultado.HasValue)
                {
                    if (pResultado.Value <= pValorDeControl)
                    {
                        pEnControl = true;
                        pAporteAlIndice = pPeso.HasValue ? pPeso : (decimal?)null;
                    }
                    else
                        pAporteAlIndice = pValorDeControl * pPeso / pResultado;
                }
            }
            else if (pComparador == Comparador.IgualQue)
            {
                if (pResultado.HasValue)
                {
                    if (pResultado.Value == pValorDeControl)
                    {
                        pEnControl = true;
                        pAporteAlIndice = pPeso.HasValue ? pPeso : (decimal?)null; ;
                    }
                    else
                        pAporteAlIndice = pValorDeControl == 0 && pPeso != null ? (pResultado == 0 ? pPeso : 0) : (pResultado * pPeso / pValorDeControl);
                }
            }
            else if (pComparador == Comparador.MayorIgualQue)
            {
                if (pResultado.HasValue)
                {
                    if (pResultado.Value >= pValorDeControl)
                    {
                        pEnControl = true;
                        pAporteAlIndice = pPeso.HasValue ? pPeso : (decimal?)null;
                    }
                    else
                        pAporteAlIndice = pResultado * pPeso / pValorDeControl;
                }
            }
            else if (pComparador == Comparador.MayorQue)
            {

            }
            else if (pComparador == Comparador.Diferencia)
            {
                if (pIndicadoresParametros.First(indPar => indPar.IdIndicador == pIndicador.Id && indPar.FechaDeVigencia <= new DateTime(pAno, pMes, 1)).ValorDeControl.Contains("+ o -"))
                {
                    if (pResultado.HasValue)
                    {
                        if (Math.Abs(pResultado.Value) <= pValorDeControl)
                        {
                            pEnControl = true;
                            pAporteAlIndice = pPeso.HasValue ? pPeso : (decimal?)null;
                        }
                        else
                            pAporteAlIndice = pValorDeControl * pPeso / Math.Abs(pResultado.Value);
                    }
                }
                else if (pIndicadoresParametros.First(indPar => indPar.IdIndicador == pIndicador.Id && indPar.FechaDeVigencia <= new DateTime(pAno, pMes, 1)).ValorDeControl.Contains("VC"))
                {
                    if (pResultado.HasValue)
                    {
                        decimal _limiteInferior = decimal.Parse(pIndicadoresParametros.First(indPar => indPar.IdIndicador == pIndicador.Id && indPar.FechaDeVigencia <= new DateTime(pAno, pMes, 1)).ValorDeControl.Substring(0, 2));
                        decimal _limiteSuperior = decimal.Parse(pIndicadoresParametros.First(indPar => indPar.IdIndicador == pIndicador.Id && indPar.FechaDeVigencia <= new DateTime(pAno, pMes, 1)).ValorDeControl.Substring(11, 3));

                        if (pResultado.Value >= _limiteInferior && pResultado.Value <= _limiteSuperior)
                        {
                            pEnControl = true;
                            pAporteAlIndice = pPeso.HasValue ? pPeso : (decimal?)null;
                        }
                        else
                            pAporteAlIndice = pValorDeControl * pPeso / Math.Abs(pResultado.Value);
                    }
                }
            }
            else if (pComparador == Comparador.SinComparador)
            {
                pEnControl = true;
            }
        }

        public static void RegistrarHistoricoDeIndiceGlobal(string pPeriodo, decimal pValor)
        {
            sgcIndiceGlobalHistorico _indice = MetodosIndiceGlobalHistorico.BuscarPorPeriodo(pPeriodo, conZupla);
            if (_indice == null)
            {
                _indice = new sgcIndiceGlobalHistorico
                {
                    Periodo = pPeriodo,
                    Valor = pValor
                };
                MetodosIndiceGlobalHistorico.Insertar(_indice, conZupla);
            }
            else
            {
                _indice.Valor = pValor;
                MetodosIndiceGlobalHistorico.Actualizar(_indice, conZupla);
            }
        }

        public static IEnumerable<sgcIndicador> FiltraIndicadoresSegunSuFrecuencia(List<sgcIndicador> pIndicadores, List<sgcIndicadorParametro> pIndicadoresParametros,
            string[] pFrecuenciasIncluidas, DateTime pPeriodo)
        {
            IEnumerable<int> idIndicadoresParametrosFiltrados = pIndicadoresParametros.GroupBy(i => i.IdIndicador)
                                                                                      .Select(i => new sgcIndicadorParametro
                                                                                      {
                                                                                          IdIndicador = i.First().IdIndicador,
                                                                                          FrecuenciaDeMedicion = i.First().FrecuenciaDeMedicion,
                                                                                          InicioDePeriodo = i.First().InicioDePeriodo,
                                                                                      })
                .Where(indPar => pFrecuenciasIncluidas.Contains(indPar.FrecuenciaDeMedicion) ||
                                 indPar.InicioDePeriodo == pPeriodo.Month)
                .Select(indPar => indPar.IdIndicador)
                .Distinct();
            return pIndicadores.Where(ind => idIndicadoresParametrosFiltrados.Contains(ind.Id));
        }

        public static IEnumerable<sgcIndicador> FiltraIndicadoresSegunIndiceGlobal(List<sgcIndicador> pIndicadores, List<sgcIndiceGlobal> pIndiceGlobal)
        {
            IEnumerable<int> idIndicadoresEnIndiceGlobal = pIndiceGlobal.Select(idg => idg.IdIndicador).Distinct();
            return pIndicadores.Where(ind => idIndicadoresEnIndiceGlobal.Contains(ind.Id));
        }
    }
}