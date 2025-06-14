using Datos.Inventario;
using Datos.Ventas;
using Dominio.SAP;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aplicacion.Ventas
{
    public partial class ServicioVenCuota
    {
        public static List<venCuota> ObtenerCuotasParaMes(int ano, int mes, string ruta)
        {
            if (ruta.CompareTo("Todas") != 0)
                return MetodosCuota.BuscarParaMesRuta(ano, mes, ruta);

            return MetodosCuota.BuscarParaMes(ano, mes)
                .GroupBy(cuo => cuo.CodiProd)
                .Select(cuo => new venCuota {
                    CodiProd = cuo.Key,
                    CodiRuta = "Todas",
                    CuotaProducto = cuo.Sum(x => x.CuotaProducto),
                    CuotaActivacion = cuo.Sum(x => x.CuotaActivacion) })
                .ToList()
                ;

            //List<OITM> articulos = MetodosSAPArticulo.ObtenerArticulos().Where(art => art.SellItem == "Y").ToList();
            //throw new NotImplementedException();
        }

        public static bool ActualizarCuota(int ano, int mes, string ruta, string codiProd, int? cuotaDeVolumen, int? cuotaDeActivacion)
        {
            if(MetodosCuota.BuscarParaMesRuta(ano, mes, ruta).Any(cuo => cuo.CodiProd.Trim() == codiProd))
            {
                venCuota cuota = MetodosCuota.BuscarParaMesRuta(ano, mes, ruta).First(cuo => cuo.CodiProd.Trim() == codiProd);
                return MetodosCuota.Actualizar(ano, mes, ruta, codiProd, cuotaDeVolumen.HasValue ? cuotaDeVolumen.Value : cuota.CuotaProducto, cuotaDeActivacion.HasValue ? cuotaDeActivacion.Value : cuota.CuotaActivacion);
            }
            else
            {
                return MetodosCuota.Insertar(ano, mes, ruta, codiProd, cuotaDeVolumen.HasValue ? cuotaDeVolumen.Value : 0, cuotaDeActivacion.HasValue ? cuotaDeActivacion.Value : 0);
            }
        }
    }
}
