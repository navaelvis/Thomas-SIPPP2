using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proProduccionSemanalOperador
    /// </summary>
    public partial class proProduccionSemanalOperador
    {
        public proProduccionSemanalOperador()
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

        private int _idOperador;
        public int IdOperador
        {
            get { return _idOperador; }
            set { _idOperador = value; }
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