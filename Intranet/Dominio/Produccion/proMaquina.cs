using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proMaquina
    /// </summary>
    public partial class proMaquina
    {
        public proMaquina()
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

        private string _nombre;
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        private int? _idPlanta;
        public int? IdPlanta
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

        private int? _capacidadInstalada;
        public int? CapacidadInstalada
        {
            get { return _capacidadInstalada; }
            set { _capacidadInstalada = value; }
        }

        private decimal? _tolerancia;
        public decimal? Tolerancia
        {
            get { return _tolerancia; }
            set { _tolerancia = value; }
        }

        #endregion
    }
}