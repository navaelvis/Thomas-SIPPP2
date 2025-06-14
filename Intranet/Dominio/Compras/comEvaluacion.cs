using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comEvaluacion
    /// </summary>
    public partial class comEvaluacion
    {
        public comEvaluacion()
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

        private int _idAspecto;
        public int IdAspecto
        {
            get { return _idAspecto; }
            set { _idAspecto = value; }
        }

        private int _calificacion;
        public int Calificacion
        {
            get { return _calificacion; }
            set { _calificacion = value; }
        }

        private int? _idOrdenCompra;
        public int? IdOrdenCompra
        {
            get { return _idOrdenCompra; }
            set { _idOrdenCompra = value; }
        }

        private int _numeroItem;
        public int NumeroItem
        {
            get { return _numeroItem; }
            set { _numeroItem = value; }
        }

        private int? _idGrupoProveedor;
        public int? IdGrupoProveedor
        {
            get { return _idGrupoProveedor; }
            set { _idGrupoProveedor = value; }
        }

        private int? _idProveedor;
        public int? IdProveedor
        {
            get { return _idProveedor; }
            set { _idProveedor = value; }
        }

        private decimal _pesoEspecifico;
        public decimal PesoEspecifico
        {
            get { return _pesoEspecifico; }
            set { _pesoEspecifico = value; }
        }

        private int _anoDeEvaluacion;
        public int AnoDeEvaluacion
        {
            get { return _anoDeEvaluacion; }
            set { _anoDeEvaluacion = value; }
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