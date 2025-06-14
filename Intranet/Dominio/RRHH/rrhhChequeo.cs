using System;

namespace Dominio.RRHH
{
    /// <summary>
    /// Descripción breve de Chequeo
    /// </summary>
    public partial class rrhhChequeo
    {
        public rrhhChequeo()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public rrhhChequeo(long pCedula, string pFecha, TimeSpan pHora, string pCodigoTrabajador)
        {
            _cedula = pCedula;
            _fecha = pFecha;
            _hora = pHora;
            _codigoTrabajador = pCodigoTrabajador;
        }

        #region Campos
        private long _cedula;
        public long Cedula
        {
            get { return _cedula; }
            set { _cedula = value; }
        }

        private string _fecha;
        public string Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private TimeSpan _hora;
        public TimeSpan Hora
        {
            get { return _hora; }
            set { _hora = value; }
        }

        private string _codigoTrabajador;
        public string CodigoTrabajador
        {
            get { return _codigoTrabajador; }
            set { _codigoTrabajador = value; }
        }
        #endregion
    }
}