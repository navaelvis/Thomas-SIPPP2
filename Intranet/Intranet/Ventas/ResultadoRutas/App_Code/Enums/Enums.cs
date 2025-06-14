using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Mese del año desde enero = 1 hasta diciembre = 12.
/// </summary>
public enum Mes
{
    Ene = 1,
    Enero = 1,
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
    Dic = 12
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