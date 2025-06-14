using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proProgramaProduccionMensual
    /// </summary>
    public partial class proProgramaProduccionMensual
    {
        public proProgramaProduccionMensual()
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

        private int _idProducto;
        public int IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private int _idMaquina;
        public int IdMaquina
        {
            get { return _idMaquina; }
            set { _idMaquina = value; }
        }

        private int? _cajasSemana1;
        public int? CajasSemana1
        {
            get { return _cajasSemana1; }
            set { _cajasSemana1 = value; }
        }

        private int? _cajasSemana2;
        public int? CajasSemana2
        {
            get { return _cajasSemana2; }
            set { _cajasSemana2 = value; }
        }

        private int? _cajasSemana3;
        public int? CajasSemana3
        {
            get { return _cajasSemana3; }
            set { _cajasSemana3 = value; }
        }

        private int? _cajasSemana4;
        public int? CajasSemana4
        {
            get { return _cajasSemana4; }
            set { _cajasSemana4 = value; }
        }

        private int? _cajasSemana5;
        public int? CajasSemana5
        {
            get { return _cajasSemana5; }
            set { _cajasSemana5 = value; }
        }

        private DateTime _fechaCreacion;
        public DateTime FechaCreacion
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

        private int? _empacadoresSemana1T1;
        public int? EmpacadoresSemana1T1
        {
            get { return _empacadoresSemana1T1; }
            set { _empacadoresSemana1T1 = value; }
        }

        private int? _empacadoresSemana1T2;
        public int? EmpacadoresSemana1T2
        {
            get { return _empacadoresSemana1T2; }
            set { _empacadoresSemana1T2 = value; }
        }

        private int? _empacadoresSemana1T3;
        public int? EmpacadoresSemana1T3
        {
            get { return _empacadoresSemana1T3; }
            set { _empacadoresSemana1T3 = value; }
        }

        private int? _empacadoresSemana2T1;
        public int? EmpacadoresSemana2T1
        {
            get { return _empacadoresSemana2T1; }
            set { _empacadoresSemana2T1 = value; }
        }

        private int? _empacadoresSemana2T2;
        public int? EmpacadoresSemana2T2
        {
            get { return _empacadoresSemana2T2; }
            set { _empacadoresSemana2T2 = value; }
        }

        private int? _empacadoresSemana2T3;
        public int? EmpacadoresSemana2T3
        {
            get { return _empacadoresSemana2T3; }
            set { _empacadoresSemana2T3 = value; }
        }

        private int? _empacadoresSemana3T1;
        public int? EmpacadoresSemana3T1
        {
            get { return _empacadoresSemana3T1; }
            set { _empacadoresSemana3T1 = value; }
        }

        private int? _empacadoresSemana3T2;
        public int? EmpacadoresSemana3T2
        {
            get { return _empacadoresSemana3T2; }
            set { _empacadoresSemana3T2 = value; }
        }

        private int? _empacadoresSemana3T3;
        public int? EmpacadoresSemana3T3
        {
            get { return _empacadoresSemana3T3; }
            set { _empacadoresSemana3T3 = value; }
        }

        private int? _empacadoresSemana4T1;
        public int? EmpacadoresSemana4T1
        {
            get { return _empacadoresSemana4T1; }
            set { _empacadoresSemana4T1 = value; }
        }

        private int? _empacadoresSemana4T2;
        public int? EmpacadoresSemana4T2
        {
            get { return _empacadoresSemana4T2; }
            set { _empacadoresSemana4T2 = value; }
        }

        private int? _empacadoresSemana4T3;
        public int? EmpacadoresSemana4T3
        {
            get { return _empacadoresSemana4T3; }
            set { _empacadoresSemana4T3 = value; }
        }

        private int? _empacadoresSemana5T1;
        public int? EmpacadoresSemana5T1
        {
            get { return _empacadoresSemana5T1; }
            set { _empacadoresSemana5T1 = value; }
        }

        private int? _empacadoresSemana5T2;
        public int? EmpacadoresSemana5T2
        {
            get { return _empacadoresSemana5T2; }
            set { _empacadoresSemana5T2 = value; }
        }

        private int? _empacadoresSemana5T3;
        public int? EmpacadoresSemana5T3
        {
            get { return _empacadoresSemana5T3; }
            set { _empacadoresSemana5T3 = value; }
        }

        private int? _idPlanta;
        public int? IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
        }

        #endregion
    }
}