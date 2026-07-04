using Datos;
using Datos.Produccion;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Transversal.Enums;

namespace Aplicacion.Produccion
{
    /// <summary>
    /// Descripción breve de ServicioProMaquina
    /// </summary>
    public partial class ServicioProMaquina
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static decimal CalcularCapacidadProduccionMaquinaT1(decimal pVelocidadTrabajo, decimal pTolerancia, int pIdProducto)
        {
            proProducto _producto = MetodosProducto.Buscar(pIdProducto, conZupla);
            proProductoEspecificacion _especificacion = MetodosProductoEspecificacion.BuscarPorIdProducto(pIdProducto, conZupla)
                                                                                     .OrderBy(esp => esp.FechaVigencia).Last();
            var molde = MetodosMolde.BuscarPorProducto(pIdProducto, conZupla);
            var turno = MetodosTurno.Buscar(1, conZupla);

            return molde.Cavidades.Value *
                   pVelocidadTrabajo *
                   (turno.Horas.Value * 60 * pTolerancia) /
                   (_especificacion.ProductoEstuche.Value * _especificacion.EstucheCaja.Value);
        }

        public static decimal CalcularCapacidadProduccionMaquinaT2(decimal pVelocidadTrabajo, decimal pTolerancia, int pIdProducto)
        {
            proProducto _producto = MetodosProducto.Buscar(pIdProducto, conZupla);
            proProductoEspecificacion _especificacion = MetodosProductoEspecificacion.BuscarPorIdProducto(pIdProducto, conZupla)
                                                                                     .OrderBy(esp => esp.FechaVigencia).Last();
            return MetodosMolde.BuscarPorProducto(pIdProducto, conZupla).Cavidades.Value *
                   pVelocidadTrabajo *
                   (MetodosTurno.Buscar(3, conZupla).Horas.Value * 60 * pTolerancia) /
                   (_especificacion.ProductoEstuche.Value * _especificacion.EstucheCaja.Value);
        }

        public static decimal CalcularCapacidadProduccionMaquinaT3(decimal pVelocidadTrabajo, decimal pTolerancia, int pIdProducto)
        {
            proProducto _producto = MetodosProducto.Buscar(pIdProducto, conZupla);
            proProductoEspecificacion _especificacion = MetodosProductoEspecificacion.BuscarPorIdProducto(pIdProducto, conZupla)
                                                                                     .OrderBy(esp => esp.FechaVigencia).Last();
            return MetodosMolde.BuscarPorProducto(pIdProducto, conZupla).Cavidades.Value *
                   pVelocidadTrabajo *
                   (MetodosTurno.Buscar(4, conZupla).Horas.Value * 60 * pTolerancia) /
                   (_especificacion.ProductoEstuche.Value * _especificacion.EstucheCaja.Value);
        }

        public static decimal CalcularCajasAfectadasPorTiempo(int pIdMaquina, decimal pTiempoParada, int pIdProducto)
        {
            proProducto _producto = MetodosProducto.Buscar(pIdProducto, conZupla);
            proMaquina _maquina = MetodosMaquina.Buscar(pIdMaquina, conZupla);
            proMaquinaProducto _maquinaProducto = MetodosMaquinaProducto.BuscarPorIdProducto(pIdProducto, conZupla).Where(pro => pro.IdMaquina == pIdMaquina).First();
            proProductoEspecificacion _especificacion = MetodosProductoEspecificacion.BuscarPorIdProducto(pIdProducto, conZupla)
                                                                                     .OrderBy(esp => esp.FechaVigencia).Last();

            int _cavidades = MetodosMolde.BuscarPorProducto(pIdProducto, conZupla).Cavidades.Value;
            return _cavidades *
                   _maquinaProducto.VelocidadTrabajo.Value *
                   (pTiempoParada * (_maquina.Tolerancia.Value > 0 ? (100 - _maquina.Tolerancia.Value) / 100 : 1)) /
                   (_especificacion.ProductoEstuche.Value * _especificacion.EstucheCaja.Value);
        }

        public static decimal CalcularCajasAfectadasPorTiempoPS(int pIdMaquina, decimal pTiempoParada, int pIdProducto, int pIdTurno)
        {
            proMaquinaProducto _maquinaProducto = MetodosMaquinaProducto.BuscarPorIdProducto(pIdProducto, conZupla)
                .Where(maqPro => maqPro.IdMaquina == pIdMaquina).First();
            return pTiempoParada *
                (pIdTurno == 1 ? (decimal)_maquinaProducto.CapacidadT1 / (decimal)540 :
                (pIdTurno == 3 ? (decimal)_maquinaProducto.CapacidadT2 / (decimal)480 :
                (pIdTurno == 4 ? (decimal)_maquinaProducto.CapacidadT3 / (decimal)420 : 0)));
        }

        public static decimal CalcularCajasAfectadasSinTolerancia(decimal pVelocidadTrabajo, decimal pTiempoParada, int pIdProducto)
        {
            proProducto _producto = MetodosProducto.Buscar(pIdProducto, conZupla);
            proProductoEspecificacion _especificacion = MetodosProductoEspecificacion.BuscarPorIdProducto(pIdProducto, conZupla)
                                                                                     .OrderBy(esp => esp.FechaVigencia).Last();
            int _cavidades = MetodosMolde.BuscarPorProducto(pIdProducto, conZupla).Cavidades.Value;
            return _cavidades *
                   pVelocidadTrabajo *
                   pTiempoParada /
                   (_especificacion.ProductoEstuche.Value * _especificacion.EstucheCaja.Value);
        }
    }
}