namespace Transversal.DTOs.Ventas
{
    public partial class DTOResultadoCuotasPorRuta
    {
        public string Producto { get; set; }
        public int? CuotaVolumen { get; set; }
        public int? ResultadoVolumen { get; set; }
        public int? FaltanteVolumen { get; set; }
        public decimal? CumplimientoVolumen { get; set; }
        public int? SugeridaVolumen { get; set; }
        public int? CuotaActivacion { get; set; }
        public int? ResultadoActivacion { get; set; }
        public int? FaltanteActivacion { get; set; }
        public decimal? CumplimientoActivacion { get; set; }
        public int? SugeridaActivacion { get; set; }
        public bool Cotizacion { get; set; }
    }
}
