using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proProduccionBobinasDetalle
    /// </summary>
    public partial class proProduccionBobinasDetalle
    {
        public proProduccionBobinasDetalle()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idProduccionBobina;
        public int IdProduccionBobina
        {
            get { return _idProduccionBobina; }
            set { _idProduccionBobina = value; }
        }

        private int? _idProducto;
        public int? IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private int? _cantidad;
        public int? Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }

        private decimal? _peso;
        public decimal? Peso
        {
            get { return _peso; }
            set { _peso = value; }
        }

        private int? _numeroBobina;
        public int? NumeroBobina
        {
            get { return _numeroBobina; }
            set { _numeroBobina = value; }
        }

        private DateTime? _horaInicio;
        public DateTime? HoraInicio
        {
            get { return _horaInicio; }
            set { _horaInicio = value; }
        }

        private DateTime? _horaFin;
        public DateTime? HoraFin
        {
            get { return _horaFin; }
            set { _horaFin = value; }
        }

        private bool _conforme;
        public bool Conforme
        {
            get { return _conforme; }
            set { _conforme = value; }
        }

        private string _codigoBobina;
        public string CodigoBobina
        {
            get { return _codigoBobina; }
            set { _codigoBobina = value; }
        }

        private decimal? _ancho;
        public decimal? Ancho
        {
            get { return _ancho; }
            set { _ancho = value; }
        }

        private decimal? _velocidadPromedio;
        public decimal? VelocidadPromedio
        {
            get { return _velocidadPromedio; }
            set { _velocidadPromedio = value; }
        }

        private decimal? _diametro;
        public decimal? Diametro
        {
            get { return _diametro; }
            set { _diametro = value; }
        }

        private decimal? _espesorLaminaExtremoIzq1;
        public decimal? EspesorLaminaExtremoIzq1
        {
            get { return _espesorLaminaExtremoIzq1; }
            set { _espesorLaminaExtremoIzq1 = value; }
        }

        private decimal? _espesorLaminaCentro1;
        public decimal? EspesorLaminaCentro1
        {
            get { return _espesorLaminaCentro1; }
            set { _espesorLaminaCentro1 = value; }
        }

        private decimal? _espesorLaminaExtremoDer1;
        public decimal? EspesorLaminaExtremoDer1
        {
            get { return _espesorLaminaExtremoDer1; }
            set { _espesorLaminaExtremoDer1 = value; }
        }

        private decimal? _espesorLaminaExtremoIzq2;
        public decimal? EspesorLaminaExtremoIzq2
        {
            get { return _espesorLaminaExtremoIzq2; }
            set { _espesorLaminaExtremoIzq2 = value; }
        }

        private decimal? _espesorLaminaCentro2;
        public decimal? EspesorLaminaCentro2
        {
            get { return _espesorLaminaCentro2; }
            set { _espesorLaminaCentro2 = value; }
        }

        private decimal? _espesorLaminaExtremoDer2;
        public decimal? EspesorLaminaExtremoDer2
        {
            get { return _espesorLaminaExtremoDer2; }
            set { _espesorLaminaExtremoDer2 = value; }
        }

        private decimal? _espesorLaminaExtremoIzq3;
        public decimal? EspesorLaminaExtremoIzq3
        {
            get { return _espesorLaminaExtremoIzq3; }
            set { _espesorLaminaExtremoIzq3 = value; }
        }

        private decimal? _espesorLaminaCentro3;
        public decimal? EspesorLaminaCentro3
        {
            get { return _espesorLaminaCentro3; }
            set { _espesorLaminaCentro3 = value; }
        }

        private decimal? _espesorLaminaExtremoDer3;
        public decimal? EspesorLaminaExtremoDer3
        {
            get { return _espesorLaminaExtremoDer3; }
            set { _espesorLaminaExtremoDer3 = value; }
        }

        private decimal? _espesorLamina1;
        public decimal? EspesorLamina1
        {
            get { return _espesorLamina1; }
            set { _espesorLamina1 = value; }
        }

        private decimal? _espesorLamina2;
        public decimal? EspesorLamina2
        {
            get { return _espesorLamina2; }
            set { _espesorLamina2 = value; }
        }

        private decimal? _espesorLamina3;
        public decimal? EspesorLamina3
        {
            get { return _espesorLamina3; }
            set { _espesorLamina3 = value; }
        }

        private decimal? _espesorLamina4;
        public decimal? EspesorLamina4
        {
            get { return _espesorLamina4; }
            set { _espesorLamina4 = value; }
        }

        private decimal? _tiempoFabricacion;
        public decimal? TiempoFabricacion
        {
            get { return _tiempoFabricacion; }
            set { _tiempoFabricacion = value; }
        }

        private bool _utilizada;
        public bool Utilizada
        {
            get { return _utilizada; }
            set { _utilizada = value; }
        }

        #endregion
    }
}