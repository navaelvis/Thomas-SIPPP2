using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proParametroLaminadora
    /// </summary>
    public partial class proParametroLaminadora
    {
        public proParametroLaminadora()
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

        private int? _numeroBobina;
        public int? NumeroBobina
        {
            get { return _numeroBobina; }
            set { _numeroBobina = value; }
        }

        private int _idTurno;
        public int IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
        }

        private int _idLaminadora;
        public int IdLaminadora
        {
            get { return _idLaminadora; }
            set { _idLaminadora = value; }
        }

        private int _idOperador;
        public int IdOperador
        {
            get { return _idOperador; }
            set { _idOperador = value; }
        }

        private int? _idProducto;
        public int? IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private decimal? _velocidadDePulido;
        public decimal? VelocidadDePulido
        {
            get { return _velocidadDePulido; }
            set { _velocidadDePulido = value; }
        }

        private decimal? _velocidadDeGoma;
        public decimal? VelocidadDeGoma
        {
            get { return _velocidadDeGoma; }
            set { _velocidadDeGoma = value; }
        }

        private decimal? _velocidadDeBomba;
        public decimal? VelocidadDeBomba
        {
            get { return _velocidadDeBomba; }
            set { _velocidadDeBomba = value; }
        }

        private decimal? _presionDeBomba;
        public decimal? PresionDeBomba
        {
            get { return _presionDeBomba; }
            set { _presionDeBomba = value; }
        }

        private decimal? _potenciaDeMotor;
        public decimal? PotenciaDeMotor
        {
            get { return _potenciaDeMotor; }
            set { _potenciaDeMotor = value; }
        }

        private string _entrada;
        public string Entrada
        {
            get { return _entrada; }
            set { _entrada = value; }
        }

        private string _cilindro;
        public string Cilindro
        {
            get { return _cilindro; }
            set { _cilindro = value; }
        }

        private string _filtro;
        public string Filtro
        {
            get { return _filtro; }
            set { _filtro = value; }
        }

        private string _bomba;
        public string Bomba
        {
            get { return _bomba; }
            set { _bomba = value; }
        }

        private string _cabezal;
        public string Cabezal
        {
            get { return _cabezal; }
            set { _cabezal = value; }
        }

        private string _labioTobera;
        public string LabioTobera
        {
            get { return _labioTobera; }
            set { _labioTobera = value; }
        }

        private decimal? _cilindro1;
        public decimal? Cilindro1
        {
            get { return _cilindro1; }
            set { _cilindro1 = value; }
        }

        private decimal? _cilindro2;
        public decimal? Cilindro2
        {
            get { return _cilindro2; }
            set { _cilindro2 = value; }
        }

        private decimal? _cilindro3;
        public decimal? Cilindro3
        {
            get { return _cilindro3; }
            set { _cilindro3 = value; }
        }

        private string _proporcionDePP2;
        public string ProporcionDePP2
        {
            get { return _proporcionDePP2; }
            set { _proporcionDePP2 = value; }
        }

        private decimal? _velocidadDeMotorDePP2;
        public decimal? VelocidadDeMotorDePP2
        {
            get { return _velocidadDeMotorDePP2; }
            set { _velocidadDeMotorDePP2 = value; }
        }

        private decimal? _velocidadDeBombaDePP2;
        public decimal? VelocidadDeBombaDePP2
        {
            get { return _velocidadDeBombaDePP2; }
            set { _velocidadDeBombaDePP2 = value; }
        }

        private decimal? _temperaturaDeEntrada01DePP2;
        public decimal? TemperaturaDeEntrada01DePP2
        {
            get { return _temperaturaDeEntrada01DePP2; }
            set { _temperaturaDeEntrada01DePP2 = value; }
        }

        private decimal? _temperaturaDeTornilloDePP2;
        public decimal? TemperaturaDeTornilloDePP2
        {
            get { return _temperaturaDeTornilloDePP2; }
            set { _temperaturaDeTornilloDePP2 = value; }
        }

        private decimal? _temperaturaDeFiltro2xDePP2;
        public decimal? TemperaturaDeFiltro2xDePP2
        {
            get { return _temperaturaDeFiltro2xDePP2; }
            set { _temperaturaDeFiltro2xDePP2 = value; }
        }

        private decimal? _temperaturaDeBombaDePP2;
        public decimal? TemperaturaDeBombaDePP2
        {
            get { return _temperaturaDeBombaDePP2; }
            set { _temperaturaDeBombaDePP2 = value; }
        }

        private decimal? _temperaturaDeCabezal4xDePP2;
        public decimal? TemperaturaDeCabezal4xDePP2
        {
            get { return _temperaturaDeCabezal4xDePP2; }
            set { _temperaturaDeCabezal4xDePP2 = value; }
        }

        private decimal? _temperaturaDeRodillo1DePP2;
        public decimal? TemperaturaDeRodillo1DePP2
        {
            get { return _temperaturaDeRodillo1DePP2; }
            set { _temperaturaDeRodillo1DePP2 = value; }
        }

        private decimal? _temperaturaDeRodillo2DePP2;
        public decimal? TemperaturaDeRodillo2DePP2
        {
            get { return _temperaturaDeRodillo2DePP2; }
            set { _temperaturaDeRodillo2DePP2 = value; }
        }

        private decimal? _temperaturaDeRodillo3DePP2;
        public decimal? TemperaturaDeRodillo3DePP2
        {
            get { return _temperaturaDeRodillo3DePP2; }
            set { _temperaturaDeRodillo3DePP2 = value; }
        }

        private decimal? _temperaturaDeRodilloDeArrastreDePP2;
        public decimal? TemperaturaDeRodilloDeArrastreDePP2
        {
            get { return _temperaturaDeRodilloDeArrastreDePP2; }
            set { _temperaturaDeRodilloDeArrastreDePP2 = value; }
        }

        private decimal? _velocidadDeRodillo1DePP2;
        public decimal? VelocidadDeRodillo1DePP2
        {
            get { return _velocidadDeRodillo1DePP2; }
            set { _velocidadDeRodillo1DePP2 = value; }
        }

        private decimal? _velocidadDeRodillo2DePP2;
        public decimal? VelocidadDeRodillo2DePP2
        {
            get { return _velocidadDeRodillo2DePP2; }
            set { _velocidadDeRodillo2DePP2 = value; }
        }

        private decimal? _velocidadDeRodillo3DePP2;
        public decimal? VelocidadDeRodillo3DePP2
        {
            get { return _velocidadDeRodillo3DePP2; }
            set { _velocidadDeRodillo3DePP2 = value; }
        }

        private decimal? _velocidadDeRodilloDeArrastreDePP2;
        public decimal? VelocidadDeRodilloDeArrastreDePP2
        {
            get { return _velocidadDeRodilloDeArrastreDePP2; }
            set { _velocidadDeRodilloDeArrastreDePP2 = value; }
        }

        private decimal? _espaciamiento12Izq;
        public decimal? Espaciamiento12Izq
        {
            get { return _espaciamiento12Izq; }
            set { _espaciamiento12Izq = value; }
        }

        private decimal? _espaciamiento12Der;
        public decimal? Espaciamiento12Der
        {
            get { return _espaciamiento12Der; }
            set { _espaciamiento12Der = value; }
        }

        private decimal? _espaciamiento23Izq;
        public decimal? Espaciamiento23Izq
        {
            get { return _espaciamiento23Izq; }
            set { _espaciamiento23Izq = value; }
        }

        private decimal? _espaciamiento23Der;
        public decimal? Espaciamiento23Der
        {
            get { return _espaciamiento23Der; }
            set { _espaciamiento23Der = value; }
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