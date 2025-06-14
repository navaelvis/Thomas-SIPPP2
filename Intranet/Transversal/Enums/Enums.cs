using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Transversal.Enums
{
    /// <summary>
    /// Mese del año desde enero = 1 hasta diciembre = 12.
    /// </summary>
    public enum Mes
    {
        Ene = 1,
        Feb = 2,
        Mar = 3,
        Abr = 4,
        May = 5,
        Jun = 6,
        Jul = 7,
        Ago = 8,
        Sep = 9,
        Oct = 10,
        Nov = 11,
        Dic = 12,

        Enero = 101,
        Febrero = 102,
        Marzo = 103,
        Abril = 104,
        Mayo = 105,
        Junio = 106,
        Julio = 107,
        Agosto = 108,
        Septiembre = 109,
        Octubre = 110,
        Noviembre = 111,
        Diciembre = 112
    }

    /// <summary>
    /// Especifica el tipo de base de datos a utilizar.
    /// </summary>
    public enum TipoBaseDatos
    {
        Sql = 0,
        MySql = 1,
        Access = 2
    }

    /// <sumary>
    /// Especifica el comparador que se debe utilizar
    /// </sumary>
    public enum Comparador
    {
        MenorQue = 0,
        MenorIgualQue = 1,
        IgualQue = 2,
        MayorIgualQue = 3,
        MayorQue = 4,
        Diferencia = 5,
        SinComparador = 6
    }
}