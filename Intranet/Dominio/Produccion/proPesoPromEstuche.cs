using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proPesoPromEstuche
    /// </summary>
    public partial class proPesoPromEstuche
    {
        public proPesoPromEstuche()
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

        private int _idProduccion;
        public int IdProduccion
        {
            get { return _idProduccion; }
            set { _idProduccion = value; }
        }

        private decimal? _pesaje1;
        public decimal? Pesaje1
        {
            get { return _pesaje1; }
            set { _pesaje1 = value; }
        }

        private decimal? _pesaje2;
        public decimal? Pesaje2
        {
            get { return _pesaje2; }
            set { _pesaje2 = value; }
        }

        private decimal? _pesaje3;
        public decimal? Pesaje3
        {
            get { return _pesaje3; }
            set { _pesaje3 = value; }
        }

        private decimal? _pesaje4;
        public decimal? Pesaje4
        {
            get { return _pesaje4; }
            set { _pesaje4 = value; }
        }

        private decimal? _pesaje5;
        public decimal? Pesaje5
        {
            get { return _pesaje5; }
            set { _pesaje5 = value; }
        }

        private decimal? _pesaje6;
        public decimal? Pesaje6
        {
            get { return _pesaje6; }
            set { _pesaje6 = value; }
        }

        private decimal? _pesaje7;
        public decimal? Pesaje7
        {
            get { return _pesaje7; }
            set { _pesaje7 = value; }
        }

        private decimal? _pesaje8;
        public decimal? Pesaje8
        {
            get { return _pesaje8; }
            set { _pesaje8 = value; }
        }

        private decimal? _pesaje9;
        public decimal? Pesaje9
        {
            get { return _pesaje9; }
            set { _pesaje9 = value; }
        }

        private decimal? _pesaje10;
        public decimal? Pesaje10
        {
            get { return _pesaje10; }
            set { _pesaje10 = value; }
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

        private bool? _funparm;
        public bool? Funparm
        {
            get { return _funparm; }
            set { _funparm = value; }
        }

        #endregion
    }
}