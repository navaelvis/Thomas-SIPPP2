namespace Transversal.DTOs.Compras
{
    public partial class DTOArticuloParaRequisicion
    {
        public int Id { get; set; }
        public string Articulo { get; set; }
        public decimal Cantidad { get; set; }
        public bool RequiereVerificacion { get; set; }
        public bool RequiereCertificado { get; set; }
    }
}
