using Aplicacion.Inventario;
using Datos;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using Transversal.DTOs.Inventario;
using Transversal.Enums;

namespace Servicios.Inventario
{
    [ServiceContract]
    public class Bobina
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [OperationContract]
        public List<DTOInventarioDeBobinasDeSupervisorDePS> ObtenerInventarioDeBobinasDeSupervisorDePS(string pFecha)
        {
            try
            {
                DateTime pFecha1 = DateTime.Parse(pFecha);
                List<DTOInventarioDeBobinasDeSupervisorDePS> deSupervisorDePsList = new List<DTOInventarioDeBobinasDeSupervisorDePS>();
                List<proProducto> source = MetodosProducto.ObtenerTodos(conZupla);
                MetodosAlmacen.ObtenerTodos(conZupla);
                foreach (IGrouping<int, DTOBobinaExistencia> grouping in ServicioInvBobina.ObtenerExistencias(pFecha1).Where(exi => exi.IdAlmacen == 10).GroupBy(exi => exi.IdProducto))
                {
                    IGrouping<int, DTOBobinaExistencia> _grupoPorProducto = grouping;
                    deSupervisorDePsList.Add(new DTOInventarioDeBobinasDeSupervisorDePS()
                    {
                        IdProducto = _grupoPorProducto.Key,
                        CodigoDeProducto = source.First(pro => pro.Id == _grupoPorProducto.Key).CodigoProducto,
                        Cantidad = _grupoPorProducto.Count(),
                        PesoTotal = Math.Round(_grupoPorProducto.Sum(x => x.Existencia), 2)
                    });
                }
                return deSupervisorDePsList;
            }
            catch (Exception ex)
            {
                Transversal.Utilidades.Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Inventario", "Bobinas.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                return new List<DTOInventarioDeBobinasDeSupervisorDePS>();
            }
        }

        [OperationContract]
        public List<DTOInventarioDeBobinasDeSupervisorDePS> ObtenerInventarioDeBobinasDeSupervisorDePP(string pFecha)
        {
            try
            {
                DateTime pFecha1 = DateTime.Parse(pFecha);
                List<DTOInventarioDeBobinasDeSupervisorDePS> deSupervisorDePsList = new List<DTOInventarioDeBobinasDeSupervisorDePS>();
                List<proProducto> source = MetodosProducto.ObtenerTodos(conZupla);
                MetodosAlmacen.ObtenerTodos(conZupla);
                foreach (IGrouping<int, DTOBobinaExistencia> grouping in ServicioInvBobina.ObtenerExistencias(pFecha1).Where(exi => exi.IdAlmacen == 11).GroupBy(exi => exi.IdProducto))
                {
                    IGrouping<int, DTOBobinaExistencia> _grupoPorProducto = grouping;
                    deSupervisorDePsList.Add(new DTOInventarioDeBobinasDeSupervisorDePS()
                    {
                        IdProducto = _grupoPorProducto.Key,
                        CodigoDeProducto = source.First(pro => pro.Id == _grupoPorProducto.Key).CodigoProducto,
                        Cantidad = _grupoPorProducto.Count(),
                        PesoTotal = Math.Round(_grupoPorProducto.Sum(x => x.Existencia), 2)
                    });
                }
                return deSupervisorDePsList;
            }
            catch (Exception ex)
            {
                Transversal.Utilidades.Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Inventario", "Bobinas.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                return new List<DTOInventarioDeBobinasDeSupervisorDePS>();
            }
        }

        [OperationContract]
        public List<DTOInventarioDeBobinasPorProductoDeSupervisorDePS> ObtenerInventarioDeBobinasPorProductoDeSupervisorDePS(string pFecha, string pCodigoDeProducto)
        {
            try
            {
                DateTime pFecha1 = DateTime.Parse(pFecha);
                List<DTOInventarioDeBobinasPorProductoDeSupervisorDePS> deSupervisorDePsList = new List<DTOInventarioDeBobinasPorProductoDeSupervisorDePS>();
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

                foreach (DTOBobinaExistencia bobinaExistencia in ServicioInvBobina.ObtenerExistencias(pFecha1).Where(exi =>
                {
                    if (exi.IdAlmacen == 10)
                        //return exi.IdProducto == _productos.First<proProducto>(closure_0 ?? (closure_0 = (Func<proProducto, bool>)(pro => pro.CodigoProducto == pCodigoDeProducto))).Id;
                        return exi.IdProducto == _productos.First(pro => pro.CodigoProducto == pCodigoDeProducto).Id;
                    return false;
                })
                )
                    deSupervisorDePsList.Add(new DTOInventarioDeBobinasPorProductoDeSupervisorDePS()
                    {
                        IdProducto = bobinaExistencia.IdProducto,
                        CodigoDeProducto = pCodigoDeProducto,
                        FechaDeBobina = bobinaExistencia.FechaDeBobina.ToShortDateString(),
                        NumeroDeBobina = bobinaExistencia.NumeroDeBobina,
                        Peso = Math.Round(bobinaExistencia.Existencia, 2)
                    });
                return deSupervisorDePsList;
            }
            catch (Exception ex)
            {
                Transversal.Utilidades.Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Inventario", "Bobinas.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                return new List<DTOInventarioDeBobinasPorProductoDeSupervisorDePS>();
            }
        }

        [OperationContract]
        public List<DTOInventarioDeBobinasPorProductoDeSupervisorDePS> ObtenerInventarioDeBobinasPorProductoDeSupervisorDePP(string pFecha, string pCodigoDeProducto)
        {
            try
            {
                DateTime pFecha1 = DateTime.Parse(pFecha);
                List<DTOInventarioDeBobinasPorProductoDeSupervisorDePS> deSupervisorDePsList = new List<DTOInventarioDeBobinasPorProductoDeSupervisorDePS>();
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

                foreach (DTOBobinaExistencia bobinaExistencia in ServicioInvBobina.ObtenerExistencias(pFecha1)
                    .OrderBy(bob => bob.FechaDeBobina).ThenBy(bob => bob.NumeroDeBobina).ToList().Where(exi =>
                    {
                        if (exi.IdAlmacen == 11)
                            //return exi.IdProducto == _productos.First<proProducto>(closure_0 ?? (closure_0 = (Func<proProducto, bool>)(pro => pro.CodigoProducto == pCodigoDeProducto))).Id;
                            return exi.IdProducto == _productos.First(pro => pro.CodigoProducto == pCodigoDeProducto).Id;
                        return false;
                    })
                )
                    deSupervisorDePsList.Add(new DTOInventarioDeBobinasPorProductoDeSupervisorDePS()
                    {
                        IdProducto = bobinaExistencia.IdProducto,
                        CodigoDeProducto = pCodigoDeProducto,
                        FechaDeBobina = bobinaExistencia.FechaDeBobina.ToShortDateString(),
                        NumeroDeBobina = bobinaExistencia.NumeroDeBobina,
                        Peso = Math.Round(bobinaExistencia.Existencia, 2)
                    });
                return deSupervisorDePsList;
            }
            catch (Exception ex)
            {
                Transversal.Utilidades.Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Inventario", "Bobinas.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                return new List<DTOInventarioDeBobinasPorProductoDeSupervisorDePS>();
            }
        }
    }
}