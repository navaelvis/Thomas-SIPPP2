using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invTeorico
    /// </summary>
    public partial class invTeorico
    {
        public invTeorico()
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

        private int _idProductoTeorico;
        public int IdProductoTeorico
        {
            get { return _idProductoTeorico; }
            set { _idProductoTeorico = value; }
        }

        private string _codigoDeUbicacionTeorico;
        public string CodigoDeUbicacionTeorico
        {
            get { return _codigoDeUbicacionTeorico; }
            set { _codigoDeUbicacionTeorico = value; }
        }

        private int _cantidadTeorico;
        public int CantidadTeorico
        {
            get { return _cantidadTeorico; }
            set { _cantidadTeorico = value; }
        }

        private string _numeroDeLoteTeorico;
        public string NumeroDeLoteTeorico
        {
            get { return _numeroDeLoteTeorico; }
            set { _numeroDeLoteTeorico = value; }
        }

        private int? _idProductoFisico;
        public int? IdProductoFisico
        {
            get { return _idProductoFisico; }
            set { _idProductoFisico = value; }
        }

        private int _cantidadFisico;
        public int CantidadFisico
        {
            get { return _cantidadFisico; }
            set { _cantidadFisico = value; }
        }

        private string _numeroDeLoteFisico;
        public string NumeroDeLoteFisico
        {
            get { return _numeroDeLoteFisico; }
            set { _numeroDeLoteFisico = value; }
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