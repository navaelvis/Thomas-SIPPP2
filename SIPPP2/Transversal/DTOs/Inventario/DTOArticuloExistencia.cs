namespace DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOArticuloExistencia
    /// </summary>
    public class DTOArticuloExistencia
    {
        public int IdArticulo { get; set; }
        public string CodigoArticulo { get; set; }
        public string Descripcion { get; set; }
        public decimal Existencia { get; set; }
    }
}