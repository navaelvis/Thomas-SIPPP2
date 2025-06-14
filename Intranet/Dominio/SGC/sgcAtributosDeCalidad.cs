using System;

namespace Dominio.SGC
{
    /// <summary>
    /// Descripción breve de sgcAtributosDeCalidad
    /// </summary>
    public partial class sgcAtributosDeCalidad
    {
        public sgcAtributosDeCalidad()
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

        private int _idProducto;
        public int IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private int _idTurno;
        public int IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
        }

        private int _numeorDeMuestra;
        public int NumeroDeMuestra
        {
            get { return _numeorDeMuestra; }
            set { _numeorDeMuestra = value; }
        }

        private int _vasosSegunEstuche;
        public int VasosSegunEstuche
        {
            get { return _vasosSegunEstuche; }
            set { _vasosSegunEstuche = value; }
        }

        private int _vasosEnEstuche;
        public int VasosEnEstuche
        {
            get { return _vasosEnEstuche; }
            set { _vasosEnEstuche = value; }
        }

        private decimal? _peso1;
        public decimal? Peso1
        {
            get { return _peso1; }
            set { _peso1 = value; }
        }

        private decimal? _peso2;
        public decimal? Peso2
        {
            get { return _peso2; }
            set { _peso2 = value; }
        }

        private decimal? _peso3;
        public decimal? Peso3
        {
            get { return _peso3; }
            set { _peso3 = value; }
        }

        private decimal? _peso4;
        public decimal? Peso4
        {
            get { return _peso4; }
            set { _peso4 = value; }
        }

        private decimal? _pesoEstuche = (decimal?)null;
        public decimal? PesoEstuche
        {
            get { return _pesoEstuche; }
            set { _pesoEstuche = value; }
        }

        private int? _filtracion;
        public int? Filtracion
        {
            get { return _filtracion; }
            set { _filtracion = value; }
        }

        private int? _deformacionDeFondoBorde;
        public int? DeformacionDeFondoBorde
        {
            get { return _deformacionDeFondoBorde; }
            set { _deformacionDeFondoBorde = value; }
        }

        private int? _bloqueo;
        public int? Bloqueo
        {
            get { return _bloqueo; }
            set { _bloqueo = value; }
        }

        private int? _contaminacionApreciable;
        public int? ContaminacionApreciable
        {
            get { return _contaminacionApreciable; }
            set { _contaminacionApreciable = value; }
        }

        private int? _espesorDeParedFondo;
        public int? EspesorDeParedFondo
        {
            get { return _espesorDeParedFondo; }
            set { _espesorDeParedFondo = value; }
        }

        private int? _manchasDeMaterialQuemado;
        public int? ManchasDeMaterialQuemado
        {
            get { return _manchasDeMaterialQuemado; }
            set { _manchasDeMaterialQuemado = value; }
        }

        private int? _defectosSuperficiales;
        public int? DefectosSuperficiales
        {
            get { return _defectosSuperficiales; }
            set { _defectosSuperficiales = value; }
        }

        private int? _vetasDeColor;
        public int? VetasDeColor
        {
            get { return _vetasDeColor; }
            set { _vetasDeColor = value; }
        }

        private int? _puntosNegros;
        public int? PuntosNegros
        {
            get { return _puntosNegros; }
            set { _puntosNegros = value; }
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