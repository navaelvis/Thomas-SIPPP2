using Datos;
using Datos.Produccion;
using Datos.ProduccionTemporal;
using Datos.RRHH;
using Dominio.Produccion;
using Dominio.ProduccionTemporal;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using Transversal.DTOs.Operaciones.Polipropileno2.Empacado;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Servicios.Operaciones.Polipropileno2
{
    [ServiceContract]
    public partial class Empacado
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [OperationContract]
        public bool ActualizarParametrosDeEmpacadoDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador, string pNombreDeEmpacador1, string pNombreDeEmpacador2, string pNombreDeEmpacador3,
            string pSoldaduraTransversal, string pSoldaduraLateral, string pVelocidadDeEmpacadora,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int? _idEmpacador1 = pNombreDeEmpacador1 != "..." && pNombreDeEmpacador1 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador1).First().id : (int?)null;
                int? _idEmpacador2 = pNombreDeEmpacador2 != "..." && pNombreDeEmpacador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador2).First().id : (int?)null;
                int? _idEmpacador3 = pNombreDeEmpacador3 != "..." && pNombreDeEmpacador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador3).First().id : (int?)null;

                decimal? _soldaduraTransversal = pSoldaduraTransversal != "" ? decimal.Parse(pSoldaduraTransversal.Replace('.', ',')) : (decimal?)null;
                decimal? _soldaduraLateral = pSoldaduraLateral != "" ? decimal.Parse(pSoldaduraLateral.Replace('.', ',')) : (decimal?)null;
                decimal? _velocidadDeEmpacadora = pVelocidadDeEmpacadora != "" ? decimal.Parse(pVelocidadDeEmpacadora.Replace('.', ',')) : (decimal?)null;

                proParametroEmpacadora _parametros = MetodosParametroEmpacadora.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);

                if (_parametros == null)
                {
                    MetodosParametroEmpacadora.Insertar(new proParametroEmpacadora
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        SoldaduraTransversal = _soldaduraTransversal,
                        SoldaduraLateral = _soldaduraLateral,
                        VelocidadDeEmpacadora = _velocidadDeEmpacadora,
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    _parametros.SoldaduraTransversal = _soldaduraTransversal;
                    _parametros.SoldaduraLateral = _soldaduraLateral;
                    _parametros.VelocidadDeEmpacadora = _velocidadDeEmpacadora;
                    _parametros.Usuario = pUsuario;

                    MetodosParametroEmpacadora.Actualizar(_parametros, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Laminación", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }


        [OperationContract]
        public DTOParametrosDeEmpacadoDeOperadorDeLineaDePP2 ObtenerParametrosDeEmpacadoDeOperadorDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                List<rrhhTrabajador> _trabajdores = MetodosTrabajador.ObtenerTodos(conZupla);
                /*int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;*/

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 5, _idMaquina, _idTurno, conZupla);
                if (_produccion != null)
                {
                    DTOParametrosDeEmpacadoDeOperadorDeLineaDePP2 _dto = new DTOParametrosDeEmpacadoDeOperadorDeLineaDePP2();

                    proParametroEmpacadora _parametros = MetodosParametroEmpacadora.BuscarPorFechaMaquinaTurno(
                        _fecha, _idMaquina, _idTurno, conZupla);
                    if (_parametros != null)
                    {
                        _dto.SoldaduraTransversal = _parametros.SoldaduraTransversal.HasValue ? _parametros.SoldaduraTransversal.Value.ToString() : "";
                        _dto.SoldaduraLateral = _parametros.SoldaduraLateral.HasValue ? _parametros.SoldaduraLateral.Value.ToString() : "";
                        _dto.VelocidadDeEmpacadora = _parametros.VelocidadDeEmpacadora.HasValue ? _parametros.VelocidadDeEmpacadora.Value.ToString() : "";
                    }
                    return _dto;
                }
                return new DTOParametrosDeEmpacadoDeOperadorDeLineaDePP2();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new DTOParametrosDeEmpacadoDeOperadorDeLineaDePP2();
            }
        }
    }
}