using Aplicacion.Inventario;
using Datos;
using Datos.Inventario;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.Inventario;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using Transversal.DTOs.Inventario;
using Transversal.DTOs.Operaciones.Polipropileno2.Laminacion;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Servicios.Operaciones.Polipropileno2
{
    [ServiceContract]
    public partial class Laminacion
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [OperationContract]
        public bool ActualizarParametrosDeExtrusionDePP2(
            string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            string pNombreDeEmpacador1, string pNombreDeEmpacador2, string pNombreDeEmpacador3,
            string pProporcionDePP2, string pVelocidadDeMotorDePP2, string pVelocidadDeBombaDePP2, string pTemperaturaDeEntrada01DePP2, string pTemperaturaDeTornillo1xDePP2,
            string pTemperaturaDeFiltro2xDePP2, string pTemperaturaDeBombaDePP2, string pTemperaturaDeCabezal4xDePP2, string pTemperaturaDeRodillo1DePP2,
            string pTemperaturaDeRodillo2DePP2, string pTemperaturaDeRodillo3DePP2,
            string pVelocidadDeRodillo1DePP2, string pVelocidadDeRodillo2DePP2, string pVelocidadDeRodillo3DePP2,
            string pVelocidadDeRodilloDeArrastreDePP2, string pEspaciamiento12Izq, string pEspaciamiento12Der, string pEspaciamiento23Izq, string pEspaciamiento23Der,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = pCodigoDeMaquina == "L-01" ? 6 : 7;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int? _idEmpacador1 = pNombreDeEmpacador1 != "..." && pNombreDeEmpacador1 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador1).First().id : (int?)null;
                int? _idEmpacador2 = pNombreDeEmpacador2 != "..." && pNombreDeEmpacador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador2).First().id : (int?)null;
                int? _idEmpacador3 = pNombreDeEmpacador3 != "..." && pNombreDeEmpacador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador3).First().id : (int?)null;
                string _proporcionDePP2 = pProporcionDePP2;
                decimal? _velocidadDeMotorDePP2 = pVelocidadDeMotorDePP2 != "" ? decimal.Parse(pVelocidadDeMotorDePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _velocidadDeBombaDePP2 = pVelocidadDeBombaDePP2 != "" ? decimal.Parse(pVelocidadDeBombaDePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _temperaturaDeEntrada01DePP2 = pTemperaturaDeEntrada01DePP2 != "" ? decimal.Parse(pTemperaturaDeEntrada01DePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _temperaturaDeTornillo1xDePP2 = pTemperaturaDeTornillo1xDePP2 != "" ? decimal.Parse(pTemperaturaDeTornillo1xDePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _temperaturaDeFiltro2xDePP2 = pTemperaturaDeFiltro2xDePP2 != "" ? decimal.Parse(pTemperaturaDeFiltro2xDePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _temperaturaDeBombaDePP2 = pTemperaturaDeBombaDePP2 != "" ? decimal.Parse(pTemperaturaDeBombaDePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _temperaturaDeCabezal4xDePP2 = pTemperaturaDeCabezal4xDePP2 != "" ? decimal.Parse(pTemperaturaDeCabezal4xDePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _temperaturaDeRodillo1DePP2 = pTemperaturaDeRodillo1DePP2 != "" ? decimal.Parse(pTemperaturaDeRodillo1DePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _temperaturaDeRodillo2DePP2 = pTemperaturaDeRodillo2DePP2 != "" ? decimal.Parse(pTemperaturaDeRodillo2DePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _temperaturaDeRodillo3DePP2 = pTemperaturaDeRodillo3DePP2 != "" ? decimal.Parse(pTemperaturaDeRodillo3DePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _velocidadDeRodillo1DePP2 = pVelocidadDeRodillo1DePP2 != "" ? decimal.Parse(pVelocidadDeRodillo1DePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _velocidadDeRodillo2DePP2 = pVelocidadDeRodillo2DePP2 != "" ? decimal.Parse(pVelocidadDeRodillo2DePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _velocidadDeRodillo3DePP2 = pVelocidadDeRodillo3DePP2 != "" ? decimal.Parse(pVelocidadDeRodillo2DePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _velocidadDeRodilloDeArrastreDePP2 = pVelocidadDeRodilloDeArrastreDePP2 != "" ? decimal.Parse(pVelocidadDeRodilloDeArrastreDePP2.Replace('.', ',')) : (decimal?)null;
                decimal? _espaciamiento12Izq = pEspaciamiento12Izq != "" ? decimal.Parse(pEspaciamiento12Izq.Replace('.', ',')) : (decimal?)null;
                decimal? _espaciamiento12Der = pEspaciamiento12Der != "" ? decimal.Parse(pEspaciamiento12Der.Replace('.', ',')) : (decimal?)null;
                decimal? _espaciamiento23Izq = pEspaciamiento23Izq != "" ? decimal.Parse(pEspaciamiento23Izq.Replace('.', ',')) : (decimal?)null;
                decimal? _espaciamiento23Der = pEspaciamiento23Der != "" ? decimal.Parse(pEspaciamiento23Der.Replace('.', ',')) : (decimal?)null;

                proParametroLaminadora _parametros = MetodosParametroLaminadora.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla).FirstOrDefault();

                if (_parametros == null)
                {
                    _parametros = new proParametroLaminadora
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdOperador = _idOperador,
                        IdLaminadora = _idLaminadora,
                        ProporcionDePP2 = _proporcionDePP2.ToString(),
                        VelocidadDeMotorDePP2 = _velocidadDeMotorDePP2,
                        VelocidadDeBombaDePP2 = _velocidadDeBombaDePP2,
                        TemperaturaDeEntrada01DePP2 = _temperaturaDeEntrada01DePP2,
                        TemperaturaDeTornilloDePP2 = _temperaturaDeTornillo1xDePP2,
                        TemperaturaDeFiltro2xDePP2 = _temperaturaDeFiltro2xDePP2,
                        TemperaturaDeBombaDePP2 = _temperaturaDeBombaDePP2,
                        TemperaturaDeCabezal4xDePP2 = _temperaturaDeCabezal4xDePP2,
                        TemperaturaDeRodillo1DePP2 = _temperaturaDeRodillo1DePP2,
                        TemperaturaDeRodillo2DePP2 = _temperaturaDeRodillo2DePP2,
                        TemperaturaDeRodillo3DePP2 = _temperaturaDeRodillo3DePP2,
                        VelocidadDeRodillo1DePP2 = _velocidadDeRodillo1DePP2,
                        VelocidadDeRodillo2DePP2 = _velocidadDeRodillo2DePP2,
                        VelocidadDeRodillo3DePP2 = _velocidadDeRodillo3DePP2,
                        VelocidadDeRodilloDeArrastreDePP2 = _velocidadDeRodilloDeArrastreDePP2,
                        Espaciamiento12Izq = _espaciamiento12Izq,
                        Espaciamiento12Der = _espaciamiento12Der,
                        Espaciamiento23Izq = _espaciamiento23Izq,
                        Espaciamiento23Der = _espaciamiento23Der,
                        Usuario = pUsuario
                    };

                    if (MetodosParametroLaminadora.Insertar(_parametros, conZupla))
                    {

                    }
                }
                else
                {
                    _parametros.IdOperador = _idOperador;
                    _parametros.IdLaminadora = _idLaminadora;
                    _parametros.ProporcionDePP2 = _proporcionDePP2;
                    _parametros.VelocidadDeMotorDePP2 = _velocidadDeMotorDePP2;
                    _parametros.VelocidadDeBombaDePP2 = _velocidadDeBombaDePP2;
                    _parametros.TemperaturaDeEntrada01DePP2 = _temperaturaDeEntrada01DePP2;
                    _parametros.TemperaturaDeFiltro2xDePP2 = _temperaturaDeFiltro2xDePP2;
                    _parametros.TemperaturaDeTornilloDePP2 = _temperaturaDeTornillo1xDePP2;
                    _parametros.TemperaturaDeBombaDePP2 = _temperaturaDeBombaDePP2;
                    _parametros.TemperaturaDeCabezal4xDePP2 = _temperaturaDeCabezal4xDePP2;
                    _parametros.TemperaturaDeRodillo1DePP2 = _temperaturaDeRodillo1DePP2;
                    _parametros.TemperaturaDeRodillo2DePP2 = _temperaturaDeRodillo2DePP2;
                    _parametros.TemperaturaDeRodillo3DePP2 = _temperaturaDeRodillo3DePP2;
                    _parametros.VelocidadDeRodillo1DePP2 = _velocidadDeRodillo1DePP2;
                    _parametros.VelocidadDeRodillo2DePP2 = _velocidadDeRodillo2DePP2;
                    _parametros.VelocidadDeRodillo3DePP2 = _velocidadDeRodillo3DePP2;
                    _parametros.VelocidadDeRodilloDeArrastreDePP2 = _velocidadDeRodilloDeArrastreDePP2;
                    _parametros.Espaciamiento12Izq = _espaciamiento12Izq;
                    _parametros.Espaciamiento12Der = _espaciamiento12Der;
                    _parametros.Espaciamiento23Izq = _espaciamiento23Izq;
                    _parametros.Espaciamiento23Der = _espaciamiento23Der;
                    _parametros.Usuario = pUsuario;

                    MetodosParametroLaminadora.Actualizar(_parametros, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarMateriaPrimaDeIngenieroDeOperacionesDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            string pCodigoDeTipoDeMateriaPrima, string pNumeroDeEstibas, string pCubigbag, string pSacos, string pCantidad, string pNumeroDeLote,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                var _tipoMateriaPrima = MetodosTipoMateriaPrima.BuscarPorCodigo(pCodigoDeTipoDeMateriaPrima, conZupla);

                invLote _lote = MetodosLote.BuscarPorNumero(pNumeroDeLote, conZupla);

                invRequisicionMateriaPrima _requisicion = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorFechaTurnoPlanta(
                    _fecha, _idTurno, 5, conZupla);

                if (_requisicion == null)
                {
                    if (_lote == null)
                    {
                        _lote = new invLote
                        {
                            NumeroLote = pNumeroDeLote,
                            Usuario = pUsuario
                        };
                        MetodosLote.Insertar(_lote, conZupla);
                    }

                    ServicioInvMateriaPrima.GenerarRequisicionMateriaPrima(
                        _fecha,
                        _idTurno,
                        _idOperador,
                        5,
                        new List<DTOMateriaPrimaRequisicionDetalle>()
                        {
                            new DTOMateriaPrimaRequisicionDetalle
                            {
                                IdTipoMateriaPrima = _tipoMateriaPrima.Id,
                                DescripcionTipoMateriaPrima = _tipoMateriaPrima.Descripcion,
                                Estibas = decimal.Parse(pNumeroDeEstibas),
                                Cubigbag = decimal.Parse(pCubigbag),
                                Sacos = decimal.Parse(pSacos),
                                Cantidad = decimal.Parse(pCantidad),
                                NumeroDeLote = _lote.NumeroLote
                            }
                        }, 8, pUsuario, false);
                }
                else
                {
                    List<invRequisicionDetalle> _detalles = MetodosRequisicionDetalle.BuscarPorRequisicion(_requisicion.Id, conZupla);

                    if (_lote == null)
                    {
                        _lote = new invLote
                        {
                            NumeroLote = pNumeroDeLote,
                            Usuario = pUsuario
                        };
                        MetodosLote.Insertar(_lote, conZupla);
                    }
                    _lote = MetodosLote.BuscarPorNumero(pNumeroDeLote, conZupla);

                    ServicioInvMateriaPrima.ActualizarRequisicionMateriaPrima(
                        _fecha,
                        _idTurno,
                        _idOperador,
                        5,
                        new List<DTOMateriaPrimaRequisicionDetalle>()
                        {
                            new DTOMateriaPrimaRequisicionDetalle
                            {
                                IdTipoMateriaPrima = _tipoMateriaPrima.Id,
                                Estibas = decimal.Parse(pNumeroDeEstibas),
                                Cubigbag = decimal.Parse(pCubigbag),
                                Sacos = decimal.Parse(pSacos),
                                Cantidad = decimal.Parse(pCantidad),
                                NumeroDeLote = _lote.NumeroLote
                            }
                        }, 8, pUsuario, false);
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
        public bool ActualizarMuestraDeLaminaDeOperadorDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            string pHoraDeMuestra, string pEspesor1, string pEspesor2, string pAncho, string pId,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;

                if (pId == "" || pId == "0")
                {
                    proMuestraDeLamina _muestra = new proMuestraDeLamina();
                    _muestra.IdPlanta = 5;
                    _muestra.Fecha = _fecha;
                    _muestra.IdTurno = _idTurno;
                    _muestra.IdMaquina = _idMaquina;
                    _muestra.IdOperador = _idOperador;
                    _muestra.HoraDeMuestra = TimeSpan.Parse(pHoraDeMuestra);
                    _muestra.Espesor1 = decimal.Parse(pEspesor1.ToString().Replace('.', ','));
                    _muestra.Espesor2 = decimal.Parse(pEspesor2.ToString().Replace('.', ','));
                    _muestra.Ancho = decimal.Parse(pAncho.ToString().Replace('.', ','));
                    _muestra.Usuario = pUsuario;

                    MetodosMuestraDeLamina.Insertar(_muestra, conZupla);
                }
                else
                {
                    List<proMuestraDeLamina> _muestras = MetodosMuestraDeLamina.BuscarPorFechaPlantaTurnoMaquina(_fecha, 5, _idTurno, _idMaquina, conZupla);

                    _muestras.ForEach(mue =>
                    {
                        if (mue.Id.ToString() == pId)
                        {
                            mue.HoraDeMuestra = TimeSpan.Parse(pHoraDeMuestra);
                            mue.Espesor1 = decimal.Parse(pEspesor1.ToString().Replace('.', ','));
                            mue.Espesor2 = decimal.Parse(pEspesor2.ToString().Replace('.', ','));
                            mue.Ancho = decimal.Parse(pAncho.ToString().Replace('.', ','));
                            mue.Usuario = pUsuario;

                            MetodosMuestraDeLamina.Actualizar(mue, conZupla);
                        }
                    });
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarMuestraDeLaminaDeOperadorDeLineaDePP2(string pId)
        {
            bool result;
            try
            {
                MetodosMuestraDeLamina.Borrar(int.Parse(pId), conZupla);
                result = true;
            }
            catch (Exception ex)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2", "Laminacion.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                result = false;
            }
            return result;
        }

        [OperationContract]
        public DTOParametrosDeLaminacionDePP2 ObtenerParametrosDeLaminacionDePP2(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                /*int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;*/
                List<proParametroLaminadora> _parametros = MetodosParametroLaminadora.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);

                if (_parametros.Count > 0)
                {
                    var _parametro = _parametros.First();
                    return new DTOParametrosDeLaminacionDePP2
                    {
                        Proporcion = _parametro.ProporcionDePP2.ToString(),
                        VelocidadDeMotorPrincipal = _parametro.VelocidadDeMotorDePP2.ToString(),
                        VelicidadDeBombaDeEngranaje = _parametro.VelocidadDeBombaDePP2.ToString(),
                        Entrada01 = _parametro.TemperaturaDeEntrada01DePP2.ToString(),
                        Tornillo1x = _parametro.TemperaturaDeTornilloDePP2.ToString(),
                        Filtro2x = _parametro.TemperaturaDeFiltro2xDePP2.ToString(),
                        Bomba3x = _parametro.TemperaturaDeBombaDePP2.ToString(),
                        Cabezal4x = _parametro.TemperaturaDeCabezal4xDePP2.ToString(),
                        Rodillo1Temperatura = _parametro.TemperaturaDeRodillo1DePP2.ToString(),
                        Rodillo2Temperatura = _parametro.TemperaturaDeRodillo2DePP2.ToString(),
                        Rodillo3Temperatura = _parametro.TemperaturaDeRodillo3DePP2.ToString(),
                        Rodillo1Velocidad = _parametro.VelocidadDeRodillo1DePP2.ToString(),
                        Rodillo2Velocidad = _parametro.VelocidadDeRodillo2DePP2.ToString(),
                        Rodillo3Velocidad = _parametro.VelocidadDeRodillo3DePP2.ToString(),
                        RodilloDeArrastre = _parametro.VelocidadDeRodilloDeArrastreDePP2.ToString(),
                        Rodillo12Izq = _parametro.Espaciamiento12Izq.ToString(),
                        Rodillo12Der = _parametro.Espaciamiento12Der.ToString(),
                        Rodillo23Izq = _parametro.Espaciamiento23Izq.ToString(),
                        Rodillo23Der = _parametro.Espaciamiento23Der.ToString(),
                    };
                }
                return new DTOParametrosDeLaminacionDePP2();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/Laminación", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new DTOParametrosDeLaminacionDePP2();
            }
        }

        [OperationContract]
        public List<DTOMuestrasDeLaminaDeOperadorDeLineaDePP2> ObtenerMuestrasDeLaminaDeOperadorDeLineaDePP2(
            string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            List<DTOMuestrasDeLaminaDeOperadorDeLineaDePP2> _dtos = new List<DTOMuestrasDeLaminaDeOperadorDeLineaDePP2>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.ObtenerTodos(conZupla).Where(tur => tur.Nombre == pCodigoDeMaquina).First().Id;

                List<proMuestraDeLamina> _muestras = MetodosMuestraDeLamina.BuscarPorFechaPlantaTurnoMaquina(_fecha, 5, _idTurno, _idMaquina, conZupla);

                if (_muestras.Count > 0)
                {
                    _muestras.ForEach(mue =>
                    {
                        _dtos.Add(new DTOMuestrasDeLaminaDeOperadorDeLineaDePP2
                        {
                            Id = mue.Id,
                            HoraDeMuestra = mue.HoraDeMuestra.ToString("hh") + ":" + mue.HoraDeMuestra.ToString("mm"),
                            Espesor1 = mue.Espesor1,
                            Espesor2 = mue.Espesor2,
                            Ancho = mue.Ancho
                        });
                    });
                }
                return _dtos;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/Laminación", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOMuestrasDeLaminaDeOperadorDeLineaDePP2>();
            }
        }
    }
}