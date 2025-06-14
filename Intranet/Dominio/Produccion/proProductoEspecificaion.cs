using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de ProductoEspecificacion
    /// </summary>
    public partial class proProductoEspecificacion
    {
        public proProductoEspecificacion()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idProducto;
        public int IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private DateTime _fechaVigencia;
        public DateTime FechaVigencia
        {
            get { return _fechaVigencia; }
            set { _fechaVigencia = value; }
        }

        private double? _pesoRef;
        public double? PesoRef
        {
            get { return _pesoRef; }
            set { _pesoRef = value; }
        }

        private double? _kgCaja;
        public double? KgCaja
        {
            get { return _kgCaja; }
            set { _kgCaja = value; }
        }

        private double? _grEstuche;
        public double? GrEstuche
        {
            get { return _grEstuche; }
            set { _grEstuche = value; }
        }

        private double? _kgCajaBolsa;
        public double? KgCajaBolsa
        {
            get { return _kgCajaBolsa; }
            set { _kgCajaBolsa = value; }
        }

        private int? _productoEstuche;
        public int? ProductoEstuche
        {
            get { return _productoEstuche; }
            set { _productoEstuche = value; }
        }

        private int? _estucheCaja;
        public int? EstucheCaja
        {
            get { return _estucheCaja; }
            set { _estucheCaja = value; }
        }

        private decimal? _cajasKgBobina;
        public decimal? CajasKgBobina
        {
            get { return _cajasKgBobina; }
            set { _cajasKgBobina = value; }
        }

        private decimal diferenciaPorcentual;
        public decimal DiferenciaPorcentual
        {
            get { return diferenciaPorcentual; }
            set { diferenciaPorcentual = value; }
        }

        private decimal? _aprovechamientoDeBobina;
        public decimal? AprovechamientoDeBobina
        {
            get { return _aprovechamientoDeBobina; }
            set { _aprovechamientoDeBobina = value; }
        }

        #endregion
    }
}