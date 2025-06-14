using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proProduccionSemanalEmpacador
    /// </summary>
    public partial class proProduccionSemanalEmpacador
    {
        public proProduccionSemanalEmpacador()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idProduccionSemanal;
        public int IdProduccionSemanal
        {
            get { return _idProduccionSemanal; }
            set { _idProduccionSemanal = value; }
        }

        private int _idEmpacador;
        public int IdEmpacador
        {
            get { return _idEmpacador; }
            set { _idEmpacador = value; }
        }

        private decimal _cajasProgramadas;
        public decimal CajasProgramadas
        {
            get { return _cajasProgramadas; }
            set { _cajasProgramadas = value; }
        }

        private DateTime? _fechaCreacion;
        public DateTime? FechaCreacion
        {
            get { return _fechaCreacion; }
            set { _fechaCreacion = value; }
        }

        private DateTime? _fechaModificacion;
        public DateTime? FechaModificacion
        {
            get { return _fechaModificacion; }
            set { _fechaModificacion = value; }
        }
        #endregion
    }
}