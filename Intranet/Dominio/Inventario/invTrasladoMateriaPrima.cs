using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invTrasladoMateriaPrima
    /// </summary>
    public partial class invTrasladoMateriaPrima
    {
        public invTrasladoMateriaPrima()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idTurno;
        public int IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private int _idAlmacenOrigen;
        public int IdAlmacenOrigen
        {
            get { return _idAlmacenOrigen; }
            set { _idAlmacenOrigen = value; }
        }

        private int _idAlmacenDestino;
        public int IdAlmacenDestino
        {
            get { return _idAlmacenDestino; }
            set { _idAlmacenDestino = value; }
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

        private string _usuario;
        public string Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
        }

        private string _codigoTrasladoMateriaPrima;
        public string CodigoTrasladoMateriaPrima
        {
            get { return _codigoTrasladoMateriaPrima; }
            set { _codigoTrasladoMateriaPrima = value; }
        }

        private int _idPlanta;
        public int IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
        }

        #endregion
    }
}