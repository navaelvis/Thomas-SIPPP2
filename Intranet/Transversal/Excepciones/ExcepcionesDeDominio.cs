using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.App_GlobalResources;

namespace Transversal.Excepciones
{
    public static class ExcepcionesDeDominio
    {
        public static Exception NumeroDeOrdenDeCompraVacio()
        {
            throw new Exception(Recursos.NumeroDeOrdenDeCompraNoPuedeEstarVacio);
        }
    }
}
