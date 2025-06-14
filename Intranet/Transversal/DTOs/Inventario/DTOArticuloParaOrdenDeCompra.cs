namespace Transversal.DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOArticuloParaOrdenDeCompra
    /// </summary>
    public partial class DTOArticuloParaOrdenDeCompra
    {
        public int NumeroDeItem { get; set; }
        public int IdArticulo { get; set; }
        public string CodigoDeArticulo { get; set; }
        public string Descripcion { get; set; }
        public bool Excento { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal MultiplicadorDePrecio { get; set; }
        public int IdGrupoDeProveedor { get; set; }
    }
}