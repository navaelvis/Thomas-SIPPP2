using Datos;
using Datos.Ventas;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.DTOs.Ventas;
using Transversal.Enums;

namespace Aplicacion.Ventas
{
    /// <summary>
    /// Descripción breve de ServicioVenEvaluacionClienteTransportista
    /// </summary>
    public partial class ServicioVenEvaluacionClienteTransportista
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static bool ActualizarEvaluacionClienteTransportista(List<DTOEvaluacionClienteTransportista> pEvaluaciones, string pUsuario)
        {
            List<venAspecto> _aspectos = MetodosAspecto.ObtenerTodos(conZupla);
            try
            {
                foreach (DTOEvaluacionClienteTransportista _evaluacion in pEvaluaciones)
                {
                    venEvaluacionClienteTransportista _venEvaluacionClienteTransportista = new venEvaluacionClienteTransportista();
                    _venEvaluacionClienteTransportista.Id = _evaluacion.Id;
                    _venEvaluacionClienteTransportista.Guia = _evaluacion.Guia;
                    _venEvaluacionClienteTransportista.Factura = _evaluacion.Factura;
                    _venEvaluacionClienteTransportista.IdAspecto = _evaluacion.IdAspecto;
                    _venEvaluacionClienteTransportista.Descripcion = _aspectos.First(asp => asp.Id == _evaluacion.IdAspecto).Descripcion;
                    _venEvaluacionClienteTransportista.Calificacion = _evaluacion.Calificacion;
                    _venEvaluacionClienteTransportista.Usuario = pUsuario;

                    if(_venEvaluacionClienteTransportista.Id == 0)
                        MetodosEvaluacionClienteTransportista.Insertar(_venEvaluacionClienteTransportista, conZupla);
                    else
                        MetodosEvaluacionClienteTransportista.Actualizar(_venEvaluacionClienteTransportista, conZupla);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}