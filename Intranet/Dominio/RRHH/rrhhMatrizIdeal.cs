using System;

namespace Dominio.RRHH
{
    public partial class rrhhMatrizIdeal
    {
        public rrhhMatrizIdeal()
        {
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private int _idCargo;
        public int IdCargo
        {
            get { return _idCargo; }
            set { _idCargo = value; }
        }

        private int _idFactor;
        public int IdFactor
        {
            get { return _idFactor; }
            set { _idFactor = value; }
        }

        private decimal _valorIdeal;
        public decimal ValorIdeal
        {
            get { return _valorIdeal; }
            set { _valorIdeal = value; }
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
