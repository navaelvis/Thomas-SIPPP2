using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invRequisicionMateriaPrima
    /// </summary>
    public partial class invRequisicionMateriaPrima
    {
        public invRequisicionMateriaPrima()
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

        private int _idTurno;
        public int IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private int _idPlanta;
        public int IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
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

        private string _codigoRequisicionMateriaPrima;
        public string CodigoRequisicionMateriaPrima
        {
            get { return _codigoRequisicionMateriaPrima; }
            set { _codigoRequisicionMateriaPrima = value; }
        }

        private bool _requisicionDevolucion;
        public bool RequisicionMateriaPrimaDevolucion
        {
            get { return _requisicionDevolucion; }
            set { _requisicionDevolucion = value; }
        }

        private int _idOperador;
        public int IdOperador
        {
            get { return _idOperador; }
            set { _idOperador = value; }
        }

        #endregion
    }
}