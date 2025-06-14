using System;

namespace Dominio.Administracion
{
    public partial class admDisponibilidad
    {
        public admDisponibilidad()
        {

        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _nombreDeBanco;
        public string NombreDeBanco
        {
            get { return _nombreDeBanco; }
            set { _nombreDeBanco = value; }
        }

        private int _idCuenta;
        public int IdCuenta
        {
            get { return _idCuenta; }
            set { _idCuenta = value; }
        }

        private decimal _disponibilidad;
        public decimal Disponibilidad
        {
            get { return _disponibilidad; }
            set { _disponibilidad = value; }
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
