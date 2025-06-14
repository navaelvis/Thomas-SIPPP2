using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proLoteMateriaPrima
    /// </summary>
    public partial class proLoteMateriaPrima
    {
        public proLoteMateriaPrima()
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

        private int _idTipoMateriaPrima;
        public int IdTipoMateriaPrima
        {
            get { return _idTipoMateriaPrima; }
            set { _idTipoMateriaPrima = value; }
        }

        private int _idLote;
        public int IdLote
        {
            get { return _idLote; }
            set { _idLote = value; }
        }

        private int _idOperador;
        public int IdOperador
        {
            get { return _idOperador; }
            set { _idOperador = value; }
        }

        private int _idMaquina;
        public int IdMaquina
        {
            get { return _idMaquina; }
            set { _idMaquina = value; }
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

        #endregion
    }
}