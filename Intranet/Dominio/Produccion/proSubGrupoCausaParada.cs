using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proSubSubGrupoCausaParada
    /// </summary>
    public partial class proSubGrupoCausaParada
    {
        public proSubGrupoCausaParada()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public proSubGrupoCausaParada(int pId, string pCodigoSubGrupoCausaParada, string pDescripcion)
        {
            _id = pId;
            _codigoSubGrupoCausaParada = pCodigoSubGrupoCausaParada;
            _descripcion = pDescripcion;
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigoSubGrupoCausaParada;
        public string CodigoSubGrupoCausaParada
        {
            get { return _codigoSubGrupoCausaParada; }
            set { _codigoSubGrupoCausaParada = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private int? _idGrupoCausaParada;
        public int? IdGrupoCausaParada
        {
            get { return _idGrupoCausaParada; }
            set { _idGrupoCausaParada = value; }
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