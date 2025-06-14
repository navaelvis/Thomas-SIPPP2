namespace Dominio.General
{
    /// <summary>
    /// Descripción breve de genConfiguracion
    /// </summary>
    public partial class genConfiguracion
    {
        public genConfiguracion()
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

        private int _idSupervisorTurno1PS;
        public int IdSupervisorTurno1PS
        {
            get { return _idSupervisorTurno1PS; }
            set { _idSupervisorTurno1PS = value; }
        }

        private int _idSupervisorTurno2PS;
        public int IdSupervisorTurno2PS
        {
            get { return _idSupervisorTurno2PS; }
            set { _idSupervisorTurno2PS = value; }
        }

        private int _idSupervisorTurno3PS;
        public int IdSupervisorTurno3PS
        {
            get { return _idSupervisorTurno3PS; }
            set { _idSupervisorTurno3PS = value; }
        }

        private int _idSupervisorTurno1PP;
        public int IdSupervisorTurno1PP
        {
            get { return _idSupervisorTurno1PP; }
            set { _idSupervisorTurno1PP = value; }
        }

        private int _idSupervisorTurno2PP;
        public int IdSupervisorTurno2PP
        {
            get { return _idSupervisorTurno2PP; }
            set { _idSupervisorTurno2PP = value; }
        }

        private int _idSupervisorTurno3PP;
        public int IdSupervisorTurno3PP
        {
            get { return _idSupervisorTurno3PP; }
            set { _idSupervisorTurno3PP = value; }
        }

        private int _idTurno1;
        public int IdTurno1
        {
            get { return _idTurno1; }
            set { _idTurno1 = value; }
        }

        private int _idTurno2;
        public int IdTurno2
        {
            get { return _idTurno2; }
            set { _idTurno2 = value; }
        }

        private int _idTurno3;
        public int IdTurno3
        {
            get { return _idTurno3; }
            set { _idTurno3 = value; }
        }

        private int _diasParaEnvioDeAlertaDeCompra;
        public int DiasParaEnvioDeAlertaDeCompra
        {
            get { return _diasParaEnvioDeAlertaDeCompra; }
            set { _diasParaEnvioDeAlertaDeCompra = value; }
        }

        private string _correoParaEnvioDeAlertaDeCompra;
        public string CorreoParaEnvioDeAlertaDeCompra
        {
            get { return _correoParaEnvioDeAlertaDeCompra; }
            set { _correoParaEnvioDeAlertaDeCompra = value; }
        }

        #endregion
    }
}