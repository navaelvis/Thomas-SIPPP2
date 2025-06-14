using System;

namespace Dominio.Produccion
{
    public partial class proParametroMaquina
    {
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

        private int _idTurno;
        public int IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
        }

        private int _idMaquina;
        public int IdMaquina
        {
            get { return _idMaquina; }
            set { _idMaquina = value; }
        }

        private int? _idProduccion;
        public int? IdProduccion
        {
            get { return _idProduccion; }
            set { _idProduccion = value; }
        }

        private decimal? _presionDePreformado;
        public decimal? PresionDePreformado
        {
            get { return _presionDePreformado; }
            set { _presionDePreformado = value; }
        }

        private decimal? _presionDeFormacion;
        public decimal? PresionDeFormacion
        {
            get { return _presionDeFormacion; }
            set { _presionDeFormacion = value; }
        }

        private decimal? _presionDeSoplado;
        public decimal? PresionDeSoplado
        {
            get { return _presionDeSoplado; }
            set { _presionDeSoplado = value; }
        }

        private decimal? _velocidad;
        public decimal? Velocidad
        {
            get { return _velocidad; }
            set { _velocidad = value; }
        }

        private decimal? _presionDeVacio;
        public decimal? PresionDeVacio
        {
            get { return _presionDeVacio; }
            set { _presionDeVacio = value; }
        }

        private decimal? _potenciaDeTornillo;
        public decimal? PotenciaDeTornillo
        {
            get { return _potenciaDeTornillo; }
            set { _potenciaDeTornillo = value; }
        }

        private decimal? _velocidadDeArrastre;
        public decimal? VelocidadDeArrastre
        {
            get { return _velocidadDeArrastre; }
            set { _velocidadDeArrastre = value; }
        }

        private decimal? _velocidadDeCorte;
        public decimal? VelocidadDeCorte
        {
            get { return _velocidadDeCorte; }
            set { _velocidadDeCorte = value; }
        }

        private decimal? _zona1;
        public decimal? Zona1
        {
            get { return _zona1; }
            set { _zona1 = value; }
        }

        private decimal? _zona2;
        public decimal? Zona2
        {
            get { return _zona2; }
            set { _zona2 = value; }
        }

        private decimal? _zona3;
        public decimal? Zona3
        {
            get { return _zona3; }
            set { _zona3 = value; }
        }

        private decimal? _zona4;
        public decimal? Zona4
        {
            get { return _zona4; }
            set { _zona4 = value; }
        }

        private decimal? _zona5;
        public decimal? Zona5
        {
            get { return _zona5; }
            set { _zona5 = value; }
        }

        private decimal? _zona6;
        public decimal? Zona6
        {
            get { return _zona6; }
            set { _zona6 = value; }
        }

        private decimal? _zona7;
        public decimal? Zona7
        {
            get { return _zona7; }
            set { _zona7 = value; }
        }

        private decimal? _zona8;
        public decimal? Zona8
        {
            get { return _zona8; }
            set { _zona8 = value; }
        }

        private decimal? _zona9;
        public decimal? Zona9
        {
            get { return _zona9; }
            set { _zona9 = value; }
        }

        private decimal? _zona10;
        public decimal? Zona10
        {
            get { return _zona10; }
            set { _zona10 = value; }
        }

        private decimal? _zona11;
        public decimal? Zona11
        {
            get { return _zona11; }
            set { _zona11 = value; }
        }

        private decimal? _zona12;
        public decimal? Zona12
        {
            get { return _zona12; }
            set { _zona12 = value; }
        }

        private decimal? _zona13;
        public decimal? Zona13
        {
            get { return _zona13; }
            set { _zona13 = value; }
        }

        private decimal? _ciclosPorMinuto;
        public decimal? CiclosPorMinuto
        {
            get { return _ciclosPorMinuto; }
            set { _ciclosPorMinuto = value; }
        }

        private decimal? _tiempoDeProduccion;
        public decimal? TiempoDeProduccion
        {
            get { return _tiempoDeProduccion; }
            set { _tiempoDeProduccion = value; }
        }

        private decimal? _ciclosDeProduccion;
        public decimal? CiclosDeProduccion
        {
            get { return _ciclosDeProduccion; }
            set { _ciclosDeProduccion = value; }
        }

        private decimal? _cantidadDeVasos;
        public decimal? CantidadDeVasos
        {
            get { return _cantidadDeVasos; }
            set { _cantidadDeVasos = value; }
        }

        private decimal? _presionRedDeAire;
        public decimal? PresionRedDeAire
        {
            get { return _presionRedDeAire; }
            set { _presionRedDeAire = value; }
        }

        private decimal? _presionAireDeMoldeo;
        public decimal? PresionAireDeMoldeo
        {
            get { return _presionAireDeMoldeo; }
            set { _presionAireDeMoldeo = value; }
        }

        private decimal? _presionPisadorPrincipal;
        public decimal? PresionPisadorPrincipal
        {
            get { return _presionPisadorPrincipal; }
            set { _presionPisadorPrincipal = value; }
        }

        private decimal? _presionPisadorInicial;
        public decimal? PresionPisadorInicial
        {
            get { return _presionPisadorInicial; }
            set { _presionPisadorInicial = value; }
        }

        private decimal? _presionCilindroFuelle;
        public decimal? PresionCilindroFuelle
        {
            get { return _presionCilindroFuelle; }
            set { _presionCilindroFuelle = value; }
        }

        private decimal? _presionRedDeAgua;
        public decimal? PresionRedDeAgua
        {
            get { return _presionRedDeAgua; }
            set { _presionRedDeAgua = value; }
        }

        private decimal? _temperaturaRedAgua;
        public decimal? TemperaturaRedAgua
        {
            get { return _temperaturaRedAgua; }
            set { _temperaturaRedAgua = value; }
        }

        private decimal? _temperaturaEntradaMolde;
        public decimal? TemperaturaEntradaMolde
        {
            get { return _temperaturaEntradaMolde; }
            set { _temperaturaEntradaMolde = value; }
        }

        private decimal? _temperaturaMoldeSuperiorSalida;
        public decimal? TemperaturaMoldeSuperiorSalida
        {
            get { return _temperaturaMoldeSuperiorSalida; }
            set { _temperaturaMoldeSuperiorSalida = value; }
        }

        private decimal? _temperaturaMoldeInferiorSalida;
        public decimal? TemperaturaMoldeInferiorSalida
        {
            get { return _temperaturaMoldeInferiorSalida; }
            set { _temperaturaMoldeInferiorSalida = value; }
        }

        private decimal? _temperaturaFondo;
        public decimal? TemperaturaFondo
        {
            get { return _temperaturaFondo; }
            set { _temperaturaFondo = value; }
        }

        private decimal? _temperaturaRieles;
        public decimal? TemperaturaRieles
        {
            get { return _temperaturaRieles; }
            set { _temperaturaRieles = value; }
        }

        private string _proporcion;
        public string Proporcion
        {
            get { return _proporcion; }
            set { _proporcion = value; }
        }

        private string _velocidadDeMotorPrincipal;
        private string _velocidadDeBombaDeEngranaje;
        private string _entrada01;
        private string _tornillo1x;
        private string _filtro2x;
        private string _bomba3x;
        private string _cabezal4x;
        private string _rodillo1Temperatura;
        private string _rodillo2Temperatura;
        private string _rodillo3Temperatura;
        private string _rodillo1Velocidad;
        private string _rodillo2Velocidad;
        private string _rodillo3Velocidad;
        private string _rodilloDeArrastre;
        private string _izqRodillo12Der;
        private string _izqRodillo23Der;

        public string VelocidadDeMotorPrincipal { get { return _velocidadDeMotorPrincipal; } set { _velocidadDeMotorPrincipal = value;  } }
        public string VelicidadDeBombaDeEngranaje { get { return _velocidadDeBombaDeEngranaje; } set { _velocidadDeBombaDeEngranaje = value;  } }
        public string Entrada01 { get { return _entrada01; } set { _entrada01 = value;  } }
        public string Tornillo1x { get { return _tornillo1x;  } set { _tornillo1x = value;  } }
        public string Filtro2x { get { return _filtro2x; } set { _filtro2x = value;  } }
        public string Bomba3x { get { return _bomba3x; } set { _bomba3x = value;  } }
        public string Cabezal4x { get { return _cabezal4x; } set { _cabezal4x = value;  } }
        public string Rodillo1Temperatura { get { return _rodillo1Temperatura; } set { _rodillo1Velocidad = value;  } }
        public string Rodillo2Temperatura { get { return _rodillo2Temperatura; } set { _rodillo2Velocidad = value;  } }
        public string Rodillo3Temperatura { get { return _rodillo3Velocidad; } set { _rodillo3Velocidad = value;  } }
        public string Rodillo1Velocidad { get { return _rodillo1Temperatura; } set { _rodillo1Temperatura = value;  } }
        public string Rodillo2Velocidad { get { return _rodillo2Temperatura; } set { _rodillo2Temperatura = value;  } }
        public string Rodillo3Velocidad { get { return _rodillo3Temperatura; } set { _rodillo3Temperatura = value;  } }
        public string RodilloDeArrastre { get { return _rodilloDeArrastre; } set { _rodilloDeArrastre = value;  } }
        public string IzqRodillo12Der { get { return _izqRodillo12Der; } set { _izqRodillo12Der = value;  } }
        public string IzqRodillo23Der { get { return _izqRodillo23Der; } set { _izqRodillo23Der = value;  } }

        private string _pistonSuperiorCon;
        private string _aireDeMoldeoCon;
        private string _pisadorCon;
        private string _expulsorSopladoCon;
        private string _vacioCon;
        private string _expulsorAdelanteCon;
        private string _expulsorAtrasCon;
        private string _presionDeMoldeoCon;
        private string _presionDePisadorCon;
        private string _pistonSuperiorDesc;
        private string _aireDeMoldeoDesc;
        private string _pisadorDesc;
        private string _expulsorSopladoDesc;
        private string _vacioDesc;
        private string _aireDeMoldeoDespues;
        private string _alturaDelPiston;
        private string _velocidadHaciaArriba;
        private string _velocidadHaciaAbajo;
        private string _unoSuperiorCalefaccion;
        private string _dosSuperiorCalefaccion;
        private string _tresSuperiorCalefaccion;
        private string _cuatroSuperiorCalefaccion;
        private string _cincoSuperiorCalefaccion;
        private string _seisSuperiorCalefaccion;
        private string _sieteSuperiorCalefaccion;
        private string _ochoSuperiorCalefaccion;
        private string _nueveSuperiorCalefaccion;
        private string _unoInferiorCalefaccion;
        private string _dosInferiorCalefaccion;
        private string _tresInferiorCalefaccion;
        private string _cuatroInferiorCalefaccion;
        private string _cincoInferiorCalefaccion;
        private string _seisInferiorCalefaccion;
        private string _sieteInferiorCalefaccion;
        private string _ochoInferiorCalefaccion;
        private string _nueveInferiorCalefaccion;
        private string _temperaturaDeAguaCalefaccion;
        private string _presionDeAguaCalefaccion;
        private string _cargaMM;
        private string _esperaMM;
        private string _velocidadPorcentaje;
        private string _descargaMM;
        private string _rodillo1;
        private string _rodillo2;
        private string _refaccion;
        private string _ciclosDeArranque;
        private string _longitudDeAvance;
        private string _velocidadDeAvance;
        private string _regulacionDeMesaDespues;
        private string _sectorDeMoldeoAngulo;
        private string _haciaAbajoAngulo;
        private string _bascularAngulo;
        private string _haciaArribaAngulo;
        private string _cerrarAngulo;
        private string _finAngulo;
        private string _sectorDeMoldeoVelocidad;
        private string _haciaAbajoVelocidad;
        private string _bascularVelocidad;
        private string _haciaArribaVelocidad;
        private string _cerrarVelocidad;
        private string _finVelocidad;

        public string PistonSuperiorCon { get { return _pistonSuperiorCon; } set { _pistonSuperiorCon = value; } }
        public string AireDeMoldeoCon { get { return _aireDeMoldeoCon; } set { _aireDeMoldeoCon = value; } }
        public string PisadorCon { get { return _pisadorCon; } set { _pisadorCon = value; } }
        public string ExpulsorSopladoCon { get { return _expulsorSopladoCon; } set { _expulsorSopladoCon = value; } }
        public string VacioCon { get { return _vacioCon; } set { _vacioCon = value; } }
        public string ExpulsorAdelanteCon { get { return _expulsorAdelanteCon; } set { _expulsorAdelanteCon = value; } }
        public string ExpulsorAtrasCon { get { return _expulsorAtrasCon; } set { _expulsorAtrasCon = value; } }
        public string PresionDeMoldeoCon { get { return _presionDeMoldeoCon; } set { _presionDeMoldeoCon = value; } }
        public string PresionDePisadorCon { get { return _presionDePisadorCon; } set { _presionDePisadorCon = value; } }
        public string PistonSuperiorDesc { get { return _pistonSuperiorDesc; } set { _pistonSuperiorDesc = value; } }
        public string AireDeMoldeoDesc { get { return _aireDeMoldeoDesc; } set { _aireDeMoldeoDesc = value; } }
        public string PisadorDesc { get { return _pisadorDesc; } set { _pisadorDesc = value; } }
        public string ExpulsorSopladoDesc { get { return _expulsorSopladoDesc; } set { _expulsorSopladoDesc = value; } }
        public string VacioDesc { get { return _vacioDesc; } set { _vacioDesc = value; } }
        public string AireDeMoldeoDespues { get { return _aireDeMoldeoDespues; } set { _aireDeMoldeoDespues = value; } }
        public string AlturaDelPiston { get { return _alturaDelPiston; } set { _alturaDelPiston = value; } }
        public string VelocidadHaciaArriba { get { return _velocidadHaciaArriba; } set { _velocidadHaciaArriba = value; } }
        public string VelocidadHaciaAbajo { get { return _velocidadHaciaAbajo; } set { _velocidadHaciaAbajo = value; } }
        public string UnoSuperiorCalefaccion { get { return _unoSuperiorCalefaccion; } set { _unoSuperiorCalefaccion = value; } }
        public string DosSuperiorCalefaccion { get { return _dosSuperiorCalefaccion; } set { _dosSuperiorCalefaccion = value; } }
        public string TresSuperiorCalefaccion { get { return _tresSuperiorCalefaccion; } set { _tresSuperiorCalefaccion = value; } }
        public string CuatroSuperiorCalefaccion { get { return _cuatroSuperiorCalefaccion; } set { _cuatroSuperiorCalefaccion = value; } }
        public string CincoSuperiorCalefaccion { get { return _cincoSuperiorCalefaccion; } set { _cincoSuperiorCalefaccion = value; } }
        public string SeisSuperiorCalefaccion { get { return _seisSuperiorCalefaccion; } set { _seisSuperiorCalefaccion = value; } }
        public string SieteSuperiorCalefaccion { get { return _sieteSuperiorCalefaccion; } set { _sieteSuperiorCalefaccion = value; } }
        public string OchoSuperiorCalefaccion { get { return _ochoSuperiorCalefaccion; } set { _ochoSuperiorCalefaccion = value; } }
        public string NueveSuperiorCalefaccion { get { return _nueveSuperiorCalefaccion; } set { _nueveSuperiorCalefaccion = value; } }
        public string UnoInferiorCalefaccion { get { return _unoInferiorCalefaccion; } set { _unoInferiorCalefaccion = value; } }
        public string DosInferiorCalefaccion { get { return _dosInferiorCalefaccion; } set { _dosInferiorCalefaccion = value; } }
        public string TresInferiorCalefaccion { get { return _tresInferiorCalefaccion; } set { _tresInferiorCalefaccion = value; } }
        public string CuatroInferiorCalefaccion { get { return _cuatroInferiorCalefaccion; } set { _cuatroInferiorCalefaccion = value; } }
        public string CincoInferiorCalefaccion { get { return _cincoInferiorCalefaccion; } set { _cincoInferiorCalefaccion = value; } }
        public string SeisInferiorCalefaccion { get { return _seisInferiorCalefaccion; } set { _seisInferiorCalefaccion = value; } }
        public string SieteInferiorCalefaccion { get { return _sieteInferiorCalefaccion; } set { _sieteInferiorCalefaccion = value; } }
        public string OchoInferiorCalefaccion { get { return _ochoInferiorCalefaccion; } set { _ochoInferiorCalefaccion = value; } }
        public string NueveInferiorCalefaccion { get { return _nueveInferiorCalefaccion; } set { _nueveInferiorCalefaccion = value; } }
        public string TemperaturaDeAguaCalefaccion { get { return _temperaturaDeAguaCalefaccion; } set { _temperaturaDeAguaCalefaccion = value; } }
        public string PresionDeAguaCalefaccion { get { return _presionDeAguaCalefaccion; } set { _presionDeAguaCalefaccion = value; } }
        public string CargaMM { get { return _cargaMM; } set { _cargaMM = value; } }
        public string EsperaMM { get { return _esperaMM; } set { _esperaMM = value; } }
        public string VelocidadPorcentaje { get { return _velocidadPorcentaje; } set { _velocidadPorcentaje = value; } }
        public string DescargaMM { get { return _descargaMM; } set { _descargaMM = value; } }
        public string Rodillo1 { get { return _rodillo1; } set { _rodillo1 = value; } }
        public string Rodillo2 { get { return _rodillo2; } set { _rodillo2 = value; } }
        public string Refaccion { get { return _refaccion; } set { _refaccion = value; } }
        public string CiclosDeArranque { get { return _ciclosDeArranque; } set { _ciclosDeArranque = value; } }
        public string LongitudDeAvance { get { return _longitudDeAvance; } set { _longitudDeAvance = value; } }
        public string VelocidadDeAvance { get { return _velocidadDeAvance; } set { _velocidadDeAvance = value; } }
        public string RegulacionDeMesaDespues { get { return _regulacionDeMesaDespues; } set { _regulacionDeMesaDespues = value; } }
        public string SectorDeMoldeoAngulo { get { return _sectorDeMoldeoAngulo; } set { _sectorDeMoldeoAngulo = value; } }
        public string HaciaAbajoAngulo { get { return _haciaAbajoAngulo; } set { _haciaAbajoAngulo = value; } }
        public string BascularAngulo { get { return _bascularAngulo; } set { _bascularAngulo = value; } }
        public string HaciaArribaAngulo { get { return _haciaArribaAngulo; } set { _haciaArribaAngulo = value; } }
        public string CerrarAngulo { get { return _cerrarAngulo; } set { _cerrarAngulo = value; } }
        public string FinAngulo { get { return _finAngulo; } set { _finAngulo = value; } }
        public string SectorDeMoldeoVelocidad { get { return _sectorDeMoldeoVelocidad; } set { _sectorDeMoldeoVelocidad = value; } }
        public string HaciaAbajoVelocidad { get { return _haciaAbajoVelocidad; } set { _haciaAbajoVelocidad = value; } }
        public string BascularVelocidad { get { return _bascularVelocidad; } set { _bascularVelocidad = value; } }
        public string HaciaArribaVelocidad { get { return _haciaArribaVelocidad; } set { _haciaArribaVelocidad = value; } }
        public string CerrarVelocidad { get { return _cerrarVelocidad; } set { _cerrarVelocidad = value; } }
        public string FinVelocidad { get { return _finVelocidad; } set { _finVelocidad = value; } }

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
