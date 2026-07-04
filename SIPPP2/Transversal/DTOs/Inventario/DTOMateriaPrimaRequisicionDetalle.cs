namespace DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOMateriaPrimaRequisicionDetalle
    /// </summary>
    public class DTOMateriaPrimaRequisicionDetalle
    {
        public int IdTipoMateriaPrima { get; set; }
        public string DescripcinTipoMateriaPrima { get; set; }
        public decimal Estibas { get; set; }
        public decimal Cubigbag { get; set; }
        public decimal Sacos { get; set; }
        public decimal Cantidad { get; set; }
        public int idMovimientoMateriaPrima { get; set; }
        public string NumeroDeLote { get; set; }
    }
}