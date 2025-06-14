using System;

namespace Dominio.General
{
    /// <summary>
    /// Descripción breve de genImpuesto
    /// </summary>
    public partial class genImpuesto
    {
        public genImpuesto()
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

        private decimal _valor;
        public decimal Valor
        {
            get { return _valor; }
            set { _valor = value; }
        }

        private bool _compras;
        public bool Compras
        {
            get { return _compras; }
            set { _compras = value; }
        }

        private bool _ventas;
        public bool Ventas
        {
            get { return _ventas; }
            set { _ventas = value; }
        }

        private DateTime _vigencia;
        public DateTime Vigencia
        {
            get { return _vigencia; }
            set { _vigencia = value; }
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