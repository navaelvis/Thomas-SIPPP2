namespace DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOArticuloCantidad
    /// </summary>
    public class DTOArticuloCantidad
    {
        public int IdArticulo { get; set; }
        public decimal Cantidad { get; set; }
        public string NumeroDeLote { get; set; }
    }
}