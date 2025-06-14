using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proMoldeMaquina
    /// </summary>
    public partial class proMoldeMaquina
    {
        public proMoldeMaquina()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public proMoldeMaquina(int pId, int pIdMolde, int pIdMaquina)
        {
            _id = pIdMolde;
            _idMolde = pIdMolde;
            _idMaquina = pIdMaquina;
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idMolde;
        public int IdMolde
        {
            get { return _idMolde; }
            set { _idMolde = value; }
        }

        private int _idMaquina;
        public int IdMaquina
        {
            get { return _idMaquina; }
            set { _idMaquina = value; }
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