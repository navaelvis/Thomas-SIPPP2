using System;
using Android.App;
using Android.OS;
using Android.Views;
using Android.Widget;
using System.Collections.Generic;
using Android.Graphics;
using System.Reflection;
using Transversal.DTOs.RRHH;
using Transversal.DTOs.Operaciones;
using Android.Content;
using System.Threading.Tasks;
using zupla.SIP.Transversal;

namespace SIPPP2IngenieroDeOperaciones
{
    [Activity(Label = "Ing. de Operaciones de PP2", MainLauncher = true, Icon = "@drawable/zupla_app_icon", Theme = "@style/AppTheme", ScreenOrientation = Android.Content.PM.ScreenOrientation.Landscape)]
    public class IngenieroDeOperacionesDePP2 : Activity
    {
        private string _exepcion = "";
        private TextView _lblInfo;
        static private ProgressDialog _ventanaDeProgreso;
        private TimePickerDialog _seleccionadorDeHora;
        private DatePickerDialog _seleccionadorDeFecha;
        private DTOCausaParada[] _causasDeParada;
        private List<Color> _colores = new List<Color>();

        private WebService _servicioProduccion = new WebService(@"http://172.16.5.135/Intranet/Servicios/Operaciones/Produccion.svc", "");
        private WebService _servicioTermoformado = new WebService(@"http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno2/Termoformado.svc", "");
        private WebService _servicioLaminacion = new WebService(@"http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno2/Laminacion.svc", "");
        private WebService _servicioEmpacado = new WebService(@"http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno2/Empacado.svc", "");
        private WebService _servicioInventario = new WebService(@"http://172.16.5.135/Intranet/Servicios/Inventario/Requisicion.svc", "");
        private WebService _servicioAlmacen = new WebService(@"http://172.16.5.135/Intranet/Servicios/Inventario/Almacen.svc", "");
        private WebService _servicioRRHH = new WebService(@"http://172.16.5.135/Intranet/Servicios/RRHH/Trabajador.svc", "");

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.IngenieroDeOperacionesDePP2);
            _ventanaDeProgreso = new ProgressDialog(this, Resource.Style.TemaVentanaDeProgreso);
            _lblInfo = (TextView)FindViewById(Resource.Id.lblInfo);

            EstablecerFechaPorDefecto();
            HacerInvisibleLosFrames();
            CargarLaListaDeOpcionesYSusAcciones();
            ObtenerListasDeTurnosMaquinasOperadoresProductosGruposYCausasDeParada();

            AgregarListenerEnBotonSalir();
            AgregarListenerEnTextoDeFecha();
            AgregarListenerEnBotonConsultar();
            AgregarListenerEnBotonesAgregarProduccionAusenciaControlDeMateriaPrimaControlDePesoCartonesyBobinas();
            AgregarListenerEnTextosDeDesperdicios();
            AgregarListenerEnBotonValidarDatos();

            AgregarListenerEnListaDeSupervisores();

            //CargarInventrario();

            //FindViewById(Resource.Id.fraInventarioDeBobinasCartones).Visibility = ViewStates.Invisible;
            //FindViewById(Resource.Id.relInventarioDeBobinasCartones).Visibility = ViewStates.Invisible;
        }

        #region Carton y Bolsa
        private void ActualizarBaseDeDatosConDevolucionDeCartonDeIngenieroDeOperacionesDePP2(LinearLayout pLl)
        {
            if (ParametrosDeFechaParaActualizarSonVálidos())
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioInventario.MethodName = "Requisicion/ActualizarDevolucionDeRequisicionDeIngenieroDeOperacionesDePP2";
                    _servicioInventario.Params.Clear();
                    _servicioInventario.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text);
                    _servicioInventario.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioInventario.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioInventario.Params.Add("pNombreDeSupervisor", ((TextView)((Spinner)FindViewById(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioInventario.Params.Add("pUbicacion", ((TextView)((Spinner)pLl.GetChildAt(0)).GetChildAt(0)).Text + "-" +
                                                                 ((TextView)((Spinner)pLl.GetChildAt(1)).GetChildAt(0)).Text + "-" +
                                                                 ((TextView)((Spinner)pLl.GetChildAt(2)).GetChildAt(0)).Text);
                    _servicioInventario.Params.Add("pCodigoDeTipoDeCartonBobina", ((TextView)((Spinner)pLl.GetChildAt(3)).GetChildAt(0)).Text);
                    _servicioInventario.Params.Add("pCantidad", ((EditText)pLl.GetChildAt(4)).Text);
                    _servicioInventario.Params.Add("pNumeroDeLote", ((EditText)pLl.GetChildAt(5)).Text);
                    _servicioInventario.Params.Add("pId", ((EditText)pLl.GetChildAt(6)).Text);
                    _servicioInventario.Params.Add("pUsuario", "usuarioPP2");
                    _servicioInventario.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Revise los campos necesarios y vuelva a intentar.";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConDevolucionDeBobinaDeIngenieroDeOperacionesDePP2(LinearLayout pLl)
        {
            if (ParametrosDeFechaParaActualizarSonVálidos())
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioInventario.MethodName = "Requisicion/ActualizarDevolucionDeRequisicionDeIngenieroDeOperacionesDePP2";
                    _servicioInventario.Params.Clear();
                    _servicioInventario.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text);
                    _servicioInventario.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioInventario.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioInventario.Params.Add("pNombreDeSupervisor", ((TextView)((Spinner)FindViewById(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioInventario.Params.Add("pUbicacion", ((TextView)((Spinner)pLl.GetChildAt(0)).GetChildAt(0)).Text + "-" +
                                                                 ((TextView)((Spinner)pLl.GetChildAt(1)).GetChildAt(0)).Text + "-" +
                                                                 ((TextView)((Spinner)pLl.GetChildAt(2)).GetChildAt(0)).Text);
                    _servicioInventario.Params.Add("pCodigoDeTipoDeCartonBobina", ((TextView)((Spinner)pLl.GetChildAt(3)).GetChildAt(0)).Text);
                    _servicioInventario.Params.Add("pCantidad", ((EditText)pLl.GetChildAt(4)).Text);
                    _servicioInventario.Params.Add("pNumeroDeLote", ((EditText)pLl.GetChildAt(5)).Text);
                    _servicioInventario.Params.Add("pId", ((EditText)pLl.GetChildAt(6)).Text);
                    _servicioInventario.Params.Add("pUsuario", "usuarioPP2");
                    _servicioInventario.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Revise los campos necesarios y vuelva a intentar.";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConDevolucionDeCartonDeIngenieroDeOperacinesDePP2(EditText pEditText, View.KeyEventArgs pE, LinearLayout pLl)
        {
            if (pE.KeyCode == Keycode.Enter && pE.Event.Action == KeyEventActions.Up)
            {
                if (
                    ((Spinner)pLl.GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)pLl.GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)pLl.GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)pLl.GetChildAt(3)).SelectedItemPosition > 0 && ((EditText)pLl.GetChildAt(4)).Text != "" && ((EditText)pLl.GetChildAt(5)).Text != "")
                    ActualizarBaseDeDatosConDevolucionDeCartonDeIngenieroDeOperacionesDePP2(pLl);
                pE.Handled = true;
            }
            else if (pE.KeyCode == Keycode.Del && pE.Event.Action == KeyEventActions.Up && pEditText.Text.Length > 0)
            {
                pEditText.Text = pEditText.Text.Substring(0, pEditText.Text.Length - 1);
                pEditText.SetSelection(pEditText.Text.Length);
                pE.Handled = true;
            }
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConDevolucionDeBobinaDeIngenieroDeOperacinesDePP2(EditText pEditText, View.KeyEventArgs pE, LinearLayout pLl)
        {
            if (pE.KeyCode == Keycode.Enter && pE.Event.Action == KeyEventActions.Up)
            {
                if (
                    ((Spinner)pLl.GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)pLl.GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)pLl.GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)pLl.GetChildAt(3)).SelectedItemPosition > 0 && ((EditText)pLl.GetChildAt(4)).Text != "" && ((EditText)pLl.GetChildAt(5)).Text != "")
                    ActualizarBaseDeDatosConDevolucionDeBobinaDeIngenieroDeOperacionesDePP2(pLl);
                pE.Handled = true;
            }
            else if (pE.KeyCode == Keycode.Del && pE.Event.Action == KeyEventActions.Up && pEditText.Text.Length > 0)
            {
                pEditText.Text = pEditText.Text.Substring(0, pEditText.Text.Length - 1);
                pEditText.SetSelection(pEditText.Text.Length);
                pE.Handled = true;
            }
        }

        private void AgregarLineaDeDevolucionDeCarton(string pUbicacion, string pCodigoDeCarton, string pCantidad, string pNumeroDeLote, string pId)
        {
            TableRow _tr = new TableRow(this);
            LinearLayout _ll = new LinearLayout(this);

            Spinner drpUbicaciones = new Spinner(this);
            drpUbicaciones.SetMinimumWidth(100);
            drpUbicaciones.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<String> _ubicaciones = new List<string>();
            List<String> _pasillos = new List<string>() { "..." };
            List<String> _niveles = new List<string>() { "...", "N1", "N2" };
            List<String> _estibas = new List<string>() { "...", "E01", "E02", "E03", "E04", "E05", "E06", "E07" };

            for (int _ubicacion = 0; _ubicacion < ((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).Count; _ubicacion++)
            {
                _ubicaciones.Add(((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_ubicacion).ToString());
                if (_ubicacion == 0)
                    continue;
                if (!_pasillos.Contains(((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_ubicacion).ToString().Substring(0, 6)))
                    _pasillos.Add(((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_ubicacion).ToString().Substring(0, 6));
            }
            //ArrayAdapter<String> dataAdapter3 = new ArrayAdapter<string>(this,
            //        Android.Resource.Layout.SimpleSpinnerItem, _ubicaciones);
            ArrayAdapter<String> dataAdapter3 = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _pasillos);
            dataAdapter3.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpUbicaciones.Adapter = (dataAdapter3);
            int _indiceParaSeleccionar1 = 0;
            for (int _item = 1; _item < drpUbicaciones.Count && pUbicacion != ""; _item++)
            {
                if (drpUbicaciones.GetItemAtPosition(_item).ToString().CompareTo(pUbicacion.Substring(0, 6)) == 0)
                {
                    _indiceParaSeleccionar1 = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionar1 == 0 && !string.IsNullOrEmpty(pUbicacion))
                return;
            drpUbicaciones.SetSelection(_indiceParaSeleccionar1);
            Spinner drpNiveles = new Spinner(this);
            drpNiveles.SetMinimumWidth(50);
            drpNiveles.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            ArrayAdapter<String> dataAdapterNiveles = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _niveles);
            dataAdapterNiveles.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpNiveles.Adapter = (dataAdapterNiveles);
            int _indiceParaSeleccionarNivel = 0;
            for (int _item = 1; _item < drpNiveles.Count && pUbicacion != ""; _item++)
            {
                if (drpNiveles.GetItemAtPosition(_item).ToString().CompareTo(pUbicacion.Substring(6, 2)) == 0)
                {
                    _indiceParaSeleccionarNivel = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionarNivel == 0 && !string.IsNullOrEmpty(pUbicacion))
                return;
            drpNiveles.SetSelection(_indiceParaSeleccionarNivel);
            Spinner drpEstibas = new Spinner(this);
            drpEstibas.SetMinimumWidth(50);
            drpEstibas.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            ArrayAdapter<String> dataAdapterEstibas = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _estibas);
            dataAdapterEstibas.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpEstibas.Adapter = (dataAdapterEstibas);
            int _indiceParaSeleccionarEstiba = 0;
            for (int _item = 1; _item < drpEstibas.Count && pUbicacion != ""; _item++)
            {
                if (drpEstibas.GetItemAtPosition(_item).ToString().CompareTo(pUbicacion.Substring(8, 3)) == 0)
                {
                    _indiceParaSeleccionarEstiba = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionarEstiba == 0 && !string.IsNullOrEmpty(pUbicacion))
                return;
            drpEstibas.SetSelection(_indiceParaSeleccionarEstiba);
            Spinner drpTiposDeCarton = new Spinner(this);
            drpTiposDeCarton.SetMinimumWidth(300);
            drpTiposDeCarton.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<String> _tiposDeCarton = new List<string>();
            for (int _tipoDeCarton = 0; _tipoDeCarton < ((Spinner)FindViewById(Resource.Id.drpTiposDeCartonDeIngenieroDeOperacionesDePP2)).Count; _tipoDeCarton++)
            {
                _tiposDeCarton.Add(((Spinner)FindViewById(Resource.Id.drpTiposDeCartonDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_tipoDeCarton).ToString());
            }
            ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _tiposDeCarton);
            dataAdapter2.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpTiposDeCarton.Adapter = (dataAdapter2);
            int _indiceParaSeleccionar = 0;
            for (int _item = 1; _item < drpTiposDeCarton.Count; _item++)
            {
                if (drpTiposDeCarton.GetItemAtPosition(_item).ToString().CompareTo(pCodigoDeCarton) == 0)
                {
                    _indiceParaSeleccionar = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionar == 0 && !string.IsNullOrEmpty(pCodigoDeCarton))
                return;
            drpTiposDeCarton.SetSelection(_indiceParaSeleccionar);
            EditText txtCantidad = new EditText(this);
            txtCantidad.SetWidth(200);
            txtCantidad.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtCantidad.Text = pCantidad;
            txtCantidad.InputType = Android.Text.InputTypes.NumberFlagDecimal;
            txtCantidad.SetTextColor(Color.Black);
            EditText txtNumeroDeLote = new EditText(this);
            txtNumeroDeLote.SetWidth(200);
            txtNumeroDeLote.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtNumeroDeLote.Text = pNumeroDeLote;
            txtNumeroDeLote.SetTextColor(Color.Black);
            EditText txtId = new EditText(this)
            {
                Visibility = ViewStates.Gone,
                Text = pId
            };
            txtId.SetBackgroundResource(Resource.Drawable.cell_shape);
            CheckBox chkEditado = new CheckBox(this)
            {
                Visibility = ViewStates.Gone,
                Checked = false
            };
            ImageButton btnEliminarCarton = new ImageButton(this);
            btnEliminarCarton.SetBackgroundResource(Resource.Drawable.boton_eliminar_en_tabla);
            btnEliminarCarton.SetImageResource(Resource.Drawable.boton_eliminar_pequenio);
            btnEliminarCarton.Click += delegate (object sender, EventArgs e)
            {
                BorrarRegistroDeCartonDeIngenieroDeOperacionesDePP2(pId);
                AccionParaElBotonConsultar();
            };
            EditText txtUbicacionOriginal = new EditText(this);
            txtUbicacionOriginal.SetWidth(200);
            txtUbicacionOriginal.Text = pUbicacion != "" ? string.Format("{0}{1}{2}", pUbicacion.Substring(0, 6), pUbicacion.Substring(6, 2), pUbicacion.Substring(8, 3)) : "";
            txtUbicacionOriginal.Visibility = ViewStates.Gone;
            EditText txtArticuloOriginal = new EditText(this);
            txtArticuloOriginal.SetWidth(200);
            txtArticuloOriginal.Text = pCodigoDeCarton;
            txtArticuloOriginal.Visibility = ViewStates.Gone;

            //// agrega los manejadores para actualizar la base de datos
            drpUbicaciones.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConDevolucionDeCartonDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            drpNiveles.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConDevolucionDeCartonDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            drpEstibas.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    //((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConDevolucionDeCartonDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            drpTiposDeCarton.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    //((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConDevolucionDeCartonDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            txtCantidad.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConDevolucionDeCartonDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtCantidad.Parent)); };
            txtNumeroDeLote.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConDevolucionDeCartonDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtCantidad.Parent)); };

            _ll.AddView(drpUbicaciones);
            _ll.AddView(drpNiveles);
            _ll.AddView(drpEstibas);
            _ll.AddView(drpTiposDeCarton);
            _ll.AddView(txtCantidad);
            _ll.AddView(txtNumeroDeLote);
            _ll.AddView(txtId);
            _ll.AddView(chkEditado);
            _ll.AddView(btnEliminarCarton);
            _ll.AddView(txtUbicacionOriginal);
            _ll.AddView(txtArticuloOriginal);

            _tr.AddView(_ll);

            ((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeCartonesDeIngenieroDeOperacionesDePP2)).AddView(
                    _tr,
                    ((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeCartonesDeIngenieroDeOperacionesDePP2)).ChildCount);

            ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "";
        }

        private void AgregarLineaDeDevolucionDeBobina(string pUbicacion, string pCodigoDeBobina, string pCantidad, string pNumeroDeLote, string pId)
        {
            TableRow _tr = new TableRow(this);
            LinearLayout _ll = new LinearLayout(this);

            Spinner drpUbicaciones = new Spinner(this);
            drpUbicaciones.SetMinimumWidth(100);
            drpUbicaciones.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<String> _ubicaciones = new List<string>();
            List<String> _pasillos = new List<string>() { "..." };
            List<String> _niveles = new List<string>() { "...", "N1", "N2" };
            List<String> _estibas = new List<string>() { "...", "E01", "E02", "E03", "E04", "E05", "E06", "E07" };

            for (int _ubicacion = 0; _ubicacion < ((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).Count; _ubicacion++)
            {
                _ubicaciones.Add(((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_ubicacion).ToString());
                if (_ubicacion == 0)
                    continue;
                if (!_pasillos.Contains(((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_ubicacion).ToString().Substring(0, 6)))
                    _pasillos.Add(((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_ubicacion).ToString().Substring(0, 6));
            }
            ArrayAdapter<String> dataAdapter3 = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _pasillos);
            dataAdapter3.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpUbicaciones.Adapter = (dataAdapter3);
            int _indiceParaSeleccionar1 = 0;
            for (int _item = 1; _item < drpUbicaciones.Count && pUbicacion != ""; _item++)
            {
                if (drpUbicaciones.GetItemAtPosition(_item).ToString().CompareTo(pUbicacion.Substring(0, 6)) == 0)
                {
                    _indiceParaSeleccionar1 = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionar1 == 0 && !string.IsNullOrEmpty(pUbicacion))
                return;
            drpUbicaciones.SetSelection(_indiceParaSeleccionar1);
            Spinner drpNiveles = new Spinner(this);
            drpNiveles.SetMinimumWidth(50);
            drpNiveles.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            ArrayAdapter<String> dataAdapterNiveles = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _niveles);
            dataAdapterNiveles.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpNiveles.Adapter = (dataAdapterNiveles);
            int _indiceParaSeleccionarNivel = 0;
            for (int _item = 1; _item < drpNiveles.Count && pUbicacion != ""; _item++)
            {
                if (drpNiveles.GetItemAtPosition(_item).ToString().CompareTo(pUbicacion.Substring(6, 2)) == 0)
                {
                    _indiceParaSeleccionarNivel = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionarNivel == 0 && !string.IsNullOrEmpty(pUbicacion))
                return;
            drpNiveles.SetSelection(_indiceParaSeleccionarNivel);
            Spinner drpEstibas = new Spinner(this);
            drpEstibas.SetMinimumWidth(50);
            drpEstibas.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            ArrayAdapter<String> dataAdapterEstibas = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _estibas);
            dataAdapterEstibas.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpEstibas.Adapter = (dataAdapterEstibas);
            int _indiceParaSeleccionarEstiba = 0;
            for (int _item = 1; _item < drpEstibas.Count && pUbicacion != ""; _item++)
            {
                if (drpEstibas.GetItemAtPosition(_item).ToString().CompareTo(pUbicacion.Substring(8, 3)) == 0)
                {
                    _indiceParaSeleccionarEstiba = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionarEstiba == 0 && !string.IsNullOrEmpty(pUbicacion))
                return;
            drpEstibas.SetSelection(_indiceParaSeleccionarEstiba);
            Spinner drpTiposDeBobina = new Spinner(this);
            drpTiposDeBobina.SetMinimumWidth(300);
            drpTiposDeBobina.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<String> _tiposDeBobina = new List<string>();
            for (int _tipoDeBobina = 0; _tipoDeBobina < ((Spinner)FindViewById(Resource.Id.drpTiposDeBobinaDeIngenieroDeOperacionesDePP2)).Count; _tipoDeBobina++)
            {
                _tiposDeBobina.Add(((Spinner)FindViewById(Resource.Id.drpTiposDeBobinaDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_tipoDeBobina).ToString());
            }
            ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _tiposDeBobina);
            dataAdapter2.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpTiposDeBobina.Adapter = (dataAdapter2);
            int _indiceParaSeleccionar = 0;
            for (int _item = 1; _item < drpTiposDeBobina.Count; _item++)
            {
                if (drpTiposDeBobina.GetItemAtPosition(_item).ToString().CompareTo(pCodigoDeBobina) == 0)
                {
                    _indiceParaSeleccionar = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionar == 0 && !string.IsNullOrEmpty(pCodigoDeBobina))
                return;
            drpTiposDeBobina.SetSelection(_indiceParaSeleccionar);
            EditText txtCantidad = new EditText(this);
            txtCantidad.SetWidth(200);
            txtCantidad.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtCantidad.Text = pCantidad;
            txtCantidad.InputType = Android.Text.InputTypes.NumberFlagDecimal;
            txtCantidad.SetTextColor(Color.Black);
            EditText txtNumeroDeLote = new EditText(this);
            txtNumeroDeLote.SetWidth(200);
            txtNumeroDeLote.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtNumeroDeLote.Text = pNumeroDeLote;
            txtNumeroDeLote.SetTextColor(Color.Black);
            EditText txtId = new EditText(this)
            {
                Visibility = ViewStates.Gone,
                Text = pId
            };
            txtId.SetBackgroundResource(Resource.Drawable.cell_shape);
            CheckBox chkEditado = new CheckBox(this)
            {
                Visibility = ViewStates.Gone,
                Checked = false
            };
            ImageButton btnEliminarBobina = new ImageButton(this);
            btnEliminarBobina.SetBackgroundResource(Resource.Drawable.boton_eliminar_en_tabla);
            btnEliminarBobina.SetImageResource(Resource.Drawable.boton_eliminar_pequenio);
            btnEliminarBobina.Click += delegate (object sender, EventArgs e)
            {
                BorrarRegistroDeBobinaDeIngenieroDeOperacionesDePP2(pId);
                AccionParaElBotonConsultar();
            };
            EditText txtUbicacionOriginal = new EditText(this);
            txtUbicacionOriginal.SetWidth(200);
            txtUbicacionOriginal.Text = pUbicacion != "" ? string.Format("{0}{1}{2}", pUbicacion.Substring(0, 6), pUbicacion.Substring(6, 2), pUbicacion.Substring(8, 3)) : "";
            txtUbicacionOriginal.Visibility = ViewStates.Gone;
            EditText txtArticuloOriginal = new EditText(this);
            txtArticuloOriginal.SetWidth(200);
            txtArticuloOriginal.Text = pCodigoDeBobina;
            txtArticuloOriginal.Visibility = ViewStates.Gone;

            //// agrega los manejadores para actualizar la base de datos
            drpUbicaciones.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConDevolucionDeBobinaDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            drpNiveles.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConDevolucionDeBobinaDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            drpEstibas.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConDevolucionDeBobinaDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            drpTiposDeBobina.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConDevolucionDeBobinaDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            txtCantidad.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConDevolucionDeBobinaDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtCantidad.Parent)); };
            txtNumeroDeLote.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConDevolucionDeBobinaDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtCantidad.Parent)); };

            _ll.AddView(drpUbicaciones);
            _ll.AddView(drpNiveles);
            _ll.AddView(drpEstibas);
            _ll.AddView(drpTiposDeBobina);
            _ll.AddView(txtCantidad);
            _ll.AddView(txtNumeroDeLote);
            _ll.AddView(txtId);
            _ll.AddView(chkEditado);
            _ll.AddView(btnEliminarBobina);
            _ll.AddView(txtUbicacionOriginal);
            _ll.AddView(txtArticuloOriginal);

            _tr.AddView(_ll);

            ((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeBobinasDeIngenieroDeOperacionesDePP2)).AddView(
                    _tr,
                    ((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeBobinasDeIngenieroDeOperacionesDePP2)).ChildCount);

            ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "";
        }

        private void BorrarRegistroDeDevolucionDeCartonDeIngenieroDeOperacionesDePP2(string pId)
        {
            if (pId != "")
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioInventario.MethodName = "Requisicion/BorrarMovimientoDeRequisicionDeIngenieroDeOperacionesDePP2";
                    _servicioInventario.Params.Clear();
                    _servicioInventario.Params.Add("pId", pId);
                    _servicioInventario.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                for (int _linea = ((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeCartonesDeIngenieroDeOperacionesDePP2)).ChildCount - 1; _linea > 0; _linea--)
                {
                    if (((EditText)((LinearLayout)((TableRow)((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeCartonesDeIngenieroDeOperacionesDePP2)).GetChildAt(_linea)).GetChildAt(0)).GetChildAt(3)).Text == "")
                        ((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeCartonesDeIngenieroDeOperacionesDePP2)).RemoveViewAt(_linea);
                }
            }
        }

        private void BorrarRegistroDeDevolucionDeBobinaDeIngenieroDeOperacionesDePP2(string pId)
        {
            if (pId != "")
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioInventario.MethodName = "Requisicion/BorrarMovimientoDeRequisicionDeIngenieroDeOperacionesDePP2";
                    _servicioInventario.Params.Clear();
                    _servicioInventario.Params.Add("pId", pId);
                    _servicioInventario.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                for (int _linea = ((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeBobinasDeIngenieroDeOperacionesDePP2)).ChildCount - 1; _linea > 0; _linea--)
                {
                    if (((EditText)((LinearLayout)((TableRow)((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeBobinasDeIngenieroDeOperacionesDePP2)).GetChildAt(_linea)).GetChildAt(0)).GetChildAt(3)).Text == "")
                        ((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeBobinasDeIngenieroDeOperacionesDePP2)).RemoveViewAt(_linea);
                }
            }
        }
        #endregion

        private void CargarInventrario()
        {
            List<invPasillo> _pasillos = new List<invPasillo>
            {
                new invPasillo { CodigoDePasillo = "A02P54", Id = 54, IdAlmacen = 12, InicioX = 1, InicioY = 1, IzquierdaDerecha = false },
                new invPasillo { CodigoDePasillo = "A02P55", Id = 55, IdAlmacen = 12, InicioX = 1, InicioY = 20, IzquierdaDerecha = false },
            };

            foreach (invPasillo _pasillo in _pasillos)
            {
                for (int _nivel = 1; _nivel < 3; _nivel++)
                {
                    for (int _posicion = 1; _posicion < 10; _posicion++)
                    {
                        RelativeLayout _relEst = new RelativeLayout(this);
                        _relEst.Top = _pasillo.InicioY;
                        _relEst.Left = _pasillo.InicioX * (_posicion * 10);
                        _relEst.SetMinimumWidth(20);
                        _relEst.SetMinimumHeight(20);
                        _relEst.SetBackgroundColor(Color.Chocolate);
                        RelativeLayout.LayoutParams _params = new RelativeLayout.LayoutParams(1, 1);
                        _params.TopMargin = _pasillo.InicioY;
                        _params.LeftMargin = _pasillo.InicioX * (_posicion * 10);
                        _relEst.LayoutParameters = _params;

                        //FindViewById<RelativeLayout>(Resource.Id.relInventarioDeBobinasCartones).AddView(_relEst);
                    }
                }
            }

            //RelativeLayout _relEstiba = new RelativeLayout(this);
            //_relEstiba.Top = 1;
            //_relEstiba.Left = 1;
            //_relEstiba.SetMinimumWidth(9);
            //_relEstiba.SetMinimumHeight(9);
            //_relEstiba.SetBackgroundColor(Color.Pink);

            //RelativeLayout _relEstiba1 = new RelativeLayout(this);
            //_relEstiba1.Top = 50;
            //_relEstiba1.Left = 50;
            //_relEstiba1.SetMinimumWidth(9);
            //_relEstiba1.SetMinimumHeight(9);
            //_relEstiba1.SetBackgroundColor(Color.Blue);

            //FindViewById<RelativeLayout>(Resource.Id.relInventarioDeBobinasCartones).AddView(_relEstiba);
            //FindViewById<RelativeLayout>(Resource.Id.relInventarioDeBobinasCartones).AddView(_relEstiba1);

            //RelativeLayout x1 = FindViewById<RelativeLayout>(Resource.Id.relInventarioDeBobinasCartones2);
            //ViewGroup.LayoutParams x = new ViewGroup.LayoutParams(x1.Height, x1.Width);
            //RelativeLayout.LayoutParams _params = new RelativeLayout.LayoutParams(1, 1);
            //_params = (RelativeLayout.LayoutParams)x1.LayoutParameters;
            //_params.LeftMargin = 30;
        }

        private void AgregarListenerEnBotonValidarDatos()
        {
            FindViewById(Resource.Id.btnValidarDatosDePP2).Click += delegate (object sender, EventArgs e)
            {
                if (ParametrosDeFechaParaActualizarSonVálidos())
                {
                    if (!_ventanaDeProgreso.IsShowing)
                    {
                        _ventanaDeProgreso.SetMessage("Actualizando...");
                        _ventanaDeProgreso.SetCancelable(false);
                        _ventanaDeProgreso.Show();
                    }

                    Task.Factory.StartNew(() =>
                    {
                        _servicioProduccion.MethodName = "Produccion/ValidarDatosDeSupervisorDePP2";
                        _servicioProduccion.Params.Clear();
                        _servicioProduccion.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text);
                        _servicioProduccion.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                        _servicioProduccion.Params.Add("pUsuario", "usuarioPP2");
                        _servicioProduccion.Invoke(false);
                    }).ContinueWith(x =>
                    {
                        ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                        ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                        _ventanaDeProgreso.Cancel();
                    }, TaskScheduler.FromCurrentSynchronizationContext());
                }
                else
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Revise los campos necesarios y vuelva a intentar.";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
                }

                zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
            };
        }

        private void AgregarListenerEnBotonConsultar()
        {
            FindViewById(Resource.Id.btnConsultarIngenieroDeOperacionesDePP2).Click += delegate (object sender, EventArgs e)
            {
                AccionParaElBotonConsultar();
            };
        }

        private void ActualizarBaseDeDatosConProduccionDeIngenieroDeOperacionesDePP2(LinearLayout pLl)
        {
            if (ParametrosDeFechaParaActualizarSonVálidos())
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioTermoformado.MethodName = "Termoformado/ActualizarProduccionDeIngenieroDeOperacionesDePP2";
                    _servicioTermoformado.Params.Clear();
                    _servicioTermoformado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text);
                    _servicioTermoformado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioTermoformado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioTermoformado.Params.Add("pNombreDeSupervisor", ((TextView)((Spinner)FindViewById(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    //_servicioTermoformado.Params.Add("pNombreDeOperador", ((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioTermoformado.Params.Add("pCodigoDeProducto", ((TextView)((Spinner)pLl.GetChildAt(0)).GetChildAt(0)).Text);
                    _servicioTermoformado.Params.Add("pCantidadDeCajas", ((EditText)pLl.GetChildAt(1)).Text);
                    _servicioTermoformado.Params.Add("pUsuario", "usuarioPP2");
                    _servicioTermoformado.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    ((TextView)FindViewById(Resource.Id.txtProduccionTotalDeIngenieroDeOperacionesDePP2)).Text = string.Format("{0:n0}", SumarTotalDeCajasDeProduccion());

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Revise los campos necesarios y vuelva a intentar.";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConAusenciaDeIngenieroDeOperacionesDePP2(LinearLayout pLl)
        {
            if (ParametrosDeFechaParaActualizarSonVálidos())
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    try
                    {
                        _servicioTermoformado.MethodName = "Termoformado/ActualizarAusenciaDeIngenieroDeOperacionesDePP2";
                        _servicioTermoformado.Params.Clear();
                        _servicioTermoformado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text);
                        _servicioTermoformado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                        _servicioTermoformado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                        _servicioTermoformado.Params.Add("pNombreDeSupervisor", ((TextView)((Spinner)FindViewById(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                        //_servicioTermoformado.Params.Add("pNombreDeOperador", ((TextView)((Spinner)FindViewById(Resource.Id.drpOperadorDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                        _servicioTermoformado.Params.Add("pNombreDeEmpleado", ((TextView)((Spinner)pLl.GetChildAt(0)).GetChildAt(0)).Text);
                        _servicioTermoformado.Params.Add("pTipoDeAusencia", ((TextView)((Spinner)pLl.GetChildAt(1)).GetChildAt(0)).Text);
                        _servicioTermoformado.Params.Add("pId", ((TextView)pLl.GetChildAt(2)).Text);
                        _servicioTermoformado.Params.Add("pUsuario", "usuarioPP2");
                        _servicioTermoformado.Invoke(false);
                    }
                    catch (Exception ex)
                    {
                        _exepcion = ex.Message;
                    }
                }).ContinueWith(x =>
                {
                    if (!string.IsNullOrEmpty(_exepcion))
                    {
                        ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Hubo un error en la actualización. Notifique al Analista de Sistemas";
                        ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
                    }
                    else
                    {
                        ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                        ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);
                    }

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Revise los campos necesarios y vuelva a intentar.";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConMateriaPrimaDeIngenieroDeOperacionesDePP2(LinearLayout pLl)
        {
            if (ParametrosDeFechaParaActualizarSonVálidos())
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioTermoformado.MethodName = "Termoformado/ActualizarMateriaPrimaDeIngenieroDeOperacionesDePP2";
                    _servicioTermoformado.Params.Clear();
                    _servicioTermoformado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text);
                    _servicioTermoformado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioTermoformado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioTermoformado.Params.Add("pNombreDeSupervisor", ((TextView)((Spinner)FindViewById(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioTermoformado.Params.Add("pCodigoDeTipoDeMateriaPrima", ((TextView)((Spinner)pLl.GetChildAt(0)).GetChildAt(0)).Text);
                    _servicioTermoformado.Params.Add("pNumeroDeEstibas", ((EditText)pLl.GetChildAt(1)).Text);
                    _servicioTermoformado.Params.Add("pCubigBag", ((EditText)pLl.GetChildAt(2)).Text);
                    _servicioTermoformado.Params.Add("pSacos", ((EditText)pLl.GetChildAt(3)).Text);
                    _servicioTermoformado.Params.Add("pCantidad", ((EditText)pLl.GetChildAt(4)).Text);
                    _servicioTermoformado.Params.Add("pLoteDeMateriaPrima", ((EditText)pLl.GetChildAt(5)).Text);
                    _servicioTermoformado.Params.Add("pId", ((EditText)pLl.GetChildAt(6)).Text);
                    _servicioTermoformado.Params.Add("pUsuario", "usuarioPP2");
                    _servicioTermoformado.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Revise los campos necesarios y vuelva a intentar.";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConPesoPromedioDeIngenieroDeOperacionesDePP2(LinearLayout pLl)
        {
            if (ParametrosDeFechaParaActualizarSonVálidos())
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioTermoformado.MethodName = "Termoformado/ActualizarControlDePesoDeIngenieroDeOperacionesDePP2";
                    _servicioTermoformado.Params.Clear();
                    _servicioTermoformado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text);
                    _servicioTermoformado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioTermoformado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioTermoformado.Params.Add("pNombreDeSupervisor", ((TextView)((Spinner)FindViewById(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioTermoformado.Params.Add("pPesaje", ((EditText)pLl.GetChildAt(0)).Text);
                    _servicioTermoformado.Params.Add("pCodigoDeProducto", ((TextView)((Spinner)pLl.GetChildAt(1)).GetChildAt(0)).Text);
                    _servicioTermoformado.Params.Add("pHoraDeMuestra", ((EditText)pLl.GetChildAt(2)).Text);
                    _servicioTermoformado.Params.Add("pVasosPorEstuche", ((EditText)pLl.GetChildAt(3)).Text);
                    _servicioTermoformado.Params.Add("pPesoDeEstuche", ((EditText)pLl.GetChildAt(4)).Text);
                    _servicioTermoformado.Params.Add("pPesoDeCaja", ((EditText)pLl.GetChildAt(5)).Text);
                    _servicioTermoformado.Params.Add("pId", ((EditText)pLl.GetChildAt(6)).Text);
                    _servicioTermoformado.Params.Add("pUsuario", "usuarioPP2");
                    _servicioTermoformado.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Revise los campos necesarios y vuelva a intentar.";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConCartonDeIngenieroDeOperacionesDePP2(LinearLayout pLl)
        {
            if (ParametrosDeFechaParaActualizarSonVálidos())
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioInventario.MethodName = "Requisicion/ActualizarMovimientoDeRequisicionDeIngenieroDeOperacionesDePP2";
                    _servicioInventario.Params.Clear();
                    _servicioInventario.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text);
                    _servicioInventario.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioInventario.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioInventario.Params.Add("pNombreDeSupervisor", ((TextView)((Spinner)FindViewById(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioInventario.Params.Add("pUbicacion", ((TextView)((Spinner)pLl.GetChildAt(0)).GetChildAt(0)).Text + "-" +
                                                                 ((TextView)((Spinner)pLl.GetChildAt(1)).GetChildAt(0)).Text + "-" +
                                                                 ((TextView)((Spinner)pLl.GetChildAt(2)).GetChildAt(0)).Text);
                    _servicioInventario.Params.Add("pCodigoDeTipoDeCartonBobina", ((TextView)((Spinner)pLl.GetChildAt(3)).GetChildAt(0)).Text);
                    _servicioInventario.Params.Add("pCantidad", ((EditText)pLl.GetChildAt(4)).Text);
                    _servicioInventario.Params.Add("pNumeroDeLote", ((EditText)pLl.GetChildAt(5)).Text);
                    _servicioInventario.Params.Add("pId", ((EditText)pLl.GetChildAt(6)).Text);
                    _servicioInventario.Params.Add("pUsuario", "usuarioPP2");
                    _servicioInventario.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Revise los campos necesarios y vuelva a intentar.";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }
        
        private void ActualizarBaseDeDatosConBobinaDeIngenieroDeOperacionesDePP2(LinearLayout pLl)
        {
            if (ParametrosDeFechaParaActualizarSonVálidos())
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioInventario.MethodName = "Requisicion/ActualizarMovimientoDeRequisicionDeIngenieroDeOperacionesDePP2";
                    _servicioInventario.Params.Clear();
                    _servicioInventario.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text);
                    _servicioInventario.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioInventario.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioInventario.Params.Add("pNombreDeSupervisor", ((TextView)((Spinner)FindViewById(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioInventario.Params.Add("pUbicacion", ((TextView)((Spinner)pLl.GetChildAt(0)).GetChildAt(0)).Text + "-" +
                                                                 ((TextView)((Spinner)pLl.GetChildAt(1)).GetChildAt(0)).Text + "-" +
                                                                 ((TextView)((Spinner)pLl.GetChildAt(2)).GetChildAt(0)).Text);
                    _servicioInventario.Params.Add("pCodigoDeTipoDeCartonBobina", ((TextView)((Spinner)pLl.GetChildAt(3)).GetChildAt(0)).Text);
                    _servicioInventario.Params.Add("pCantidad", ((EditText)pLl.GetChildAt(4)).Text);
                    _servicioInventario.Params.Add("pNumeroDeLote", ((EditText)pLl.GetChildAt(5)).Text);
                    _servicioInventario.Params.Add("pId", ((EditText)pLl.GetChildAt(6)).Text);
                    _servicioInventario.Params.Add("pUsuario", "usuarioPP2");
                    _servicioInventario.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Revise los campos necesarios y vuelva a intentar.";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void ActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2()
        {
            if (ParametrosDeFechaParaActualizarSonVálidos())
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioTermoformado.MethodName = "Termoformado/ActualizarDesperdicioDeIngenieroDePP2";
                    _servicioTermoformado.Params.Clear();
                    _servicioTermoformado.Params.Add("pFecha", ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text);
                    _servicioTermoformado.Params.Add("pCodigoDeTurno", ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioTermoformado.Params.Add("pCodigoDeMaquina", ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioTermoformado.Params.Add("pNombreDeSupervisor", ((TextView)((Spinner)FindViewById(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2)).SelectedView).Text);
                    _servicioTermoformado.Params.Add("pDesperdicioKgDeMateriaPrimaLamina", FindViewById<TextView>(Resource.Id.txtLaminaParaMolerDeIngenieroDeOperacionesDePP2).Text);
                    _servicioTermoformado.Params.Add("pDesperdicioKgDeMateriaPrimaVasos", FindViewById<TextView>(Resource.Id.txtVasosParaMolerDeIngenieroDeOperacionesDePP2).Text);
                    _servicioTermoformado.Params.Add("pDesperdicioKgDeMateriaPrimaTorta", FindViewById<TextView>(Resource.Id.txtTortaDeIngenieroDeOperacionesDePP2).Text);
                    _servicioTermoformado.Params.Add("pDesperdicioKgDeEmpaqueBobina", FindViewById<TextView>(Resource.Id.txtBobinasDeResiduoDeIngenieroDeOperacionesDePP2).Text);
                    _servicioTermoformado.Params.Add("pDesperdicioKgDeEmpaqueMalo", FindViewById<TextView>(Resource.Id.txtEmpaquesMalosDeIngenieroDeOperacionesDePP2).Text);
                    _servicioTermoformado.Params.Add("pDesperdicioCartonesManejoInterno", FindViewById<TextView>(Resource.Id.txtManejoInternoDeIngenieroDeOperacionesDePP2).Text);
                    _servicioTermoformado.Params.Add("pInsumosNoConformeCartonesDespegado", FindViewById<TextView>(Resource.Id.txtCartonesDespegadosDeIngenieroDeOperacionesDePP2).Text);
                    _servicioTermoformado.Params.Add("pInsumosNoConformeCartonesDecolorado", FindViewById<TextView>(Resource.Id.txtCartonesDecoloradosDeIngenieroDeOperacionesDePP2).Text);
                    _servicioTermoformado.Params.Add("pInsumosNoConformeCartonesNumeroDeLote", FindViewById<TextView>(Resource.Id.txtNumeroDeLoteDeCartonesNoConformesDeIngenieroDeOperacionesDePP2).Text);
                    _servicioTermoformado.Params.Add("pInsumosNoConformeBobinaCantidad", FindViewById<TextView>(Resource.Id.txtCantidadDeBobinasDeIngenieroDeOperacionesDePP2).Text);
                    _servicioTermoformado.Params.Add("pInsumosNoConformeBobinaPeso", FindViewById<TextView>(Resource.Id.txtPesoKGDeIngenieroDeOperacionesDePP2).Text);
                    _servicioTermoformado.Params.Add("pInsumosNoConformeBobinaNumeroDeLote", FindViewById<TextView>(Resource.Id.txtNumeroDeLoteDeBobinasParaEmpaqueDeIngenieroDeOperacionesDePP2).Text);
                    _servicioTermoformado.Params.Add("pInsumosNoConformeBobinaOtraBobina", FindViewById<CheckBox>(Resource.Id.chkOtraBobinaFuncionoDeIngenieroDeOperacionesDePP2).Checked ? "1" : "0");
                    _servicioTermoformado.Params.Add("pUsuario", "usuarioPP2");
                    
                    _servicioTermoformado.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Revise los campos necesarios y vuelva a intentar.";
                ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Orange);
            }

            zupla.SIP.Transversal.Utilidades.EsconderTeclado(this);
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConProduccionDeIngenieroDeOperacinesDePP2(EditText pEditText, View.KeyEventArgs pE, LinearLayout pLl)
        {
            if (pE.KeyCode == Keycode.Enter && pE.Event.Action == KeyEventActions.Up)
            {
                if(((Spinner)pLl.GetChildAt(0)).SelectedItemPosition > 0 && pEditText.Text != "")
                    ActualizarBaseDeDatosConProduccionDeIngenieroDeOperacionesDePP2(pLl);
                pE.Handled = true;
            }
            else if (pE.KeyCode == Keycode.Del && pE.Event.Action == KeyEventActions.Up && pEditText.Text.Length > 0)
            {
                pEditText.Text = pEditText.Text.Substring(0, pEditText.Text.Length - 1);
                pEditText.SetSelection(pEditText.Text.Length);
                pE.Handled = true;
            }

            ((TextView)FindViewById(Resource.Id.txtProduccionTotalDeIngenieroDeOperacionesDePP2)).Text = string.Format("{0:n0}", SumarTotalDeCajasDeProduccion());
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConMateriaPrimaDeIngenieroDeOperacinesDePP2(EditText pEditText, View.KeyEventArgs pE, LinearLayout pLl)
        {
            if (pE.KeyCode == Keycode.Enter && pE.Event.Action == KeyEventActions.Up)
            {
                if (((Spinner)pLl.GetChildAt(0)).SelectedItemPosition > 0 && ((EditText)pLl.GetChildAt(4)).Text != "" && ((EditText)pLl.GetChildAt(5)).Text != "")
                    ActualizarBaseDeDatosConMateriaPrimaDeIngenieroDeOperacionesDePP2(pLl);
                pE.Handled = true;
            }
            else if (pE.KeyCode == Keycode.Del && pE.Event.Action == KeyEventActions.Up && pEditText.Text.Length > 0)
            {
                pEditText.Text = pEditText.Text.Substring(0, pEditText.Text.Length - 1);
                pEditText.SetSelection(pEditText.Text.Length);
                pE.Handled = true;
            }
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConPesoPromedioDeIngenieroDeOperacinesDePP2(EditText pEditText, View.KeyEventArgs pE, LinearLayout pLl)
        {
            if (pE.KeyCode == Keycode.Enter && pE.Event.Action == KeyEventActions.Up)
            {
                if (((Spinner)pLl.GetChildAt(1)).SelectedItemPosition > 0 && ((EditText)pLl.GetChildAt(2)).Text != "" && ((EditText)pLl.GetChildAt(3)).Text != "" && ((EditText)pLl.GetChildAt(4)).Text != "" && ((EditText)pLl.GetChildAt(5)).Text != "")
                    ActualizarBaseDeDatosConPesoPromedioDeIngenieroDeOperacionesDePP2(pLl);
                pE.Handled = true;
            }
            else if (pE.KeyCode == Keycode.Del && pE.Event.Action == KeyEventActions.Up && pEditText.Text.Length > 0)
            {
                pEditText.Text = pEditText.Text.Substring(0, pEditText.Text.Length - 1);
                pEditText.SetSelection(pEditText.Text.Length);
                pE.Handled = true;
            }
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConCartonDeIngenieroDeOperacinesDePP2(EditText pEditText, View.KeyEventArgs pE, LinearLayout pLl)
        {
            if (pE.KeyCode == Keycode.Enter && pE.Event.Action == KeyEventActions.Up)
            {
                if (
                    ((Spinner)pLl.GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)pLl.GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)pLl.GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)pLl.GetChildAt(3)).SelectedItemPosition > 0 && ((EditText)pLl.GetChildAt(4)).Text != "" && ((EditText)pLl.GetChildAt(5)).Text != "")
                    ActualizarBaseDeDatosConCartonDeIngenieroDeOperacionesDePP2(pLl);
                pE.Handled = true;
            }
            else if (pE.KeyCode == Keycode.Del && pE.Event.Action == KeyEventActions.Up && pEditText.Text.Length > 0)
            {
                pEditText.Text = pEditText.Text.Substring(0, pEditText.Text.Length - 1);
                pEditText.SetSelection(pEditText.Text.Length);
                pE.Handled = true;
            }
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConBobinaDeIngenieroDeOperacinesDePP2(EditText pEditText, View.KeyEventArgs pE, LinearLayout pLl)
        {
            if (pE.KeyCode == Keycode.Enter && pE.Event.Action == KeyEventActions.Up)
            {
                if (
                    ((Spinner)pLl.GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)pLl.GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)pLl.GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)pLl.GetChildAt(3)).SelectedItemPosition > 0 && ((EditText)pLl.GetChildAt(4)).Text != "" && ((EditText)pLl.GetChildAt(5)).Text != "")
                    ActualizarBaseDeDatosConBobinaDeIngenieroDeOperacionesDePP2(pLl);
                pE.Handled = true;
            }
            else if (pE.KeyCode == Keycode.Del && pE.Event.Action == KeyEventActions.Up && pEditText.Text.Length > 0)
            {
                pEditText.Text = pEditText.Text.Substring(0, pEditText.Text.Length - 1);
                pEditText.SetSelection(pEditText.Text.Length);
                pE.Handled = true;
            }
        }

        private void EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(EditText pEditText, View.KeyEventArgs pE)
        {
            if (pE.KeyCode == Keycode.Enter && pE.Event.Action == KeyEventActions.Up)
            {
                ActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2();
                pE.Handled = true;
            }
            else if (pE.KeyCode == Keycode.Del && pE.Event.Action == KeyEventActions.Up && pEditText.Text.Length > 0)
            {
                pEditText.Text = pEditText.Text.Substring(0, pEditText.Text.Length - 1);
                pEditText.SetSelection(pEditText.Text.Length);
                pE.Handled = true;
            }
            else
                pE.Handled = false;
        }

        private void AgregarLineaDeProduccion(string pCodigoDeProducto, string pCantidadDeCajas, string pId)
        {
            TableRow _tr = new TableRow(this);
            LinearLayout _ll = new LinearLayout(this);

            Spinner drpProductos = new Spinner(this);
            drpProductos.SetMinimumWidth(250);
            drpProductos.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<string> _productos = new List<string>();
            for (int _producto = 0; _producto < ((Spinner)FindViewById(Resource.Id.drpProductosDeIngenieroDeOperacionesDePP2)).Count; _producto++)
            {
                _productos.Add(((Spinner)FindViewById(Resource.Id.drpProductosDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_producto).ToString());
            }
            ArrayAdapter<string> dataAdapter2 = new ArrayAdapter<string>(this,
                    //Android.Resource.Layout.simple_spinner_item, _productos);
                    Android.Resource.Layout.SimpleSpinnerItem, _productos);
            dataAdapter2.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpProductos.Adapter = dataAdapter2;
            int _indiceParaSeleccionarProducto = 0;
            for (int _item = 1; _item < drpProductos.Count; _item++)
            {
                if (drpProductos.GetItemAtPosition(_item).ToString().CompareTo(pCodigoDeProducto) == 0)
                {
                    _indiceParaSeleccionarProducto = _item;
                    break;
                }
            }
            drpProductos.SetSelection(_indiceParaSeleccionarProducto);
            EditText txtCantidadDeCajas = new EditText(this);
            txtCantidadDeCajas.SetWidth(250);
            txtCantidadDeCajas.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtCantidadDeCajas.InputType = Android.Text.InputTypes.ClassNumber;
            txtCantidadDeCajas.Text = pCantidadDeCajas;
            txtCantidadDeCajas.SetTextColor(Color.Black);
            EditText txtId = new EditText(this)
            {
                Visibility = ViewStates.Gone,
                Text = pId
            };
            txtId.SetBackgroundResource(Resource.Drawable.cell_shape);
            EditText txtProductoOriginal = new EditText(this)
            {
                Visibility = ViewStates.Gone,
                Text = pCodigoDeProducto
            };
            txtProductoOriginal.SetBackgroundResource(Resource.Drawable.cell_shape);
            ImageButton btnEliminarProduccion = new ImageButton(this);
            btnEliminarProduccion.SetBackgroundResource(Resource.Drawable.boton_eliminar_en_tabla);
            btnEliminarProduccion.SetImageResource(Resource.Drawable.boton_eliminar_pequenio);
            btnEliminarProduccion.Click += delegate (object sender, EventArgs e)
            {
                BorrarRegistroDeProduccionDeIngenieroDeOperacionesDePP2(pId);
                AccionParaElBotonConsultar();
            };

            //// agrega los manejadores para actualizar la base de datos
            drpProductos.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (e.Position > 0 && ((TextView)e.View).Text != ((EditText)((LinearLayout)e.Parent.Parent).GetChildAt(3)).Text &&
                ((EditText)((LinearLayout)e.Parent.Parent).GetChildAt(1)).Text != "")
                    ActualizarBaseDeDatosConProduccionDeIngenieroDeOperacionesDePP2((LinearLayout)e.Parent.Parent);
            };
            txtCantidadDeCajas.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConProduccionDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtCantidadDeCajas.Parent)); };

            _ll.AddView(drpProductos);
            _ll.AddView(txtCantidadDeCajas);
            _ll.AddView(txtId);
            _ll.AddView(txtProductoOriginal);
            _ll.AddView(btnEliminarProduccion);

            _tr.AddView(_ll);
            ((TableLayout)FindViewById(Resource.Id.tblProduccionDeIngenieroDeOperacionesDePP2)).AddView(
                    _tr,
                    ((TableLayout)FindViewById(Resource.Id.tblProduccionDeIngenieroDeOperacionesDePP2)).ChildCount);

            ((TextView)FindViewById(Resource.Id.txtProduccionTotalDeIngenieroDeOperacionesDePP2)).Text = string.Format("{0:n0}", SumarTotalDeCajasDeProduccion());

            ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "";
        }

        private void AgregarLineaDeAusencia(string pNombreDeEmpleado, string pTipoDeAusencia, string pId)
        {
            TableRow _trAusencias = new TableRow(this);
            LinearLayout _llAusencias = new LinearLayout(this);

            Spinner drpEmpleadoAusencia = new Spinner(this);
            drpEmpleadoAusencia.SetMinimumWidth(300);
            drpEmpleadoAusencia.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<string> _empleados = new List<string>();
            for (int _empleado = 0; _empleado < ((Spinner)FindViewById(Resource.Id.drpEmpleadosDeIngenieroDeOperacionesDePP2)).Count; _empleado++)
            {
                _empleados.Add(((Spinner)FindViewById(Resource.Id.drpEmpleadosDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_empleado).ToString());
            }
            ArrayAdapter<string> dataAdapter1 = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _empleados);
            dataAdapter1.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpEmpleadoAusencia.Adapter = dataAdapter1;
            int _indiceParaSeleccionar = 0;
            for (int _item = 1; _item < drpEmpleadoAusencia.Count; _item++)
            {

                if (drpEmpleadoAusencia.GetItemAtPosition(_item).ToString().CompareTo(pNombreDeEmpleado) == 0)
                {
                    _indiceParaSeleccionar = _item;
                    break;
                }
            }
            drpEmpleadoAusencia.SetSelection(_indiceParaSeleccionar);
            Spinner drpTipoDeAusencia = new Spinner(this);
            drpTipoDeAusencia.SetMinimumWidth(300);
            drpTipoDeAusencia.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<string> _tiposDeAusencia = new List<string>();
            for (int _tipoDeAusencia = 0; _tipoDeAusencia < ((Spinner)FindViewById(Resource.Id.drpTiposDeAusenciaDeIngenieroDeOperacionesDePP2)).Count; _tipoDeAusencia++)
            {
                _tiposDeAusencia.Add(((Spinner)FindViewById(Resource.Id.drpTiposDeAusenciaDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_tipoDeAusencia).ToString());
            }
            ArrayAdapter<string> dataAdapter2 = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _tiposDeAusencia);
            dataAdapter2.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpTipoDeAusencia.Adapter = dataAdapter2;
            _indiceParaSeleccionar = 0;
            for (int _item = 1; _item < drpTipoDeAusencia.Count; _item++)
            {

                if (drpTipoDeAusencia.GetItemAtPosition(_item).ToString().CompareTo(pTipoDeAusencia) == 0)
                {
                    _indiceParaSeleccionar = _item;
                    break;
                }
            }
            drpTipoDeAusencia.SetSelection(_indiceParaSeleccionar);
            EditText txtId = new EditText(this)
            {
                Visibility = ViewStates.Gone,
                Text = pId
            };
            txtId.SetBackgroundResource(Resource.Drawable.cell_shape);
            EditText txtEmpleadoOriginal = new EditText(this)
            {
                Visibility = ViewStates.Gone,
                Text = pNombreDeEmpleado
            };
            txtEmpleadoOriginal.SetBackgroundResource(Resource.Drawable.cell_shape);
            EditText txtTipoDeAusenciaOriginal = new EditText(this)
            {
                Visibility = ViewStates.Gone,
                Text = pTipoDeAusencia
            };
            txtTipoDeAusenciaOriginal.SetBackgroundResource(Resource.Drawable.cell_shape);
            ImageButton btnEliminarAusencia = new ImageButton(this);
            btnEliminarAusencia.SetBackgroundResource(Resource.Drawable.boton_eliminar_en_tabla);
            btnEliminarAusencia.SetImageResource(Resource.Drawable.boton_eliminar_pequenio);
            btnEliminarAusencia.Click += delegate (object sender, EventArgs e)
            {
                BorrarRegistroDeAusenciaDeIngenieroDeOperacionesDePP2(pId);
                AccionParaElBotonConsultar();
            };

            //// agrega los manejadores para actualizar la base de datos
            drpEmpleadoAusencia.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if ((((Spinner)((LinearLayout)e.Parent.Parent).GetChildAt(0)).SelectedItemPosition > 0 && ((Spinner)((LinearLayout)e.Parent.Parent).GetChildAt(1)).SelectedItemPosition > 0) &&
                (((TextView)((Spinner)((LinearLayout)e.Parent.Parent).GetChildAt(0)).GetChildAt(0)).Text != ((EditText)((LinearLayout)e.Parent.Parent).GetChildAt(3)).Text ||
                ((TextView)((Spinner)((LinearLayout)e.Parent.Parent).GetChildAt(1)).GetChildAt(0)).Text != ((EditText)((LinearLayout)e.Parent.Parent).GetChildAt(4)).Text))
                    ActualizarBaseDeDatosConAusenciaDeIngenieroDeOperacionesDePP2((LinearLayout)e.Parent.Parent);
            };
            drpTipoDeAusencia.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if ((((Spinner)((LinearLayout)e.Parent.Parent).GetChildAt(0)).SelectedItemPosition > 0 && ((Spinner)((LinearLayout)e.Parent.Parent).GetChildAt(1)).SelectedItemPosition > 0) &&
                (((TextView)((Spinner)((LinearLayout)e.Parent.Parent).GetChildAt(0)).GetChildAt(0)).Text != ((EditText)((LinearLayout)e.Parent.Parent).GetChildAt(3)).Text ||
                ((TextView)((Spinner)((LinearLayout)e.Parent.Parent).GetChildAt(1)).GetChildAt(0)).Text != ((EditText)((LinearLayout)e.Parent.Parent).GetChildAt(4)).Text))
                    ActualizarBaseDeDatosConAusenciaDeIngenieroDeOperacionesDePP2((LinearLayout)e.Parent.Parent);
            };

            _llAusencias.AddView(drpEmpleadoAusencia);
            _llAusencias.AddView(drpTipoDeAusencia);
            _llAusencias.AddView(txtId);
            _llAusencias.AddView(txtEmpleadoOriginal);
            _llAusencias.AddView(txtTipoDeAusenciaOriginal);
            _llAusencias.AddView(btnEliminarAusencia);

            _trAusencias.AddView(_llAusencias);
            ((TableLayout)FindViewById(Resource.Id.tblAusenciasIngenieroDeOperacionesDePP2)).AddView(
                    _trAusencias,
                    ((TableLayout)FindViewById(Resource.Id.tblAusenciasIngenieroDeOperacionesDePP2)).ChildCount);

            ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "";
        }

        private void AgregarLineaDeMateriaPrima(string pTipoDeMateriaPrima, string pNumeroDeEstibas, string pCubigbag,
            string pSacos, string pPeso, string pNumeroDeLote, string pId)
        {
            TableRow _tr = new TableRow(this);
            LinearLayout _ll = new LinearLayout(this);

            Spinner drpTipoDeMateriaPrima = new Spinner(this);
            drpTipoDeMateriaPrima.SetMinimumWidth(240);
            drpTipoDeMateriaPrima.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<string> _tiposDeMateriaPrima = new List<string>();
            for (int _tipoDeMateriaPrima = 0; _tipoDeMateriaPrima < ((Spinner)FindViewById(Resource.Id.drpTiposDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).Count; _tipoDeMateriaPrima++)
            {
                _tiposDeMateriaPrima.Add(((Spinner)FindViewById(Resource.Id.drpTiposDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_tipoDeMateriaPrima).ToString());
            }
            ArrayAdapter<string> dataAdapter2 = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _tiposDeMateriaPrima);
            dataAdapter2.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpTipoDeMateriaPrima.Adapter = dataAdapter2;
            int _indiceParaSeleccionarProducto = 0;
            for (int _item = 1; _item < drpTipoDeMateriaPrima.Count; _item++)
            {
                if (drpTipoDeMateriaPrima.GetItemAtPosition(_item).ToString().CompareTo(pTipoDeMateriaPrima) == 0)
                {
                    _indiceParaSeleccionarProducto = _item;
                    break;
                }
            }
            drpTipoDeMateriaPrima.SetSelection(_indiceParaSeleccionarProducto);
            EditText txtNumeroDeEstibas = new EditText(this);
            txtNumeroDeEstibas.SetWidth(150);
            txtNumeroDeEstibas.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtNumeroDeEstibas.InputType = Android.Text.InputTypes.ClassNumber;
            txtNumeroDeEstibas.Text = pNumeroDeEstibas != "0" ? pNumeroDeEstibas : "";
            txtNumeroDeEstibas.SetTextColor(Color.Black);
            EditText txtCubigbag = new EditText(this);
            txtCubigbag.SetWidth(150);
            txtCubigbag.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtCubigbag.InputType = Android.Text.InputTypes.ClassNumber;
            txtCubigbag.Text = pCubigbag != "0" ? pCubigbag : "";
            txtCubigbag.SetTextColor(Color.Black);
            EditText txtSacos = new EditText(this);
            txtSacos.SetWidth(150);
            txtSacos.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtSacos.InputType = Android.Text.InputTypes.ClassNumber;
            txtSacos.Text = pSacos != "0" ? pSacos : "";
            txtSacos.SetTextColor(Color.Black);
            EditText txtCantidad = new EditText(this);
            txtCantidad.SetWidth(150);
            txtCantidad.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtCantidad.InputType = Android.Text.InputTypes.NumberFlagDecimal;
            txtCantidad.Text = pPeso;
            txtCantidad.SetTextColor(Color.Black);
            EditText txtNumeroDeLote = new EditText(this);
            txtNumeroDeLote.SetWidth(150);
            txtNumeroDeLote.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtNumeroDeLote.Text = pNumeroDeLote;
            txtNumeroDeLote.SetTextColor(Color.Black);
            EditText txtId = new EditText(this)
            {
                Visibility = ViewStates.Gone,
                Text = pId
            };
            txtId.SetBackgroundResource(Resource.Drawable.cell_shape);
            CheckBox chkEditado = new CheckBox(this)
            {
                Visibility = ViewStates.Gone,
                Checked = false
            };
            ImageButton btnEliminarControlDeMateriaPrima = new ImageButton(this);
            btnEliminarControlDeMateriaPrima.SetBackgroundResource(Resource.Drawable.boton_eliminar_en_tabla);
            btnEliminarControlDeMateriaPrima.SetImageResource(Resource.Drawable.boton_eliminar_pequenio);
            btnEliminarControlDeMateriaPrima.Click += delegate (object sender, EventArgs e)
            {
                BorrarRegistroDeControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2(pId);
                AccionParaElBotonConsultar();
            };

            //// agrega los manejadores para actualizar la base de datos
            drpTipoDeMateriaPrima.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)e.Parent.Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)e.Parent.Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)e.Parent.Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)e.Parent.Parent).GetChildAt(7)).Checked
                    )
                        ActualizarBaseDeDatosConMateriaPrimaDeIngenieroDeOperacionesDePP2((LinearLayout)e.Parent.Parent);
                chkEditado.Checked = true;
            };
            txtNumeroDeEstibas.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConMateriaPrimaDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtNumeroDeEstibas.Parent)); };
            txtCubigbag.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConMateriaPrimaDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtNumeroDeEstibas.Parent)); };
            txtSacos.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConMateriaPrimaDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtNumeroDeEstibas.Parent)); };
            txtCantidad.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConMateriaPrimaDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtNumeroDeEstibas.Parent)); };
            txtNumeroDeLote.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConMateriaPrimaDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtNumeroDeEstibas.Parent)); };

            _ll.AddView(drpTipoDeMateriaPrima);
            _ll.AddView(txtNumeroDeEstibas);
            _ll.AddView(txtCubigbag);
            _ll.AddView(txtSacos);
            _ll.AddView(txtCantidad);
            _ll.AddView(txtNumeroDeLote);
            _ll.AddView(txtId);
            _ll.AddView(chkEditado);
            _ll.AddView(btnEliminarControlDeMateriaPrima);

            _tr.AddView(_ll);
            ((TableLayout)FindViewById(Resource.Id.tblControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).AddView(
                    _tr,
                    ((TableLayout)FindViewById(Resource.Id.tblControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).ChildCount);

            ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "";
        }

        private void AgregarLineaDeControlDePesoPromedio(string pPesaje, string pCodigoDeProducto, string pHoraDeMuestra, string pVasosPorEstuche, string pPesoDeEstuche, string pPesoDeCaja, string pId)
        {
            TableRow _tr = new TableRow(this);
            LinearLayout _ll = new LinearLayout(this);

            EditText txtPesaje = new EditText(this);
            txtPesaje.SetBackgroundResource(Resource.Drawable.cell_shape);
            //txtPesaje.Focusable = false;
            txtPesaje.Text = pPesaje.CompareTo("") != 0 ? pPesaje:
                    (((TableLayout)FindViewById(Resource.Id.tblControlDePesoPrimaDeIngenieroDeOperacionesDePP2)).ChildCount).ToString();
            txtPesaje.SetTextColor(Color.Black);
            Spinner drpProductos = new Spinner(this);
            drpProductos.SetMinimumWidth(210);
            drpProductos.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<string> _productos = new List<string>();
            for (int _producto = 0; _producto < ((Spinner)FindViewById(Resource.Id.drpProductosDeIngenieroDeOperacionesDePP2)).Count; _producto++)
            {
                _productos.Add(((Spinner)FindViewById(Resource.Id.drpProductosDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_producto).ToString());
            }
            ArrayAdapter<string> dataAdapter2 = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _productos);
            dataAdapter2.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpProductos.Adapter = dataAdapter2;
            int _indiceParaSeleccionar = 0;
            for (int _item = 1; _item < drpProductos.Count; _item++)
            {
                if (drpProductos.GetItemAtPosition(_item).ToString().CompareTo(pCodigoDeProducto) == 0)
                {
                    _indiceParaSeleccionar = _item;
                    break;
                }
            }
            drpProductos.SetSelection(_indiceParaSeleccionar);
            EditText txtHoraDeMuestra = new EditText(this);
            txtHoraDeMuestra.SetWidth(185);
            txtHoraDeMuestra.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtHoraDeMuestra.Text = pHoraDeMuestra;
            txtHoraDeMuestra.SetTextColor(Color.Black);
            txtHoraDeMuestra.Focusable = false;
            EditText txtVasos = new EditText(this);
            txtVasos.SetWidth(185);
            txtVasos.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtVasos.Text = pVasosPorEstuche;
            txtVasos.InputType = Android.Text.InputTypes.ClassNumber;
            txtVasos.SetTextColor(Color.Black);
            EditText txtPesoDeEstuche = new EditText(this);
            txtPesoDeEstuche.SetWidth(185);
            txtPesoDeEstuche.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtPesoDeEstuche.Text = pPesoDeEstuche;
            txtPesoDeEstuche.InputType = Android.Text.InputTypes.NumberFlagDecimal;
            txtPesoDeEstuche.SetTextColor(Color.Black);
            EditText txtPesoDeCaja = new EditText(this);
            txtPesoDeCaja.SetWidth(185);
            txtPesoDeCaja.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtPesoDeCaja.Text = pPesoDeCaja;
            txtPesoDeCaja.InputType = Android.Text.InputTypes.NumberFlagDecimal;
            txtPesoDeCaja.SetTextColor(Color.Black);
            EditText txtId = new EditText(this)
            {
                Visibility = ViewStates.Gone,
                Text = pId
            };
            txtId.SetBackgroundResource(Resource.Drawable.cell_shape);
            CheckBox chkEditado = new CheckBox(this)
            {
                Visibility = ViewStates.Gone,
                Checked = false
            };
            ImageButton btnEliminarControlDePeso = new ImageButton(this);
            btnEliminarControlDePeso.SetBackgroundResource(Resource.Drawable.boton_eliminar_en_tabla);
            btnEliminarControlDePeso.SetImageResource(Resource.Drawable.boton_eliminar_pequenio);
            btnEliminarControlDePeso.Click += delegate (object sender, EventArgs e)
            {
                BorrarRegistroDeControlDePesoDeIngenieroDeOperacionesDePP2(pId + "-" + pPesaje);
                AccionParaElBotonConsultar();
            };

            //// agrega los manejadores para actualizar la base de datos
            drpProductos.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(2)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(3)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked
                    )
                    ActualizarBaseDeDatosConPesoPromedioDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            txtHoraDeMuestra.Click += delegate (object sender, EventArgs e)
            {
                _seleccionadorDeHora = new TimePickerDialog(this,
                delegate (object _sender, TimePickerDialog.TimeSetEventArgs _e)
                {
                    ((EditText)sender).Text = _e.HourOfDay.ToString().PadLeft(2, '0') + ":" + _e.Minute.ToString().PadLeft(2, '0');
                    if (
                        ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                        ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(2)).Text != "" &&
                        ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(3)).Text != "" &&
                        ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                        ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != ""
                        )
                            ActualizarBaseDeDatosConPesoPromedioDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                }, DateTime.Now.Hour, DateTime.Now.Minute, true);

                _seleccionadorDeHora.SetTitle("Seleccione la hora de la muestra");
                _seleccionadorDeHora.Show();
            };
            txtVasos.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConPesoPromedioDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtVasos.Parent)); };
            txtPesoDeEstuche.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConPesoPromedioDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtVasos.Parent)); };
            txtPesoDeCaja.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConPesoPromedioDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtVasos.Parent)); };

            _ll.AddView(txtPesaje);
            _ll.AddView(drpProductos);
            _ll.AddView(txtHoraDeMuestra);
            _ll.AddView(txtVasos);
            _ll.AddView(txtPesoDeEstuche);
            _ll.AddView(txtPesoDeCaja);
            _ll.AddView(txtId);
            _ll.AddView(chkEditado);
            _ll.AddView(btnEliminarControlDePeso);

            _tr.AddView(_ll);

            ((TableLayout)FindViewById(Resource.Id.tblControlDePesoPrimaDeIngenieroDeOperacionesDePP2)).AddView(
                    _tr,
                    ((TableLayout)FindViewById(Resource.Id.tblControlDePesoPrimaDeIngenieroDeOperacionesDePP2)).ChildCount
            );

            ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "";
        }

        private void AgregarLineaDeCarton(string pUbicacion, string pCodigoDeCarton, string pCantidad, string pNumeroDeLote, string pId)
        {
            TableRow _tr = new TableRow(this);
            LinearLayout _ll = new LinearLayout(this);

            Spinner drpUbicaciones = new Spinner(this);
            drpUbicaciones.SetMinimumWidth(100);
            drpUbicaciones.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<String> _ubicaciones = new List<string>();
            List<String> _pasillos = new List<string>() { "..." };
            List<String> _niveles = new List<string>() { "...", "N1", "N2" };
            List<String> _estibas = new List<string>() { "...", "E01", "E02", "E03", "E04", "E05", "E06", "E07" };

            for (int _ubicacion = 0; _ubicacion < ((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).Count; _ubicacion++)
            {
                _ubicaciones.Add(((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_ubicacion).ToString());
                if (_ubicacion == 0)
                    continue;
                if(!_pasillos.Contains(((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_ubicacion).ToString().Substring(0, 6)))
                    _pasillos.Add(((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_ubicacion).ToString().Substring(0, 6));
            }
            //ArrayAdapter<String> dataAdapter3 = new ArrayAdapter<string>(this,
            //        Android.Resource.Layout.SimpleSpinnerItem, _ubicaciones);
            ArrayAdapter<String> dataAdapter3 = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _pasillos);
            dataAdapter3.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpUbicaciones.Adapter = (dataAdapter3);
            int _indiceParaSeleccionar1 = 0;
            for (int _item = 1; _item < drpUbicaciones.Count && pUbicacion != ""; _item++)
            {
                if (drpUbicaciones.GetItemAtPosition(_item).ToString().CompareTo(pUbicacion.Substring(0, 6)) == 0)
                {
                    _indiceParaSeleccionar1 = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionar1 == 0 && !string.IsNullOrEmpty(pUbicacion))
                return;
            drpUbicaciones.SetSelection(_indiceParaSeleccionar1);
            Spinner drpNiveles = new Spinner(this);
            drpNiveles.SetMinimumWidth(50);
            drpNiveles.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            ArrayAdapter<String> dataAdapterNiveles = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _niveles);
            dataAdapterNiveles.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpNiveles.Adapter = (dataAdapterNiveles);
            int _indiceParaSeleccionarNivel = 0;
            for (int _item = 1; _item < drpNiveles.Count && pUbicacion != ""; _item++)
            {
                if (drpNiveles.GetItemAtPosition(_item).ToString().CompareTo(pUbicacion.Substring(6, 2)) == 0)
                {
                    _indiceParaSeleccionarNivel = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionarNivel == 0 && !string.IsNullOrEmpty(pUbicacion))
                return;
            drpNiveles.SetSelection(_indiceParaSeleccionarNivel);
            Spinner drpEstibas = new Spinner(this);
            drpEstibas.SetMinimumWidth(50);
            drpEstibas.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            ArrayAdapter<String> dataAdapterEstibas = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _estibas);
            dataAdapterEstibas.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpEstibas.Adapter = (dataAdapterEstibas);
            int _indiceParaSeleccionarEstiba = 0;
            for (int _item = 1; _item < drpEstibas.Count && pUbicacion != ""; _item++)
            {
                if (drpEstibas.GetItemAtPosition(_item).ToString().CompareTo(pUbicacion.Substring(8, 3)) == 0)
                {
                    _indiceParaSeleccionarEstiba = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionarEstiba == 0 && !string.IsNullOrEmpty(pUbicacion))
                return;
            drpEstibas.SetSelection(_indiceParaSeleccionarEstiba);
            Spinner drpTiposDeCarton = new Spinner(this);
            drpTiposDeCarton.SetMinimumWidth(300);
            drpTiposDeCarton.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<String> _tiposDeCarton = new List<string>();
            for (int _tipoDeCarton = 0; _tipoDeCarton < ((Spinner)FindViewById(Resource.Id.drpTiposDeCartonDeIngenieroDeOperacionesDePP2)).Count; _tipoDeCarton++)
            {
                _tiposDeCarton.Add(((Spinner)FindViewById(Resource.Id.drpTiposDeCartonDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_tipoDeCarton).ToString());
            }
            ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _tiposDeCarton);
            dataAdapter2.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpTiposDeCarton.Adapter = (dataAdapter2);
            int _indiceParaSeleccionar = 0;
            for (int _item = 1; _item < drpTiposDeCarton.Count; _item++)
            {
                if (drpTiposDeCarton.GetItemAtPosition(_item).ToString().CompareTo(pCodigoDeCarton) == 0)
                {
                    _indiceParaSeleccionar = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionar == 0 && !string.IsNullOrEmpty(pCodigoDeCarton))
                return;
            drpTiposDeCarton.SetSelection(_indiceParaSeleccionar);
            EditText txtCantidad = new EditText(this);
            txtCantidad.SetWidth(200);
            txtCantidad.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtCantidad.Text = pCantidad;
            txtCantidad.InputType = Android.Text.InputTypes.NumberFlagDecimal;
            txtCantidad.SetTextColor(Color.Black);
            EditText txtNumeroDeLote = new EditText(this);
            txtNumeroDeLote.SetWidth(200);
            txtNumeroDeLote.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtNumeroDeLote.Text = pNumeroDeLote;
            txtNumeroDeLote.SetTextColor(Color.Black);
            EditText txtId = new EditText(this)
            {
                Visibility = ViewStates.Gone,
                Text = pId
            };
            txtId.SetBackgroundResource(Resource.Drawable.cell_shape);
            CheckBox chkEditado = new CheckBox(this)
            {
                Visibility = ViewStates.Gone,
                Checked = false
            };
            ImageButton btnEliminarCarton = new ImageButton(this);
            btnEliminarCarton.SetBackgroundResource(Resource.Drawable.boton_eliminar_en_tabla);
            btnEliminarCarton.SetImageResource(Resource.Drawable.boton_eliminar_pequenio);
            btnEliminarCarton.Click += delegate (object sender, EventArgs e)
            {
                BorrarRegistroDeCartonDeIngenieroDeOperacionesDePP2(pId);
                AccionParaElBotonConsultar();
            };
            EditText txtUbicacionOriginal = new EditText(this);
            txtUbicacionOriginal.SetWidth(200);
            txtUbicacionOriginal.Text = pUbicacion != "" ? string.Format("{0}{1}{2}", pUbicacion.Substring(0, 6), pUbicacion.Substring(6, 2), pUbicacion.Substring(8, 3)) : "";
            txtUbicacionOriginal.Visibility = ViewStates.Gone;
            EditText txtArticuloOriginal = new EditText(this);
            txtArticuloOriginal.SetWidth(200);
            txtArticuloOriginal.Text = pCodigoDeCarton;
            txtArticuloOriginal.Visibility = ViewStates.Gone;

            //// agrega los manejadores para actualizar la base de datos
            drpUbicaciones.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConCartonDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            drpNiveles.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConCartonDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            drpEstibas.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    //((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConCartonDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            drpTiposDeCarton.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    //((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConCartonDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            txtCantidad.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConCartonDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtCantidad.Parent)); };
            txtNumeroDeLote.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConCartonDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtCantidad.Parent)); };

            _ll.AddView(drpUbicaciones);
            _ll.AddView(drpNiveles);
            _ll.AddView(drpEstibas);
            _ll.AddView(drpTiposDeCarton);
            _ll.AddView(txtCantidad);
            _ll.AddView(txtNumeroDeLote);
            _ll.AddView(txtId);
            _ll.AddView(chkEditado);
            _ll.AddView(btnEliminarCarton);
            _ll.AddView(txtUbicacionOriginal);
            _ll.AddView(txtArticuloOriginal);

            _tr.AddView(_ll);

            ((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).AddView(
                    _tr,
                    ((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).ChildCount);

            ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "";
        }

        private void AgregarLineaDeBobina(string pUbicacion, string pCodigoDeBobina, string pCantidad, string pNumeroDeLote, string pId)
        {
            TableRow _tr = new TableRow(this);
            LinearLayout _ll = new LinearLayout(this);

            Spinner drpUbicaciones = new Spinner(this);
            drpUbicaciones.SetMinimumWidth(100);
            drpUbicaciones.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<String> _ubicaciones = new List<string>();
            List<String> _pasillos = new List<string>() { "..." };
            List<String> _niveles = new List<string>() { "...", "N1", "N2" };
            List<String> _estibas = new List<string>() { "...", "E01", "E02", "E03", "E04", "E05", "E06", "E07" };

            for (int _ubicacion = 0; _ubicacion < ((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).Count; _ubicacion++)
            {
                _ubicaciones.Add(((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_ubicacion).ToString());
                if (_ubicacion == 0)
                    continue;
                if (!_pasillos.Contains(((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_ubicacion).ToString().Substring(0, 6)))
                    _pasillos.Add(((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_ubicacion).ToString().Substring(0, 6));
            }
            //ArrayAdapter<String> dataAdapter3 = new ArrayAdapter<string>(this,
            //        Android.Resource.Layout.SimpleSpinnerItem, _ubicaciones);
            ArrayAdapter<String> dataAdapter3 = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _pasillos);
            dataAdapter3.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpUbicaciones.Adapter = (dataAdapter3);
            int _indiceParaSeleccionar1 = 0;
            for (int _item = 1; _item < drpUbicaciones.Count && pUbicacion != ""; _item++)
            {
                if (drpUbicaciones.GetItemAtPosition(_item).ToString().CompareTo(pUbicacion.Substring(0, 6)) == 0)
                {
                    _indiceParaSeleccionar1 = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionar1 == 0 && !string.IsNullOrEmpty(pUbicacion))
                return;
            drpUbicaciones.SetSelection(_indiceParaSeleccionar1);
            Spinner drpNiveles = new Spinner(this);
            drpNiveles.SetMinimumWidth(50);
            drpNiveles.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            ArrayAdapter<String> dataAdapterNiveles = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _niveles);
            dataAdapterNiveles.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpNiveles.Adapter = (dataAdapterNiveles);
            int _indiceParaSeleccionarNivel = 0;
            for (int _item = 1; _item < drpNiveles.Count && pUbicacion != ""; _item++)
            {
                if (drpNiveles.GetItemAtPosition(_item).ToString().CompareTo(pUbicacion.Substring(6, 2)) == 0)
                {
                    _indiceParaSeleccionarNivel = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionarNivel == 0 && !string.IsNullOrEmpty(pUbicacion))
                return;
            drpNiveles.SetSelection(_indiceParaSeleccionarNivel);
            Spinner drpEstibas = new Spinner(this);
            drpEstibas.SetMinimumWidth(50);
            drpEstibas.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            ArrayAdapter<String> dataAdapterEstibas = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _estibas);
            dataAdapterEstibas.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpEstibas.Adapter = (dataAdapterEstibas);
            int _indiceParaSeleccionarEstiba = 0;
            for (int _item = 1; _item < drpEstibas.Count && pUbicacion != ""; _item++)
            {
                if (drpEstibas.GetItemAtPosition(_item).ToString().CompareTo(pUbicacion.Substring(8, 3)) == 0)
                {
                    _indiceParaSeleccionarEstiba = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionarEstiba == 0 && !string.IsNullOrEmpty(pUbicacion))
                return;
            drpEstibas.SetSelection(_indiceParaSeleccionarEstiba);
            Spinner drpTiposDeBobina = new Spinner(this);
            drpTiposDeBobina.SetMinimumWidth(300);
            drpTiposDeBobina.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            List<String> _tiposDeBobina = new List<string>();
            for (int _tipoDeBobina = 0; _tipoDeBobina < ((Spinner)FindViewById(Resource.Id.drpTiposDeBobinaDeIngenieroDeOperacionesDePP2)).Count; _tipoDeBobina++)
            {
                _tiposDeBobina.Add(((Spinner)FindViewById(Resource.Id.drpTiposDeBobinaDeIngenieroDeOperacionesDePP2)).GetItemAtPosition(_tipoDeBobina).ToString());
            }
            ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<string>(this,
                    Android.Resource.Layout.SimpleSpinnerItem, _tiposDeBobina);
            dataAdapter2.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            drpTiposDeBobina.Adapter = (dataAdapter2);
            int _indiceParaSeleccionar = 0;
            for (int _item = 1; _item < drpTiposDeBobina.Count; _item++)
            {
                if (drpTiposDeBobina.GetItemAtPosition(_item).ToString().CompareTo(pCodigoDeBobina) == 0)
                {
                    _indiceParaSeleccionar = _item;
                    break;
                }
            }
            if (_indiceParaSeleccionar == 0 && !string.IsNullOrEmpty(pCodigoDeBobina))
                return;
            drpTiposDeBobina.SetSelection(_indiceParaSeleccionar);
            EditText txtCantidad = new EditText(this);
            txtCantidad.SetWidth(200);
            txtCantidad.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtCantidad.Text = pCantidad;
            txtCantidad.InputType = Android.Text.InputTypes.NumberFlagDecimal;
            txtCantidad.SetTextColor(Color.Black);
            EditText txtNumeroDeLote = new EditText(this);
            txtNumeroDeLote.SetWidth(200);
            txtNumeroDeLote.SetBackgroundResource(Resource.Drawable.cell_shape);
            txtNumeroDeLote.Text = pNumeroDeLote;
            txtNumeroDeLote.SetTextColor(Color.Black);
            EditText txtId = new EditText(this)
            {
                Visibility = ViewStates.Gone,
                Text = pId
            };
            txtId.SetBackgroundResource(Resource.Drawable.cell_shape);
            CheckBox chkEditado = new CheckBox(this)
            {
                Visibility = ViewStates.Gone,
                Checked = false
            };
            ImageButton btnEliminarBobina = new ImageButton(this);
            btnEliminarBobina.SetBackgroundResource(Resource.Drawable.boton_eliminar_en_tabla);
            btnEliminarBobina.SetImageResource(Resource.Drawable.boton_eliminar_pequenio);
            btnEliminarBobina.Click += delegate (object sender, EventArgs e)
            {
                BorrarRegistroDeBobinaDeIngenieroDeOperacionesDePP2(pId);
                AccionParaElBotonConsultar();
            };
            EditText txtUbicacionOriginal = new EditText(this);
            txtUbicacionOriginal.SetWidth(200);
            txtUbicacionOriginal.Text = pUbicacion != "" ? string.Format("{0}{1}{2}", pUbicacion.Substring(0, 6), pUbicacion.Substring(6, 2), pUbicacion.Substring(8, 3)) : "";
            txtUbicacionOriginal.Visibility = ViewStates.Gone;
            EditText txtArticuloOriginal = new EditText(this);
            txtArticuloOriginal.SetWidth(200);
            txtArticuloOriginal.Text = pCodigoDeBobina;
            txtArticuloOriginal.Visibility = ViewStates.Gone;

            //// agrega los manejadores para actualizar la base de datos
            drpUbicaciones.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConBobinaDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            drpNiveles.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConBobinaDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            drpEstibas.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConBobinaDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            drpTiposDeBobina.ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedItemPosition > 0 &&
                    ((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedItemPosition > 0 &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(4)).Text != "" &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(5)).Text != "" &&
                    ((CheckBox)((LinearLayout)((View)sender).Parent).GetChildAt(7)).Checked &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(9)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(0)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(1)).SelectedView).Text +
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(2)).SelectedView).Text &&
                    ((EditText)((LinearLayout)((View)sender).Parent).GetChildAt(10)).Text !=
                        ((TextView)((Spinner)((LinearLayout)((View)sender).Parent).GetChildAt(3)).SelectedView).Text
                    )
                    ActualizarBaseDeDatosConBobinaDeIngenieroDeOperacionesDePP2((LinearLayout)((View)sender).Parent);
                chkEditado.Checked = true;
            };
            txtCantidad.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConBobinaDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtCantidad.Parent)); };
            txtNumeroDeLote.KeyPress += delegate (object sender, View.KeyEventArgs e)
            { EvaluarKeyPressParaActualizarBaseDeDatosConBobinaDeIngenieroDeOperacinesDePP2(((EditText)sender), e, ((LinearLayout)txtCantidad.Parent)); };

            _ll.AddView(drpUbicaciones);
            _ll.AddView(drpNiveles);
            _ll.AddView(drpEstibas);
            _ll.AddView(drpTiposDeBobina);
            _ll.AddView(txtCantidad);
            _ll.AddView(txtNumeroDeLote);
            _ll.AddView(txtId);
            _ll.AddView(chkEditado);
            _ll.AddView(btnEliminarBobina);
            _ll.AddView(txtUbicacionOriginal);
            _ll.AddView(txtArticuloOriginal);

            _tr.AddView(_ll);

            ((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).AddView(
                    _tr,
                    ((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).ChildCount);

            ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "";
        }

        private void BorrarRegistroDeProduccionDeIngenieroDeOperacionesDePP2(string pId)
        {
            if (pId != "")
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioTermoformado.MethodName = "Termoformado/BorrarProduccionDeIngenieroDeOperacionesDePP2";
                    _servicioTermoformado.Params.Clear();
                    _servicioTermoformado.Params.Add("pId", pId);
                    _servicioTermoformado.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                for (int _linea = ((TableLayout)FindViewById(Resource.Id.tblProduccionDeIngenieroDeOperacionesDePP2)).ChildCount - 1; _linea > 0; _linea--)
                {
                    if (((EditText)((LinearLayout)((TableRow)((TableLayout)FindViewById(Resource.Id.tblProduccionDeIngenieroDeOperacionesDePP2)).GetChildAt(_linea)).GetChildAt(0)).GetChildAt(2)).Text == "")
                        ((TableLayout)FindViewById(Resource.Id.tblProduccionDeIngenieroDeOperacionesDePP2)).RemoveViewAt(_linea);
                }
            }
        }

        private void BorrarRegistroDeAusenciaDeIngenieroDeOperacionesDePP2(string pId)
        {
            if (pId != "")
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioRRHH.MethodName = "Trabajador/BorrarAusencia";
                    _servicioRRHH.Params.Clear();
                    _servicioRRHH.Params.Add("pId", pId);
                    _servicioRRHH.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                for (int _linea = ((TableLayout)FindViewById(Resource.Id.tblAusenciasIngenieroDeOperacionesDePP2)).ChildCount - 1; _linea > 0; _linea--)
                {
                    if (((EditText)((LinearLayout)((TableRow)((TableLayout)FindViewById(Resource.Id.tblAusenciasIngenieroDeOperacionesDePP2)).GetChildAt(_linea)).GetChildAt(0)).GetChildAt(4)).Text == "")
                        ((TableLayout)FindViewById(Resource.Id.tblAusenciasIngenieroDeOperacionesDePP2)).RemoveViewAt(_linea);
                }
            }
        }

        private void BorrarRegistroDeControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2(string pId)
        {
            if (pId != "")
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioTermoformado.MethodName = "Termoformado/BorrarMateriaPrimaDeIngenieroDeOperacionesDePP2";
                    _servicioTermoformado.Params.Clear();
                    _servicioTermoformado.Params.Add("pId", pId);
                    _servicioTermoformado.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                for (int _linea = ((TableLayout)FindViewById(Resource.Id.tblControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).ChildCount - 1; _linea > 0; _linea--)
                {
                    if (((EditText)((LinearLayout)((TableRow)((TableLayout)FindViewById(Resource.Id.tblControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).GetChildAt(_linea)).GetChildAt(0)).GetChildAt(4)).Text == "")
                        ((TableLayout)FindViewById(Resource.Id.tblControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).RemoveViewAt(_linea);
                }
            }
        }

        private void BorrarRegistroDeControlDePesoDeIngenieroDeOperacionesDePP2(string pId)
        {
            if (pId != "")
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioTermoformado.MethodName = "Termoformado/BorrarPesoDeIngenieroDeOperacionesDePP2";
                    _servicioTermoformado.Params.Clear();
                    _servicioTermoformado.Params.Add("pId", pId);
                    _servicioTermoformado.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                for (int _linea = ((TableLayout)FindViewById(Resource.Id.tblControlDePesoPrimaDeIngenieroDeOperacionesDePP2)).ChildCount - 1; _linea > 0; _linea--)
                {
                    if (((EditText)((LinearLayout)((TableRow)((TableLayout)FindViewById(Resource.Id.tblControlDePesoPrimaDeIngenieroDeOperacionesDePP2)).GetChildAt(_linea)).GetChildAt(0)).GetChildAt(6)).Text == "")
                        ((TableLayout)FindViewById(Resource.Id.tblControlDePesoPrimaDeIngenieroDeOperacionesDePP2)).RemoveViewAt(_linea);
                }
            }
        }

        private void BorrarRegistroDeCartonDeIngenieroDeOperacionesDePP2(string pId)
        {
            if (pId != "")
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioInventario.MethodName = "Requisicion/BorrarMovimientoDeRequisicionDeIngenieroDeOperacionesDePP2";
                    _servicioInventario.Params.Clear();
                    _servicioInventario.Params.Add("pId", pId);
                    _servicioInventario.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                for (int _linea = ((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).ChildCount - 1; _linea > 0; _linea--)
                {
                    if (((EditText)((LinearLayout)((TableRow)((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2))
                        .GetChildAt(_linea)).GetChildAt(0)).GetChildAt(6)).Text == "")
                        ((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).RemoveViewAt(_linea);
                }
            }
        }

        private void BorrarRegistroDeBobinaDeIngenieroDeOperacionesDePP2(string pId)
        {
            if (pId != "")
            {
                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                Task.Factory.StartNew(() =>
                {
                    _servicioInventario.MethodName = "Requisicion/BorrarMovimientoDeRequisicionDeIngenieroDeOperacionesDePP2";
                    _servicioInventario.Params.Clear();
                    _servicioInventario.Params.Add("pId", pId);
                    _servicioInventario.Invoke(false);
                }).ContinueWith(x =>
                {
                    ((TextView)FindViewById(Resource.Id.lblInfo)).Text = "Listo";
                    ((TextView)FindViewById(Resource.Id.lblInfo)).SetTextColor(Color.Green);

                    _ventanaDeProgreso.Cancel();
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                for (int _linea = ((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).ChildCount - 1; _linea > 0; _linea--)
                {
                    if (((EditText)((LinearLayout)((TableRow)((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2))
                        .GetChildAt(_linea)).GetChildAt(0)).GetChildAt(6)).Text == "")
                        ((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).RemoveViewAt(_linea);
                }
            }
        }

        private void AgregarListenerEnBotonesAgregarProduccionAusenciaControlDeMateriaPrimaControlDePesoCartonesyBobinas()
        {
            FindViewById(Resource.Id.btnAgregarProduccionDeIngenieroDeOperacionesDePP2).Click += delegate { AgregarLineaDeProduccion("", "", ""); };
            FindViewById(Resource.Id.btnAgregarAusenciaDeIngenieroDeOperacionesDePP2).Click += delegate { AgregarLineaDeAusencia("", "", ""); };
            FindViewById(Resource.Id.btnAgregarMateriaPrimaDeIngenieroDeOperacionesDePP2).Click += delegate { AgregarLineaDeMateriaPrima("", "", "", "", "", "", ""); };
            FindViewById(Resource.Id.btnAgregarControlDePesoDeIngenieroDeOperacionesDePP2).Click += delegate { AgregarLineaDeControlDePesoPromedio("", "", "", "", "", "", ""); };
            FindViewById(Resource.Id.btnAgregarCartonDeIngenieroDeOperacionesDePP2).Click += delegate { AgregarLineaDeCarton("", "", "", "", ""); };
            FindViewById(Resource.Id.btnAgregarBobinaDeIngenieroDeOperacionesDePP2).Click += delegate { AgregarLineaDeBobina("", "", "", "", ""); };
            FindViewById(Resource.Id.btnAgregarDevolucionesDeCartonDeIngenieroDeOperacionesDePP2).Click += delegate { AgregarLineaDeDevolucionDeCarton("", "", "", "", ""); };
            FindViewById(Resource.Id.btnAgregarDevolucionesDeBobinaDeIngenieroDeOperacionesDePP2).Click += delegate { AgregarLineaDeDevolucionDeBobina("", "", "", "", ""); };
        }

        private void ObtenerListasDeTurnosMaquinasOperadoresProductosGruposYCausasDeParada()
        {
            try
            {
                int _idPlanta = 5;
                string[] _lista = new string[100];

                #region Turnos
                _servicioProduccion.MethodName = "Produccion/ObtenerTurnos";
                _servicioProduccion.Params.Clear();
                _servicioProduccion.Invoke(false);
                DTOTurno[] _turnos = DevolverListaParaSpinner<DTOTurno>(_servicioProduccion.ResultString, new DTOTurno()).ToArray();
                _lista = new string[_turnos.Length];
                ((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                     Utilidades.LlenarListaDeOpciones(_turnos, "CodigoTurno"));
                #endregion
                #region Líneas
                _servicioProduccion.MethodName = "Produccion/ObtenerMaquinasPorPlanta";
                _servicioProduccion.Params.Clear();
                _servicioProduccion.Params.Add("pIdPlanta", 5.ToString());
                _servicioProduccion.Invoke(false);
                DTOMaquina[] _maquinas = DevolverListaParaSpinner<DTOMaquina>(_servicioProduccion.ResultString, new DTOMaquina()).ToArray();
                _lista = new string[_maquinas.Length];
                ((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                    Utilidades.LlenarListaDeOpciones(_maquinas, "Nombre"));
                #endregion
                #region Grupos de causas de parada
                _servicioProduccion.MethodName = "Produccion/ObtenerGruposCausaParada";
                _servicioProduccion.Params.Clear();
                _servicioProduccion.Invoke(false);
                DTOGrupoCausaParada[] _gruposDeCausaDeParada = DevolverListaParaSpinner<DTOGrupoCausaParada>(_servicioProduccion.ResultString, new DTOGrupoCausaParada()).ToArray();
                _lista = new string[_gruposDeCausaDeParada.Length];
                ((Spinner)FindViewById(Resource.Id.drpGruposDeCausasDeParadaDeIngenieroDeOperacionesDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                    Utilidades.LlenarListaDeOpciones(_gruposDeCausaDeParada, "CodigoGrupoCausaParada"));
                #endregion
                #region Tipos de materia prima
                _servicioProduccion.MethodName = "Produccion/ObtenerTiposDeMateriaPrima";
                _servicioProduccion.Params.Clear();
                _servicioProduccion.Invoke(false);
                DTOTipoDeMateriaPrima[] _tiposDeMateriaPrima = DevolverListaParaSpinner<DTOTipoDeMateriaPrima>(_servicioProduccion.ResultString, new DTOTipoDeMateriaPrima()).ToArray();
                _lista = new string[_tiposDeMateriaPrima.Length];
                ((Spinner)FindViewById(Resource.Id.drpTiposDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                    Utilidades.LlenarListaDeOpciones(_tiposDeMateriaPrima, "CodigoDeTipoDeMateriaPrima"));
                #endregion
                #region Operadores
                //_servicioRRHH.MethodName = "Trabajador/ObtenerOperadoresPorPlanta";
                //_servicioRRHH.Params.Clear();
                //_servicioRRHH.Params.Add("pIdPlanta", _idPlanta.ToString());
                //_servicioRRHH.Invoke(false);
                //DTOTrabajador[] _operadores = DevolverListaParaSpinner<DTOTrabajador>(_servicioRRHH.ResultString, new DTOTrabajador()).ToArray();
                //_lista = new string[_operadores.Length];
                //((Spinner)FindViewById(Resource.Id.drpOperadorDeIngenieroDeOperacionesDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                //    SIP.Utilidades.LlenarListaDeOpciones(_operadores, "Nombre"));
                #endregion
                #region Ingenieros de línea
                _servicioRRHH.MethodName = "Trabajador/ObtenerSupervisoresPorPlanta";
                _servicioRRHH.Params.Clear();
                _servicioRRHH.Params.Add("pIdPlanta", _idPlanta.ToString());
                _servicioRRHH.Invoke(false);
                DTOTrabajador[] _ingenieros = DevolverListaParaSpinner<DTOTrabajador>(_servicioRRHH.ResultString, new DTOTrabajador()).ToArray();
                _lista = new string[_ingenieros.Length];
                ((Spinner)FindViewById(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                    Utilidades.LlenarListaDeOpciones(_ingenieros, "Nombre"));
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
                _lista = new string[_productos.Length];
                ((Spinner)FindViewById(Resource.Id.drpProductosDeIngenieroDeOperacionesDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                    Utilidades.LlenarListaDeOpciones(_productos, "Nombre"));
                #endregion
                #region Empleados
                _servicioRRHH.MethodName = "Trabajador/ObtenerEmpleadosActivosPorPlanta";
                _servicioRRHH.Params.Clear();
                _servicioRRHH.Params.Add("pIdPlanta", _idPlanta.ToString());
                _servicioRRHH.Invoke(false);
                DTOTrabajador[] _empleados = DevolverListaParaSpinner<DTOTrabajador>(_servicioRRHH.ResultString, new DTOTrabajador()).ToArray();
                _lista = new string[_empleados.Length];
                ((Spinner)FindViewById(Resource.Id.drpEmpleadosDeIngenieroDeOperacionesDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                    Utilidades.LlenarListaDeOpciones(_empleados, "Nombre"));
                #endregion
                #region Tipos de ausencias
                _servicioProduccion.MethodName = "Produccion/ObtenerTiposDeAusencias";
                _servicioProduccion.Params.Clear();
                _servicioProduccion.Invoke(false);
                DTOTiposDeAusencias[] _tiposDeAusencias = DevolverListaParaSpinner<DTOTiposDeAusencias>(_servicioProduccion.ResultString, new DTOTiposDeAusencias()).ToArray();
                _lista = new string[_tiposDeAusencias.Length];
                ((Spinner)FindViewById(Resource.Id.drpTiposDeAusenciaDeIngenieroDeOperacionesDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                    Utilidades.LlenarListaDeOpciones(_tiposDeAusencias, "CodigoTipoDeAusencia"));
                #endregion
                #region Cartones
                _servicioProduccion.MethodName = "Produccion/ObtenerCartones";
                _servicioProduccion.Params.Clear();
                _servicioProduccion.Invoke(false);
                DTOCodigoDeCarton[] _cartones = DevolverListaParaSpinner<DTOCodigoDeCarton>(_servicioProduccion.ResultString, new DTOCodigoDeCarton()).ToArray();
                _lista = new string[_cartones.Length];
                ((Spinner)FindViewById(Resource.Id.drpTiposDeCartonDeIngenieroDeOperacionesDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                    Utilidades.LlenarListaDeOpciones(_cartones, "CodigoDeCarton"));
                #endregion
                #region Bobinas
                _servicioProduccion.MethodName = "Produccion/ObtenerBolsas";
                _servicioProduccion.Params.Clear();
                _servicioProduccion.Invoke(false);
                DTOCodigoDeBolsa[] _bobinas = DevolverListaParaSpinner<DTOCodigoDeBolsa>(_servicioProduccion.ResultString, new DTOCodigoDeBolsa()).ToArray();
                _lista = new string[_bobinas.Length];
                ((Spinner)FindViewById(Resource.Id.drpTiposDeBobinaDeIngenieroDeOperacionesDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                    Utilidades.LlenarListaDeOpciones(_bobinas, "CodigoDeBolsa"));
                #endregion
                #region Ubicaciones
                _servicioAlmacen.MethodName = "Almacen/ObtenerUbicaciones";
                _servicioAlmacen.Params.Clear();
                _servicioAlmacen.Invoke(false);
                DTOUbicacion[] _ubicaciones = DevolverListaParaSpinner<DTOUbicacion>(_servicioAlmacen.ResultString, new DTOUbicacion()).ToArray();
                _lista = new string[_ubicaciones.Length];
                ((Spinner)FindViewById(Resource.Id.drpUbicacionesDeIngenieroDeOperacionesDePP2)).Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                    Utilidades.LlenarListaDeOpciones(_ubicaciones, "Ubicacion"));
                #endregion
            }
            catch (Exception ex)
            {
                ex = new Exception();
            }
            finally
            {

            }
        }

        private void AgregarListenerEnTextoDeFecha()
        {
            _seleccionadorDeFecha = new DatePickerDialog(this,
                delegate (object sender, DatePickerDialog.DateSetEventArgs e)
                {
                    ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text =
                        e.DayOfMonth.ToString().PadLeft(2, '0') + "/" + (e.MonthOfYear + 1).ToString().PadLeft(2, '0') + "/" + e.Year.ToString();

                    _lblInfo.Text = "";
                }
                , DateTime.Now.Year, DateTime.Now.Month - 1, DateTime.Now.Day);

            FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2).Click += delegate { _seleccionadorDeFecha.Show(); };

        }

        private void AgregarListenerEnBotonSalir()
        {
            FindViewById(Resource.Id.btnSalirDeIngenieroDeOperacionesDePP2).Click += delegate { Finish(); };

            Intent launchIntent = PackageManager.GetLaunchIntentForPackage("SIPPP2.SIPPP2");
            if (launchIntent != null)
                StartActivity(launchIntent);
        }

        private void AgregarListenerEnListaDeSupervisores()
        {
            ((Spinner)FindViewById(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2)).ItemSelected += delegate (object sender, AdapterView.ItemSelectedEventArgs e)
            {
                if (e.Position <= 0)
                    e.View.SetBackgroundResource(Resource.Drawable.drp_cell_shape_orange);
                else
                    e.View.SetBackgroundResource(Resource.Drawable.drp_cell_shape);
            };
        }

        private void AgregarListenerEnTextosDeDesperdicios()
        {
            FindViewById(Resource.Id.txtLaminaParaMolerDeIngenieroDeOperacionesDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            {
                EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(((EditText)sender), e);
            };
            FindViewById(Resource.Id.txtVasosParaMolerDeIngenieroDeOperacionesDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            {
                EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(((EditText)sender), e);
            };
            FindViewById(Resource.Id.txtTortaDeIngenieroDeOperacionesDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            {
                EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(((EditText)sender), e);
            };
            FindViewById(Resource.Id.txtBobinasDeResiduoDeIngenieroDeOperacionesDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            {
                EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(((EditText)sender), e);
            };
            FindViewById(Resource.Id.txtEmpaquesMalosDeIngenieroDeOperacionesDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            {
                EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(((EditText)sender), e);
            };
            FindViewById(Resource.Id.txtManejoInternoDeIngenieroDeOperacionesDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            {
                EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(((EditText)sender), e);
            };
            FindViewById(Resource.Id.txtCartonesDespegadosDeIngenieroDeOperacionesDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            {
                EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(((EditText)sender), e);
            };
            FindViewById(Resource.Id.txtCartonesDecoloradosDeIngenieroDeOperacionesDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            {
                EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(((EditText)sender), e);
            };
            FindViewById(Resource.Id.txtNumeroDeLoteDeCartonesNoConformesDeIngenieroDeOperacionesDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            {
                EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(((EditText)sender), e);
            };
            FindViewById(Resource.Id.txtCantidadDeBobinasDeIngenieroDeOperacionesDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            {
                EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(((EditText)sender), e);
            };
            FindViewById(Resource.Id.txtPesoKGDeIngenieroDeOperacionesDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            {
                EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(((EditText)sender), e);
            };
            FindViewById(Resource.Id.txtNumeroDeLoteDeBobinasParaEmpaqueDeIngenieroDeOperacionesDePP2).KeyPress += delegate (object sender, View.KeyEventArgs e)
            {
                EvaluarKeyPressParaActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2(((EditText)sender), e);
            };
            FindViewById(Resource.Id.chkOtraBobinaFuncionoDeIngenieroDeOperacionesDePP2).Click += delegate (object sender, EventArgs e)
            {
                ActualizarBaseDeDatosConDesperdicioDeIngenieroDeOperacionesDePP2();
            };
        }

        private void CargarLaListaDeOpcionesYSusAcciones()
        {
            ListView lstOpciones = (ListView)FindViewById(Resource.Id.lstOpcionesDeIngenieroDeOperacionesDePP2);
            lstOpciones.Adapter = new ArrayAdapter<string>(this, Resource.Layout.item_de_lista_de_opciones, Android.Resource.Id.Text1,
                new string[] { "Producción", "Ausencias", "Control de Materia Prima", "Control de peso", "Bobinas y cartones", "Devolucion de Bobinas y cartones", "Desperdicios", "Validar datos" });
            lstOpciones.ItemClick += lstOpciones_ItemClick;
        }

        private void HacerInvisibleLosFrames()
        {
            FindViewById(Resource.Id.fraProduccionDeIngenieroDeOperacionesDePP2).Visibility = ViewStates.Invisible;
            FindViewById(Resource.Id.fraAusenciasIngenieroDeOperacionesDePP2).Visibility = ViewStates.Invisible;
            FindViewById(Resource.Id.fraControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2).Visibility = ViewStates.Invisible;
            FindViewById(Resource.Id.fraControlDePesoPromedioDeIngenieroDeOperacionesDePP2).Visibility = ViewStates.Invisible;
            FindViewById(Resource.Id.fraBobinasCartonesDeIngenieroDeOperacionesDePP2).Visibility = ViewStates.Invisible;
            FindViewById(Resource.Id.fraDevolucionesDeBobinasCartonesDeIngenieroDeOperacionesDePP2).Visibility = ViewStates.Invisible;
            FindViewById(Resource.Id.fraDesperdiciosDeIngenieroDeOperacionesDePP2).Visibility = ViewStates.Invisible;
            FindViewById(Resource.Id.fraValidarDatosDeIngenieroDeOperacionesDePP2).Visibility = ViewStates.Invisible;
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

            ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text = _fecha;
        }

        private void lstOpciones_ItemClick(object sender, AdapterView.ItemClickEventArgs e)
        {
            switch (((ListView)sender).GetItemAtPosition(e.Position).ToString())
            {
                case "Producción":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraProduccionDeIngenieroDeOperacionesDePP2);
                    break;
                case "Ausencias":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraAusenciasIngenieroDeOperacionesDePP2);
                    break;
                case "Control de Materia Prima":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2);
                    break;
                case "Control de peso":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraControlDePesoPromedioDeIngenieroDeOperacionesDePP2);
                    break;
                case "Bobinas y cartones":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraBobinasCartonesDeIngenieroDeOperacionesDePP2);
                    break;
                case "Devolucion de Bobinas y cartones":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraDevolucionesDeBobinasCartonesDeIngenieroDeOperacionesDePP2);
                    break;
                case "Desperdicios":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraDesperdiciosDeIngenieroDeOperacionesDePP2);
                    break;
                case "Validar datos":
                    HacerVisibleFrameSeleccionado(Resource.Id.fraValidarDatosDeIngenieroDeOperacionesDePP2);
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

        private void HacerVisibleFrameSeleccionado(int pView)
        {
            FindViewById(Resource.Id.fraProduccionDeIngenieroDeOperacionesDePP2).Visibility = Resource.Id.fraProduccionDeIngenieroDeOperacionesDePP2 == pView ? ViewStates.Visible : ViewStates.Gone;
            FindViewById(Resource.Id.fraAusenciasIngenieroDeOperacionesDePP2).Visibility = Resource.Id.fraAusenciasIngenieroDeOperacionesDePP2 == pView ? ViewStates.Visible : ViewStates.Gone;
            FindViewById(Resource.Id.fraControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2).Visibility = Resource.Id.fraControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2 == pView ? ViewStates.Visible : ViewStates.Gone;
            FindViewById(Resource.Id.fraControlDePesoPromedioDeIngenieroDeOperacionesDePP2).Visibility = Resource.Id.fraControlDePesoPromedioDeIngenieroDeOperacionesDePP2 == pView ? ViewStates.Visible : ViewStates.Gone;
            FindViewById(Resource.Id.fraBobinasCartonesDeIngenieroDeOperacionesDePP2).Visibility = Resource.Id.fraBobinasCartonesDeIngenieroDeOperacionesDePP2 == pView ? ViewStates.Visible : ViewStates.Gone;
            FindViewById(Resource.Id.fraDevolucionesDeBobinasCartonesDeIngenieroDeOperacionesDePP2).Visibility = Resource.Id.fraDevolucionesDeBobinasCartonesDeIngenieroDeOperacionesDePP2 == pView ? ViewStates.Visible : ViewStates.Gone;
            FindViewById(Resource.Id.fraDesperdiciosDeIngenieroDeOperacionesDePP2).Visibility = Resource.Id.fraDesperdiciosDeIngenieroDeOperacionesDePP2 == pView ? ViewStates.Visible : ViewStates.Gone;
            FindViewById(Resource.Id.fraValidarDatosDeIngenieroDeOperacionesDePP2).Visibility = Resource.Id.fraValidarDatosDeIngenieroDeOperacionesDePP2 == pView ? ViewStates.Visible : ViewStates.Gone;
        }

        private bool ParametrosDeFechaSonVálidos()
        {
            return
                !((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text.Equals("") &&
                ((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedItemPosition > 0 &&
                ((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).SelectedItemPosition > 0;
            //&&
            //   ((Spinner)FindViewById(Resource.Id.drpOperadorDeIngenieroDeOperacionesDePP2)).SelectedItemPosition > 0
        }

        private bool ParametrosDeFechaParaActualizarSonVálidos()
        {
            return
                !((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text.Equals("") &&
                ((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedItemPosition > 0 &&
                ((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).SelectedItemPosition > 0 &&
                ((Spinner)FindViewById(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2)).SelectedItemPosition > 0;
        }

        private string ExtraerVariable(string pRespuesta, string pNombreDeVariable)
        {
            var _cadenaPartiendoDeVariable = pRespuesta.Substring(pRespuesta.IndexOf("<a:" + pNombreDeVariable) + "<a:".Length + pNombreDeVariable.Length + ">".Length);
            var _respuesta = _cadenaPartiendoDeVariable.Length > 0 && !_cadenaPartiendoDeVariable.StartsWith("i:nil") && !_cadenaPartiendoDeVariable.StartsWith(">") ? _cadenaPartiendoDeVariable.Substring(0, _cadenaPartiendoDeVariable.IndexOf("</a")) : "";
            if (decimal.TryParse(_respuesta, out decimal _decimal))
                return _respuesta.Replace('.', ',');
            else
                return _respuesta;
        }

        private List<T> DevolverListaParaSpinner<T>(string pRespuesta, T pTipo2)
        {
            List<T> _respuesta = new List<T>();

            string _tipo = pTipo2.ToString().Substring(pTipo2.ToString().LastIndexOf(".") + 1);
            //string _datos = pRespuesta.Substring(pRespuesta.IndexOf("<a:" + pTipo.Name + ">"));
            //_datos = _datos.Substring(0, _datos.LastIndexOf("</a:" + pTipo.Name + ">") + "</a:".Length + pTipo.Name.Length + ">".Length);
            string _datos = pRespuesta.Substring(pRespuesta.IndexOf("<a:" + _tipo + ">"));
            _datos = _datos.Substring(0, _datos.LastIndexOf("</a:" + _tipo + ">") + "</a:".Length + _tipo.Length + ">".Length);

            while (_datos.Length > 0)
            {
                //string _dato = _datos.Substring(_datos.IndexOf("<a:" + pTipo.Name + ">"), _datos.IndexOf("</a:" + pTipo.Name + ">") + "</a:".Length + pTipo.Name.Length + ">".Length);
                string _dato = _datos.Substring(_datos.IndexOf("<a:" + _tipo + ">"), _datos.IndexOf("</a:" + _tipo + ">") + "</a:".Length + _tipo.Length + ">".Length);
                _datos = _datos.Replace(_dato, "");

                var _nuevoObjeto = (T)Activator.CreateInstance(pTipo2.GetType());
                SetAllProperties(_dato, _nuevoObjeto);

                _respuesta.Add(_nuevoObjeto);
            }

            return _respuesta;
        }

        private IEnumerable<System.Xml.Linq.XNode> DevolverNodosDeTipo(IEnumerable<System.Xml.Linq.XNode> pNodos, string pNombreDeNodos)
        {
            //IEnumerable<System.Xml.Linq.XNode> _nodos = null;

            foreach (System.Xml.Linq.XNode _nodo in pNodos)
            {
                if (((System.Xml.Linq.XElement)_nodo).Name.LocalName.Equals(pNombreDeNodos))
                    return pNodos;
                else
                    return DevolverNodosDeTipo(((System.Xml.Linq.XElement)_nodo).Nodes(), pNombreDeNodos);
            }

            return null;
        }

        private string[] DevolverListaParaSpinnerXML(System.Xml.Linq.XDocument pRespuesta, Type pTipo)
        {
            string[] _respuesta = new string[100];

            IEnumerable<System.Xml.Linq.XNode> _nodos = DevolverNodosDeTipo(pRespuesta.Nodes(), pTipo.Name);

            int _indice = 0;
            foreach (System.Xml.Linq.XNode _nodo in _nodos)
            {
                _respuesta[_indice] = _nodo.ToString();
            }

            return new string[1];
        }

        private IEnumerable<System.Xml.Linq.XNode> DevolverNodosDeTipoXML(IEnumerable<System.Xml.Linq.XNode> pNodos, string pNombreDeNodos)
        {
            //IEnumerable<System.Xml.Linq.XNode> _nodos = null;

            foreach (System.Xml.Linq.XNode _nodo in pNodos)
            {
                if (((System.Xml.Linq.XElement)_nodo).Name.LocalName.Equals(pNombreDeNodos))
                    return pNodos;
                else
                    return DevolverNodosDeTipoXML(((System.Xml.Linq.XElement)_nodo).Nodes(), pNombreDeNodos);
            }

            return null;
        }

        private void SetAllProperties<T>(string pDato, T newObject)
        {
            var properties = typeof(T).GetProperties();

            foreach (var propertyInfo in properties)
            {
                if(!propertyInfo.Name.Contains("Specified"))
                    SetPropertyValue(pDato, newObject, propertyInfo);
            }
        }

        private void SetPropertyValue<T>(string pDato, T pNuevoObjeo, PropertyInfo pProp)
        {
            var _tipo = Nullable.GetUnderlyingType(pProp.PropertyType) ?? pProp.PropertyType;
            string _dato = ExtraerVariable(pDato, pProp.Name);
            //var columnAttribute = pProp.FindAttribute<SqlMetaAttribute>();

            //if (columnAttribute == null) return;

            //propertyInfo.SetValue(newObject, row.GetValue<object>(columnAttribute.ColumnName), null);
            if (pProp.PropertyType.FullName.Contains("System.Nullable`1[[System.Int32"))
                pProp.SetValue(pNuevoObjeo, Convert.ChangeType(_dato == "" ? 0.ToString() : _dato, _tipo), null);
            else if (pProp.PropertyType.FullName.Contains("System.Int32"))
                pProp.SetValue(pNuevoObjeo, int.Parse(ExtraerVariable(pDato, pProp.Name)), null);
            else if (pProp.PropertyType.FullName.Contains("System.String"))
                pProp.SetValue(pNuevoObjeo, string.Format("{0}", (ExtraerVariable(pDato, pProp.Name))), null);
            else
                throw new Exception("No se ha considerado el tipo " + pProp.PropertyType.FullName + " para la asignación de variable por reflexión");
        }

        private decimal SumarTotalDeCajasDeProduccion()
        {
            decimal _sumaTotal = 0;
            TableLayout _tbl = ((TableLayout)FindViewById(Resource.Id.tblProduccionDeIngenieroDeOperacionesDePP2));

            for (int _linea = 1; _linea < _tbl.ChildCount; _linea++)
            {
                if (decimal.TryParse(((EditText)((LinearLayout)((TableRow)_tbl.GetChildAt(_linea)).GetChildAt(0)).GetChildAt(1)).Text, out decimal _cantidad))
                    _sumaTotal += _cantidad;
            }

            return _sumaTotal;
        }

        private void AccionParaElBotonConsultar()
        {
            if (ParametrosDeFechaSonVálidos())
            {
                string _fecha = ((EditText)FindViewById(Resource.Id.txtFechaDeIngenieroDeOperacionesDePP2)).Text;
                string _turno = ((TextView)((Spinner)FindViewById(Resource.Id.drpTurnosDeIngenieroDeOperacionesDePP2)).SelectedView).Text;
                string _linea = ((TextView)((Spinner)FindViewById(Resource.Id.drpLineasDeIngenieroDeOperacionesDePP2)).SelectedView).Text;

                if (!_ventanaDeProgreso.IsShowing)
                {
                    _ventanaDeProgreso.SetMessage("Actualizando...");
                    _ventanaDeProgreso.SetCancelable(false);
                    _ventanaDeProgreso.Show();
                }

                try
                {
                    string _produccion = "";
                    string _ausencias = "";
                    string _mps = "";
                    string _pesos = "";
                    string _detalles = "";
                    string _detallesBobinas = "";
                    string _detallesDevolucionesDeCarton = "";
                    string _detallesDevolucionesDeBobinas = "";
                    string _parametrosDeMaquina = "";
                    string _desperdicio = "";

                    Task.Factory.StartNew(() =>
                    {
                        #region Producción
                        _servicioTermoformado.MethodName = "Termoformado/ObtenerProduccionDeIngenieroDeLineaDePP2";
                        _servicioTermoformado.Params.Clear();
                        _servicioTermoformado.Params.Add("pFecha", _fecha);
                        _servicioTermoformado.Params.Add("pCodigoDeTurno", _turno);
                        _servicioTermoformado.Params.Add("pCodigoDeMaquina", _linea);
                        _servicioTermoformado.Invoke(false);
                        _produccion = _servicioTermoformado.ResultString;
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
                        #region Ausencias
                        _servicioTermoformado.MethodName = "Termoformado/ObtenerAusenciasDeIngenieroDeOperacionesDePP2";
                        _servicioTermoformado.Params.Clear();
                        _servicioTermoformado.Params.Add("pFecha", _fecha);
                        _servicioTermoformado.Params.Add("pIdPlanta", "5");
                        _servicioTermoformado.Params.Add("pCodigoDeTurno", _turno);
                        _servicioTermoformado.Invoke(false);
                        _ausencias = _servicioTermoformado.ResultString;
                        #endregion
                        #region Materia Prima
                        _servicioTermoformado.MethodName = "Termoformado/ObtenerMateriaPrimaDeIngenieroDeLineaDePP2";
                        _servicioTermoformado.Params.Clear();
                        _servicioTermoformado.Params.Add("pFecha", _fecha);
                        _servicioTermoformado.Params.Add("pCodigoDeTurno", _turno);
                        _servicioTermoformado.Params.Add("pCodigoDeMaquina", _linea);
                        _servicioTermoformado.Invoke(false);
                        _mps = _servicioTermoformado.ResultString;
                        #endregion
                        #region Peso promedio
                        _servicioTermoformado.MethodName = "Termoformado/ObtenerPesoPromedioDeIngenieroDeLineaDePP2";
                        _servicioTermoformado.Params.Clear();
                        _servicioTermoformado.Params.Add("pFecha", _fecha);
                        _servicioTermoformado.Params.Add("pCodigoDeTurno", _turno);
                        _servicioTermoformado.Params.Add("pCodigoDeMaquina", _linea);
                        _servicioTermoformado.Invoke(false);
                        _pesos = _servicioTermoformado.ResultString;
                        #endregion
                        #region Cartones y Bobinas
                        _servicioInventario.MethodName = "Requisicion/ObtenerCartonBobinaDeIngenieroDeLineaDePP2";
                        _servicioInventario.Params.Clear();
                        _servicioInventario.Params.Add("pFecha", _fecha);
                        _servicioInventario.Params.Add("pCodigoDeTurno", _turno);
                        //_servicioInventario.Params.Add("pCodigoDeMaquina", _linea);
                        _servicioInventario.Invoke(false);
                        _detalles = _servicioInventario.ResultString;
                        #endregion
                        #region Devolucion de Cartones
                        _servicioInventario.MethodName = "Requisicion/ObtenerDevolucionesCartonBobinaDeIngenieroDeLineaDePP2";
                        _servicioInventario.Params.Clear();
                        _servicioInventario.Params.Add("pFecha", _fecha);
                        _servicioInventario.Params.Add("pCodigoDeTurno", _turno);
                        //_servicioInventario.Params.Add("pCodigoDeMaquina", _linea);
                        _servicioInventario.Invoke(false);
                        _detallesDevolucionesDeCarton = _servicioInventario.ResultString;
                        #endregion
                        #region Bobinas
                        _servicioInventario.MethodName = "Requisicion/ObtenerCartonBobinaDeIngenieroDeLineaDePP2";
                        _servicioInventario.Params.Clear();
                        _servicioInventario.Params.Add("pFecha", _fecha);
                        _servicioInventario.Params.Add("pCodigoDeTurno", _turno);
                        //_servicioInventario.Params.Add("pCodigoDeMaquina", _linea);
                        _servicioInventario.Invoke(false);
                        _detallesBobinas = _servicioInventario.ResultString;
                        #endregion
                        #region Devolucion de Bobinas
                        _servicioInventario.MethodName = "Requisicion/ObtenerDevolucionesCartonBobinaDeIngenieroDeLineaDePP2";
                        _servicioInventario.Params.Clear();
                        _servicioInventario.Params.Add("pFecha", _fecha);
                        _servicioInventario.Params.Add("pCodigoDeTurno", _turno);
                        //_servicioInventario.Params.Add("pCodigoDeMaquina", _linea);
                        _servicioInventario.Invoke(false);
                        _detallesDevolucionesDeBobinas = _servicioInventario.ResultString;
                        #endregion
                        #region Desperdicio
                        _servicioTermoformado.MethodName = "Termoformado/ObtenerDesperdicioDeIngenieroDeOperacionesDePP2";
                        _servicioTermoformado.Params.Clear();
                        _servicioTermoformado.Params.Add("pFecha", _fecha);
                        _servicioTermoformado.Params.Add("pCodigoDeTurno", _turno);
                        _servicioTermoformado.Params.Add("pCodigoDeMaquina", _linea);
                        _servicioTermoformado.Invoke(false);
                        _desperdicio = _servicioTermoformado.ResultString;
                        #endregion
                    }).ContinueWith(x =>
                    {
                        #region Producción
                        ((TextView)FindViewById(Resource.Id.txtProduccionTotalDeIngenieroDeOperacionesDePP2)).Text = "";

                        TableRow _trHeader = (TableRow)((TableLayout)FindViewById(Resource.Id.tblProduccionDeIngenieroDeOperacionesDePP2)).GetChildAt(0);
                        //TableRow _trFooter = (TableRow)((TableLayout)FindViewById(Resource.Id.tblProduccionDeIngenieroDeOperacionesDePP2)).GetChildAt(
                        //    ((TableLayout)FindViewById(Resource.Id.tblProduccionDeIngenieroDeOperacionesDePP2)).ChildCount - 1
                        //    );
                        ((TableLayout)FindViewById(Resource.Id.tblProduccionDeIngenieroDeOperacionesDePP2)).RemoveAllViews();
                        ((TableLayout)FindViewById(Resource.Id.tblProduccionDeIngenieroDeOperacionesDePP2)).AddView(_trHeader);
                        //((TableLayout)FindViewById(Resource.Id.tblProduccionDeIngenieroDeOperacionesDePP2)).AddView(_trFooter);
                        foreach (var _item in _produccion.Split(new string[] { "<a:DTOProduccionDeIngenieroDeOperacionesDePP2>" }, StringSplitOptions.None))
                        {
                            string _pro = _item.IndexOf("</a:DTOProduccionDeIngenieroDeOperacionesDePP2>") > 0 ? _item.Substring(0, _item.IndexOf("</a:DTOProduccionDeIngenieroDeOperacionesDePP2>")) : "";

                            if (_pro != "")
                            {
                                AgregarLineaDeProduccion(
                                    ExtraerVariable(_pro, "CodigoDeProducto"),
                                    ExtraerVariable(_pro, "CantidadDeCajas"),
                                    ExtraerVariable(_pro, "Id")
                                    );

                                int _indiceParaSeleccionarProducto = 0;
                                string _nombreDeSupervisor = ExtraerVariable(_pro, "NombreDeSupervisor");
                                Spinner drpIngenieroDeIngenieroDeOperacionesDePP2 = FindViewById<Spinner>(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2);
                                for (int _supervisor = 1; _supervisor < drpIngenieroDeIngenieroDeOperacionesDePP2.Count; _supervisor++)
                                {
                                    if (FindViewById<Spinner>(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2).GetItemAtPosition(_supervisor).ToString().CompareTo(_nombreDeSupervisor) == 0)
                                    {
                                        _indiceParaSeleccionarProducto = _supervisor;
                                        break;
                                    }
                                }
                                FindViewById<Spinner>(Resource.Id.drpIngenieroDeIngenieroDeOperacionesDePP2).SetSelection(_indiceParaSeleccionarProducto);
                            }
                        }
                        #endregion
                        #region Parámetros de termoformado
                        ((EditText)FindViewById(Resource.Id.txtCiclosDeProduccionDeIngenieroDeOperacionesDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "CiclosDeProduccion");
                        ((EditText)FindViewById(Resource.Id.txtTiempoDeProduccionDeIngenieroDeOperacionesDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "TiempoDeProduccion");
                        ((EditText)FindViewById(Resource.Id.txtCantidadDeVasosDeIngenieroDeOperacionesDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "CantidadDeVasos");
                        ((EditText)FindViewById(Resource.Id.txtVelocidadCiclosMinutosDeIngenieroDeOperacionesDePP2)).Text = ExtraerVariable(_parametrosDeMaquina, "VelocidadCiclosPorMinuto");
                        #endregion
                        #region Ausencias
                        TableRow _trHeaderAusencias = (TableRow)((TableLayout)FindViewById(Resource.Id.tblAusenciasIngenieroDeOperacionesDePP2)).GetChildAt(0);
                        //TableRow _trFooterAusencias = (TableRow)((TableLayout)FindViewById(Resource.Id.tblAusenciasIngenieroDeOperacionesDePP2)).GetChildAt(
                        //    ((TableLayout)FindViewById(Resource.Id.tblAusenciasIngenieroDeOperacionesDePP2)).ChildCount - 1
                        //    );
                        ((TableLayout)FindViewById(Resource.Id.tblAusenciasIngenieroDeOperacionesDePP2)).RemoveAllViews();
                        ((TableLayout)FindViewById(Resource.Id.tblAusenciasIngenieroDeOperacionesDePP2)).AddView(_trHeaderAusencias);
                        //((TableLayout)FindViewById(Resource.Id.tblAusenciasIngenieroDeOperacionesDePP2)).AddView(_trFooterAusencias);
                        foreach (var _item in _ausencias.Split(new string[] { "<a:DTOAusencia>" }, StringSplitOptions.None))
                        {
                            string _ausencia = _item.IndexOf("</a:DTOAusencia>") > 0 ? _item.Substring(0, _item.IndexOf("</a:DTOAusencia>")) : "";

                            if (_ausencia != "")
                                AgregarLineaDeAusencia(
                                    ExtraerVariable(_ausencia, "NombreDeEmpleado"),
                                    ExtraerVariable(_ausencia, "TipoDeAusencia"),
                                    ExtraerVariable(_ausencia, "Id")
                                    );
                        }
                        #endregion
                        #region Materia Prima
                        TableRow _trHeaderMateriaPrima = (TableRow)((TableLayout)FindViewById(Resource.Id.tblControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).GetChildAt(0);
                        //TableRow _trFooterMateriaPrima = (TableRow)((TableLayout)FindViewById(Resource.Id.tblControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).GetChildAt(
                        //    ((TableLayout)FindViewById(Resource.Id.tblControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).ChildCount - 1
                        //    );
                        ((TableLayout)FindViewById(Resource.Id.tblControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).RemoveAllViews();
                        ((TableLayout)FindViewById(Resource.Id.tblControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).AddView(_trHeaderMateriaPrima);
                        //((TableLayout)FindViewById(Resource.Id.tblControlDeMateriaPrimaDeIngenieroDeOperacionesDePP2)).AddView(_trFooterMateriaPrima);
                        foreach (var _mp in _mps.Split(new string[] { "<a:DTOMateriaPrimaDeIngenieroDeOperacionesDePP2>" }, StringSplitOptions.None))
                        {
                            string _materiaPrima = _mp.IndexOf("</a:DTOMateriaPrimaDeIngenieroDeOperacionesDePP2>") > 0 ? _mp.Substring(0, _mp.IndexOf("</a:DTOMateriaPrimaDeIngenieroDeOperacionesDePP2>")) : "";

                            if (_materiaPrima != "")
                                AgregarLineaDeMateriaPrima(
                                    ExtraerVariable(_materiaPrima, "CodigoDeMateriaPrima"),
                                    ExtraerVariable(_materiaPrima, "NumeroDeEstibas"),
                                    ExtraerVariable(_materiaPrima, "Cubigbag"),
                                    ExtraerVariable(_materiaPrima, "Sacos"),
                                    ExtraerVariable(_materiaPrima, "Cantidad"),
                                    ExtraerVariable(_materiaPrima, "NumeroDeLote"),
                                    ExtraerVariable(_materiaPrima, "Id")
                                    );
                        }
                        #endregion
                        #region Peso promedio
                        TableRow _trHeaderPesosPromedio = (TableRow)((TableLayout)FindViewById(Resource.Id.tblControlDePesoPrimaDeIngenieroDeOperacionesDePP2)).GetChildAt(0);
                        //TableRow _trFooterPesosPromedio = (TableRow)((TableLayout)FindViewById(Resource.Id.tblControlDePesoPrimaDeIngenieroDeOperacionesDePP2)).GetChildAt(
                        //    ((TableLayout)FindViewById(Resource.Id.tblControlDePesoPrimaDeIngenieroDeOperacionesDePP2)).ChildCount - 1
                        //    );
                        ((TableLayout)FindViewById(Resource.Id.tblControlDePesoPrimaDeIngenieroDeOperacionesDePP2)).RemoveAllViews();
                        ((TableLayout)FindViewById(Resource.Id.tblControlDePesoPrimaDeIngenieroDeOperacionesDePP2)).AddView(_trHeaderPesosPromedio);
                        //((TableLayout)FindViewById(Resource.Id.tblControlDePesoPrimaDeIngenieroDeOperacionesDePP2)).AddView(_trFooterPesosPromedio);
                        foreach (var _peso in _pesos.Split(new string[] { "<a:DTOPesoPromedioIngenieroDeOperacionesDePP2>" }, StringSplitOptions.None))
                        {
                            string _pesaje = _peso.IndexOf("</a:DTOPesoPromedioIngenieroDeOperacionesDePP2>") > 0 ? _peso.Substring(0, _peso.IndexOf("</a:DTOPesoPromedioIngenieroDeOperacionesDePP2>")) : "";

                            if (_pesaje != "")
                                AgregarLineaDeControlDePesoPromedio(
                                    ExtraerVariable(_pesaje, "Pesaje"),
                                    ExtraerVariable(_pesaje, "CodigoDeProducto"),
                                    ExtraerVariable(_pesaje, "HoraDeMuestra").Substring(0, 5),
                                    ExtraerVariable(_pesaje, "VasosPorEstuche"),
                                    ExtraerVariable(_pesaje, "PesoDeEstuche"),
                                    ExtraerVariable(_pesaje, "PesoDeCaja"),
                                    ExtraerVariable(_pesaje, "Id")
                                    );
                        }
                        #endregion
                        #region Cartones
                        TableRow _trHeaderCarton = (TableRow)((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).GetChildAt(0);
                        //TableRow _trFooterCarton = (TableRow)((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).GetChildAt(
                        //    ((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).ChildCount - 1
                        //    );
                        ((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).RemoveAllViews();
                        ((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).AddView(_trHeaderCarton);
                        //((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).AddView(_trFooterCarton);
                        foreach (var _detalle in _detalles.Split(new string[] { "<a:DTOCartonBobinaDeIngenieroDeOperacionesDePP2>" }, StringSplitOptions.None))
                        {
                            string _det = _detalle.IndexOf("</a:DTOCartonBobinaDeIngenieroDeOperacionesDePP2>") > 0 ? _detalle.Substring(0, _detalle.IndexOf("</a:DTOCartonBobinaDeIngenieroDeOperacionesDePP2>")) : "";

                            if (_det != "")
                                AgregarLineaDeCarton(
                                    ExtraerVariable(_det, "Ubicacion"),
                                    ExtraerVariable(_det, "CodigoDeCartonBobina"),
                                    ExtraerVariable(_det, "Cantidad"),
                                    ExtraerVariable(_det, "NumeroDeLote"),
                                    ExtraerVariable(_det, "Id")
                                    );
                        }
                        #endregion
                        #region Bobinas
                        TableRow _trHeaderBobina = (TableRow)((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).GetChildAt(0);
                        //TableRow _trFooterBobina = (TableRow)((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).GetChildAt(
                        //    ((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).ChildCount - 1
                        //    );
                        ((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).RemoveAllViews();
                        ((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).AddView(_trHeaderBobina);
                        //((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).AddView(_trFooterBobina);
                        foreach (var _detalle in _detallesBobinas.Split(new string[] { "<a:DTOCartonBobinaDeIngenieroDeOperacionesDePP2>" }, StringSplitOptions.None))
                        {
                            string _det = _detalle.IndexOf("</a:DTOCartonBobinaDeIngenieroDeOperacionesDePP2>") > 0 ? _detalle.Substring(0, _detalle.IndexOf("</a:DTOCartonBobinaDeIngenieroDeOperacionesDePP2>")) : "";

                            if (_det != "")
                                AgregarLineaDeBobina(
                                    ExtraerVariable(_det, "Ubicacion"),
                                    ExtraerVariable(_det, "CodigoDeCartonBobina"),
                                    ExtraerVariable(_det, "Cantidad"),
                                    ExtraerVariable(_det, "NumeroDeLote"),
                                    ExtraerVariable(_det, "Id")
                                    );
                        }
                        #endregion
                        #region Devolucion de Cartones
                        TableRow _trHeaderDevolucionDeCarton = (TableRow)((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeCartonesDeIngenieroDeOperacionesDePP2)).GetChildAt(0);
                        //TableRow _trFooterCarton = (TableRow)((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).GetChildAt(
                        //    ((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).ChildCount - 1
                        //    );
                        ((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeCartonesDeIngenieroDeOperacionesDePP2)).RemoveAllViews();
                        ((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeCartonesDeIngenieroDeOperacionesDePP2)).AddView(_trHeaderDevolucionDeCarton);
                        //((TableLayout)FindViewById(Resource.Id.tblCartonesDeIngenieroDeOperacionesDePP2)).AddView(_trFooterCarton);
                        foreach (var _detalle in _detallesDevolucionesDeCarton.Split(new string[] { "<a:DTOCartonBobinaDeIngenieroDeOperacionesDePP2>" }, StringSplitOptions.None))
                        {
                            string _det = _detalle.IndexOf("</a:DTOCartonBobinaDeIngenieroDeOperacionesDePP2>") > 0 ? _detalle.Substring(0, _detalle.IndexOf("</a:DTOCartonBobinaDeIngenieroDeOperacionesDePP2>")) : "";

                            if (_det != "")
                                AgregarLineaDeDevolucionDeCarton(
                                    ExtraerVariable(_det, "Ubicacion"),
                                    ExtraerVariable(_det, "CodigoDeCartonBobina"),
                                    ExtraerVariable(_det, "Cantidad"),
                                    ExtraerVariable(_det, "NumeroDeLote"),
                                    ExtraerVariable(_det, "Id")
                                    );
                        }
                        #endregion
                        #region Devolucion de Bobinas
                        TableRow _trHeaderDevolucionBobina = (TableRow)((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeBobinasDeIngenieroDeOperacionesDePP2)).GetChildAt(0);
                        //TableRow _trFooterBobina = (TableRow)((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).GetChildAt(
                        //    ((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).ChildCount - 1
                        //    );
                        ((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeBobinasDeIngenieroDeOperacionesDePP2)).RemoveAllViews();
                        ((TableLayout)FindViewById(Resource.Id.tblDevolucionesDeBobinasDeIngenieroDeOperacionesDePP2)).AddView(_trHeaderDevolucionBobina);
                        //((TableLayout)FindViewById(Resource.Id.tblBobinasDeIngenieroDeOperacionesDePP2)).AddView(_trFooterBobina);
                        foreach (var _detalle in _detallesDevolucionesDeBobinas.Split(new string[] { "<a:DTOCartonBobinaDeIngenieroDeOperacionesDePP2>" }, StringSplitOptions.None))
                        {
                            string _det = _detalle.IndexOf("</a:DTOCartonBobinaDeIngenieroDeOperacionesDePP2>") > 0 ? _detalle.Substring(0, _detalle.IndexOf("</a:DTOCartonBobinaDeIngenieroDeOperacionesDePP2>")) : "";

                            if (_det != "")
                                AgregarLineaDeDevolucionDeBobina(
                                    ExtraerVariable(_det, "Ubicacion"),
                                    ExtraerVariable(_det, "CodigoDeCartonBobina"),
                                    ExtraerVariable(_det, "Cantidad"),
                                    ExtraerVariable(_det, "NumeroDeLote"),
                                    ExtraerVariable(_det, "Id")
                                    );
                        }
                        #endregion
                        #region Desperdicio
                        FindViewById<EditText>(Resource.Id.txtLaminaParaMolerDeIngenieroDeOperacionesDePP2).Text = ExtraerVariable(_desperdicio, "DesperdicioKgDeMateriaPrimaLamina");
                        FindViewById<EditText>(Resource.Id.txtVasosParaMolerDeIngenieroDeOperacionesDePP2).Text = ExtraerVariable(_desperdicio, "DesperdicioKgDeMateriaPrimaVasos");
                        FindViewById<EditText>(Resource.Id.txtTortaDeIngenieroDeOperacionesDePP2).Text = ExtraerVariable(_desperdicio, "DesperdicioKgDeMateriaPrimaTorta");
                        FindViewById<EditText>(Resource.Id.txtBobinasDeResiduoDeIngenieroDeOperacionesDePP2).Text = ExtraerVariable(_desperdicio, "DesperdicioKgDeEmpaqueBobina");
                        FindViewById<EditText>(Resource.Id.txtEmpaquesMalosDeIngenieroDeOperacionesDePP2).Text = ExtraerVariable(_desperdicio, "DesperdicioKgDeEmpaqueMalo");
                        FindViewById<EditText>(Resource.Id.txtManejoInternoDeIngenieroDeOperacionesDePP2).Text = ExtraerVariable(_desperdicio, "DesperdicioCartonesManejoInterno");
                        FindViewById<EditText>(Resource.Id.txtCartonesDespegadosDeIngenieroDeOperacionesDePP2).Text = ExtraerVariable(_desperdicio, "InsumosNoConformeCartonesDespegado");
                        FindViewById<EditText>(Resource.Id.txtCartonesDecoloradosDeIngenieroDeOperacionesDePP2).Text = ExtraerVariable(_desperdicio, "InsumosNoConformeCartonesDecolorado");
                        FindViewById<EditText>(Resource.Id.txtNumeroDeLoteDeCartonesNoConformesDeIngenieroDeOperacionesDePP2).Text = ExtraerVariable(_desperdicio, "InsumosNoConformeCartonesNumeroDeLote");
                        FindViewById<EditText>(Resource.Id.txtCantidadDeBobinasDeIngenieroDeOperacionesDePP2).Text = ExtraerVariable(_desperdicio, "InsumosNoConformeBobinaCantidad");
                        FindViewById<EditText>(Resource.Id.txtPesoKGDeIngenieroDeOperacionesDePP2).Text = ExtraerVariable(_desperdicio, "InsumosNoConformeBobinaPeso");
                        FindViewById<EditText>(Resource.Id.txtNumeroDeLoteDeBobinasParaEmpaqueDeIngenieroDeOperacionesDePP2).Text = ExtraerVariable(_desperdicio, "InsumosNoConformeBobinaNumeroDeLote");
                        FindViewById<CheckBox>(Resource.Id.chkOtraBobinaFuncionoDeIngenieroDeOperacionesDePP2).Checked = ExtraerVariable(_desperdicio, "InsumosNoConformeBobinaOtraBobina").ToLower() == "true";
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
            }
        }

        private void LlenarListaDeColor()
        {
            _colores.AddRange(new Color[]
            {
                Color.AliceBlue,
                Color.AntiqueWhite,
                Color.Aqua,
                Color.Aquamarine,
                Color.Azure,
                Color.Beige,
                Color.Bisque,
                Color.Black,
                Color.BlanchedAlmond,
                Color.Blue,
                Color.BlueViolet,
                Color.Brown,
                Color.BurlyWood,
                Color.CadetBlue,
                Color.Chartreuse,
                Color.Chocolate,
                Color.Coral,
                Color.CornflowerBlue,
                Color.Cornsilk,
                Color.Crimson,
                Color.Cyan,
                Color.DarkBlue,
                Color.DarkCyan,
                Color.DarkGoldenrod,
                Color.DarkGray,
                Color.DarkGreen,
                Color.DarkKhaki,
                Color.DarkMagenta,
                Color.DarkOliveGreen,
                Color.DarkOrange,
                Color.DarkOrchid,
                Color.DarkRed,
                Color.DeepPink,
                Color.DarkSalmon,
                Color.DarkSeaGreen,
                Color.DarkSlateBlue,
                Color.DarkSlateGray,
                Color.DarkTurquoise,
                Color.DarkViolet,
                Color.DeepPink,
                Color.DeepSkyBlue,
                Color.DimGray,
                Color.DodgerBlue,
                Color.Firebrick,
                Color.FloralWhite,
                Color.ForestGreen,
                Color.Fuchsia,
                Color.Gainsboro,
                Color.GhostWhite,
                Color.Gold,
                Color.Goldenrod,
                Color.Gray,
                Color.Green,
                Color.GreenYellow,
                Color.Honeydew,
                Color.HotPink,
                Color.IndianRed,
                Color.Indigo,
                Color.Ivory,
                Color.Khaki,
                Color.Lavender,
                Color.LavenderBlush,
                Color.LawnGreen,
                Color.LemonChiffon,
                Color.LightBlue,
                Color.LightCoral,
                Color.LightCyan,
                Color.LightGoldenrodYellow,
                Color.LightGray,
                Color.LightGreen,
                Color.LightPink,
                Color.LightSalmon,
                Color.LightSeaGreen,
                Color.LightSkyBlue,
                Color.LightSlateGray,
                Color.LightSteelBlue,
                Color.LightYellow,
                Color.Lime,
                Color.LimeGreen,
                Color.Linen,
                Color.Magenta,
                Color.Maroon,
                Color.MediumAquamarine,
                Color.MediumBlue,
                Color.MediumOrchid,
                Color.MediumPurple,
                Color.MediumSeaGreen,
                Color.MediumSlateBlue,
                Color.MediumSpringGreen,
                Color.MediumTurquoise,
                Color.MediumVioletRed,
                Color.MidnightBlue,
                Color.MintCream,
                Color.MistyRose,
                Color.Moccasin,
                Color.NavajoWhite,
                Color.Navy,
                Color.OldLace,
                Color.Olive,
                Color.OliveDrab,
                Color.Orange,
                Color.OrangeRed,
                Color.Orchid,
                Color.PaleGoldenrod,
                Color.PaleGreen,
                Color.PaleTurquoise,
                Color.PaleVioletRed,
                Color.PapayaWhip,
                Color.PeachPuff,
                Color.Peru,
                Color.Pink,
                Color.Plum,
                Color.PowderBlue,
                Color.Purple,
                Color.Red,
                Color.RosyBrown,
                Color.RoyalBlue,
                Color.SaddleBrown,
                Color.Salmon,
                Color.SandyBrown,
                Color.SeaGreen,
                Color.SeaShell,
                Color.Sienna,
                Color.Silver,
                Color.SkyBlue,
                Color.SlateBlue,
                Color.SlateGray,
                Color.Snow,
                Color.SpringGreen,
                Color.SteelBlue,
                Color.Tan,
                Color.Teal,
                Color.Thistle,
                Color.Tomato,
                Color.Turquoise,
                Color.Violet,
                Color.Wheat,
                Color.White,
                Color.WhiteSmoke,
                Color.Yellow,
                Color.YellowGreen
            });
        }
    }

    class invPasillo
    {
        public invPasillo()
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

        private string _codigoDePasillo;
        public string CodigoDePasillo
        {
            get { return _codigoDePasillo; }
            set { _codigoDePasillo = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private bool _activo;
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; }
        }

        private int? _idAlmacen;
        public int? IdAlmacen
        {
            get { return _idAlmacen; }
            set { _idAlmacen = value; }
        }

        private int _inicioY;
        public int InicioY
        {
            get { return _inicioY; }
            set { _inicioY = value; }
        }

        private int _inicioX;
        public int InicioX
        {
            get { return _inicioX; }
            set { _inicioX = value; }
        }

        private bool _izquierdaDerecha;
        public bool IzquierdaDerecha
        {
            get { return _izquierdaDerecha; }
            set { _izquierdaDerecha = value; }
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