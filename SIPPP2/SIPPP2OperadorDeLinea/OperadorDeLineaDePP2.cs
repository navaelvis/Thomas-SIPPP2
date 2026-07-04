using Android.App;
using Android.Graphics;
using Android.OS;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Transversal.DTOs.Operaciones;
using Transversal.DTOs.RRHH;
using zupla.SIP.Transversal;

namespace SIPPP2OperadorDeLinea
{
    [Activity(Label = "Operador de línea de PP2", MainLauncher = true, Icon = "@drawable/zupla_app_icon", Theme = "@style/AppTheme", ScreenOrientation = Android.Content.PM.ScreenOrientation.Landscape)]
    public class OperadorDeLineaDePP2 : Activity
    {
        private TextView _lblInfo;
        static private ProgressDialog _ventanaDeProgreso;
        private TimePickerDialog _seleccionadorDeHora;
        private DatePickerDialog _seleccionadorDeFecha;
        private DTOCausaParada[] _causasDeParada;

        private WebService _servicioProduccion = new WebService(@"http://172.16.5.135/Intranet/Servicios/Operaciones/Produccion.svc", "");
        private WebService _servicioTermoformado = new WebService(@"http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno2/Termoformado.svc", "");
        private WebService _servicioLaminacion = new WebService(@"http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno2/Laminacion.svc", "");
        private WebService _servicioEmpacado = new WebService(@"http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno2/Empacado.svc", "");
        private WebService _servicioRRHH = new WebService(@"http://172.16.5.135/Intranet/Servicios/RRHH/Trabajador.svc", "");

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.OperadorDeLineaDePP2);
            _ventanaDeProgreso = new ProgressDialog(this, Resource.Style.TemaVentanaDeProgreso);
            _lblInfo = (TextView)FindViewById(Resource.Id.lblInfo);

            EstablecerFechaPorDefecto();
            HacerInvisibleLosFrames();
            CargarLaListaDeOpcionesYSusAcciones();
            ObtenerListasDeTurnosMaquinasOperadoresEmpacadoresProductosGruposYCausasDeParada();

            AgregarListenerEnBotonSalir();
            AgregarListenerEnTextoDeFecha();
            AgregarListenerEnBotonConsultar();
            AgregarListenerEnTextoHoraDeArranque();
            AgregarListenerEnBotonesAgregarMateriaPrimaYParada();
            AgregarListenerEnBotonAgregarMedicionesDeEspesor();
            AgregarListenerEnTextosDeParametrosDeExtrusion();
            AgregarListenerEnTextosDeParametrosDeTermoformado();
            AgregarListenerEnTextosDeParametrosDeEmpacado();
            AgregarListenerEnSpinnerEnProducto();
            AgregarListenerEnSpinnerAyudanteDeLinea();
            AgregarListenerEnTextosDeKgProcesadosDeMateriaPrima();
            AgregarListenerEnListaDeOperadores();
        }

        private void AgregarListenerEnBotonConsultar()
        {
            FindViewById(Resource.Id.btnConsultarOperadorDeLineaDePP2).Click += delegate (object sender, EventArgs e)
            {
                AccionParaBotonConsultar();
            };
        }

        private void ActualizarBaseDeDatosConParametrosDeTermoformadoDePP2()
        {
            if (ParametrosDeFechaSonVálidos())
            {
                _servicioTermoformado.MethodName = "Termoformado/ActualizarParametrosDeTermoformadoDePP2";
                _servicioTermoformado.Params.Clear();
                _servicioTermoformado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeOperador", ((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeEmpacador1", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador2", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador3", "");
                _servicioTermoformado.Params.Add("pCiclosDeProduccion", ((EditText)FindViewById(Resource.Id.txtCiclosDeProduccionDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pTiempoDeProduccion", ((EditText)FindViewById(Resource.Id.txtTiempoDeProduccionDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pCantidadDeVasos", ((EditText)FindViewById(Resource.Id.txtCantidadDeVasosDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pVelocidadCiclosPorMinuto", ((EditText)FindViewById(Resource.Id.txtVelocidadCiclosMinutosDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pPresionRedDeAire", ((EditText)FindViewById(Resource.Id.txtRedDeAireDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pPresionAireDeMoldeo", ((EditText)FindViewById(Resource.Id.txtAireDeMoldeoDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pPresionPisadorPrincipal", ((EditText)FindViewById(Resource.Id.txtPisadorPrinciaplDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pPresionPisadorInicial", ((EditText)FindViewById(Resource.Id.txtPisadorInicialDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pPresionCilindroFuelle", ((EditText)FindViewById(Resource.Id.txtCilindroFuelleDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pPresionRedDeAgua", ((EditText)FindViewById(Resource.Id.txtRedDeAguaDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pPresionVacioRetencion", ((EditText)FindViewById(Resource.Id.txtVacioRetensionDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pTemperaturaRedAgua", ((EditText)FindViewById(Resource.Id.txtRedDeAguaDeTemperaturaDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pTemperaturaEntradaMolde", ((EditText)FindViewById(Resource.Id.txtEntradaDeMoldeDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pTemperaturaMoldeSuperiorSalida", ((EditText)FindViewById(Resource.Id.txtMoldeSuperiorSalidaDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pTemperaturaMoldeInferiorSalida", ((EditText)FindViewById(Resource.Id.txtMoldeInferorDeSalidaDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pTemperaturaFondo", ((EditText)FindViewById(Resource.Id.txtFondosDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pTemperaturaRieles", ((EditText)FindViewById(Resource.Id.txtRielesDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pUsuario", "usuarioPP2");
                _servicioTermoformado.Invoke(false);
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);
            }
            else
            {
                MostrarRevisarCampos();
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConHoraDeArranqueDeOperadorDeLineaDePP2()
        {
            if (ParametrosDeFechaSonVálidos())
            {
                _servicioTermoformado.MethodName = "Termoformado/ActualizarHoraDeArranqueDeOperadorDeLineaDePP2";
                _servicioTermoformado.Params.Clear();
                _servicioTermoformado.Params.Add("pIdPlanta", 5.ToString());
                _servicioTermoformado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeOperador", ((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeEmpacador1", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador2", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador3", "");
                _servicioTermoformado.Params.Add("pHoraDeArranque", ((EditText)FindViewById(Resource.Id.txtHoraDeArranqueDeOperadotDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pObservacion", FindViewById<EditText>(Resource.Id.txtObservacionDeOperadotDeLineaDePP2).Text);
                _servicioTermoformado.Params.Add("pUsuario", "usuarioPP2");
                _servicioTermoformado.Invoke(false);
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);
            }
            else
            {
                MostrarRevisarCampos();
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConProductoDeOperadorDeLineaDePP2()
        {
            if (ParametrosDeFechaSonVálidos())
            {
                _servicioTermoformado.MethodName = "Termoformado/ActualizarProductoDeOperadorDeLineaDePP2";
                _servicioTermoformado.Params.Clear();
                _servicioTermoformado.Params.Add("pIdPlanta", 5.ToString());
                _servicioTermoformado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeOperador", ((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeEmpacador1", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador2", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador3", "");
                _servicioTermoformado.Params.Add("pProducto", ((TextView)FindViewById<Spinner>(Resource.Id.drpProductoDeOperadorDeLineaDePP2).SelectedView).Text);
                _servicioTermoformado.Params.Add("pUsuario", "usuarioPP2");
                _servicioTermoformado.Invoke(false);
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);
            }
            else
            {
                MostrarRevisarCampos();
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConAyudanteDeLineaDeOperadorDeLineaDePP2(string nombre)
        {
            if (ParametrosDeFechaSonVálidos())
            {
                _servicioTermoformado.MethodName = "Termoformado/ActualizarAyudanteDeLineaDeOperadorDeLineaDePP2";
                _servicioTermoformado.Params.Clear();
                _servicioTermoformado.Params.Add("pIdPlanta", 5.ToString());
                _servicioTermoformado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeOperador", ((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeEmpacador1", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador2", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador3", "");
                _servicioTermoformado.Params.Add("pNombre", nombre);
                _servicioTermoformado.Params.Add("pUsuario", "usuarioPP2");
                _servicioTermoformado.Invoke(false);
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);
            }
            else
            {
                MostrarRevisarCampos();
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConParametrosDeExtrusionDePP2()
        {
            if (ParametrosDeFechaSonVálidos())
            {
                _servicioLaminacion.MethodName = "Laminacion/ActualizarParametrosDeExtrusionDePP2";
                _servicioLaminacion.Params.Clear();
                _servicioLaminacion.Params.Add("pIdPlanta", 5.ToString());
                _servicioLaminacion.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioLaminacion.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioLaminacion.Params.Add("pNombreDeOperador", ((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioLaminacion.Params.Add("pNombreDeEmpacador1", "");
                _servicioLaminacion.Params.Add("pNombreDeEmpacador2", "");
                _servicioLaminacion.Params.Add("pNombreDeEmpacador3", "");
                _servicioLaminacion.Params.Add("pProporcionDePP2", ((EditText)FindViewById(Resource.Id.txtProporcionDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pVelocidadDeMotorDePP2", ((EditText)FindViewById(Resource.Id.txtVelocidadDeMotorPrincipalDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pVelocidadDeBombaDePP2", ((EditText)FindViewById(Resource.Id.txtVelocidadDeBombaDeEngranagesDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pTemperaturaDeEntrada01DePP2", ((EditText)FindViewById(Resource.Id.txtEntrada_0_1DeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pTemperaturaDeTornillo1xDePP2", ((EditText)FindViewById(Resource.Id.txtTornillo_1_xDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pTemperaturaDeFiltro2xDePP2", ((EditText)FindViewById(Resource.Id.txtFiltro_2_xDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pTemperaturaDeBombaDePP2", ((EditText)FindViewById(Resource.Id.txtBomba_3_xDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pTemperaturaDeCabezal4xDePP2", ((EditText)FindViewById(Resource.Id.txtCabezal_4_xDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pTemperaturaDeRodillo1DePP2", ((EditText)FindViewById(Resource.Id.txtTemperaturaDeRodillo1DeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pTemperaturaDeRodillo2DePP2", ((EditText)FindViewById(Resource.Id.txtTemperaturaDeRodillo2DeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pTemperaturaDeRodillo3DePP2", ((EditText)FindViewById(Resource.Id.txtTemperaturaDeRodillo3DeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pVelocidadDeRodillo1DePP2", ((EditText)FindViewById(Resource.Id.txtVelocidadDeRodillo1DeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pVelocidadDeRodillo2DePP2", ((EditText)FindViewById(Resource.Id.txtVelocidadDeRodillo2DeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pVelocidadDeRodillo3DePP2", ((EditText)FindViewById(Resource.Id.txtVelocidadDeRodillo3DeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pVelocidadDeRodilloDeArrastreDePP2", ((EditText)FindViewById(Resource.Id.txtVelocidadDeRodilloDeArrastreDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pEspaciamiento12Izq", ((EditText)FindViewById(Resource.Id.txtEspaciamientoDeRodillo12IzqDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pEspaciamiento12Der", ((EditText)FindViewById(Resource.Id.txtEspaciamientoDeRodillo12DerDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pEspaciamiento23Izq", ((EditText)FindViewById(Resource.Id.txtEspaciamientoDeRodillo23IzqDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pEspaciamiento23Der", ((EditText)FindViewById(Resource.Id.txtEspaciamientoDeRodillo23DerDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pUsuario", "usuarioPP2");
                _servicioLaminacion.Invoke(false);
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);
            }
            else
            {
                MostrarRevisarCampos();
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConParadasDeOperadorDeLineaDePP2(LinearLayout ll)
        {
            if (ParametrosDeFechaSonVálidos())
            {
                _servicioTermoformado.MethodName = "Termoformado/ActualizarParadasDeOperadorDeLineaDePP2";
                _servicioTermoformado.Params.Clear();
                _servicioTermoformado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeOperador", ((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeEmpacador1", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador2", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador3", "");
                _servicioTermoformado.Params.Add("pHoraDeParada", ((EditText)ll.GetChildAt(0)).Text);
                _servicioTermoformado.Params.Add("pTiempoDeParada", ((EditText)ll.GetChildAt(1)).Text);
                _servicioTermoformado.Params.Add("pGrupoDeCausa", ((TextView)((Spinner)ll.GetChildAt(2)).GetChildAt(0)).Text);
                _servicioTermoformado.Params.Add("pCausa", ((TextView)((Spinner)ll.GetChildAt(3)).GetChildAt(0)).Text);
                _servicioTermoformado.Params.Add("pId", ((EditText)ll.GetChildAt(4)).Text);
                //_servicioTermoformado.Params.Add("pId", ((EditText)((LinearLayout)pLl.GetChildAt(0)).GetChildAt(2)).Text);
                _servicioTermoformado.Params.Add("pUsuario", "usuarioPP2");
                _servicioTermoformado.Invoke(false);
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);
            }
            else
            {
                MostrarRevisarCampos();
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConMateriaPrimaDeOperadorDeLineaDePP2(LinearLayout ll)
        {
            if (ParametrosDeFechaSonVálidos())
            {
                _servicioTermoformado.MethodName = "Termoformado/ActualizarMateriaPrimaDeOperadorDeLineaDePP2";
                _servicioTermoformado.Params.Clear();
                _servicioTermoformado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeOperador", ((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeEmpacador1", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador2", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador3", "");
                _servicioTermoformado.Params.Add("pCodigoDeTipoDeMateriaPrima", ((TextView)((Spinner)ll.GetChildAt(0)).GetChildAt(0)).Text);
                _servicioTermoformado.Params.Add("pLoteDeTipoDeMateriaPrima", ((EditText)ll.GetChildAt(1)).Text);
                _servicioTermoformado.Params.Add("pId", ((EditText)ll.GetChildAt(2)).Text);
                _servicioTermoformado.Params.Add("pUsuario", "usuarioPP2");
                _servicioTermoformado.Invoke(false);
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);
            }
            else
            {
                MostrarRevisarCampos();
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConMuestraDeEspesorDeOperadorDeLineaDePP2(TableRow tr)
        {
            if (ParametrosDeFechaSonVálidos())
            {
                _servicioLaminacion.MethodName = "Laminacion/ActualizarMuestraDeLaminaDeOperadorDeLineaDePP2";
                _servicioLaminacion.Params.Clear();
                _servicioLaminacion.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text);
                _servicioLaminacion.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioLaminacion.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioLaminacion.Params.Add("pNombreDeOperador", ((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioLaminacion.Params.Add("pHoraDeMuestra", ((EditText)tr.GetChildAt(0)).Text);
                _servicioLaminacion.Params.Add("pEspesor1", ((EditText)tr.GetChildAt(1)).Text);
                _servicioLaminacion.Params.Add("pEspesor2", ((EditText)tr.GetChildAt(2)).Text);
                _servicioLaminacion.Params.Add("pAncho", ((EditText)tr.GetChildAt(4)).Text);
                _servicioLaminacion.Params.Add("pId", ((EditText)tr.GetChildAt(5)).Text);
                _servicioLaminacion.Params.Add("pUsuario", "usuarioPP2");
                _servicioLaminacion.Invoke(false);
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);
            }
            else
            {
                MostrarRevisarCampos();
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConParametrosDeEmpacadoDePP2()
        {
            if (ParametrosDeFechaSonVálidos())
            {
                _servicioEmpacado.MethodName = "Empacado/ActualizarParametrosDeEmpacadoDePP2";
                _servicioEmpacado.Params.Clear();
                _servicioEmpacado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text);
                _servicioEmpacado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioEmpacado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioEmpacado.Params.Add("pNombreDeOperador", ((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioEmpacado.Params.Add("pNombreDeEmpacador1", "");
                _servicioEmpacado.Params.Add("pNombreDeEmpacador2", "");
                _servicioEmpacado.Params.Add("pNombreDeEmpacador3", "");
                _servicioEmpacado.Params.Add("pSoldaduraTransversal", ((EditText)FindViewById(Resource.Id.txtSoldTransversal)).Text);
                _servicioEmpacado.Params.Add("pSoldaduraLateral", ((EditText)FindViewById(Resource.Id.txtSoldLateral)).Text);
                _servicioEmpacado.Params.Add("pVelocidadDeEmpacadora", ((EditText)FindViewById(Resource.Id.txtVelocidadDeEmpacadoraDeOperadorDeLineaDePP2)).Text);
                _servicioEmpacado.Params.Add("pUsuario", "usuarioPP2");
                _servicioEmpacado.Invoke(false);
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);
            }
            else
            {
                MostrarRevisarCampos();
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }
        
        private void ActualizarBaseDeDatosConTotalKgProcesadorDePP2()
        {
            if (ParametrosDeFechaSonVálidos())
            {
                _servicioTermoformado.MethodName = "Termoformado/ActualizarTotalKgProcesadosDePP2";
                _servicioTermoformado.Params.Clear();
                _servicioTermoformado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeOperador", ((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).SelectedView).Text);
                _servicioTermoformado.Params.Add("pNombreDeEmpacador1", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador2", "");
                _servicioTermoformado.Params.Add("pNombreDeEmpacador3", "");
                _servicioTermoformado.Params.Add("pTotalKgMolidos", ((EditText)FindViewById(Resource.Id.txtTotalKgMolidosProcesadosDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pTotalKgVirgenF409", ((EditText)FindViewById(Resource.Id.txtTotalKgVirgenF409ProcesadosDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pTotalKgVirgenF407", ((EditText)FindViewById(Resource.Id.txtTotalKgVirgenF407ProcesadosDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pTotalKgColorante", ((EditText)FindViewById(Resource.Id.txtTotalKgColoranteProcesadosDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pTotalKgProcesados", ((EditText)FindViewById(Resource.Id.txtTotalKgProcesadosDeOperadorDeLineaDePP2)).Text);
                _servicioTermoformado.Params.Add("pUsuario", "usuarioPP2");
                _servicioTermoformado.Invoke(false);
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);
            }
            else
            {
                MostrarRevisarCampos();
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void AgregarListenerEnTextosDeParametrosDeEmpacado()
        {
            FindViewById(Resource.Id.txtSoldTransversal).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeEmpacadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtSoldLateral).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeEmpacadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtVelocidadDeEmpacadoraDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeEmpacadoDePP2(((EditText)sender), e); };
        }

        private void AgregarListenerEnTextosDeParametrosDeTermoformado()
        {
            FindViewById(Resource.Id.txtCiclosDeProduccionDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtTiempoDeProduccionDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtCantidadDeVasosDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtVelocidadCiclosMinutosDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtRedDeAireDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtAireDeMoldeoDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtPisadorPrinciaplDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtPisadorInicialDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtCilindroFuelleDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtRedDeAguaDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtVacioRetensionDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtRedDeAguaDeTemperaturaDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtEntradaDeMoldeDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtMoldeSuperiorSalidaDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtMoldeInferorDeSalidaDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtFondosDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtRielesDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(((EditText)sender), e); };
        }

        private void AgregarListenerEnTextosDeParametrosDeExtrusion()
        {
            FindViewById(Resource.Id.txtProporcionDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtVelocidadDeMotorPrincipalDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtVelocidadDeBombaDeEngranagesDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtEntrada_0_1DeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtTornillo_1_xDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtFiltro_2_xDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtBomba_3_xDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtCabezal_4_xDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtTemperaturaDeRodillo1DeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtTemperaturaDeRodillo2DeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtTemperaturaDeRodillo3DeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtVelocidadDeRodillo1DeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtVelocidadDeRodillo2DeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtVelocidadDeRodillo3DeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtVelocidadDeRodilloDeArrastreDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtEspaciamientoDeRodillo12IzqDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtEspaciamientoDeRodillo12DerDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtEspaciamientoDeRodillo23IzqDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtEspaciamientoDeRodillo23DerDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(((EditText)sender), e); };
        }

        private void AgregarListenerEnTextosDeKgProcesadosDeMateriaPrima()
        {
            FindViewById(Resource.Id.txtTotalKgMolidosProcesadosDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConTotalKgProcesadosDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtTotalKgVirgenF409ProcesadosDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConTotalKgProcesadosDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtTotalKgVirgenF407ProcesadosDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConTotalKgProcesadosDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtTotalKgColoranteProcesadosDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConTotalKgProcesadosDePP2(((EditText)sender), e); };
            FindViewById(Resource.Id.txtTotalKgProcesadosDeOperadorDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConTotalKgProcesadosDePP2(((EditText)sender), e); };
        }

        private void AgregarListenerEnListaDeOperadores()
        {
            ((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (e.Position <= 0)
                    e.View.SetBackgroundResource(Resource.Drawable.drp_cell_shape_orange);
                else
                    e.View.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            };
        }

        private void AgregarListenerEnSpinnerEnProducto()
        {
            ((Spinner)FindViewById(Resource.Id.drpProductoDeOperadorDeLineaDePP2)).ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (e.Position > 0)
                    ActualizarBaseDeDatosConProductoDeOperadorDeLineaDePP2();
            };
        }

        private void AgregarListenerEnSpinnerAyudanteDeLinea()
        {
            ((Spinner)FindViewById(Resource.Id.drpAyudanteDeLineaDeOperadorDeLineaDePP2)).ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (e.Position > 0)
                {
                    AgregarLineaDeAyudanteDeLinea(((TextView)FindViewById<Spinner>(Resource.Id.drpAyudanteDeLineaDeOperadorDeLineaDePP2).SelectedView).Text, "");
                    ActualizarBaseDeDatosConAyudanteDeLineaDeOperadorDeLineaDePP2(((TextView)FindViewById<Spinner>(Resource.Id.drpAyudanteDeLineaDeOperadorDeLineaDePP2).SelectedView).Text);
                }
            };
        }

        private void AgregarListenerEnBotonesAgregarMateriaPrimaYParada()
        {
            FindViewById(Resource.Id.btnAgregarMateriaPrimaDeOperadorDeLineaDePP2).Click += delegate { AgregarLineaDeMateriaPrima("", "", ""); };
            FindViewById(Resource.Id.btnAgregarParadaDeOperadorDeLineaDePP2).Click += delegate { AgregarLineaDeParada("", "", "", "", ""); };
        }

        private void AgregarListenerEnBotonAgregarMedicionesDeEspesor()
        {
            FindViewById(Resource.Id.btnAgregarMuestraDeEspesorDeOperadorDeLineaDePP2).Click += delegate { AgregarLineaDeMuestraDeEspesor("", "", "", "", ""); };
        }

        private void AgregarListenerEnTextoHoraDeArranque()
        {
            _seleccionadorDeHora = new TimePickerDialog(this,
                delegate (object sender, TimePickerDialog.TimeSetEventArgs e)
                {
                    ((EditText)FindViewById(Resource.Id.txtHoraDeArranqueDeOperadotDeLineaDePP2)).Text = e.HourOfDay.ToString().PadLeft(2, '0') + ":" + e.Minute.ToString().PadLeft(2, '0');

                    ActualizarBaseDeDatosConHoraDeArranqueDeOperadorDeLineaDePP2();
                }, DateTime.Now.Hour, DateTime.Now.Minute, true);

            FindViewById(Resource.Id.txtHoraDeArranqueDeOperadotDeLineaDePP2).Click += delegate { _seleccionadorDeHora.Show(); };
            FindViewById<Spinner>(Resource.Id.drpProductoDeOperadorDeLineaDePP2).ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (e.Position > 0)
                    ActualizarBaseDeDatosConHoraDeArranqueDeOperadorDeLineaDePP2();
            };
            FindViewById<EditText>(Resource.Id.txtObservacionDeOperadotDeLineaDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConObservacionDeOperadorDeLineaDePP2(((EditText)sender), e); };
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConObservacionDeOperadorDeLineaDePP2(EditText editText, View.KeyEventArgs e)
        {
            ValidateKeysFormAndExcecuteAction(
                editText, e,
                () =>
                {
                    ActualizarBaseDeDatosConHoraDeArranqueDeOperadorDeLineaDePP2();
                });
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeExtrusionDePP2(EditText editText, View.KeyEventArgs e)
        {
            ValidateKeysFormAndExcecuteAction(
                editText, e,
                () =>
                {
                    ActualizarBaseDeDatosConParametrosDeExtrusionDePP2();
                });
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeTermoformadoDePP2(EditText editText, View.KeyEventArgs e)
        {
            ValidateKeysFormAndExcecuteAction(
                editText, e,
                () =>
                {
                    ActualizarBaseDeDatosConParametrosDeTermoformadoDePP2();
                });
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConParametrosDeEmpacadoDePP2(EditText editText, View.KeyEventArgs e)
        {
            ValidateKeysFormAndExcecuteAction(
                editText, e,
                () =>
                {
                    ActualizarBaseDeDatosConParametrosDeEmpacadoDePP2();
                });
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConTipoDeMateriaPrimaDeMateriaPrimaDePP2(EditText editText, View.KeyEventArgs e, LinearLayout ll)
        {
            ValidateKeysFormAndExcecuteAction(
                editText, e,
                () =>
                {
                    if (((Spinner)ll.GetChildAt(0)).SelectedItemPosition > 0
                            &&
                        ((EditText)ll.GetChildAt(1)).Text != "")
                        ActualizarBaseDeDatosConMateriaPrimaDeOperadorDeLineaDePP2((LinearLayout)editText.Parent);
                });
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConCausaDeParadaDePP2(EditText editText, View.KeyEventArgs e, LinearLayout ll)
        {
            ValidateKeysFormAndExcecuteAction(
                editText, e,
                () =>
                {
                    if (
                        ((EditText)ll.GetChildAt(0)).Text != "" &&
                        ((EditText)ll.GetChildAt(1)).Text != "" &&
                        (((Spinner)ll.GetChildAt(2)).SelectedItemPosition > 0 && ((TextView)((Spinner)ll.GetChildAt(2)).GetChildAt(0)).Text != ((EditText)ll.GetChildAt(4)).Text) &&
                        (((Spinner)ll.GetChildAt(3)).SelectedItemPosition > 0 && ((TextView)((Spinner)ll.GetChildAt(3)).GetChildAt(0)).Text != ((EditText)ll.GetChildAt(5)).Text)
                        )
                        ActualizarBaseDeDatosConParadasDeOperadorDeLineaDePP2((LinearLayout)editText.Parent);
                });
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConTotalKgProcesadosDePP2(EditText editText, View.KeyEventArgs e)
        {
            ValidateKeysFormAndExcecuteAction(
                editText, e,
                () =>
                {
                    ActualizarBaseDeDatosConTotalKgProcesadorDePP2();
                });
        }

        private void EvaluarKeyPressParaActualizarMuestraDeEspesor(EditText editText, View.KeyEventArgs e, LinearLayout ll)
        {
            ValidateKeysFormAndExcecuteAction(
                editText, e,
                () =>
                {
                    if (
                        ((EditText)ll.GetChildAt(0)).Text != "" &&
                        ((EditText)ll.GetChildAt(1)).Text != "" &&
                        ((EditText)ll.GetChildAt(2)).Text != "" &&
                        ((EditText)ll.GetChildAt(4)).Text != ""
                        )
                        ActualizarBaseDeDatosConMuestraDeEspesorDeOperadorDeLineaDePP2((TableRow)editText.Parent);
                });
        }

        private void AgregarLineaDeParada(string horaDeParada, string tiempoDeParada, string grupoDeCausa, string causa, string id)
        {
            TableRow _tr = new TableRow(this);
            LinearLayout _ll = new LinearLayout(this);

            EditText txtHoraDeParada = new EditText(this);
            txtHoraDeParada.SetWidth(100);
            txtHoraDeParada.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtHoraDeParada.Text = horaDeParada;
            txtHoraDeParada.TextSize = 22;
            txtHoraDeParada.SetTextColor(Color.Black);
            txtHoraDeParada.Focusable = false;
            EditText txtTiempoDeParada = new EditText(this);
            txtTiempoDeParada.SetWidth(100);
            txtTiempoDeParada.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtTiempoDeParada.Text = tiempoDeParada;
            txtTiempoDeParada.TextSize = 22;
            txtTiempoDeParada.SetTextColor(Color.Black);
            txtTiempoDeParada.InputType = Android.Text.InputTypes.ClassNumber;
            Spinner drpGruposDeCausaDeParada = new Spinner(this);
            drpGruposDeCausaDeParada.SetMinimumWidth(350);
            drpGruposDeCausaDeParada.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<string> _grupos = new List<string>();
            for (int _grupo = 0; _grupo < ((Spinner)FindViewById(Resource.Id.drpGruposDeCausasDeParadaDeOperadorDeLineaDePP2)).Count; _grupo++)
            {
                _grupos.Add(((Spinner)FindViewById(Resource.Id.drpGruposDeCausasDeParadaDeOperadorDeLineaDePP2)).GetItemAtPosition(_grupo).ToString());
            }
            ArrayAdapter<string> dataAdapter = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _grupos);
            dataAdapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpGruposDeCausaDeParada.Adapter = dataAdapter;
            int _indiceParaSeleccionar = 0;
            for (int _item = 1; _item < drpGruposDeCausaDeParada.Count; _item++)
            {
                if (drpGruposDeCausaDeParada.GetItemAtPosition(_item).ToString().Equals(grupoDeCausa))
                {
                    _indiceParaSeleccionar = _item;
                    break;
                }
            }
            drpGruposDeCausaDeParada.SetSelection(_indiceParaSeleccionar);
            Spinner drpCausasDeParada = new Spinner(this);
            drpCausasDeParada.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            drpCausasDeParada.SetMinimumWidth(350);
            EditText txtId = new EditText(this);
            txtId.Visibility = ViewStates.Gone;
            txtId.Text = id;
            txtId.SetBackgroundResource(Resource.Drawable.cell_shape);
            EditText txtCausaDeParadaOriginal = new EditText(this);
            txtCausaDeParadaOriginal.Visibility = ViewStates.Gone;
            txtCausaDeParadaOriginal.Text = causa;
            txtCausaDeParadaOriginal.SetBackgroundResource(Resource.Drawable.cell_shape);
            ImageButton btnEliminarParada = new ImageButton(this);
            btnEliminarParada.SetBackgroundResource(Resource.Drawable.boton_eliminar_en_tabla);
            btnEliminarParada.SetImageResource(Resource.Drawable.boton_eliminar_pequenio);
            btnEliminarParada.Click += delegate (object sender, EventArgs e)
            {
                BorrarRegistroDeParadaDeOperadorDeLineaDePP2(id);
                AccionParaBotonConsultar();
            };

            _ll.AddView(txtHoraDeParada);
            _ll.AddView(txtTiempoDeParada);
            _ll.AddView(drpGruposDeCausaDeParada);
            _ll.AddView(drpCausasDeParada);
            _ll.AddView(txtId);
            _ll.AddView(txtCausaDeParadaOriginal);
            _ll.AddView(btnEliminarParada);

            //// agrega los manejadores para actualizar la base de datos
            txtHoraDeParada.Click += delegate (object sender, EventArgs e)
            {
                _seleccionadorDeHora = new TimePickerDialog(this,
                delegate (object _sender, TimePickerDialog.TimeSetEventArgs _e)
                {
                    ((EditText)sender).Text = _e.HourOfDay.ToString().PadLeft(2, '0') + ":" + _e.Minute.ToString().PadLeft(2, '0');
                    if (
                        ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(0)).Text != "" &&
                        ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(1)).Text != "" &&
                        (((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 && ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).GetChildAt(0)).Text != ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text) &&
                        (((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 && ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).GetChildAt(0)).Text != ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text)
                        )
                        ActualizarBaseDeDatosConParadasDeOperadorDeLineaDePP2((LinearLayout)((View)sender).Parent);
                }, DateTime.Now.Hour, DateTime.Now.Minute, true);

                _seleccionadorDeHora.SetTitle("Seleccione la hora de parada");
                _seleccionadorDeHora.Show();
            };
            txtTiempoDeParada.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConCausaDeParadaDePP2(((EditText)sender), e, ((LinearLayout)((EditText)sender).Parent)); };
            drpGruposDeCausaDeParada.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (e.Position > 0)
                {
                    List<string> _causasCargadas = new List<string>();
                    _causasCargadas.Add("...");
                    for (int _causaCargada = 0; _causaCargada < _causasDeParada.Length; _causaCargada++)
                    {
                        if (((TextView)e.View).Text.Equals(((DTOCausaParada)_causasDeParada.GetValue(_causaCargada)).CodigoGrupoCausaParada))
                        {
                            _causasCargadas.Add(((DTOCausaParada)_causasDeParada.GetValue(_causaCargada)).CodigoCausaParada);
                        }
                    }

                    ArrayAdapter<string> dataAdapterCausasCargadas = new ArrayAdapter<string>(this,
                            Android.Resource.Layout.SimpleSpinnerItem, _causasCargadas);
                    dataAdapterCausasCargadas.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
                    drpCausasDeParada.Adapter = dataAdapterCausasCargadas;

                    int _indiceParaSeleccionarCausa = 0;
                    LinearLayout _llParada = (LinearLayout)e.View.Parent.Parent;
                    for (int _item = 1; _item < drpCausasDeParada.Count; _item++)
                    {
                        if (drpCausasDeParada.GetItemAtPosition(_item).ToString().Equals(((TextView)_llParada.GetChildAt(5)).Text))
                        {
                            _indiceParaSeleccionarCausa = _item;
                            break;
                        }
                    }
                    drpCausasDeParada.SetSelection(_indiceParaSeleccionarCausa);
                }
            };
            drpCausasDeParada.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (e.Position > 0)
                {
                    if (
                        ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(0)).Text != "" &&
                        ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(1)).Text != "" &&
                        (((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 && ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).GetChildAt(0)).Text != ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text) &&
                        (((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 && ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).GetChildAt(0)).Text != ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text)
                        )
                        ActualizarBaseDeDatosConParadasDeOperadorDeLineaDePP2((LinearLayout)((View)sender).Parent);
                }
            };

            _tr.AddView(_ll);

            ((TableLayout)FindViewById(Resource.Id.tblParadasDeOperadorDeLineaDePP2)).AddView(_tr,
                    ((TableLayout)FindViewById(Resource.Id.tblParadasDeOperadorDeLineaDePP2)).ChildCount);

            ((TextView)FindViewById(Resource.Id.txtTiempoTotalDeParadaDeOperadorDeLineaDePP2)).Text = string.Format("{0:n0}", SumarTotalTiempoDeParada());
        }

        private void AgregarLineaDeMateriaPrima(string codigoDeTipoDeMateriaPrima, string numeroDeLote, string id)
        {
            TableRow _tr = new TableRow(this);
            LinearLayout _ll = new LinearLayout(this);

            Spinner drpTiposDeMateriaPrima = new Spinner(this);
            drpTiposDeMateriaPrima.SetMinimumWidth(250);
            drpTiposDeMateriaPrima.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<string> _grupos = new List<string>();
            for (int _grupo = 0; _grupo < ((Spinner)FindViewById(Resource.Id.drpTiposDeMateriaPrimaDeOperadorDeLineaDePP2)).Count; _grupo++)
            {
                _grupos.Add(((Spinner)FindViewById(Resource.Id.drpTiposDeMateriaPrimaDeOperadorDeLineaDePP2)).GetItemAtPosition(_grupo).ToString());
            }
            ArrayAdapter<string> dataAdapter = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _grupos);
            dataAdapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpTiposDeMateriaPrima.Adapter = dataAdapter;
            int _indiceParaSeleccionar = 0;
            for (int _item = 1; _item < drpTiposDeMateriaPrima.Count; _item++)
            {
                if (drpTiposDeMateriaPrima.GetItemAtPosition(_item).ToString().CompareTo(codigoDeTipoDeMateriaPrima) == 0)
                {
                    _indiceParaSeleccionar = _item;
                    break;
                }
            }
            drpTiposDeMateriaPrima.SetSelection(_indiceParaSeleccionar);
            EditText txtNumeroDeLote = new EditText(this);
            txtNumeroDeLote.SetWidth(150);
            txtNumeroDeLote.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtNumeroDeLote.Text = numeroDeLote;
            txtNumeroDeLote.TextSize = 20;
            txtNumeroDeLote.SetTextColor(Color.Black);
            EditText txtId = new EditText(this);
            txtId.Visibility = ViewStates.Gone;
            txtId.Text = id;
            txtId.SetBackgroundResource(Resource.Drawable.cell_shape);
            EditText txtCodigoDeMateriaPrimaOriginal = new EditText(this);
            txtCodigoDeMateriaPrimaOriginal.Visibility = ViewStates.Gone;
            txtCodigoDeMateriaPrimaOriginal.Text = codigoDeTipoDeMateriaPrima;
            txtCodigoDeMateriaPrimaOriginal.SetBackgroundResource(Resource.Drawable.cell_shape);
            ImageButton btnEliminarMateriaPrima = new ImageButton(this);
            btnEliminarMateriaPrima.SetBackgroundResource(Resource.Drawable.boton_eliminar_en_tabla);
            btnEliminarMateriaPrima.SetImageResource(Resource.Drawable.boton_eliminar_pequenio);
            btnEliminarMateriaPrima.Click += delegate (object sender, EventArgs e)
            {
                BorrarRegistroDeMateriaPrimaDeOperadorDeLineaDePP2(id);
                AccionParaBotonConsultar();
            };

            _ll.AddView(drpTiposDeMateriaPrima);
            _ll.AddView(txtNumeroDeLote);
            _ll.AddView(txtId);
            _ll.AddView(txtCodigoDeMateriaPrimaOriginal);
            _ll.AddView(btnEliminarMateriaPrima);

            //// agrega los manejadores para actualizar la base de datos
            drpTiposDeMateriaPrima.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if ((e.Position > 0 && ((TextView)e.View).Text != ((EditText)((LinearLayout)e.Parent.Parent).GetChildAt(3)).Text) && ((EditText)((LinearLayout)e.Parent.Parent).GetChildAt(1)).Text != "")
                    ActualizarBaseDeDatosConMateriaPrimaDeOperadorDeLineaDePP2((LinearLayout)e.Parent.Parent);
            };
            txtNumeroDeLote.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConTipoDeMateriaPrimaDeMateriaPrimaDePP2(((EditText)sender), e, ((LinearLayout)txtNumeroDeLote.Parent)); };

            _tr.AddView(_ll);

            ((TableLayout)FindViewById(Resource.Id.tblMateriaPrimaDeOperadorDeLineaDePP2)).AddView(_tr,
                    ((TableLayout)FindViewById(Resource.Id.tblMateriaPrimaDeOperadorDeLineaDePP2)).ChildCount);
        }

        private void AgregarLineaDeMuestraDeEspesor(string hora, string muestra1, string muestra2, string ancho, string id)
        {
            TableRow _tr = new TableRow(this);

            EditText txtHora = new EditText(this);
            txtHora.SetWidth(90);
            txtHora.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtHora.Text = hora;
            txtHora.TextSize = 22;
            txtHora.SetTextColor(Color.Black);
            txtHora.Focusable = false;
            EditText txtMuestra1 = new EditText(this);
            txtMuestra1.SetWidth(90);
            txtMuestra1.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtMuestra1.Text = muestra1;
            txtMuestra1.TextSize = 22;
            txtMuestra1.SetTextColor(Color.Black);
            txtMuestra1.InputType = Android.Text.InputTypes.NumberFlagSigned;
            EditText txtMuestra2 = new EditText(this);
            txtMuestra2.SetWidth(90);
            txtMuestra2.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtMuestra2.Text = muestra2;
            txtMuestra2.TextSize = 22;
            txtMuestra2.SetTextColor(Color.Black);
            txtMuestra2.InputType = Android.Text.InputTypes.NumberFlagDecimal;
            EditText txtPromedio = new EditText(this);
            txtPromedio.SetWidth(90);
            txtPromedio.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtPromedio.Text = muestra2;
            txtPromedio.TextSize = 22;
            txtPromedio.SetTextColor(Color.Black);
            txtPromedio.Enabled = false;
            EditText txtAncho = new EditText(this);
            txtAncho.SetWidth(90);
            txtAncho.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtAncho.Text = ancho;
            txtAncho.TextSize = 22;
            txtAncho.SetTextColor(Color.Black);
            txtAncho.InputType = Android.Text.InputTypes.NumberFlagDecimal;

            EditText txtId = new EditText(this);
            txtId.Visibility = ViewStates.Gone;
            txtId.Text = id;
            txtId.SetBackgroundResource(Resource.Drawable.cell_shape);
            ImageButton btnEliminarMuestra = new ImageButton(this);
            btnEliminarMuestra.SetBackgroundResource(Resource.Drawable.boton_eliminar_en_tabla);
            btnEliminarMuestra.SetImageResource(Resource.Drawable.boton_eliminar_pequenio);
            btnEliminarMuestra.Click += delegate (object sender, EventArgs e)
            {
                BorrarRegistroDeMuestraDeLaminaDeOperadorDeLineaDePP2(id);
                AccionParaBotonConsultar();
            };

            txtHora.Click += delegate (object sender, EventArgs e)
            {
                    _seleccionadorDeHora = new TimePickerDialog(this,
                    delegate (object _sender, TimePickerDialog.TimeSetEventArgs _e)
                    {
                        ((EditText)sender).Text = _e.HourOfDay.ToString().PadLeft(2, '0') + ":" + _e.Minute.ToString().PadLeft(2, '0');
                        if (
                            ((EditText)((TableRow)((View)sender).Parent).GetChildAt(0)).Text != "" &&
                            ((EditText)((TableRow)((View)sender).Parent).GetChildAt(1)).Text != "" &&
                            ((EditText)((TableRow)((View)sender).Parent).GetChildAt(2)).Text != "" &&
                            ((EditText)((TableRow)((View)sender).Parent).GetChildAt(4)).Text != ""
                            )
                            ActualizarBaseDeDatosConMuestraDeEspesorDeOperadorDeLineaDePP2((TableRow)((View)sender).Parent);
                    }, DateTime.Now.Hour, DateTime.Now.Minute, true);

                    _seleccionadorDeHora.SetTitle("Seleccione la hora");
                    _seleccionadorDeHora.Show();
            };
            txtMuestra1.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarMuestraDeEspesor(((EditText)sender), e, ((LinearLayout)((EditText)sender).Parent)); };
            txtMuestra2.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarMuestraDeEspesor(((EditText)sender), e, ((LinearLayout)((EditText)sender).Parent)); };
            txtAncho.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarMuestraDeEspesor(((EditText)sender), e, ((LinearLayout)((EditText)sender).Parent)); };

            _tr.AddView(txtHora);
            _tr.AddView(txtMuestra1);
            _tr.AddView(txtMuestra2);
            _tr.AddView(txtPromedio);
            _tr.AddView(txtAncho);
            _tr.AddView(txtId);
            _tr.AddView(btnEliminarMuestra);
            
            ((TableLayout)FindViewById(Resource.Id.tblMuestrasDeEspesorDeOperadorDeLineaDePP2)).AddView(_tr,
                    ((TableLayout)FindViewById(Resource.Id.tblMuestrasDeEspesorDeOperadorDeLineaDePP2)).ChildCount - 1);
        }

        private void AgregarLineaDeAyudanteDeLinea(string nombre, string id)
        {
            LinearLayout _ll = new LinearLayout(this);

            TextView _txtAyudante = new TextView(this);
            _txtAyudante.Text = nombre;
            _txtAyudante.SetBackgroundResource(Resource.Drawable.cell_shape);
            _txtAyudante.TextSize = 22;
            _txtAyudante.SetTextColor(Color.Black);
            _txtAyudante.SetWidth(400);
            TextView _id = new TextView(this);
            _id.Text = id;
            _id.Visibility = ViewStates.Invisible;
            ImageButton btnEliminarAyudanteDeLinea = new ImageButton(this);
            btnEliminarAyudanteDeLinea.SetBackgroundResource(Resource.Drawable.boton_eliminar_en_tabla);
            btnEliminarAyudanteDeLinea.SetImageResource(Resource.Drawable.boton_eliminar_pequenio);
            btnEliminarAyudanteDeLinea.Click += delegate (object sender, EventArgs e)
            {
                BorrarRegistroDeAyudanteDeLineaDeOperadorDeLineaDePP2(id);
                AccionParaBotonConsultar();
            };

            _ll.AddView(_txtAyudante);
            _ll.AddView(_id);
            _ll.AddView(btnEliminarAyudanteDeLinea);

            FindViewById<LinearLayout>(Resource.Id.llAyudanteDeLineaDeOperadorDeLineaDePP2).AddView(_ll);
        }

        private void BorrarRegistroDeParadaDeOperadorDeLineaDePP2(string id)
        {
            if (id != "")
            {
                MostrarVentanaDeProgreso();

                Task.Factory.StartNew(() =>
                {
                    EstablecerMetodoEnServicioParaBorrarRegistro(id, _servicioTermoformado, "Termoformado/BorrarParadaDeOperadorDeLineaDePP2");
                }).ContinueWith(x =>
                {
                    MostrarListoYCerrarVentanaDeProgreso();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                for (int _linea = ((TableLayout)FindViewById(Resource.Id.tblParadasDeOperadorDeLineaDePP2)).ChildCount - 1; _linea > 0; _linea--)
                {
                    if (((EditText)((LinearLayout)((TableRow)((TableLayout)FindViewById(Resource.Id.tblParadasDeOperadorDeLineaDePP2)).GetChildAt(_linea)).GetChildAt(0)).GetChildAt(4)).Text == "")
                        ((TableLayout)FindViewById(Resource.Id.tblParadasDeOperadorDeLineaDePP2)).RemoveViewAt(_linea);
                }
            }
        }

        private void BorrarRegistroDeMateriaPrimaDeOperadorDeLineaDePP2(string id)
        {
            if (id != "")
            {
                MostrarVentanaDeProgreso();

                Task.Factory.StartNew(() =>
                {
                    EstablecerMetodoEnServicioParaBorrarRegistro(id, _servicioTermoformado, "Termoformado/BorrarMateriaPrimaDeOperadorDeLineaDePP2");
                }).ContinueWith(x =>
                {
                    MostrarListoYCerrarVentanaDeProgreso();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                for (int _linea = ((TableLayout)FindViewById(Resource.Id.tblMateriaPrimaDeOperadorDeLineaDePP2)).ChildCount - 1; _linea > 0; _linea--)
                {
                    if (((EditText)((LinearLayout)((TableRow)((TableLayout)FindViewById(Resource.Id.tblMateriaPrimaDeOperadorDeLineaDePP2)).GetChildAt(_linea)).GetChildAt(0)).GetChildAt(2)).Text == "")
                        ((TableLayout)FindViewById(Resource.Id.tblMateriaPrimaDeOperadorDeLineaDePP2)).RemoveViewAt(_linea);
                }
            }
        }

        private void BorrarRegistroDeAyudanteDeLineaDeOperadorDeLineaDePP2(string id)
        {
            if (id != "")
            {
                MostrarVentanaDeProgreso();

                Task.Factory.StartNew(() =>
                {
                    EstablecerMetodoEnServicioParaBorrarRegistro(id, _servicioTermoformado, "Termoformado/BorrarAyudanteDeLineaDeOperadorDeLineaDePP2");
                }).ContinueWith(x =>
                {
                    MostrarListoYCerrarVentanaDeProgreso();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                for (int _linea = FindViewById<LinearLayout>(Resource.Id.llAyudanteDeLineaDeOperadorDeLineaDePP2).ChildCount - 1; _linea > 0; _linea--)
                {
                    if (((TextView)FindViewById<LinearLayout>(Resource.Id.llAyudanteDeLineaDeOperadorDeLineaDePP2).GetChildAt(_linea)).Text == "")
                        FindViewById<LinearLayout>(Resource.Id.llAyudanteDeLineaDeOperadorDeLineaDePP2).RemoveViewAt(_linea);
                }
            }
        }

        private void BorrarRegistroDeMuestraDeLaminaDeOperadorDeLineaDePP2(string id)
        {
            if (id != "")
            {
                MostrarVentanaDeProgreso();

                Task.Factory.StartNew(() =>
                {
                    EstablecerMetodoEnServicioParaBorrarRegistro(id, _servicioLaminacion, "Laminacion/BorrarMuestraDeLaminaDeOperadorDeLineaDePP2");
                }).ContinueWith(x =>
                {
                    MostrarListoYCerrarVentanaDeProgreso();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                for (int _linea = FindViewById<LinearLayout>(Resource.Id.llAyudanteDeLineaDeOperadorDeLineaDePP2).ChildCount - 1; _linea > 0; _linea--)
                {
                    if (((TextView)FindViewById<LinearLayout>(Resource.Id.llAyudanteDeLineaDeOperadorDeLineaDePP2).GetChildAt(_linea)).Text == "")
                        FindViewById<LinearLayout>(Resource.Id.llAyudanteDeLineaDeOperadorDeLineaDePP2).RemoveViewAt(_linea);
                }
            }
        }

        private void ObtenerListasDeTurnosMaquinasOperadoresEmpacadoresProductosGruposYCausasDeParada()
        {
            int _idPlanta = 5;

            #region Turnos
            _servicioProduccion.MethodName = "Produccion/ObtenerTurnos";
            _servicioProduccion.Params.Clear();
            _servicioProduccion.Invoke(false);
            DTOTurno[] _turnos = DevolverListaParaSpinner<DTOTurno>(_servicioProduccion.ResultString, new DTOTurno()).ToArray();
            //_lista = new string[_turnos.Length];
            ((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                Utilidades.LlenarListaDeOpciones(_turnos, "CodigoTurno"));
            #endregion
            #region Líneas
            _servicioProduccion.MethodName = "Produccion/ObtenerMaquinasPorPlanta";
            _servicioProduccion.Params.Clear();
            _servicioProduccion.Params.Add("pIdPlanta", 5.ToString());
            _servicioProduccion.Invoke(false);
            DTOMaquina[] _maquinas = DevolverListaParaSpinner<DTOMaquina>(_servicioProduccion.ResultString, new DTOMaquina()).ToArray();
            //_lista = new string[_maquinas.Length];
            ((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                Utilidades.LlenarListaDeOpciones(_maquinas, "Nombre"));
            #endregion
            #region Grupos de causas de parada
            _servicioProduccion.MethodName = "Produccion/ObtenerGruposCausaParada";
            _servicioProduccion.Params.Clear();
            _servicioProduccion.Invoke(false);
            DTOGrupoCausaParada[] _gruposDeCausaDeParada = DevolverListaParaSpinner<DTOGrupoCausaParada>(_servicioProduccion.ResultString, new DTOGrupoCausaParada()).ToArray();
            //_lista = new string[_gruposDeCausaDeParada.Length];
            ((Spinner)FindViewById(Resource.Id.drpGruposDeCausasDeParadaDeOperadorDeLineaDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                Utilidades.LlenarListaDeOpciones(_gruposDeCausaDeParada, "CodigoGrupoCausaParada"));
            #endregion
            #region Tipos de materia prima
            _servicioProduccion.MethodName = "Produccion/ObtenerTiposDeMateriaPrima";
            _servicioProduccion.Params.Clear();
            _servicioProduccion.Invoke(false);
            DTOTipoDeMateriaPrima[] _tiposDeMateriaPrima = DevolverListaParaSpinner<DTOTipoDeMateriaPrima>(_servicioProduccion.ResultString, new DTOTipoDeMateriaPrima()).ToArray();
            //_lista = new string[_tiposDeMateriaPrima.Length];
            ((Spinner)FindViewById(Resource.Id.drpTiposDeMateriaPrimaDeOperadorDeLineaDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                Utilidades.LlenarListaDeOpciones(_tiposDeMateriaPrima, "CodigoDeTipoDeMateriaPrima"));
            #endregion
            #region Operadores
            _servicioRRHH.MethodName = "Trabajador/ObtenerOperadores";
            _servicioRRHH.Params.Clear();
            //_servicioRRHH.Params.Add("pIdPlanta", _idPlanta.ToString());
            _servicioRRHH.Invoke(false);
            DTOTrabajador[] _operadores = DevolverListaParaSpinner<DTOTrabajador>(_servicioRRHH.ResultString, new DTOTrabajador()).ToArray();
            //_lista = new string[_operadores.Length];
            ((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                Utilidades.LlenarListaDeOpciones(_operadores, "Nombre"));
            #endregion
            #region Empacadores
            _servicioRRHH.MethodName = "Trabajador/ObtenerEmpacadoresPorPlanta";
            _servicioRRHH.Params.Clear();
            _servicioRRHH.Params.Add("pIdPlanta", _idPlanta.ToString());
            _servicioRRHH.Invoke(false);
            DTOTrabajador[] _empacadoresDePS = DevolverListaParaSpinner<DTOTrabajador>(_servicioRRHH.ResultString, new DTOTrabajador()).ToArray();

            _servicioRRHH.MethodName = "Trabajador/ObtenerEmpacadoresPorPlanta";
            _servicioRRHH.Params.Clear();
            _servicioRRHH.Params.Add("pIdPlanta", (1).ToString());
            _servicioRRHH.Invoke(false);
            DTOTrabajador[] _empacadoresDePP = DevolverListaParaSpinner<DTOTrabajador>(_servicioRRHH.ResultString, new DTOTrabajador()).ToArray();

            _servicioRRHH.MethodName = "Trabajador/ObtenerEmpacadoresPorPlanta";
            _servicioRRHH.Params.Clear();
            _servicioRRHH.Params.Add("pIdPlanta", (4).ToString());
            _servicioRRHH.Invoke(false);
            DTOTrabajador[] _empacadoresDePP2 = DevolverListaParaSpinner<DTOTrabajador>(_servicioRRHH.ResultString, new DTOTrabajador()).ToArray();

            //_lista = new string[_empacadoresDePS.Length + _empacadoresDePP.Length + _empacadoresDePP2.Length];
            List<DTOTrabajador> _empacadores = new List<DTOTrabajador>();
            foreach (DTOTrabajador _empacador in _empacadoresDePS)
                _empacadores.Add(_empacador);
            foreach (DTOTrabajador _empacador in _empacadoresDePP)
                _empacadores.Add(_empacador);
            foreach (DTOTrabajador _empacador in _empacadoresDePP2)
                _empacadores.Add(_empacador);

            ((Spinner)FindViewById(Resource.Id.drpAyudanteDeLineaDeOperadorDeLineaDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                Utilidades.LlenarListaDeOpciones(_empacadores.OrderBy(emp => emp.Nombre).ToArray(), "Nombre"));
            #endregion
            #region Causas de parada
            _servicioProduccion.MethodName = "Produccion/ObtenerCausasParada";
            _servicioProduccion.Params.Clear();
            _servicioProduccion.Invoke(false);
            _causasDeParada = DevolverListaParaSpinner<DTOCausaParada>(_servicioProduccion.ResultString, new DTOCausaParada()).ToArray();
            #endregion
            #region Productos
            _servicioProduccion.MethodName = "Produccion/ObtenerProductosPorPlanta";
            _servicioProduccion.Params.Clear();
            _servicioProduccion.Params.Add("pIdPlanta", _idPlanta.ToString());
            _servicioProduccion.Invoke(false);
            DTOProducto[] _productos = DevolverListaParaSpinner<DTOProducto>(_servicioProduccion.ResultString, new DTOProducto()).ToArray();
            //_lista = new string[_productos.Length];
            ((Spinner)FindViewById(Resource.Id.drpProductoDeOperadorDeLineaDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                Utilidades.LlenarListaDeOpciones(_productos, "Nombre"));
            #endregion
        }

        private void AgregarListenerEnTextoDeFecha()
        {
            _seleccionadorDeFecha = new DatePickerDialog(this,
                delegate (object sender, DatePickerDialog.DateSetEventArgs e)
                {
                    ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text =
                        e.DayOfMonth.ToString().PadLeft(2, '0') + "/" + (e.MonthOfYear + 1).ToString().PadLeft(2, '0') + "/" + e.Year.ToString();
                }
                , DateTime.Now.Year, DateTime.Now.Month - 1, DateTime.Now.Day);

            FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2).Click += delegate { _seleccionadorDeFecha.Show(); };

        }

        private void AgregarListenerEnBotonSalir()
        {
            FindViewById(Resource.Id.btnSalirDeOperadorDeLineaDePP2).Click += delegate { Finish(); };
        }

        private void CargarLaListaDeOpcionesYSusAcciones()
        {
            ListView lstOpciones = (ListView)FindViewById(Resource.Id.lstOpcionesDeOperadorDeLineaDePP2);
            lstOpciones.Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                new string[] { "Hora de arranque", "Parámetros de extrusión y laminación", "Parámetros de termoformado", "Parámetros de empacado",
                    "Materia prima", "Paradas" });
            lstOpciones.ItemClick += lstOpciones_ItemClick;
        }

        private void HacerInvisibleLosFrames()
        {
            FindViewById(Resource.Id.fraHoraDeArranqueDeOperadorDeLineaDePP2).Visibility = ViewStates.Invisible;
            FindViewById(Resource.Id.fraParametrosDeExtrusionDeOperadorDeLineaDePP2).Visibility = ViewStates.Invisible;
            FindViewById(Resource.Id.fraParametrosDeTermoformadoDeOperadorDeLineaDePP2).Visibility = ViewStates.Invisible;
            FindViewById(Resource.Id.fraParametrosDeEmpacadoDeOperadorDeLineaDePP2).Visibility = ViewStates.Invisible;
            FindViewById(Resource.Id.fraMateriaPrimaDeOperadorDeLineaDePP2).Visibility = ViewStates.Invisible;
            FindViewById(Resource.Id.fraParadasDeOperadorDeLineaDePP2).Visibility = ViewStates.Invisible;
        }

        private void EstablecerFechaPorDefecto()
        {
            DateTime _hoy = DateTime.Now;
            string _fecha = "";
            if (_hoy.Hour <= 6)
                _fecha = _hoy.Day < 10 ? "0" + (_hoy.Day - 1).ToString() : (_hoy.Day - 1).ToString();
            else
                _fecha = _hoy.Day < 10 ? "0" + (_hoy.Day).ToString() : (_hoy.Day).ToString();
            _fecha += "/" + (_hoy.Month <= 9 ? "0" + (_hoy.Month).ToString() : (_hoy.Month).ToString()) + "/" + _hoy.Year.ToString();

            ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text = _fecha;
        }

        private void lstOpciones_ItemClick(object sender, AdapterView.ItemClickEventArgs e)
        {
            switch (((ListView)sender).GetItemAtPosition(e.Position).ToString())
            {
                case "Hora de arranque":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraHoraDeArranqueDeOperadorDeLineaDePP2);
                    break;
                case "Parámetros de extrusión y laminación":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraParametrosDeExtrusionDeOperadorDeLineaDePP2);
                    break;
                case "Parámetros de termoformado":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraParametrosDeTermoformadoDeOperadorDeLineaDePP2);
                    break;
                case "Parámetros de empacado":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraParametrosDeEmpacadoDeOperadorDeLineaDePP2);
                    break;
                case "Materia prima":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraMateriaPrimaDeOperadorDeLineaDePP2);
                    break;
                case "Paradas":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraParadasDeOperadorDeLineaDePP2);
                    break;
            }

            for (int _item = 0; _item < ((ListView)sender).ChildCount; _item++)
            {
                ((TextView)((ListView)sender).GetChildAt(_item)).SetBackgroundResource(Resource.Color.colorDeBarraDeOpcionesYEncabezado);
                ((TextView)((ListView)sender).GetChildAt(_item)).SetTextColor(Color.White);
            }
            ((TextView)e.View).SetBackgroundResource(Resource.Color.colorDeMenuSeleccionado);
            ((TextView)e.View).SetTextColor(Color.Black);
        }

        private void HacerVisibleFrameSeleccionado(int view)
        {
            FindViewById(Resource.Id.fraHoraDeArranqueDeOperadorDeLineaDePP2).Visibility = Resource.Id.fraHoraDeArranqueDeOperadorDeLineaDePP2 == view ? ViewStates.Visible : ViewStates.Gone;
            FindViewById(Resource.Id.fraParametrosDeExtrusionDeOperadorDeLineaDePP2).Visibility = Resource.Id.fraParametrosDeExtrusionDeOperadorDeLineaDePP2 == view ? ViewStates.Visible : ViewStates.Gone;
            FindViewById(Resource.Id.fraParametrosDeTermoformadoDeOperadorDeLineaDePP2).Visibility = Resource.Id.fraParametrosDeTermoformadoDeOperadorDeLineaDePP2 == view ? ViewStates.Visible : ViewStates.Gone;
            FindViewById(Resource.Id.fraParametrosDeEmpacadoDeOperadorDeLineaDePP2).Visibility = Resource.Id.fraParametrosDeEmpacadoDeOperadorDeLineaDePP2 == view ? ViewStates.Visible : ViewStates.Gone;
            FindViewById(Resource.Id.fraMateriaPrimaDeOperadorDeLineaDePP2).Visibility = Resource.Id.fraMateriaPrimaDeOperadorDeLineaDePP2 == view ? ViewStates.Visible : ViewStates.Gone;
            FindViewById(Resource.Id.fraParadasDeOperadorDeLineaDePP2).Visibility = Resource.Id.fraParadasDeOperadorDeLineaDePP2 == view ? ViewStates.Visible : ViewStates.Gone;
        }

        private bool ParametrosDeFechaSonVálidos()
        {
            return
                !((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text.Equals("") &&
                ((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).SelectedItemPosition > 0 &&
                ((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).SelectedItemPosition > 0;
        }

        private string ExtraerVariable(string respuesta, string nombreDeVariable)
        {
            var _cadenaPartiendoDeVariable = respuesta.Substring(respuesta.IndexOf("<a:" + nombreDeVariable) + "<a:".Length + nombreDeVariable.Length + ">".Length);
            return _cadenaPartiendoDeVariable.Length > 0 && !_cadenaPartiendoDeVariable.StartsWith("i:nil") && !_cadenaPartiendoDeVariable.StartsWith(">") ? _cadenaPartiendoDeVariable.Substring(0, _cadenaPartiendoDeVariable.IndexOf("</a")) : "";
        }

        private List<T> DevolverListaParaSpinner<T>(string respuesta, T tipo2)
        {
            List<T> _respuesta = new List<T>();

            string _tipo = tipo2.ToString().Substring(tipo2.ToString().LastIndexOf(".") + 1);
            //string _datos = pRespuesta.Substring(pRespuesta.IndexOf("<a:" + pTipo.Name + ">"));
            //_datos = _datos.Substring(0, _datos.LastIndexOf("</a:" + pTipo.Name + ">") + "</a:".Length + pTipo.Name.Length + ">".Length);
            string _datos = respuesta.Substring(respuesta.IndexOf("<a:" + _tipo + ">"));
            _datos = _datos.Substring(0, _datos.LastIndexOf("</a:" + _tipo + ">") + "</a:".Length + _tipo.Length + ">".Length);

            while (_datos.Length > 0)
            {
                //string _dato = _datos.Substring(_datos.IndexOf("<a:" + pTipo.Name + ">"), _datos.IndexOf("</a:" + pTipo.Name + ">") + "</a:".Length + pTipo.Name.Length + ">".Length);
                string _dato = _datos.Substring(_datos.IndexOf("<a:" + _tipo + ">"), _datos.IndexOf("</a:" + _tipo + ">") + "</a:".Length + _tipo.Length + ">".Length);
                _datos = _datos.Replace(_dato, "");

                var _nuevoObjeto = (T)Activator.CreateInstance(tipo2.GetType());
                SetAllProperties(_dato, _nuevoObjeto);

                _respuesta.Add(_nuevoObjeto);
            }

            return _respuesta;
        }

        private IEnumerable<System.Xml.Linq.XNode> DevolverNodosDeTipo(IEnumerable<System.Xml.Linq.XNode> nodos, string nombreDeNodos)
        {
            //IEnumerable<System.Xml.Linq.XNode> _nodos = null;

            foreach (System.Xml.Linq.XNode _nodo in nodos)
            {
                if (((System.Xml.Linq.XElement)_nodo).Name.LocalName.Equals(nombreDeNodos))
                    return nodos;
                else
                    return DevolverNodosDeTipo(((System.Xml.Linq.XElement)_nodo).Nodes(), nombreDeNodos);
            }

            return null;
        }

        private string[] DevolverListaParaSpinnerXML(System.Xml.Linq.XDocument respuesta, Type tipo)
        {
            string[] _respuesta = new string[100];

            IEnumerable<System.Xml.Linq.XNode> _nodos = DevolverNodosDeTipo(respuesta.Nodes(), tipo.Name);

            int _indice = 0;
            foreach (System.Xml.Linq.XNode _nodo in _nodos)
            {
                _respuesta[_indice] = _nodo.ToString();
            }

            return new string[1];
        }

        private IEnumerable<System.Xml.Linq.XNode> DevolverNodosDeTipoXML(IEnumerable<System.Xml.Linq.XNode> nodos, string nombreDeNodos)
        {
            //IEnumerable<System.Xml.Linq.XNode> _nodos = null;

            foreach (System.Xml.Linq.XNode _nodo in nodos)
            {
                if (((System.Xml.Linq.XElement)_nodo).Name.LocalName.Equals(nombreDeNodos))
                    return nodos;
                else
                    return DevolverNodosDeTipoXML(((System.Xml.Linq.XElement)_nodo).Nodes(), nombreDeNodos);
            }

            return null;
        }

        private void SetAllProperties<T>(string dato, T nuevoObjeto)
        {
            var properties = typeof(T).GetProperties();

            foreach (var propertyInfo in properties)
            {
                if (!propertyInfo.Name.Contains("Specified"))
                    SetPropertyValue(dato, nuevoObjeto, propertyInfo);
            }
        }

        private void SetPropertyValue<T>(string dato, T nuevoObjeto, PropertyInfo prop)
        {
            var _tipo = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            string _dato = ExtraerVariable(dato, prop.Name);
            
            if (prop.PropertyType.FullName.Contains("System.Nullable`1[[System.Int32"))
                prop.SetValue(nuevoObjeto, Convert.ChangeType(_dato == "" ? 0.ToString() : _dato, _tipo), null);
            else if (prop.PropertyType.FullName.Contains("System.Int32"))
                prop.SetValue(nuevoObjeto, int.Parse(ExtraerVariable(dato, prop.Name)), null);
            else if (prop.PropertyType.FullName.Contains("System.String"))
                prop.SetValue(nuevoObjeto, string.Format("{0}", (ExtraerVariable(dato, prop.Name))), null);
            else
                throw new Exception("No se ha considerado el tipo " + prop.PropertyType.FullName + " para la asignación de variable por reflección");
        }

        private decimal SumarTotalTiempoDeParada()
        {
            decimal _sumaTotal = 0;
            TableLayout _tbl = ((TableLayout)FindViewById(Resource.Id.tblParadasDeOperadorDeLineaDePP2));

            for (int _linea = 0; _linea < _tbl.ChildCount; _linea++)
            {
                decimal _cantidad = 0;
                if (((LinearLayout)((TableRow)_tbl.GetChildAt(_linea)).GetChildAt(0)).GetChildAt(1) is EditText)
                    decimal.TryParse(((EditText)((LinearLayout)((TableRow)_tbl.GetChildAt(_linea)).GetChildAt(0)).GetChildAt(1)).Text, out _cantidad);
                else if (((LinearLayout)((TableRow)_tbl.GetChildAt(_linea)).GetChildAt(0)).GetChildAt(1) is TextView)
                    decimal.TryParse(((TextView)((LinearLayout)((TableRow)_tbl.GetChildAt(_linea)).GetChildAt(0)).GetChildAt(1)).Text, out _cantidad);

                _sumaTotal += _cantidad;
            }

            return _sumaTotal;
        }

        private void AccionParaBotonConsultar()
        {
            if (ParametrosDeFechaSonVálidos())
            {
                string _fecha = ((EditText)FindViewById(Resource.Id.txtFechaDeOperadorDeLineaDePP2)).Text;
                string _turno = ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeOperadorDeLineaDePP2)).SelectedView).Text;
                string _linea = ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeOperadorDeLineaDePP2)).SelectedView).Text;

                MostrarVentanaDeProgreso();

                try
                {
                    try
                    {
                        string _horaDeArranqueParametros = "";
                        string _ayudantesDeLinea = "";
                        string _paradas = "";
                        string _materiaPrima = "";
                        string _kgProcesados = "";
                        string _parametrosDeEmpacado = "";
                        string _parametrosDeMaquina = "";
                        string _parametrosDeExtrusion = "";
                        string _muestrasDeLamina = "";

                        Task.Factory.StartNew(() =>
                        {
                            #region Hora de arranque
                            _servicioTermoformado.MethodName = "Termoformado/ObtenerHoraDeArranqueParametrosDeOperadorDeLineaDePP2";
                            _servicioTermoformado.Params.Clear();
                            _servicioTermoformado.Params.Add("pFecha", _fecha);
                            _servicioTermoformado.Params.Add("pCodigoDeTurno", _turno);
                            _servicioTermoformado.Params.Add("pCodigoDeMaquina", _linea);
                            _servicioTermoformado.Invoke(false);
                            _horaDeArranqueParametros = _servicioTermoformado.ResultString;
                            #endregion
                            #region Ayudantes de línea
                            _servicioTermoformado.MethodName = "Termoformado/ObtenerAyudanteDeLineaDeOperadorDeLineaDePP2";
                            _servicioTermoformado.Params.Clear();
                            _servicioTermoformado.Params.Add("pFecha", _fecha);
                            _servicioTermoformado.Params.Add("pCodigoDeTurno", _turno);
                            _servicioTermoformado.Params.Add("pCodigoDeMaquina", _linea);
                            _servicioTermoformado.Invoke(false);
                            _ayudantesDeLinea = _servicioTermoformado.ResultString;
                            #endregion
                            #region Parámetros de extrusión y laminación
                            _servicioLaminacion.MethodName = "Laminacion/ObtenerParametrosDeLaminacionDePP2";
                            _servicioLaminacion.Params.Clear();
                            _servicioLaminacion.Params.Add("pFecha", _fecha);
                            _servicioLaminacion.Params.Add("pCodigoDeTurno", _turno);
                            _servicioLaminacion.Params.Add("pCodigoDeLaminadora", _linea == "L-01" ? "Laminadora de Linea 1 de PP2" : "Laminadora de Linea 2 de PP2");
                            _servicioLaminacion.Invoke(false);
                            _parametrosDeExtrusion = _servicioLaminacion.ResultString;
                            #endregion
                            #region Parámetros de termoformado
                            _servicioTermoformado.MethodName = "Termoformado/ObtenerHoraDeArranqueParametrosDeOperadorDeLineaDePP2";
                            _servicioTermoformado.Params.Clear();
                            _servicioTermoformado.Params.Add("pFecha", _fecha);
                            _servicioTermoformado.Params.Add("pCodigoDeTurno", _turno);
                            _servicioTermoformado.Params.Add("pCodigoDeMaquina", _linea);
                            _servicioTermoformado.Invoke(false);
                            _parametrosDeMaquina = _servicioTermoformado.ResultString;
                            #endregion
                            #region Parámetros de empacado
                            _servicioEmpacado.MethodName = "Empacado/ObtenerParametrosDeEmpacadoDeOperadorDeLineaDePP2";
                            _servicioEmpacado.Params.Clear();
                            _servicioEmpacado.Params.Add("pFecha", _fecha);
                            _servicioEmpacado.Params.Add("pCodigoDeTurno", _turno);
                            _servicioEmpacado.Params.Add("pCodigoDeMaquina", _linea);
                            _servicioEmpacado.Invoke(false);
                            _parametrosDeEmpacado = _servicioEmpacado.ResultString;
                            #endregion
                            #region Materia prima
                            _servicioTermoformado.MethodName = "Termoformado/ObtenerMateriaPrimaDeOperadorDeLineaDePP2";
                            _servicioTermoformado.Params.Clear();
                            _servicioTermoformado.Params.Add("pFecha", _fecha);
                            _servicioTermoformado.Params.Add("pCodigoDeTurno", _turno);
                            _servicioTermoformado.Params.Add("pCodigoDeMaquina", _linea);
                            _servicioTermoformado.Invoke(false);
                            _materiaPrima = _servicioTermoformado.ResultString;
                            #endregion
                            #region Kg procesados
                            _servicioTermoformado.MethodName = "Termoformado/ObtenerKgProcesadosDeOperadorDeLineaDePP2";
                            _servicioTermoformado.Params.Clear();
                            _servicioTermoformado.Params.Add("pFecha", _fecha);
                            _servicioTermoformado.Params.Add("pCodigoDeTurno", _turno);
                            _servicioTermoformado.Params.Add("pCodigoDeMaquina", _linea);
                            _servicioTermoformado.Invoke(false);
                            _kgProcesados = _servicioTermoformado.ResultString;
                            #endregion
                            #region Paradas
                            _servicioTermoformado.MethodName = "Termoformado/ObtenerParadasDeOperadorDeLineaDePP2";
                            _servicioTermoformado.Params.Clear();
                            _servicioTermoformado.Params.Add("pFecha", _fecha);
                            _servicioTermoformado.Params.Add("pCodigoDeTurno", _turno);
                            _servicioTermoformado.Params.Add("pCodigoDeMaquina", _linea);
                            _servicioTermoformado.Invoke(false);
                            _paradas = _servicioTermoformado.ResultString;
                            #endregion
                            #region Muestras de lámina
                            _servicioLaminacion.MethodName = "Laminacion/ObtenerMuestrasDeLaminaDeOperadorDeLineaDePP2";
                            _servicioLaminacion.Params.Clear();
                            _servicioLaminacion.Params.Add("pFecha", _fecha);
                            _servicioLaminacion.Params.Add("pCodigoDeTurno", _turno);
                            _servicioLaminacion.Params.Add("pCodigoDeMaquina", _linea);
                            _servicioLaminacion.Invoke(false);
                            _muestrasDeLamina = _servicioLaminacion.ResultString;
                            #endregion
                        }).ContinueWith(x =>
                        {
                            #region Hora de arranque
                            int _operador = 0;
                            Spinner _drpOperadorDeOperadorDeLineaDePP2 = ((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2));
                            int _operadores = _drpOperadorDeOperadorDeLineaDePP2.Adapter.Count;
                            ArrayAdapter<string> _lista = (ArrayAdapter<string>)_drpOperadorDeOperadorDeLineaDePP2.Adapter;
                            int _indiceParaSeleccionar = 0;
                            string _nombreDeOperador = ExtraerVariable(_horaDeArranqueParametros, "Operador");
                            for (_operador = 0; _operador < _operadores; _operador++)
                            {
                                if (_lista.GetItem(_operador).Equals(_nombreDeOperador))
                                //if (((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).Adapter.GetItem(_operador)).Text == ExtraerVariable(_horaDeArranqueParametros, "Operador"))
                                {
                                    _indiceParaSeleccionar = _operador;
                                    break;
                                }
                            }
                            ((Spinner)FindViewById(Resource.Id.drpOperadorDeOperadorDeLineaDePP2)).SetSelection(_indiceParaSeleccionar);
                            Spinner drpProducto = FindViewById<Spinner>(Resource.Id.drpProductoDeOperadorDeLineaDePP2);
                            _indiceParaSeleccionar = 0;
                            string _producto = ExtraerVariable(_horaDeArranqueParametros, "Producto");
                            for (int _item = 1; _item < drpProducto.Count && _producto != ""; _item++)
                            {
                                if (drpProducto.GetItemAtPosition(_item).ToString().Equals(_producto))
                                {
                                    _indiceParaSeleccionar = _item;
                                    break;
                                }
                            }
                            drpProducto.SetSelection(_indiceParaSeleccionar);
                            //((TextView)FindViewById(Resource.Id.txtHoraDeArranqueDeOperadotDeLineaDePP2)).Text = _horaDeArranqueParametros.IndexOf("HoraDeArranque i:nil") < 0 && _horaDeArranqueParametros.IndexOf("HoraDeArranque/>") < 0 ? ExtraerVariable(_horaDeArranqueParametros, "HoraDeArranque").Substring(0, 5) : "";
                            ((TextView)FindViewById(Resource.Id.txtHoraDeArranqueDeOperadotDeLineaDePP2)).Text = _horaDeArranqueParametros.IndexOf(@"<a:HoraDeArranque>") > 0 ? ExtraerVariable(_horaDeArranqueParametros, "HoraDeArranque").Substring(0, 5) : "";
                            FindViewById<TextView>(Resource.Id.txtObservacionDeOperadotDeLineaDePP2).Text = ExtraerVariable(_horaDeArranqueParametros, "Observacion");
                            #endregion
                            #region Ayudantes de línea
                            LinearLayout _llAyudanteDeLineaDeOperadorDeLineaDePP2 = FindViewById<LinearLayout>(Resource.Id.llAyudanteDeLineaDeOperadorDeLineaDePP2);
                            _llAyudanteDeLineaDeOperadorDeLineaDePP2.RemoveAllViews();
                            foreach (var _item in _ayudantesDeLinea.Split(new string[] { "<a:DTOAyudanteDeLineaDeOperadorDeLineaDePP2>" }, StringSplitOptions.None))
                            {
                                string _ayudanteDeLinea = _item.IndexOf("</a:DTOAyudanteDeLineaDeOperadorDeLineaDePP2>") > 0 ? _item.Substring(0, _item.IndexOf("</a:DTOAyudanteDeLineaDeOperadorDeLineaDePP2>")) : "";

                                if (_ayudanteDeLinea != "")
                                    AgregarLineaDeAyudanteDeLinea(
                                        ExtraerVariable(_ayudanteDeLinea, "Empacador"),
                                        ExtraerVariable(_ayudanteDeLinea, "Id")
                                        );
                            }
                            #endregion
                            #region Parámetros de extrusión y laminación
                                ((TextView)FindViewById(Resource.Id.txtProporcionDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Proporcion");
                            ((TextView)FindViewById(Resource.Id.txtVelocidadDeMotorPrincipalDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "VelocidadDeMotorPrincipal");
                            ((TextView)FindViewById(Resource.Id.txtVelocidadDeBombaDeEngranagesDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "VelicidadDeBombaDeEngranaje");
                            ((TextView)FindViewById(Resource.Id.txtEntrada_0_1DeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Entrada01");
                            ((TextView)FindViewById(Resource.Id.txtTornillo_1_xDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Tornillo1x");
                            ((TextView)FindViewById(Resource.Id.txtFiltro_2_xDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Filtro2x");
                            ((TextView)FindViewById(Resource.Id.txtBomba_3_xDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Bomba3x");
                            ((TextView)FindViewById(Resource.Id.txtCabezal_4_xDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Cabezal4x");
                            ((TextView)FindViewById(Resource.Id.txtTemperaturaDeRodillo1DeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Rodillo1Temperatura");
                            ((TextView)FindViewById(Resource.Id.txtTemperaturaDeRodillo2DeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Rodillo2Temperatura");
                            ((TextView)FindViewById(Resource.Id.txtTemperaturaDeRodillo3DeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Rodillo3Temperatura");
                            ((TextView)FindViewById(Resource.Id.txtVelocidadDeRodillo1DeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Rodillo1Velocidad");
                            ((TextView)FindViewById(Resource.Id.txtVelocidadDeRodillo2DeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Rodillo2Velocidad");
                            ((TextView)FindViewById(Resource.Id.txtVelocidadDeRodillo3DeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Rodillo3Velocidad");
                            ((TextView)FindViewById(Resource.Id.txtVelocidadDeRodilloDeArrastreDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "RodilloDeArrastre");
                            ((TextView)FindViewById(Resource.Id.txtEspaciamientoDeRodillo12IzqDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Rodillo12Izq");
                            ((TextView)FindViewById(Resource.Id.txtEspaciamientoDeRodillo12DerDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Rodillo12Der");
                            ((TextView)FindViewById(Resource.Id.txtEspaciamientoDeRodillo23IzqDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Rodillo23Izq");
                            ((TextView)FindViewById(Resource.Id.txtEspaciamientoDeRodillo23DerDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeExtrusion, "Rodillo23Der");
                            #endregion
                            #region Parámetros de termoformado
                            ((EditText)FindViewById(Resource.Id.txtCiclosDeProduccionDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "CiclosDeProduccion");
                            ((EditText)FindViewById(Resource.Id.txtTiempoDeProduccionDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "TiempoDeProduccion");
                            ((EditText)FindViewById(Resource.Id.txtCantidadDeVasosDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "CantidadDeVasos");
                            ((EditText)FindViewById(Resource.Id.txtVelocidadCiclosMinutosDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "VelocidadCiclosPorMinuto");
                            ((EditText)FindViewById(Resource.Id.txtRedDeAireDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "PresionRedDeAire");
                            ((EditText)FindViewById(Resource.Id.txtAireDeMoldeoDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "PresionAireDeMoldeo");
                            ((EditText)FindViewById(Resource.Id.txtPisadorPrinciaplDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "PresionPisadorPrincipal");
                            ((EditText)FindViewById(Resource.Id.txtPisadorInicialDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "PresionPisadorInicial");
                            ((EditText)FindViewById(Resource.Id.txtCilindroFuelleDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "PresionCilindroFuelle");
                            ((EditText)FindViewById(Resource.Id.txtRedDeAguaDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "PresionRedDeAgua");
                            ((EditText)FindViewById(Resource.Id.txtVacioRetensionDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "PresionVacioRetencion");
                            ((EditText)FindViewById(Resource.Id.txtRedDeAguaDeTemperaturaDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "TemperaturaRedAgua");
                            ((EditText)FindViewById(Resource.Id.txtEntradaDeMoldeDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "TemperaturaEntradaMolde");
                            ((EditText)FindViewById(Resource.Id.txtMoldeSuperiorSalidaDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "TemperaturaMoldeSuperiorSalida");
                            ((EditText)FindViewById(Resource.Id.txtMoldeInferorDeSalidaDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "TemperaturaMoldeInferiorSalida");
                            ((EditText)FindViewById(Resource.Id.txtFondosDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "TemperaturaFondo");
                            ((EditText)FindViewById(Resource.Id.txtRielesDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "TemperaturaRieles");
                            #endregion
                            #region Parámetros de empacado
                            ((TextView)FindViewById(Resource.Id.txtSoldTransversal)).Text = ExtraerVariable(_parametrosDeEmpacado, "SoldaduraTransversal");
                            ((TextView)FindViewById(Resource.Id.txtSoldLateral)).Text = ExtraerVariable(_parametrosDeEmpacado, "SoldaduraLateral");
                            ((TextView)FindViewById(Resource.Id.txtVelocidadDeEmpacadoraDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_parametrosDeEmpacado, "VelocidadDeEmpacadora");
                            #endregion
                            #region Materia prima
                            TableRow _trHeader = (TableRow)((TableLayout)FindViewById(Resource.Id.tblMateriaPrimaDeOperadorDeLineaDePP2)).GetChildAt(0);
                            //TableRow _trFooter = (TableRow)((TableLayout)FindViewById(Resource.Id.tblMateriaPrimaDeOperadorDeLineaDePP2)).GetChildAt(
                            //    ((TableLayout)FindViewById(Resource.Id.tblMateriaPrimaDeOperadorDeLineaDePP2)).ChildCount - 1
                            //    );
                            ((TableLayout)FindViewById(Resource.Id.tblMateriaPrimaDeOperadorDeLineaDePP2)).RemoveAllViews();
                            ((TableLayout)FindViewById(Resource.Id.tblMateriaPrimaDeOperadorDeLineaDePP2)).AddView(_trHeader);
                            //((TableLayout)FindViewById(Resource.Id.tblMateriaPrimaDeOperadorDeLineaDePP2)).AddView(_trFooter);
                            foreach (var _item in _materiaPrima.Split(new string[] { "<a:DTOMateriaPrimaDeOperadorDeLineaDePP2>" }, StringSplitOptions.None))
                            {
                                string _tipoMateriaPrima = _item.IndexOf("</a:DTOMateriaPrimaDeOperadorDeLineaDePP2>") > 0 ? _item.Substring(0, _item.IndexOf("</a:DTOMateriaPrimaDeOperadorDeLineaDePP2>")) : "";

                                if (_tipoMateriaPrima != "")
                                    AgregarLineaDeMateriaPrima(
                                        ExtraerVariable(_tipoMateriaPrima, "CodigoDeMateriaPrima"),
                                        ExtraerVariable(_tipoMateriaPrima, "NumeroDeLote"),
                                        ExtraerVariable(_tipoMateriaPrima, "Id")
                                        );
                            }
                            #endregion
                            #region Kg procesados
                            ((TextView)FindViewById(Resource.Id.txtTotalKgMolidosProcesadosDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_kgProcesados, "TotalKgMolidos");
                            ((TextView)FindViewById(Resource.Id.txtTotalKgVirgenF409ProcesadosDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_kgProcesados, "TotalKgVirgenF409");
                            ((TextView)FindViewById(Resource.Id.txtTotalKgVirgenF407ProcesadosDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_kgProcesados, "TotalKgVirgenF407");
                            ((TextView)FindViewById(Resource.Id.txtTotalKgColoranteProcesadosDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_kgProcesados, "TotalKgColorante");
                            ((TextView)FindViewById(Resource.Id.txtTotalKgProcesadosDeOperadorDeLineaDePP2)).Text = ExtraerVariable(_kgProcesados, "TotalKgProcesados");
                            #endregion
                            #region Paradas
                            TableRow _trHeaderParadas = (TableRow)((TableLayout)FindViewById(Resource.Id.tblParadasDeOperadorDeLineaDePP2)).GetChildAt(0);
                            //TableRow _trFooterParadas = (TableRow)((TableLayout)FindViewById(Resource.Id.tblParadasDeOperadorDeLineaDePP2)).GetChildAt(
                            //    ((TableLayout)FindViewById(Resource.Id.tblParadasDeOperadorDeLineaDePP2)).ChildCount - 1
                            //    );
                            ((TableLayout)FindViewById(Resource.Id.tblParadasDeOperadorDeLineaDePP2)).RemoveAllViews();
                            ((TableLayout)FindViewById(Resource.Id.tblParadasDeOperadorDeLineaDePP2)).AddView(_trHeaderParadas);
                            foreach (var _item in _paradas.Split(new string[] { "<a:DTOParadaDeOperadorDeLineaDePP2>" }, StringSplitOptions.None))
                            {
                                string _parada = _item.IndexOf("</a:DTOParadaDeOperadorDeLineaDePP2>") > 0 ? _item.Substring(0, _item.IndexOf("</a:DTOParadaDeOperadorDeLineaDePP2>")) : "";

                                if (_parada != "")
                                    AgregarLineaDeParada(
                                        ExtraerVariable(_parada, "HoraDeParada"),
                                        ExtraerVariable(_parada, "TiempoDeParada"),
                                        ExtraerVariable(_parada, "CodigoDeGrupoDeCausaDeParada"),
                                        ExtraerVariable(_parada, "CodigoDeCausaDeParada"),
                                        ExtraerVariable(_parada, "Id")
                                        );
                            }
                            FindViewById<TextView>(Resource.Id.txtTiempoTotalDeParadaDeOperadorDeLineaDePP2).Text = string.Format("{0:n0}", SumarTotalTiempoDeParada());
                            #endregion
                            #region Muestras de lámina
                            //TableRow _trHeaderMuestras = (TableRow)((TableLayout)FindViewById(Resource.Id.tblMuestrasDeEspesorDeOperadorDeLineaDePP2)).GetChildAt(0);
                            TableRow _trFooterMuestras = (TableRow)((TableLayout)FindViewById(Resource.Id.tblMuestrasDeEspesorDeOperadorDeLineaDePP2)).GetChildAt(((TableLayout)FindViewById(Resource.Id.tblMuestrasDeEspesorDeOperadorDeLineaDePP2)).ChildCount - 1);
                            ((TableLayout)FindViewById(Resource.Id.tblMuestrasDeEspesorDeOperadorDeLineaDePP2)).RemoveAllViews();
                            ((TableLayout)FindViewById(Resource.Id.tblMuestrasDeEspesorDeOperadorDeLineaDePP2)).AddView(_trFooterMuestras);
                            foreach (var _item in _muestrasDeLamina.Split(new string[] { "<a:DTOMuestrasDeLaminaDeOperadorDeLineaDePP2>" }, StringSplitOptions.None))
                            {
                                string _muestra = _item.IndexOf("</a:DTOMuestrasDeLaminaDeOperadorDeLineaDePP2>") > 0 ? _item.Substring(0, _item.IndexOf("</a:DTOMuestrasDeLaminaDeOperadorDeLineaDePP2>")) : "";

                                if (_muestra != "")
                                    AgregarLineaDeMuestraDeEspesor(
                                        ExtraerVariable(_muestra, "HoraDeMuestra"),
                                        ExtraerVariable(_muestra, "Espesor1"),
                                        ExtraerVariable(_muestra, "Espesor2"),
                                        ExtraerVariable(_muestra, "Ancho"),
                                        ExtraerVariable(_muestra, "Id")
                                        );
                            }
                            #endregion

                            ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                            ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                            _ventanaDeProgreso.Cancel();
                        }, TaskScheduler.FromCurrentSynchronizationContext());
                    }
                    catch (Exception ex)
                    {
                        ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Hubo un error en la consulta. Vuelva a intentar.";
                        ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);

                        ex = new Exception();
                    }

                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);
                }
                catch
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Hubo un error en la consulta. Vuelva a intentar.";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
                }

            }
        }

        private void MostrarRevisarCampos()
        {
            ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Revise los campos necesarios y vuelva a intentar.";
            ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
        }

        private bool CheckPressKeyAndRelease(View.KeyEventArgs e, Keycode key)
        {
            return e.KeyCode == key && e.Event.Action == KeyEventActions.Up;
        }

        private void ValidateKeysFormAndExcecuteAction(EditText editText, View.KeyEventArgs e, Action action)
        {
            if (CheckPressKeyAndRelease(e, Keycode.Enter))
            {
                action.Invoke();
                e.Handled = true;
            }
            else if (CheckPressKeyAndRelease(e, Keycode.Del) && editText.Text.Length > 0)
            {
                editText.Text = editText.Text.Substring(0, editText.Text.Length - 1);
                editText.SetSelection(editText.Text.Length);
                e.Handled = true;
            }
        }

        private void EstablecerMetodoEnServicioParaBorrarRegistro(string id, WebService webService, string nombreDeMetodo)
        {
            webService.MethodName = nombreDeMetodo;
            webService.Params.Clear();
            webService.Params.Add("pId", id);
            webService.Invoke(false);
        }

        private void MostrarListoYCerrarVentanaDeProgreso()
        {
            ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
            ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

            _ventanaDeProgreso.Cancel();
        }

        private static void MostrarVentanaDeProgreso()
        {
            if (!_ventanaDeProgreso.IsShowing)
            {
                _ventanaDeProgreso.SetMessage("Actualizando...");
                _ventanaDeProgreso.SetCancelable(false);
                _ventanaDeProgreso.Show();
            }
        }
    }
}