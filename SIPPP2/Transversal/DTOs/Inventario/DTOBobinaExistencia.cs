using System;

namespace DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOBobinaExistencia
    /// </summary>
    public class DTOBobinaExistencia
    {
        public int IdAlmacen { get; set; }
        public string CodigoDeAlmacen { get; set; }
        public int IdProducto { get; set; }
        public string CodigoDeProducto { get; set; }
        public DateTime FechaDeBobina { get; set; }
        public int? NumeroDeBobina { get; set; }
        public int Cantidad { get; set; }
        public decimal Existencia { get; set; }
    }
}