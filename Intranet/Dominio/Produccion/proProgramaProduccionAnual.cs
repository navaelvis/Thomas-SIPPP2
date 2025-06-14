using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proProgramaProduccionAnual
    /// </summary>
    public partial class proProgramaProduccionAnual
    {
        public proProgramaProduccionAnual()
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

        private int _ano;
        public int Ano
        {
            get { return _ano; }
            set { _ano = value; }
        }

        private int _mes;
        public int Mes
        {
            get { return _mes; }
            set { _mes = value; }
        }

        private int _idPlanta;
        public int IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
        }

        private int _idProducto;
        public int IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private int _cantidadEmpacadores;
        public int CantidadEmpacadores
        {
            get { return _cantidadEmpacadores; }
            set { _cantidadEmpacadores = value; }
        }

        private int _cajas;
        public int Cajas
        {
            get { return _cajas; }
            set { _cajas = value; }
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