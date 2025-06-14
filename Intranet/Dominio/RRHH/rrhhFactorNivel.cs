using System;

namespace Dominio.RRHH
{
    public partial class rrhhFactorNivel
    {
        public rrhhFactorNivel()
        {
        }

        #region
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idFactor;
        public int IdFactor
        {
            get { return _idFactor; }
            set { _idFactor = value; }
        }

        private int _idNivel;
        public int IdNivel
        {
            get { return _idNivel; }
            set { _idNivel = value; }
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

        #endregion
    }
}
