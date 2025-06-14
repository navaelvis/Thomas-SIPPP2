using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proArticuloPlanta
    /// </summary>
    public partial class proArticuloPlanta
    {
        public proArticuloPlanta()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idArticulo;
        public int IdArticulo
        {
            get { return _idArticulo; }
            set { _idArticulo = value; }
        }

        private int _idPlanta;
        public int IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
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