using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proGrupoCausaParada
    /// </summary>
    public partial class proGrupoCausaParada
    {
        public proGrupoCausaParada()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public proGrupoCausaParada(int pId, string pCodigoGrupoCausaParada, string pDescripcion)
        {
            _id = pId;
            _codigoGrupoCausaParada = pCodigoGrupoCausaParada;
            _descripcion = pDescripcion;
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigoGrupoCausaParada;
        public string CodigoGrupoCausaParada
        {
            get { return _codigoGrupoCausaParada; }
            set { _codigoGrupoCausaParada = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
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
        #endregion
    }
}