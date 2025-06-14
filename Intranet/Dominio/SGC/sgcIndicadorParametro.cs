using System;

namespace Dominio.SGC
{
    public partial class sgcIndicadorParametro
    {
        public sgcIndicadorParametro()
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

        private string _formula;
        public string Formula
        {
            get { return _formula; }
            set { _formula = value; }
        }

        private string _valorDeControl;
        public string ValorDeControl
        {
            get { return _valorDeControl; }
            set { _valorDeControl = value; }
        }

        private string _frecuenciaDeMedicion;
        public string FrecuenciaDeMedicion
        {
            get { return _frecuenciaDeMedicion; }
            set { _frecuenciaDeMedicion = value; }
        }

        private int? _inicioDePeriodo;
        public int? InicioDePeriodo
        {
            get { return _inicioDePeriodo; }
            set { _inicioDePeriodo = value; }
        }
        #endregion
    }
}
