using System;
using System.Linq;

namespace Dominio.SGC
{
    public partial class sgcMedicion
    {
        public sgcMedicion()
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

        //private string _periodo;
        private int _mes;
        private int _ano;
        public string Periodo
        {
            get { return string.Format("{0}-{1}", _mes.ToString().PadLeft(2, '0'), _ano); }
            set { _mes = int.Parse(value.Split('-').ElementAt(0)); _ano = int.Parse(value.Split('-').ElementAt(1)); }
        }

        private string _meta;
        public string Meta
        {
            get { return _meta; }
            set { _meta = value; }
        }

        private decimal? _resultado;
        public decimal? Resultado
        {
            get { return _resultado; }
            set { _resultado = value; }
        }

        private string _analisisDeDatos;
        public string AnalisisDeDatos
        {
            get { return _analisisDeDatos; }
            set { _analisisDeDatos = value; }
        }

        private string _observacion;
        public string Observacion
        {
            get { return _observacion; }
            set { _observacion = value; }
        }

        private string _accionParaSeguimiento;
        public string AccionesParaSeguimiento
        {
            get { return _accionParaSeguimiento; }
            set { _accionParaSeguimiento = value; }
        }

        private decimal? _planificado;
        public decimal? Planificado
        {
            get { return _planificado; }
            set { _planificado = value; }
        }

        private decimal? _ejecutado;
        public decimal? Ejecutado
        {
            get { return _ejecutado; }
            set { _ejecutado = value; }
        }

        private decimal? _aporteAlIndiceGlobal;
        public decimal? AporteAlIndiceGlobal
        {
            get { return _aporteAlIndiceGlobal; }
            set { _aporteAlIndiceGlobal = value; }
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