using System;

namespace Dominio.SGC
{
    /// <summary>
    /// Descripción breve de sgcAccion
    /// </summary>
    public partial class sgcAccion
    {
        public sgcAccion()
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

        private string _codigoAccion;
        public string CodigoAccion
        {
            get { return _codigoAccion; }
            set { _codigoAccion = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private int _idTipoAccion;
        public int IdTipoAccion
        {
            get { return _idTipoAccion; }
            set { _idTipoAccion = value; }
        }

        private int _idEstadoAccion;
        public int IdEstadoAccion
        {
            get { return _idEstadoAccion; }
            set { _idEstadoAccion = value; }
        }

        private int _idViaDeteccion;
        public int IdViaDeteccion
        {
            get { return _idViaDeteccion; }
            set { _idViaDeteccion = value; }
        }

        private int _idProceso;
        public int IdProceso
        {
            get { return _idProceso; }
            set { _idProceso = value; }
        }

        private string _personaQueDetecta;
        public string PersonaQueDetecta
        {
            get { return _personaQueDetecta; }
            set { _personaQueDetecta = value; }
        }

        private string _fechaDeAuditoria;
        public string FechaDeAuditoria
        {
            get { return _fechaDeAuditoria; }
            set { _fechaDeAuditoria = value; }
        }

        private int _idAreaQueImpacta;
        public int IdAreaQueImpacta
        {
            get { return _idAreaQueImpacta; }
            set { _idAreaQueImpacta = value; }
        }
        
        private string _descripcionDelHallazgo;
        public string DescripcionDelHallazgo
        {
            get { return _descripcionDelHallazgo; }
            set { _descripcionDelHallazgo = value; }
        }

        private string _adjuntoDelHallazgo;
        public string AdjuntoDelHallazgo
        {
            get { return _adjuntoDelHallazgo; }
            set { _adjuntoDelHallazgo = value; }
        }

        private string _analisisDeCausa;
        public string AnalisisDeCausa
        {
            get { return _analisisDeCausa; }
            set { _analisisDeCausa = value; }
        }

        private string _adjuntoDelAnalisis;
        public string AdjuntoDelAnalisis
        {
            get { return _adjuntoDelAnalisis; }
            set { _adjuntoDelAnalisis = value; }
        }

        private int _correlativo;
        public int Correlativo
        {
            get { return _correlativo; }
            set { _correlativo = value; }
        }

        private string _accionAplicar;
        public string AccionAplicar
        {
            get { return _accionAplicar; }
            set { _accionAplicar = value; }
        }

        private string _valorAgregado;
        public string ValorAgregado
        {
            get { return _valorAgregado; }
            set { _valorAgregado = value; }
        }

        private string _documentosQueAfecta;
        public string DocumentosQueAfecta
        {
            get { return _documentosQueAfecta; }
            set { _documentosQueAfecta = value; }
        }

        private string _numeroReporte;
        public string NumeroReporte
        {
            get { return _numeroReporte; }
            set { _numeroReporte = value; }
        }

        private string _estadoActual;
        public string EstadoActual
        {
            get { return _estadoActual; }
            set { _estadoActual = value; }
        }

        private string _estadoEsperado;
        public string EstadoEsperado
        {
            get { return _estadoEsperado; }
            set { _estadoEsperado = value; }
        }

        private string _referencia;
        public string Referencia
        {
            get { return _referencia; }
            set { _referencia = value; }
        }

        private DateTime? _fechaCierre;
        public DateTime? FechaCierre
        {
            get { return _fechaCierre; }
            set { _fechaCierre = value; }
        }

        private string _responsableDeCierre;
        public string ResponsableDeCierre
        {
            get { return _responsableDeCierre; }
            set { _responsableDeCierre = value; }
        }

        private int? _idTipoProductoNoConforme;
        public int? IdTipoProductoNoConforme
        {
            get { return _idTipoProductoNoConforme; }
            set { _idTipoProductoNoConforme = value; }
        }

        private string _tipoDeCorreccion;
        public string TipoDeCorreccion
        {
            get { return _tipoDeCorreccion; }
            set { _tipoDeCorreccion = value; }
        }

        private string _tipoDeMejora;
        public string TipoDeMejora
        {
            get { return _tipoDeMejora; }
            set { _tipoDeMejora = value; }
        }

        private string _tipoDeProyectoDeMejora;
        public string TipoDeProyectoDeMejora
        {
            get { return _tipoDeProyectoDeMejora; }
            set { _tipoDeProyectoDeMejora = value; }
        }

        private string _recursos;
        public string Recursos
        {
            get { return _recursos; }
            set { _recursos = value; }
        }

        private string _partesInteresadas;
        public string PartesInteresadas
        {
            get { return _partesInteresadas; }
            set { _partesInteresadas = value; }
        }

        private bool _accionesParaAbordarNuevosRiesgos;
        public bool AccionesParaAbordarNuevosRiesgos
        {
            get { return _accionesParaAbordarNuevosRiesgos; }
            set { _accionesParaAbordarNuevosRiesgos = value; }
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