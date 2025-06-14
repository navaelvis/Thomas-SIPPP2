using Datos;
using Datos.Compras;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.Compras;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Transversal.DTOs.Compras;
using Transversal.Enums;

namespace Aplicacion.Compras
{
    /// <summary>
    /// Descripción breve de ServicioComProveedor
    /// </summary>
    public partial class ServicioComProveedor
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static bool BorrarComunicacion(int pIdComunicacion, bool pEnTransaccion)
        {
            try
            {
                return MetodosComunicacion.Borrar(pIdComunicacion, conZupla);
            }
            catch
            {
                return false;
            }
        }

        public static List<comProveedor> ObtenerTodos()
        {
            try
            {
                return MetodosProveedor.ObtenerTodos(conZupla);
            }
            catch
            {
                return null;
            }
        }

        public static List<DTOProveedorParaOrdenDeCompra> ObtenerTodosParaOrdenDeCompra()
        {
            List<DTOProveedorParaOrdenDeCompra> proveedoresParaOrdenDeCompra = new List<DTOProveedorParaOrdenDeCompra>();

            List<comProveedor> proveedores = MetodosProveedor.ObtenerTodos();
            List<comContacto> contactos = MetodosContacto.ObtenerTodos();
            List<comProveedorTipoProveedor> proveedorTipoProveedor = MetodosProveedorTipoProveedor.ObtenerTodos();
            List<comGrupoProveedor> gruposDeProveedor = MetodosGrupoProveedor.ObtenerTodos();

            foreach (comProveedor proveedor in proveedores)
            {
                var gruposParaElProveedorActual = proveedorTipoProveedor.Where(proTip => proTip.IdProveedor == proveedor.Id).Select(proTip => proTip.IdGrupoProveedor).ToList();
                proveedoresParaOrdenDeCompra.Add(new DTOProveedorParaOrdenDeCompra
                {
                    IdProveedor = proveedor.Id,
                    Rif = proveedor.Rif,
                    NombreDeProveedor = proveedor.NombreProveedor,
                    RazonSocial = proveedor.RazonSocial,
                    Direccion = proveedor.Direccion,
                    Telefonos = proveedor.Telefonos,
                    PersonaDeContacto = contactos.Any(con => con.IdProveedor == proveedor.Id) ? contactos.First(con => con.IdProveedor == proveedor.Id)?.NombreContacto : "",
                    GrupoDeProveedor = gruposDeProveedor.Any(gru => gruposParaElProveedorActual.Contains(gru.Id)) ? gruposDeProveedor.Where(gru => gruposParaElProveedorActual.Contains(gru.Id)).Select(gru => new Tuple<int, string>(gru.Id, gru.CodigoGrupoProveedor)).ToList() : new List<Tuple<int, string>>()
                });
            }

            return proveedoresParaOrdenDeCompra;
        }
    }
}