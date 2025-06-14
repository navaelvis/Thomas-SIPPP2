using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comAspectoTipoProveedor
    /// </summary>
    public partial class comAspectoTipoProveedor
    {
        public comAspectoTipoProveedor()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idAspecto;
        public int IdAspecto
        {
            get { return _idAspecto; }
            set { _idAspecto = value; }
        }

        private int _idTipoProveedor;
        public int IdTipoProveedor
        {
            get { return _idTipoProveedor; }
            set { _idTipoProveedor = value; }
        }

        private decimal _pesoEspecifico;
        public decimal PesoEspecifico
        {
            get { return _pesoEspecifico; }
            set { _pesoEspecifico = value; }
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