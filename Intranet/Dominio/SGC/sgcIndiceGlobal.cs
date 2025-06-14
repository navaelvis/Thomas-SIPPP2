using System;

namespace Dominio.SGC
{
    public partial class sgcIndiceGlobal
    {
        public sgcIndiceGlobal()
        {

        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idIndicador;
        public int IdIndicador
        {
            get { return _idIndicador; }
            set { _idIndicador = value; }
        }

        private DateTime _fechaDeVigencia;
        public DateTime FechaDeVigencia
        {
            get { return _fechaDeVigencia; }
            set { _fechaDeVigencia = value; }
        }

        private decimal? _peso;
        public decimal? Peso
        {
            get { return _peso; }
            set { _peso = value; }
        }

        #endregion
    }
}
