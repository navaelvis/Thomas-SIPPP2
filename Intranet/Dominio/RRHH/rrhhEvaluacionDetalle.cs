namespace Dominio.RRHH
{
    public partial class rrhhEvaluacionDetalle
    {
        public rrhhEvaluacionDetalle()
        {
        }

        #region
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idEvaluacion;
        public int IdEvaluacion
        {
            get { return _idEvaluacion; }
            set { _idEvaluacion = value; }
        }

        private int _idFactor;
        public int IdFactor
        {
            get { return _idFactor; }
            set { _idFactor = value; }
        }

        private string _codigoDeFactor;
        public string CodigoDeFactor
        {
            get { return _codigoDeFactor; }
            set { _codigoDeFactor = value; }
        }

        private decimal _calificacion;
        public decimal Calificacion
        {
            get { return _calificacion; }
            set { _calificacion = value; }
        }

        #endregion
    }
}
