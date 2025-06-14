using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proPlanProduccion
    /// </summary>
    public partial class proPlanProduccion
    {
        public proPlanProduccion()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public proPlanProduccion(int pId, int pIdProducto, int pMes, int pAno, int pCantidad, int pIdPlanta, int pIdTurno)
        {
            _id = pId;
            _idProducto = pIdProducto;
            _mes = pMes;
            _ano = pAno;
            _cantidad = pCantidad;
            _idPlanta = pIdPlanta;
            _idTurno = IdTurno;
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idProducto;
        public int IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private int? _mes;
        public int? Mes
        {
            get { return _mes; }
            set { _mes = value; }
        }

        private int _ano;
        public int Ano
        {
            get { return _ano; }
            set { _ano = value; }
        }

        private int? _cantidad;
        public int? Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }

        private int _idPlanta;
        public int IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
        }

        private int? _idTurno;
        public int? IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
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