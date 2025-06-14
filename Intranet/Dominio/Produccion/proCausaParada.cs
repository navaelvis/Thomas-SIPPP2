using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proCausaParada
    /// </summary>
    public partial class proCausaParada
    {
        public proCausaParada()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigoCausaParada;
        public string CodigoCausaParada
        {
            get { return _codigoCausaParada; }
            set { _codigoCausaParada = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private int? _idPlanta;
        public int? IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
        }

        private int? _idGrupo;
        public int? IdGrupo
        {
            get { return _idGrupo; }
            set { _idGrupo = value; }
        }

        private int? _idSubGrupoCausaParada;
        public int? IdSubGrupoCausaParada
        {
            get { return _idSubGrupoCausaParada; }
            set { _idSubGrupoCausaParada = value; }
        }

        private bool _activa;
        public bool Activa
        {
            get { return _activa; }
            set { _activa = value; }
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