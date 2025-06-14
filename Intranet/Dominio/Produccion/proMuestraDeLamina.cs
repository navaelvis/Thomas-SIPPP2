using System;

namespace Dominio.Produccion
{
    public class proMuestraDeLamina
    {
        public proMuestraDeLamina()
        {

        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idPlanta;
        public int IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private int _idTurno;
        public int IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
        }

        private int _idMaquina;
        public int IdMaquina
        {
            get { return _idMaquina; }
            set { _idMaquina = value; }
        }

        private int _idOperador;
        public int IdOperador
        {
            get { return _idOperador; }
            set { _idOperador = value; }
        }

        private TimeSpan _horaDeMuestra;
        public TimeSpan HoraDeMuestra
        {
            get { return _horaDeMuestra; }
            set { _horaDeMuestra = value; }
        }

        private decimal _espesor1;
        public decimal Espesor1
        {
            get { return _espesor1; }
            set { _espesor1 = value; }
        }

        private decimal _espesor2;
        public decimal Espesor2
        {
            get { return _espesor2; }
            set { _espesor2 = value; }
        }

        private decimal _ancho;
        public decimal Ancho
        {
            get { return _ancho; }
            set { _ancho = value; }
        }

        private DateTime _fechaCreacion;
        public DateTime FechaCreacion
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
