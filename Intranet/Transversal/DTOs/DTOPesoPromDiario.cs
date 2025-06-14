using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de DTOPesoPromDiario
/// </summary>
public partial class DTOPesoPromDiario
{
    public int IdProduccion { get; set; }
    public int IdProducto { get; set; }
    public DateTime Fecha { get; set; }
    public decimal SumaDePesosProm { get; set; }
    public int CantidadPesos { get; set; }
    public int CajasFabricadas { get; set; }
}