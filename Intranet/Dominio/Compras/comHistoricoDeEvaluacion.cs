using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comHistoricoDeEvaluacion
    /// </summary>
    public partial class comHistoricoDeEvaluacion
    {
        public comHistoricoDeEvaluacion()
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

        private int _idProveedor;
        public int IdProveedor
        {
            get { return _idProveedor; }
            set { _idProveedor = value; }
        }

        private int _idTipoProveedor;
        public int IdTipoProveedor
        {
            get { return _idTipoProveedor; }
            set { _idTipoProveedor = value; }
        }

        private int _ano;
        public int Ano
        {
            get { return _ano; }
            set { _ano = value; }
        }

        private decimal _evaluacion;
        public decimal Evaluacion
        {
            get { return _evaluacion; }
            set { _evaluacion = value; }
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