using System;

namespace Dominio.RRHH
{
    public partial class rrhhFormacionEvaluacion
    {
        public rrhhFormacionEvaluacion()
        {
        }

        #region
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idFormacionTrabajador;
        public int IdFormacionTrabajador
        {
            get { return _idFormacionTrabajador; }
            set { _idFormacionTrabajador = value; }
        }

        private int _idCriterio;
        public int IdCriterio
        {
            get { return _idCriterio; }
            set { _idCriterio = value; }
        }

        private int? _idEscala;
        public int? IdEscala
        {
            get { return _idEscala; }
            set { _idEscala = value; }
        }

        private string _explique;
        public string Explique
        {
            get { return _explique; }
            set { _explique = value; }
        }

        private string _mejora;
        public string Mejora
        {
            get { return _mejora; }
            set { _mejora = value; }
        }

        private bool? _sino;
        public bool? SiNo
        {
            get { return _sino; }
            set { _sino = value; }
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
