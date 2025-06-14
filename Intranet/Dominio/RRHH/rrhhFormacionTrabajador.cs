using System;

namespace Dominio.RRHH
{
    public partial class rrhhFormacionTrabajador
    {
        public rrhhFormacionTrabajador()
        {
        }

        #region
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idTrabajador;
        public int IdTrabajador
        {
            get { return _idTrabajador; }
            set { _idTrabajador = value; }
        }

        private int _idFormacion;
        public int IdFormacion
        {
            get { return _idFormacion; }
            set { _idFormacion = value; }
        }

        private string _cargo;
        public string Cargo
        {
            get { return _cargo; }
            set { _cargo = value; }
        }

        private bool _asistio;
        public bool Asistio
        {
            get { return _asistio; }
            set { _asistio = value; }
        }

        private bool _aprobo;
        public bool Aprobo
        {
            get { return _aprobo; }
            set { _aprobo = value; }
        }

        private string _comentarios;
        public string Comentarios
        {
            get { return _comentarios; }
            set { _comentarios = value; }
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
