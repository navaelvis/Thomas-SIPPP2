using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Inventario;
using Datos.SGC;
using Dominio.Compras;
using Dominio.Inventario;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Linq;
using Transversal.DTOs.Compras;
using Transversal.DTOs.Inventario;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Aplicacion.Requisicions
{
    /// <summary>
    /// Descripción breve de ServicioComRequisicion
    /// </summary>
    public partial class ServicioComRequisicion
    {
        public static List<comRequisicionDeCompra> BuscarRequisicionesEnProceso()
        {
            return MetodosRequisicionDeCompra.BuscarRequisicionesEnProceso();
        }

        public static List<comPrioridadRequisicionDeCompra> ObtenerPrioridad()
        {
            return MetodosPrioridadRequisicionDeCompra.ObtenerTodos();
        }

        public static bool GenerarActualizarRequisicion(DTORequisicionDeCompra requisicion)
        {
            try
            {
                List<comPrioridadRequisicionDeCompra> prioridades = MetodosPrioridadRequisicionDeCompra.ObtenerTodos();
                List<sgcProceso> procesos = MetodosProceso.ObtenerTodos();

                if (requisicion.Id == 0)
                    MetodosRequisicionDeCompra.Insertar(
                        new comRequisicionDeCompra
                        {
                            Fecha = requisicion.Fecha,
                            Solicitante = requisicion.Solicitante,
                            IdPrioridad = prioridades.First(p => p.CodigoDePrioridad == requisicion.Prioridad).Id,
                            IdProceso = procesos.First(p => p.CodigoProceso == requisicion.Proceso).Id,
                            Uso = requisicion.Uso,
                            Completa = requisicion.Completa
                        });
                else
                    MetodosRequisicionDeCompra.Actualizar(
                        new comRequisicionDeCompra
                        {
                            Id = requisicion.Id,
                            Fecha = requisicion.Fecha,
                            Solicitante = requisicion.Solicitante,
                            IdPrioridad = prioridades.First(p => p.CodigoDePrioridad == requisicion.Prioridad).Id,
                            IdProceso = procesos.First(p => p.CodigoProceso == requisicion.Proceso).Id,
                            Uso = requisicion.Uso,
                            Completa = requisicion.Completa
                        });

                if (requisicion.Id > 0) MetodosRequisicionDeCompraDetalle.BorrarPorIdRequisicionDeCompra(requisicion.Id);

                int idRequisicion = MetodosRequisicionDeCompra.ObtenerTodos().Last().Id;
                foreach (DTOArticuloParaRequisicion articulo in requisicion.Articulos)
                    MetodosRequisicionDeCompraDetalle.Insertar(
                        new comRequisicionDeCompraDetalle
                        {
                            IdRequisicion = idRequisicion,
                            Referencia = articulo.Articulo,
                            Cantidad = articulo.Cantidad,
                            RequiereVerificacion = articulo.RequiereVerificacion,
                            RequiereCertificado = articulo.RequiereCertificado
                        });

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}