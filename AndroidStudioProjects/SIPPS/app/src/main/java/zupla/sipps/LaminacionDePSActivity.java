package zupla.sipps;

import android.app.Activity;
import android.app.DatePickerDialog;
import android.app.ProgressDialog;
import android.app.TimePickerDialog;
import android.content.Context;
import android.content.res.ColorStateList;
import android.os.AsyncTask;
import android.os.Bundle;
import android.os.Handler;
import android.text.InputType;
import android.text.format.Time;
import android.text.method.DigitsKeyListener;
import android.view.KeyEvent;
import android.view.View;
import android.view.inputmethod.InputMethodManager;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.DatePicker;
import android.widget.EditText;
import android.widget.FrameLayout;
import android.widget.ImageButton;
import android.widget.LinearLayout;
import android.widget.ListView;
import android.widget.Spinner;
import android.widget.TableLayout;
import android.widget.TableRow;
import android.widget.TextView;
import android.widget.TimePicker;
import android.widget.Toast;

import org.ksoap2.SoapEnvelope;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;
import org.ksoap2.serialization.SoapPrimitive;
import org.ksoap2.serialization.SoapSerializationEnvelope;
import org.ksoap2.transport.HttpTransportSE;

import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.Date;
import java.util.List;
import java.util.Locale;

public class LaminacionDePSActivity extends Activity {
    private TimePickerDialog seleccionadorDeHora;
    private DatePickerDialog fromDatePickerDialog;
    private SimpleDateFormat dateFormatter;
    private Handler mHandler = new Handler();
    private final String[] opciones = {
            "Parámetros de laminadora",
            "Bobinas",
            "Control de temperatura",
            "Control de Materia Prima",
            "Desperdicio"
    };
    TextView _lblInfo;
    ProgressDialog _ventanaDeProgreso;
    int _llamadasAServiciosWEB = 0;
    boolean _enterEnCasillaManejado = false;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_laminacion_de_ps);
        _lblInfo = (TextView) findViewById(R.id.lblInfo);
        _ventanaDeProgreso = new ProgressDialog(this, R.style.TemaVentanaDeProgreso);
        dateFormatter = new SimpleDateFormat("dd/MM/yyyy", Locale.US);

        EstablecerFechaPorDefecto();
        HacerInvisibleLosFrames();
        ObtenerListasDeTurnosLaminadorasOperadoresYProductos();
        CargarLaListaDeOpcionesYSusAcciones();

        //// agrega el listener para que se muestre el datePicker
        findViewById(R.id.txtFechaLaminacionDePS).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                fromDatePickerDialog.show();
            }
        });
        Calendar newCalendar = Calendar.getInstance();
        fromDatePickerDialog = new DatePickerDialog(this, new DatePickerDialog.OnDateSetListener() {
            public void onDateSet(DatePicker view, int year, int monthOfYear, int dayOfMonth) {
                Calendar newDate = Calendar.getInstance();
                newDate.set(year, monthOfYear, dayOfMonth);
                ((EditText) findViewById(R.id.txtFechaLaminacionDePS)).setText(dateFormatter.format(newDate.getTime()));

                ObtenerOperadoresLaminacion _operadores = new ObtenerOperadoresLaminacion();
                try {
                    _operadores.execute("1");
                    if(_operadores.Excepcion != "") {
                        MostrarMensajeDeErrorPorPantalla(_operadores.Excepcion);
                    }
                } catch (Exception ex) {
                    //MostrarMensajeDeError(_productos.Excepcion, true);
                }
            }
        },newCalendar.get(Calendar.YEAR), newCalendar.get(Calendar.MONTH), newCalendar.get(Calendar.DAY_OF_MONTH));

        AgregarListenerEnBotonSalir();
        AgregarListenerEnBotonConsultar();
        AgregarListenerEnBotonAgregarParametros();
        AgregarListanerEnBotonAgregarBobina();
        AgregarListenerEnZonasDeTemperatura();
        AgregarListenerEnCuadrosDeTextosDeControlDeMateriaPrima();
        AgregarListenerEnBotonAgregarDesperdicio();
        AgregarListenerEnBotonAgregarLoteDeColoranteYPS();
    }

    //region Desperdidio
    private void AgregarListenerEnBotonAgregarDesperdicio() {
        findViewById(R.id.btnAgregarTortaDeLaminacionDePS).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeDesperdicio("", "", "");
            }
        });
    }

    private void AgregarLineaDeDesperdicio(
            String pNumero, String pPeso, final String pId
    ) {
        TableRow _tr = new TableRow(this);
        LinearLayout _ll = new LinearLayout(this);

        EditText txtNumero = new EditText(this);
        txtNumero.setWidth(60);
        txtNumero.setBackgroundResource(R.drawable.cell_shape);
        txtNumero.setText(pNumero);
        txtNumero.setKeyListener(new DigitsKeyListener(false, true));
        txtNumero.setTextSize(20);
        EditText txtPeso = new EditText(this);
        txtPeso.setWidth(100);
        txtPeso.setBackgroundResource(R.drawable.cell_shape);
        txtPeso.setText(pPeso);
        txtPeso.setPadding(10, 0, 0, 0);
        txtPeso.setTextSize(20);
        txtPeso.setSingleLine(true);
        ImageButton btnEliminarDesperdicioDeLaminacionDePS = new ImageButton(this);
        btnEliminarDesperdicioDeLaminacionDePS.setContentDescription(pId);
        btnEliminarDesperdicioDeLaminacionDePS.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarDesperdicioDeLaminacionDePS.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarDesperdicioDeLaminacionDePS.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeDesperdicioDeLaminacionDePS(
                        pId
                );
            }
        });

        //// agrega los manejadores para actualizar la base de datos
        txtNumero.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConDesperdicioDeLaminacionDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        txtPeso.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConDesperdicioDeLaminacionDePS(_tr);
                    return true;
                }
                return false;
            }
        });

        //_ll.addView(txtNumero);
        _ll.addView(txtPeso);
        _ll.addView(btnEliminarDesperdicioDeLaminacionDePS);

        _tr.addView(_ll);

        ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePS)).addView(
                _tr, ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePS)).getChildCount() -1);
    }

    private void BorrarRegistroDeDesperdicioDeLaminacionDePS(String pId) {
        if (!pId.equals("")) {
            String _exp;
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarDesperdicioDeLaminacionDePS _desperdicio = new BorrarDesperdicioDeLaminacionDePS();
            try {
                _desperdicio.execute(pId);
                if (!_desperdicio.Excepcion.equals("")) {
                    _exp = _desperdicio.Excepcion;
                    MostrarMensajeDeError(_exp, false);
                } else {
                    _lblInfo.setText("Listo");
                    _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));
                }
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    private void ActualizarBaseDeDatosConDesperdicioDeLaminacionDePS(TableRow pTr) {
        if(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString() != ""
                ) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarDesperdicioDeLaminacionDePS _desperdicio = new ActualizarDesperdicioDeLaminacionDePS();
            try {
                _desperdicio.execute(
                        ((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedView()).getText().toString(),
                        "0",
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0 )).getText().toString(),
                        "usuarioDePS"
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    class BorrarDesperdicioDeLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        //boolean resp = false;
        //private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/BorrarDesperdicioDeLaminacionDePS";
            OPERATION_NAME = "BorrarDesperdicioDeLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo pCodigoDeDesperdicio = new PropertyInfo();
            pCodigoDeDesperdicio.setName("pId");
            pCodigoDeDesperdicio.setValue(params[0]);

            request.addProperty(pCodigoDeDesperdicio);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                envelope.getResponse();
            }
            catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(!Excepcion.equals("")){
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
                    CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ActualizarDesperdicioDeLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        //boolean resp = false;
        //private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarDesperdicioDeLaminacionDePS";
            OPERATION_NAME = "ActualizarDesperdicioDeLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroCodigoDeOperador = new PropertyInfo();
            _parametroCodigoDeOperador.setName("pNombreDeOperador");
            _parametroCodigoDeOperador.setValue(params[3]);
            PropertyInfo _parametroNumero = new PropertyInfo();
            _parametroNumero.setName("pNumero");
            _parametroNumero.setValue(params[4]);
            PropertyInfo _parametroPeso = new PropertyInfo();
            _parametroPeso.setName("pPeso");
            _parametroPeso.setValue(params[5]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[6]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador);
            request.addProperty(_parametroNumero);
            request.addProperty(_parametroPeso);
            request.addProperty(_parametroUsuario);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                envelope.getResponse();
            } catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if (!Excepcion.equals("")) {
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
                    CerrarVentanaDeProgreso("");
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerDesperdicioDeLaminacionDePS extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[50];
        //String response = "";
        //boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerDesperdicioDeLaminacionDePS";
            OPERATION_NAME = "ObtenerDesperdicioDeLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                _cantidadDeRegistrosDevueltos = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                    response[i] = x.getProperty(i).toString();
                }
            } catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if (!Excepcion.equals("")) {
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
                    CerrarVentanaDeProgreso("");
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePS)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePS)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePS)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePS)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));
                            String _numero = result[i].substring(result[i].indexOf("Numero=") + 7)
                                    .substring(0, result[i].substring(result[i].indexOf("Numero=") + 7).indexOf(";"));
                            String _peso = result[i].substring(result[i].indexOf("Peso=") + 5)
                                    .substring(0, result[i].substring(result[i].indexOf("Peso=") + 5).indexOf(";"));

                            AgregarLineaDeDesperdicio(
                                    _numero,
                                    _peso,
                                    _id
                            );
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }
    //endregion

    private void EstablecerFechaPorDefecto() {
        Calendar _cal = Calendar.getInstance();
        if(_cal.get(Calendar.HOUR_OF_DAY) <= 6) {
            ((EditText) findViewById(R.id.txtFechaLaminacionDePS)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1)) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        }
        else {
            ((EditText) findViewById(R.id.txtFechaLaminacionDePS)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH)) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH))) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        }
    }

    private void HacerInvisibleLosFrames() {
        findViewById(R.id.fraParametrosLaminadoraDePS).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraBobinaDeLaminacionPS).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraControlDeTemperaturaDeLaminacionPS).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraControlDeMateriaPrimaDeLaminacionPS).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraDesperdicioDeLaminacionDePS).setVisibility(View.INVISIBLE);
    }

    private void ObtenerListasDeTurnosLaminadorasOperadoresYProductos() {
        ObtenerTurnos _turnos = new ObtenerTurnos();
        ObtenerLaminadoras _laminadoras = new ObtenerLaminadoras();
        ObtenerOperadoresLaminacion _operadores = new ObtenerOperadoresLaminacion();
        ObtenerProductos _productos = new ObtenerProductos();
        try {
            _turnos.execute("null");
            if(_turnos.Excepcion != "") {
                MostrarMensajeDeError(_turnos.Excepcion, false);
            }
            _laminadoras.execute("1");
            if(_laminadoras.Excepcion != "") {
                MostrarMensajeDeErrorPorPantalla(_laminadoras.Excepcion);
            }
            _operadores.execute("1");
            if(_operadores.Excepcion != "") {
                MostrarMensajeDeErrorPorPantalla(_operadores.Excepcion);
            }
            _productos.execute("1");
            if(_productos.Excepcion != "") {
                MostrarMensajeDeErrorPorPantalla(_productos.Excepcion);
            }
        } catch (Exception ex) {
            //MostrarMensajeDeError(_productos.Excepcion, true);
        }
    }

    private void MostrarMensajeDeErrorPorPantalla(String pExcepcion){
        Toast.makeText(LaminacionDePSActivity.this, pExcepcion, Toast.LENGTH_LONG).show();
    }

    private void MostrarMensajeDeError(String pExcepcion, boolean pInforError){
        _lblInfo.setText(pExcepcion);
        if(pInforError) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
        } else {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaError));
        }
    }

    private void CargarLaListaDeOpcionesYSusAcciones() {
        final ListView lstOpciones = (ListView) findViewById(R.id.lstOpcionesDeLaminacionDePS);

        lstOpciones.setAdapter(new ArrayAdapter<String>(this, R.layout.item_de_lista_de_opciones, android.R.id.text1, opciones));
        lstOpciones.setOnItemClickListener(new AdapterView.OnItemClickListener() {
            @Override
            public void onItemClick(AdapterView<?> arg0, View arg1, int arg2, long arg3) {
                Enums.OpcionesDeCuerpo _opc = Enums.OpcionesDeCuerpo.valueOf(opciones[arg2].replace(" ", "_"));
                switch (_opc) {
                    case Parámetros_de_laminadora:
                        HacerVisibleFrameSeleccionado(R.id.fraParametrosLaminadoraDePS);
                        break;
                    case Bobinas:
                        HacerVisibleFrameSeleccionado(R.id.fraBobinaDeLaminacionPS);
                        break;
                    case Control_de_temperatura:
                        HacerVisibleFrameSeleccionado(R.id.fraControlDeTemperaturaDeLaminacionPS);
                        break;
                    case Control_de_Materia_Prima:
                        HacerVisibleFrameSeleccionado(R.id.fraControlDeMateriaPrimaDeLaminacionPS);
                        break;
                    case Desperdicio:
                        HacerVisibleFrameSeleccionado(R.id.fraDesperdicioDeLaminacionDePS);
                        break;
                }
            }
        });
    }

    private void HacerVisibleFrameSeleccionado(int pView){
        findViewById(R.id.fraParametrosLaminadoraDePS).setVisibility(R.id.fraParametrosLaminadoraDePS == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraBobinaDeLaminacionPS).setVisibility(R.id.fraBobinaDeLaminacionPS == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraControlDeTemperaturaDeLaminacionPS).setVisibility(R.id.fraControlDeTemperaturaDeLaminacionPS == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraControlDeMateriaPrimaDeLaminacionPS).setVisibility(R.id.fraControlDeMateriaPrimaDeLaminacionPS == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraDesperdicioDeLaminacionDePS).setVisibility(R.id.fraDesperdicioDeLaminacionDePS == pView ? View.VISIBLE : View.GONE);
    }

    private void AgregarListenerEnBotonSalir() {
        findViewById(R.id.btnSalirDeLaminacionDePS).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                finish();
            }
        });
    }

    private void AgregarListenerEnBotonConsultar() {
        findViewById(R.id.btnConsultarLaminacionDePS).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                if(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString().compareTo("") == 0 ||
                        ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedItemPosition() <= 0 ||
                        ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedItemPosition() <= 0 ||
                        ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedItemPosition() <= 0) {
                    return;
                }
                String _exp = "";

                /*((EditText) findViewById(R.id.txtMuestra1ExtremoIzq)).setText("");
                ((EditText) findViewById(R.id.txtMuestra1Cen)).setText("");
                ((EditText) findViewById(R.id.txtMuestra1ExtremoDer)).setText("");
                ((EditText) findViewById(R.id.txtMuestra2ExtremoIzq)).setText("");
                ((EditText) findViewById(R.id.txtMuestra2Cen)).setText("");
                ((EditText) findViewById(R.id.txtMuestra2ExtremoDer)).setText("");
                ((EditText) findViewById(R.id.txtMuestra3ExtremoIzq)).setText("");
                ((EditText) findViewById(R.id.txtMuestra3Cen)).setText("");
                ((EditText) findViewById(R.id.txtMuestra3ExtremoDer)).setText("");*/

                String _fecha = ((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString();
                String _turno = ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString();
                String _laminadora = ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString();
                String _operador = ((TextView) ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedView()).getText().toString();

                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                //// obtener datos del día, turno y laminadora especificado
                ObtenerParametrosDeLaminadora _parametros = new ObtenerParametrosDeLaminadora();
                ObtenerBobinasDeLaminacionDePS _bobinasDeLaminacionDePS = new ObtenerBobinasDeLaminacionDePS();
                ObtenerTemperaturasDeLaminacionDePS _temperaturasDeLaminacionDePS = new ObtenerTemperaturasDeLaminacionDePS();
                ObtenerSacosEstibasDeLaminacionDePS _sacosYEstibas = new ObtenerSacosEstibasDeLaminacionDePS();
                ObtenerLotesColoranteYPSDeLaminacionDePS _lotes = new ObtenerLotesColoranteYPSDeLaminacionDePS();
                ObtenerDesperdicioDeLaminacionDePS _desperdicioDeLaminacionDePS = new ObtenerDesperdicioDeLaminacionDePS();
                try {
                    _parametros.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedView()).getText().toString());
                    _bobinasDeLaminacionDePS.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedView()).getText().toString());
                    _temperaturasDeLaminacionDePS.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedView()).getText().toString());
                    _sacosYEstibas.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedView()).getText().toString());
                    _lotes.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedView()).getText().toString());
                    _desperdicioDeLaminacionDePS.execute(
                            ((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedView()).getText().toString());
                } catch (Exception ex) {
                    MostrarMensajeDeError(ex.getMessage(), true);
                }
            }
        });
    }

    private void AgregarListenerEnBotonAgregarParametros() {
        findViewById(R.id.btnAgregarParametrosLaminacionDePS).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeParametros("", "", "", "", "", "", "", "0");
            }
        });
    }

    private void AgregarLineaDeParametros(String pNumeroDeBobina, String pCodigoDeProducto,
                                          String pVelocidadDePulido, String pVelocidadDeGoma, String pVelocidadDeBomba,
                                          String pPresionDeBomba, String pPotenciaDeMotor, String pId) {
        TableRow _tr = new TableRow(LaminacionDePSActivity.this);
        LinearLayout _ll = new LinearLayout(LaminacionDePSActivity.this);

        //// crea los controles
        final EditText txtNumero = new EditText(LaminacionDePSActivity.this);
        txtNumero.setWidth(45);
        txtNumero.setBackgroundResource(R.drawable.cell_shape);
        txtNumero.setInputType(InputType.TYPE_CLASS_NUMBER);
        txtNumero.setText(pNumeroDeBobina);
        txtNumero.setTextSize(20);
        final Spinner drpProductos = new Spinner(LaminacionDePSActivity.this);
        drpProductos.setMinimumWidth(180);
        drpProductos.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _productos = new ArrayList<String>();
        for (int _producto = 0; _producto < ((Spinner) findViewById(R.id.drpProductosLaminacionDePS)).getCount(); _producto++) {
            _productos.add(((Spinner) findViewById(R.id.drpProductosLaminacionDePS)).getItemAtPosition(_producto).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<String>(LaminacionDePSActivity.this,
                android.R.layout.simple_spinner_item, _productos);
        dataAdapter2.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpProductos.setAdapter(dataAdapter2);
        int _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpProductos.getCount(); _item++) {

            if ( drpProductos.getItemAtPosition(_item).toString().compareTo(pCodigoDeProducto) == 0){
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpProductos.setSelection(_indiceParaSeleccionar);
        EditText txtVelocidadDePulido = new EditText(LaminacionDePSActivity.this);
        txtVelocidadDePulido.setWidth(150);
        txtVelocidadDePulido.setBackgroundResource(R.drawable.cell_shape);
        txtVelocidadDePulido.setKeyListener(new DigitsKeyListener(false, true));
        txtVelocidadDePulido.setText(pVelocidadDePulido);
        txtVelocidadDePulido.setTextSize(20);
        EditText txtVelocidadDeGoma = new EditText(LaminacionDePSActivity.this);
        txtVelocidadDeGoma.setWidth(150);
        txtVelocidadDeGoma.setBackgroundResource(R.drawable.cell_shape);
        txtVelocidadDeGoma.setKeyListener(new DigitsKeyListener(false, true));
        txtVelocidadDeGoma.setText(pVelocidadDeGoma);
        txtVelocidadDeGoma.setTextSize(20);
        EditText txtVelocidadDeBomba = new EditText(LaminacionDePSActivity.this);
        txtVelocidadDeBomba.setWidth(160);
        txtVelocidadDeBomba.setBackgroundResource(R.drawable.cell_shape);
        txtVelocidadDeBomba.setKeyListener(new DigitsKeyListener(false, true));
        txtVelocidadDeBomba.setText(pVelocidadDeBomba);
        txtVelocidadDeBomba.setTextSize(20);
        EditText txtPresionDeBomba = new EditText(LaminacionDePSActivity.this);
        txtPresionDeBomba.setWidth(175);
        txtPresionDeBomba.setBackgroundResource(R.drawable.cell_shape);
        txtPresionDeBomba.setKeyListener(new DigitsKeyListener(false, true));
        txtPresionDeBomba.setText(pPresionDeBomba);
        txtPresionDeBomba.setTextSize(20);
        EditText txtPotenciaDelMotor = new EditText(LaminacionDePSActivity.this);
        txtPotenciaDelMotor.setWidth(150);
        txtPotenciaDelMotor.setBackgroundResource(R.drawable.cell_shape);
        txtPotenciaDelMotor.setKeyListener(new DigitsKeyListener(false, true));
        txtPotenciaDelMotor.setText(pPotenciaDeMotor);
        txtPotenciaDelMotor.setTextSize(20);
        EditText txtId = new EditText(LaminacionDePSActivity.this);
        txtId.setVisibility(View.GONE);
        txtId.setText(pId);

        //// agrega los manejadores para actualizar la base de datos
        txtNumero.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConParametrosDeLaminacionDePS(_tr);
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        txtVelocidadDePulido.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConParametrosDeLaminacionDePS(_tr);
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        txtVelocidadDeGoma.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConParametrosDeLaminacionDePS(_tr);
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        txtVelocidadDeBomba.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConParametrosDeLaminacionDePS(_tr);
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        txtPresionDeBomba.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConParametrosDeLaminacionDePS(_tr);
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        txtPotenciaDelMotor.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConParametrosDeLaminacionDePS(_tr);
                    return true;
                }
                else {
                    return false;
                }
            }
        });

        //// agrega los controles al LinearLayout
        _ll.addView(txtNumero);
        _ll.addView(drpProductos);
        _ll.addView(txtVelocidadDePulido);
        _ll.addView(txtVelocidadDeGoma);
        _ll.addView(txtVelocidadDeBomba);
        _ll.addView(txtPresionDeBomba);
        _ll.addView(txtPotenciaDelMotor);
        _ll.addView(txtId);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblParametrosLaminacionDePS)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblParametrosLaminacionDePS)).getChildCount() - 1);

        //// pone en blanco todos los TextViews
        /*((EditText) findViewById(R.id.txtMuestra1ExtremoIzq)).setText("");
        ((EditText) findViewById(R.id.txtMuestra1Cen)).setText("");
        ((EditText) findViewById(R.id.txtMuestra1ExtremoDer)).setText("");
        ((EditText) findViewById(R.id.txtMuestra2ExtremoIzq)).setText("");
        ((EditText) findViewById(R.id.txtMuestra2Cen)).setText("");
        ((EditText) findViewById(R.id.txtMuestra2ExtremoDer)).setText("");
        ((EditText) findViewById(R.id.txtMuestra3ExtremoIzq)).setText("");
        ((EditText) findViewById(R.id.txtMuestra3Cen)).setText("");
        ((EditText) findViewById(R.id.txtMuestra3ExtremoDer)).setText("");*/

        ((EditText) findViewById(R.id.txtZona1TunelDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona2TunelDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona3TunelDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona4TunelDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona5TunelDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona1PlatoDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona2PlatoDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona3PlatoDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona4PlatoDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona5PlatoDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona1CabezalDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona2CabezalDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona3CabezalDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona4CabezalDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona5CabezalDePS)).setText("");

        ((EditText) findViewById(R.id.txtSacosUtilizadosLaminacionDePS)).setText("");
        ((EditText) findViewById(R.id.txtEstibasSacadasLaminacionDePS)).setText("");
        ((EditText) findViewById(R.id.txtSacosPSUtilizadosLaminacionDePS)).setText("");
    }

    private void AgregarListanerEnBotonAgregarBobina() {
        /*((EditText) findViewById(R.id.txtMuestra1ExtremoIzq)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66) {
                    OcultarKeyboard(v);

                    TableLayout _tbl = (TableLayout) findViewById(R.id.tblBobinasLaminacionDePS);
                    for (int _linea = 1; _linea < _tbl.getChildCount() - 1; _linea++) {
                        if(((Button) ((LinearLayout) ((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)).getText().toString() ==
                                "*") {
                            ActualizarBaseDeDatosConBobinaDeLaminacionDePS((TableRow)_tbl.getChildAt(_linea));
                        }
                    }
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtMuestra1Cen)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66) {
                    OcultarKeyboard(v);

                    TableLayout _tbl = (TableLayout) findViewById(R.id.tblBobinasLaminacionDePS);
                    for (int _linea = 1; _linea < _tbl.getChildCount() - 1; _linea++) {
                        if(((Button) ((LinearLayout) ((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)).getText().toString() ==
                                "*") {
                            ActualizarBaseDeDatosConBobinaDeLaminacionDePS((TableRow)_tbl.getChildAt(_linea));
                        }
                    }
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtMuestra1ExtremoDer)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66) {
                    OcultarKeyboard(v);

                    TableLayout _tbl = (TableLayout) findViewById(R.id.tblBobinasLaminacionDePS);
                    for (int _linea = 1; _linea < _tbl.getChildCount() - 1; _linea++) {
                        if(((Button) ((LinearLayout) ((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)).getText().toString() ==
                                "*") {
                            ActualizarBaseDeDatosConBobinaDeLaminacionDePS((TableRow)_tbl.getChildAt(_linea));
                        }
                    }
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtMuestra2ExtremoIzq)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66) {
                    OcultarKeyboard(v);

                    TableLayout _tbl = (TableLayout) findViewById(R.id.tblBobinasLaminacionDePS);
                    for (int _linea = 1; _linea < _tbl.getChildCount() - 1; _linea++) {
                        if(((Button) ((LinearLayout) ((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)).getText().toString() ==
                                "*") {
                            ActualizarBaseDeDatosConBobinaDeLaminacionDePS((TableRow)_tbl.getChildAt(_linea));
                        }
                    }
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtMuestra2Cen)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66) {
                    OcultarKeyboard(v);

                    TableLayout _tbl = (TableLayout) findViewById(R.id.tblBobinasLaminacionDePS);
                    for (int _linea = 1; _linea < _tbl.getChildCount() - 1; _linea++) {
                        if(((Button) ((LinearLayout) ((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)).getText().toString() ==
                                "*") {
                            ActualizarBaseDeDatosConBobinaDeLaminacionDePS((TableRow)_tbl.getChildAt(_linea));
                        }
                    }
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtMuestra2ExtremoDer)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66) {
                    OcultarKeyboard(v);

                    TableLayout _tbl = (TableLayout) findViewById(R.id.tblBobinasLaminacionDePS);
                    for (int _linea = 1; _linea < _tbl.getChildCount() - 1; _linea++) {
                        if(((Button) ((LinearLayout) ((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)).getText().toString() ==
                                "*") {
                            ActualizarBaseDeDatosConBobinaDeLaminacionDePS((TableRow)_tbl.getChildAt(_linea));
                        }
                    }
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtMuestra3ExtremoIzq)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66) {
                    OcultarKeyboard(v);

                    TableLayout _tbl = (TableLayout) findViewById(R.id.tblBobinasLaminacionDePS);
                    for (int _linea = 1; _linea < _tbl.getChildCount() - 1; _linea++) {
                        if(((Button) ((LinearLayout) ((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)).getText().toString() ==
                                "*") {
                            ActualizarBaseDeDatosConBobinaDeLaminacionDePS((TableRow)_tbl.getChildAt(_linea));
                        }
                    }
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtMuestra3Cen)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66) {
                    OcultarKeyboard(v);

                    TableLayout _tbl = (TableLayout) findViewById(R.id.tblBobinasLaminacionDePS);
                    for (int _linea = 1; _linea < _tbl.getChildCount() - 1; _linea++) {
                        if(((Button) ((LinearLayout) ((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)).getText().toString() ==
                                "*") {
                            ActualizarBaseDeDatosConBobinaDeLaminacionDePS((TableRow)_tbl.getChildAt(_linea));
                        }
                    }
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtMuestra3ExtremoDer)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66) {
                    OcultarKeyboard(v);

                    TableLayout _tbl = (TableLayout) findViewById(R.id.tblBobinasLaminacionDePS);
                    for (int _linea = 1; _linea < _tbl.getChildCount() - 1; _linea++) {
                        if(((Button) ((LinearLayout) ((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)).getText().toString() ==
                                "*") {
                            ActualizarBaseDeDatosConBobinaDeLaminacionDePS((TableRow)_tbl.getChildAt(_linea));
                        }
                    }
                    return true;
                }
                return false;
            }
        });*/

        findViewById(R.id.btnAgregarBobinaDePS).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeBobina("", "", "", "", "", "",
                        "", "", "",
                        "", "", "",
                        "", "", "",
                        "");
            }
        });
    }

    private void AgregarLineaDeBobina(String pNumero, String pCodigoDeProducto,
                                      String pHoraInicio, String pHoraFin, String pAnchoDeLamina, String pPesoDeBobina,
                                      String pMuestra1ExtIzq, String pMuestra1Cen, String pMuestra1ExtDer,
                                      String pMuestra2ExtIzq, String pMuestra2Cen, String pMuestra2ExtDer,
                                      String pMuestra3ExtIzq, String pMuestra3Cen, String pMuestra3ExtDer,
                                      final String pCodigoDeBobina){
        TableRow _tr = new TableRow(LaminacionDePSActivity.this);
        LinearLayout _ll = new LinearLayout(LaminacionDePSActivity.this);

        Button btnNumero = new Button(LaminacionDePSActivity.this);
        btnNumero.setBackgroundResource(R.drawable.boton_selecionador_en_tabla);
        btnNumero.setText("->");
        btnNumero.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                ObtenerMuestrasDeBobinaDeLaminacionDePS _muestras = new ObtenerMuestrasDeBobinaDeLaminacionDePS();
                try {
                    _muestras.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedView()).getText().toString(),
                            ((EditText) ((LinearLayout) v.getParent()).getChildAt(1)).getText().toString());
                    if (_muestras.Excepcion != "") {
                        MostrarMensajeDeError(_muestras.Excepcion, false);
                    } else {
                        _lblInfo.setText("Listo");
                        _lblInfo.setTextColor(ColorStateList.valueOf(getResources().getColor(R.color.colorDeTextoParaStandBy)));
                    }
                } catch (Exception ex) {
                    MostrarMensajeDeError(ex.getMessage(), true);
                }

                TableLayout _tbl = (TableLayout) v.getParent().getParent().getParent();
                for (int _linea = 1; _linea < _tbl.getChildCount() - 1; _linea++) {
                    if (((LinearLayout) ((TableRow) _tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)
                            == v) {
                        ((LinearLayout) ((TableRow) _tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)
                                .setBackgroundResource(R.drawable.boton_selecionado_en_tabla);
                        ((Button) ((LinearLayout) ((TableRow) _tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0))
                                .setText("*");
                    } else {
                        ((LinearLayout) ((TableRow) _tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)
                                .setBackgroundResource(R.drawable.boton_selecionador_en_tabla);
                        ((Button) ((LinearLayout) ((TableRow) _tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0))
                                .setText("->");
                    }
                }
            }
        });
        EditText txtNumero = new EditText(LaminacionDePSActivity.this);
        txtNumero.setWidth(50);
        txtNumero.setBackgroundResource(R.drawable.cell_shape);
        txtNumero.setInputType(InputType.TYPE_CLASS_NUMBER);
        txtNumero.setText(pNumero);
        txtNumero.setTextSize(20);
        Spinner drpProductos = new Spinner(LaminacionDePSActivity.this);
        drpProductos.setMinimumWidth(120);
        drpProductos.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _productos = new ArrayList<String>();
        for (int _producto = 0; _producto < ((Spinner) findViewById(R.id.drpProductosLaminacionDePS)).getCount(); _producto++) {
            _productos.add(((Spinner) findViewById(R.id.drpProductosLaminacionDePS)).getItemAtPosition(_producto).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<String>(LaminacionDePSActivity.this,
                R.layout.simple_spinner_item_con_letras_pequenia, _productos);
        dataAdapter2.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpProductos.setAdapter(dataAdapter2);
        int _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpProductos.getCount(); _item++) {

            if ( drpProductos.getItemAtPosition(_item).toString().compareTo(pCodigoDeProducto) == 0){
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpProductos.setSelection(_indiceParaSeleccionar);
        EditText txtHoraInicio = new EditText(LaminacionDePSActivity.this);
        txtHoraInicio.setWidth(70);
        txtHoraInicio.setBackgroundResource(R.drawable.cell_shape);
        txtHoraInicio.setFocusable(false);
        txtHoraInicio.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txt = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int hour = mcurrentTime.get(Calendar.HOUR_OF_DAY);
                int minute = mcurrentTime.get(Calendar.MINUTE);
                seleccionadorDeHora = new TimePickerDialog(LaminacionDePSActivity.this, new TimePickerDialog.OnTimeSetListener() {
                    @Override
                    public void onTimeSet(TimePicker timePicker, int selectedHour, int selectedMinute) {
                        timePicker.setIs24HourView(false);
                        _txt.setText(
                                (selectedHour > 9 ? selectedHour : "0" + selectedHour)
                                        + ":" +
                                        (selectedMinute > 9 ? selectedMinute : "0" + selectedMinute));
                        //ValidarHoraInicioVSHoraFinLaminacionDePS((TableRow) _txt.getParent().getParent());
                    }
                }, hour, minute, false);//Yes 24 hour time
                seleccionadorDeHora.setTitle("Seleccione la hora inicio");
                seleccionadorDeHora.show();
            }
        });
        txtHoraInicio.setText(pHoraInicio);
        txtHoraInicio.setTextSize(20);
        EditText txtHoraFin = new EditText(LaminacionDePSActivity.this);
        txtHoraFin.setWidth(70);
        txtHoraFin.setBackgroundResource(R.drawable.cell_shape);
        txtHoraFin.setFocusable(false);
        txtHoraFin.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txt = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int hour = mcurrentTime.get(Calendar.HOUR_OF_DAY);
                int minute = mcurrentTime.get(Calendar.MINUTE);
                seleccionadorDeHora = new TimePickerDialog(LaminacionDePSActivity.this, new TimePickerDialog.OnTimeSetListener() {
                    @Override
                    public void onTimeSet(TimePicker timePicker, int selectedHour, int selectedMinute) {
                        timePicker.setIs24HourView(false);
                        _txt.setText(
                                (selectedHour > 9 ? selectedHour : "0" + selectedHour)
                                        + ":" +
                                        (selectedMinute > 9 ? selectedMinute : "0" + selectedMinute));
                        //ValidarHoraInicioVSHoraFinLaminacionDePS((TableRow) _txt.getParent().getParent());
                    }
                }, hour, minute, false);//Yes 24 hour time
                seleccionadorDeHora.setTitle("Seleccione la hora fin");
                seleccionadorDeHora.show();
            }
        });
        txtHoraFin.setText(pHoraFin);
        txtHoraFin.setTextSize(20);
        EditText txtAnchoDeLamina = new EditText(LaminacionDePSActivity.this);
        txtAnchoDeLamina.setWidth(80);
        txtAnchoDeLamina.setBackgroundResource(R.drawable.cell_shape);
        txtAnchoDeLamina.setKeyListener(new DigitsKeyListener(false, true));
        txtAnchoDeLamina.setText(pAnchoDeLamina);
        txtAnchoDeLamina.setTextSize(20);
        EditText txtPesoDeBobina = new EditText(LaminacionDePSActivity.this);
        txtPesoDeBobina.setWidth(80);
        txtPesoDeBobina.setBackgroundResource(R.drawable.cell_shape);
        txtPesoDeBobina.setKeyListener(new DigitsKeyListener(false, true));
        txtPesoDeBobina.setText(pPesoDeBobina);
        txtPesoDeBobina.setTextSize(20);
        EditText txtEspesorLaminaExtremoIzq1 = new EditText(LaminacionDePSActivity.this);
        txtEspesorLaminaExtremoIzq1.setWidth(60);
        txtEspesorLaminaExtremoIzq1.setBackgroundResource(R.drawable.cell_shape_gray);
        txtEspesorLaminaExtremoIzq1.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoIzq1.setText(pMuestra1ExtIzq);
        txtEspesorLaminaExtremoIzq1.setTextSize(20);
        EditText txtEspesorLaminaExtremoCentro1 = new EditText(LaminacionDePSActivity.this);
        txtEspesorLaminaExtremoCentro1.setWidth(60);
        txtEspesorLaminaExtremoCentro1.setBackgroundResource(R.drawable.cell_shape_gray);
        txtEspesorLaminaExtremoCentro1.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoCentro1.setText(pMuestra1Cen);
        txtEspesorLaminaExtremoCentro1.setTextSize(20);
        EditText txtEspesorLaminaExtremoDer1 = new EditText(LaminacionDePSActivity.this);
        txtEspesorLaminaExtremoDer1.setWidth(60);
        txtEspesorLaminaExtremoDer1.setBackgroundResource(R.drawable.cell_shape_gray);
        txtEspesorLaminaExtremoDer1.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoDer1.setText(pMuestra1ExtDer);
        txtEspesorLaminaExtremoDer1.setTextSize(20);
        EditText txtEspesorLaminaExtremoIzq2 = new EditText(LaminacionDePSActivity.this);
        txtEspesorLaminaExtremoIzq2.setWidth(60);
        txtEspesorLaminaExtremoIzq2.setBackgroundResource(R.drawable.cell_shape);
        txtEspesorLaminaExtremoIzq2.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoIzq2.setText(pMuestra2ExtIzq);
        txtEspesorLaminaExtremoIzq2.setTextSize(20);
        EditText txtEspesorLaminaExtremoCentro2 = new EditText(LaminacionDePSActivity.this);
        txtEspesorLaminaExtremoCentro2.setWidth(60);
        txtEspesorLaminaExtremoCentro2.setBackgroundResource(R.drawable.cell_shape);
        txtEspesorLaminaExtremoCentro2.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoCentro2.setText(pMuestra2Cen);
        txtEspesorLaminaExtremoCentro2.setTextSize(20);
        EditText txtEspesorLaminaExtremoDer2 = new EditText(LaminacionDePSActivity.this);
        txtEspesorLaminaExtremoDer2.setWidth(60);
        txtEspesorLaminaExtremoDer2.setBackgroundResource(R.drawable.cell_shape);
        txtEspesorLaminaExtremoDer2.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoDer2.setText(pMuestra2ExtDer);
        txtEspesorLaminaExtremoDer2.setTextSize(20);
        EditText txtEspesorLaminaExtremoIzq3 = new EditText(LaminacionDePSActivity.this);
        txtEspesorLaminaExtremoIzq3.setWidth(60);
        txtEspesorLaminaExtremoIzq3.setBackgroundResource(R.drawable.cell_shape_gray);
        txtEspesorLaminaExtremoIzq3.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoIzq3.setText(pMuestra3ExtIzq);
        txtEspesorLaminaExtremoIzq3.setTextSize(20);
        EditText txtEspesorLaminaExtremoCentro3 = new EditText(LaminacionDePSActivity.this);
        txtEspesorLaminaExtremoCentro3.setWidth(60);
        txtEspesorLaminaExtremoCentro3.setBackgroundResource(R.drawable.cell_shape_gray);
        txtEspesorLaminaExtremoCentro3.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoCentro3.setText(pMuestra3Cen);
        txtEspesorLaminaExtremoCentro3.setTextSize(20);
        EditText txtEspesorLaminaExtremoDer3 = new EditText(LaminacionDePSActivity.this);
        txtEspesorLaminaExtremoDer3.setWidth(60);
        txtEspesorLaminaExtremoDer3.setBackgroundResource(R.drawable.cell_shape_gray);
        txtEspesorLaminaExtremoDer3.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoDer3.setText(pMuestra3ExtDer);
        txtEspesorLaminaExtremoDer3.setTextSize(20);
        ImageButton btnEliminarBobinaDeLaminacionDePS = new ImageButton(LaminacionDePSActivity.this);
        btnEliminarBobinaDeLaminacionDePS.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarBobinaDeLaminacionDePS.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarBobinaDeLaminacionDePS.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeBobinaDeLaminacionDePS(
                        pCodigoDeBobina
                );
            }
        });

        TextView txtCodigoBobina = new TextView(LaminacionDePSActivity.this);
        txtCodigoBobina.setVisibility(View.GONE);
        txtCodigoBobina.setText(pCodigoDeBobina);
        txtCodigoBobina.setWidth(1);

        //// agrega los manejadores para actualizar la base de datos
        txtNumero.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && !_enterEnCasillaManejado) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePS(_tr);
                    _enterEnCasillaManejado = true;
                }
                else {
                    _enterEnCasillaManejado = false;
                    return false;
                }
                return true;
            }
        });
        txtAnchoDeLamina.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && !_enterEnCasillaManejado) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePS(_tr);
                    _enterEnCasillaManejado = true;
                }
                else {
                    _enterEnCasillaManejado = false;
                    return false;
                }
                return true;
            }
        });
        txtPesoDeBobina.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && !_enterEnCasillaManejado) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePS(_tr);
                    _enterEnCasillaManejado = true;
                }
                else {
                    _enterEnCasillaManejado = false;
                    return false;
                }
                return true;
            }
        });
        txtEspesorLaminaExtremoIzq1.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && !_enterEnCasillaManejado) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePS(_tr);
                    _enterEnCasillaManejado = true;
                }
                else {
                    _enterEnCasillaManejado = false;
                    return false;
                }
                return true;
            }
        });
        txtEspesorLaminaExtremoCentro1.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && !_enterEnCasillaManejado) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePS(_tr);
                    _enterEnCasillaManejado = true;
                }
                else {
                    _enterEnCasillaManejado = false;
                    return false;
                }
                return true;
            }
        });
        txtEspesorLaminaExtremoDer1.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && !_enterEnCasillaManejado) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePS(_tr);
                    _enterEnCasillaManejado = true;
                }
                else {
                    _enterEnCasillaManejado = false;
                    return false;
                }
                return true;
            }
        });
        txtEspesorLaminaExtremoIzq2.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && !_enterEnCasillaManejado) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePS(_tr);
                    _enterEnCasillaManejado = true;
                }
                else {
                    _enterEnCasillaManejado = false;
                    return false;
                }
                return true;
            }
        });
        txtEspesorLaminaExtremoCentro2.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && !_enterEnCasillaManejado) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePS(_tr);
                    _enterEnCasillaManejado = true;
                }
                else {
                    _enterEnCasillaManejado = false;
                    return false;
                }
                return true;
            }
        });
        txtEspesorLaminaExtremoDer2.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && !_enterEnCasillaManejado) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePS(_tr);
                    _enterEnCasillaManejado = true;
                }
                else {
                    _enterEnCasillaManejado = false;
                    return false;
                }
                return true;
            }
        });
        txtEspesorLaminaExtremoIzq3.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && !_enterEnCasillaManejado) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePS(_tr);
                    _enterEnCasillaManejado = true;
                }
                else {
                    _enterEnCasillaManejado = false;
                    return false;
                }
                return true;
            }
        });
        txtEspesorLaminaExtremoCentro3.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && !_enterEnCasillaManejado) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePS(_tr);
                    _enterEnCasillaManejado = true;
                }
                else {
                    _enterEnCasillaManejado = false;
                    return false;
                }
                return true;
            }
        });
        txtEspesorLaminaExtremoDer3.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && !_enterEnCasillaManejado) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePS(_tr);
                    _enterEnCasillaManejado = true;
                } else {
                    _enterEnCasillaManejado = false;
                    return false;
                }
                return true;
            }
        });

        //_ll.addView(btnNumero);
        _ll.addView(txtNumero);
        _ll.addView(drpProductos);
        _ll.addView(txtHoraInicio);
        _ll.addView(txtHoraFin);
        _ll.addView(txtAnchoDeLamina);
        _ll.addView(txtPesoDeBobina);
        _ll.addView(txtEspesorLaminaExtremoIzq1);
        _ll.addView(txtEspesorLaminaExtremoCentro1);
        _ll.addView(txtEspesorLaminaExtremoDer1);
        _ll.addView(txtEspesorLaminaExtremoIzq2);
        _ll.addView(txtEspesorLaminaExtremoCentro2);
        _ll.addView(txtEspesorLaminaExtremoDer2);
        _ll.addView(txtEspesorLaminaExtremoIzq3);
        _ll.addView(txtEspesorLaminaExtremoCentro3);
        _ll.addView(txtEspesorLaminaExtremoDer3);
        _ll.addView(txtCodigoBobina);
        _ll.addView(btnEliminarBobinaDeLaminacionDePS);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePS)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePS)).getChildCount() - 1);

        /*((EditText) findViewById(R.id.txtMuestra1ExtremoIzq)).setText(pMuestra1ExtIzq);
        ((EditText) findViewById(R.id.txtMuestra1Cen)).setText(pMuestra1Cen);
        ((EditText) findViewById(R.id.txtMuestra1ExtremoDer)).setText(pMuestra1ExtDer);
        ((EditText) findViewById(R.id.txtMuestra2ExtremoIzq)).setText(pMuestra2ExtIzq);
        ((EditText) findViewById(R.id.txtMuestra2Cen)).setText(pMuestra2Cen);
        ((EditText) findViewById(R.id.txtMuestra2ExtremoDer)).setText(pMuestra2ExtDer);
        ((EditText) findViewById(R.id.txtMuestra3ExtremoIzq)).setText(pMuestra3ExtIzq);
        ((EditText) findViewById(R.id.txtMuestra3Cen)).setText(pMuestra3Cen);
        ((EditText) findViewById(R.id.txtMuestra3ExtremoDer)).setText(pMuestra3ExtDer);*/
    }

    private void AgregarListenerEnZonasDeTemperatura() {
        findViewById(R.id.txtZona1TunelDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona2TunelDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona3TunelDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona4TunelDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona5TunelDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona1PlatoDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona2PlatoDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona3PlatoDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona4PlatoDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona5PlatoDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona1CabezalDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona2CabezalDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona3CabezalDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona4CabezalDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtZona5CabezalDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConTemperaturasLaminacionDePS();
                    return true;
                }
                else {
                    return false;
                }
            }
        });
    }

    private void AgregarListenerEnCuadrosDeTextosDeControlDeMateriaPrima() {
        findViewById(R.id.txtSacosUtilizadosLaminacionDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConSacosDeColoranteLaminacionDePS(
                            ((EditText) v).getText().toString()
                    );
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtEstibasSacadasLaminacionDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConEstibasDePSSacadasLaminacionDePS(
                            ((EditText) v).getText().toString()
                    );
                    return true;
                }
                else {
                    return false;
                }
            }
        });
        findViewById(R.id.txtSacosPSUtilizadosLaminacionDePS).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if(keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConSacosDePSUtilizadosLaminacionDePS(
                            ((EditText) v).getText().toString()
                    );
                    return true;
                }
                else {
                    return false;
                }
            }
        });
    }

    private void AgregarListenerEnBotonAgregarLoteDeColoranteYPS() {
        findViewById(R.id.btnAgregarLoteDeColoranteLaminacionDePS).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeColorante("", "");
            }
        });

        findViewById(R.id.btnAgregarLoteDePSLaminacionDePS).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDePS("", "", "");
            }
        });
    }

    private void AgregarLineaDeColorante(String pLoteDeColorante, final String pId) {
        TableRow _tr = new TableRow(LaminacionDePSActivity.this);
        LinearLayout _ll = new LinearLayout(LaminacionDePSActivity.this);

        EditText txtLoteDeColorante = new EditText(LaminacionDePSActivity.this);
        txtLoteDeColorante.setWidth(100);
        txtLoteDeColorante.setBackgroundResource(R.drawable.cell_shape);
        txtLoteDeColorante.setText(pLoteDeColorante);
        txtLoteDeColorante.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosCoNumeroDeLoteDeColoranteLaminacionDePS(
                            ((EditText) v).getText().toString()
                    );
                    return true;
                }
                return false;
            }
        });
        ImageButton btnEliminarLote = new ImageButton(LaminacionDePSActivity.this);
        btnEliminarLote.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarLote.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarLote.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeLoteDeColoranteLaminacionDePS(
                        pId
                );
            }
        });
        TextView txtId = new TextView(LaminacionDePSActivity.this);
        txtId.setText(pId);
        txtId.setVisibility(View.INVISIBLE);

        _ll.addView(txtLoteDeColorante);
        _ll.addView(btnEliminarLote);
        _ll.addView(txtId);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblLoteColoranteLaminacionDePS)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblLoteColoranteLaminacionDePS)).getChildCount() - 1);
    }

    private void AgregarLineaDePS(String pEstibasDePS, String pLoteDePS, final String pId) {
        TableRow _tr = new TableRow(LaminacionDePSActivity.this);

        EditText txtEstibasUtilizadas = new EditText(LaminacionDePSActivity.this);
        txtEstibasUtilizadas.setWidth(100);
        txtEstibasUtilizadas.setBackgroundResource(R.drawable.cell_shape);
        txtEstibasUtilizadas.setInputType(InputType.TYPE_CLASS_NUMBER);
        txtEstibasUtilizadas.setText(pEstibasDePS);
        EditText txtLoteDePS = new EditText(LaminacionDePSActivity.this);
        txtLoteDePS.setWidth(100);
        txtLoteDePS.setBackgroundResource(R.drawable.cell_shape);
        txtLoteDePS.setText(pLoteDePS);
        ImageButton btnEliminarLote = new ImageButton(LaminacionDePSActivity.this);
        btnEliminarLote.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarLote.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarLote.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeLoteDePSLaminacionDePS(
                        pId
                );
            }
        });
        TextView txtId = new TextView(LaminacionDePSActivity.this);
        txtId.setText(pId);
        txtId.setVisibility(View.INVISIBLE);

        txtEstibasUtilizadas.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent();
                    ActualizarBaseDeDatosConEstibasDePSYNumeroDeLoteLaminacionDePS(
                            ((EditText) _tr.getChildAt(0)).getText().toString(),
                            ((EditText) _tr.getChildAt(1)).getText().toString()
                    );
                    return true;
                }
                return false;
            }
        });
        txtLoteDePS.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent();
                    ActualizarBaseDeDatosConEstibasDePSYNumeroDeLoteLaminacionDePS(
                            ((EditText) _tr.getChildAt(0)).getText().toString(),
                            ((EditText) _tr.getChildAt(1)).getText().toString()
                    );
                    return true;
                }
                return false;
            }
        });

        _tr.addView(txtEstibasUtilizadas);
        _tr.addView(txtLoteDePS);
        _tr.addView(btnEliminarLote);
        _tr.addView(txtId);

        ((TableLayout) findViewById(R.id.tblLotePSLaminacionDePS)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblLotePSLaminacionDePS)).getChildCount() - 1);
    }

    class ObtenerTurnos extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[50];
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Produccion/ObtenerTurnos";
            OPERATION_NAME = "ObtenerTurnos";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Produccion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                _cantidadDeRegistrosDevueltos = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                    response[i] = x.getProperty(i).toString();
                }
            }
            catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<String>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("CodigoTurno=") + 12);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(LaminacionDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpTurnos = (Spinner) findViewById(R.id.drpTurnosLaminacionDePS);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpTurnos.setAdapter(dataAdapter);

                        Calendar _cal = Calendar.getInstance();
                        int _turno = _cal.get(Calendar.HOUR_OF_DAY) <= 14 ? 1 :
                                (_cal.get(Calendar.HOUR_OF_DAY) >= 15 && _cal.get(Calendar.HOUR_OF_DAY) <= 22 ? 2 : 3);
                        ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).setSelection(_turno);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerLaminadoras extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[50];
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Produccion/ObtenerLaminadorasPorPlanta";
            OPERATION_NAME = "ObtenerLaminadorasPorPlanta";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Produccion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroIdPlanta = new PropertyInfo();
            _parametroIdPlanta.setName("pIdPlanta");
            _parametroIdPlanta.setValue(params[0]);
            request.addProperty(_parametroIdPlanta);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                _cantidadDeRegistrosDevueltos = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                    response[i] = x.getProperty(i).toString();
                }
            }
            catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<String>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(LaminacionDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpLaminadoras = (Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpLaminadoras.setAdapter(dataAdapter);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerOperadores extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[50];
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Trabajador/ObtenerOperadoresPorPlanta";
            OPERATION_NAME = "ObtenerOperadoresPorPlanta";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/RRHH/Trabajador.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroIdPlanta = new PropertyInfo();
            _parametroIdPlanta.setName("pIdPlanta");
            _parametroIdPlanta.setValue(params[0]);
            request.addProperty(_parametroIdPlanta);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                _cantidadDeRegistrosDevueltos = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                    response[i] = x.getProperty(i).toString();
                }
            }
            catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<String>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(LaminacionDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpLaminadoras = (Spinner) findViewById(R.id.drpOperadorLaminacionDePS);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpLaminadoras.setAdapter(dataAdapter);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerOperadoresLaminacion extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[100];
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            /*SOAP_ACTION = "http://tempuri.org/Trabajador/ObtenerOperadoresLaminacionPorPlanta";
            OPERATION_NAME = "ObtenerOperadoresLaminacionPorPlanta";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/RRHH/Trabajador.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroIdPlanta = new PropertyInfo();
            _parametroIdPlanta.setName("pIdPlanta");
            _parametroIdPlanta.setValue(params[0]);
            request.addProperty(_parametroIdPlanta);*/

            SOAP_ACTION = "http://tempuri.org/Trabajador/ObtenerOperadores";
            OPERATION_NAME = "ObtenerOperadores";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/RRHH/Trabajador.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                _cantidadDeRegistrosDevueltos = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                    response[i] = x.getProperty(i).toString();
                }
            }
            catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<String>();
                        _lista.add("...");
                        SimpleDateFormat _sdfHoy = new SimpleDateFormat("dd/MM/yyyy");
                        SimpleDateFormat _sdf = new SimpleDateFormat("yyyy-MM-dd");
                        Date _hoy;
                        try {
                            _hoy = _sdfHoy.parse(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString());
                            for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                                String _temp1 = result[i].substring(result[i].indexOf("FechaDesactivacion=") + 19);
                                Date _fechaDeDesactivacion = _temp1.startsWith("null") ? _hoy : _sdf.parse(_temp1.substring(0, 10));

                                if(_hoy.compareTo(_fechaDeDesactivacion) <= 0) {
                                    String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                                    _lista.add(_temp.substring(0, _temp.indexOf(";")));
                                }
                            }

                            ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(LaminacionDePSActivity.this,
                                    android.R.layout.simple_spinner_item, _lista);
                            Spinner drpLaminadoras = (Spinner) findViewById(R.id.drpOperadorLaminacionDePS);
                            dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                            drpLaminadoras.setAdapter(dataAdapter);
                        } catch (Exception e) {
                            e.printStackTrace();
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerProductos extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[50];
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Produccion/ObtenerProductosPorPlanta";
            OPERATION_NAME = "ObtenerProductosPorPlanta";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Produccion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroIdPlanta = new PropertyInfo();
            _parametroIdPlanta.setName("pIdPlanta");
            _parametroIdPlanta.setValue(params[0]);
            request.addProperty(_parametroIdPlanta);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                _cantidadDeRegistrosDevueltos = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                    response[i] = x.getProperty(i).toString();
                }
            }
            catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<String>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(LaminacionDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpLaminadoras = (Spinner) findViewById(R.id.drpProductosLaminacionDePS);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpLaminadoras.setAdapter(dataAdapter);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    private void BorrarRegistroDeBobinaDeLaminacionDePS(String pId) {
        if (pId != ""
                ) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarBobinaDeLaminacionDePS _bobina = new BorrarBobinaDeLaminacionDePS();
            try {
                _bobina.execute(pId);
                if (_bobina.Excepcion != "") {
                    _exp = _bobina.Excepcion;
                    MostrarMensajeDeError(_exp, false);
                } else {
                    _lblInfo.setText("Listo");
                    _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaStandBy));
                }
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    private boolean ActualizarBaseDeDatosConParametrosDeLaminacionDePS(TableRow pTr) {
        if(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString() != "" &&
                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItemPosition() > 0 &&
                (
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString() != "" ||
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString() != "" ||
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString() != "" ||
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString() != "" ||
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(6)).getText().toString() != ""
                )
                ) {
            ActualizarParametosLaminadora _actualizar = new ActualizarParametosLaminadora();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItem().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(6)).getText().toString(),
                        ((TextView) ((LinearLayout) pTr.getChildAt(0)).getChildAt(7)).getText().toString(),
                        "");

            } catch (Exception ex) {
                MostrarMensajeDeError(_actualizar.Excepcion, true);
            }

            return true;
        }
        else
            return false;
    }

    private boolean ActualizarBaseDeDatosConBobinaDeLaminacionDePS(TableRow pTr) {
        if(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString() != "" &&
                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItemPosition() > 0 &&
                (
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString() != "" ||
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString() != "" ||
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString() != "" ||
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString() != ""
                )
                ) {
            ActualizarBobinaLaminacionDePS _actualizar = new ActualizarBobinaLaminacionDePS();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString(),
                        ((TextView) ((LinearLayout) pTr.getChildAt(0)).getChildAt(15)).getText().toString(),//codigoDeBobina
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItem().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(6)).getText().toString(),//((EditText) findViewById(R.id.txtMuestra1ExtremoIzq)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(7)).getText().toString(),//((EditText) findViewById(R.id.txtMuestra1Cen)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(8)).getText().toString(),//((EditText) findViewById(R.id.txtMuestra1ExtremoDer)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(9)).getText().toString(),//((EditText) findViewById(R.id.txtMuestra2ExtremoIzq)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(10)).getText().toString(),//((EditText) findViewById(R.id.txtMuestra2Cen)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(11)).getText().toString(),//((EditText) findViewById(R.id.txtMuestra2ExtremoDer)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(12)).getText().toString(),//((EditText) findViewById(R.id.txtMuestra3ExtremoIzq)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(13)).getText().toString(),//((EditText) findViewById(R.id.txtMuestra3Cen)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(14)).getText().toString(),//((EditText) findViewById(R.id.txtMuestra3ExtremoDer)).getText().toString(),
                        "");

            } catch (Exception ex) {
                MostrarMensajeDeError(_actualizar.Excepcion, true);
            }
            return true;
        }
        else
            return false;
    }

    private boolean ActualizarBaseDeDatosConTemperaturasLaminacionDePS() {
        ActualizarTemperaturasLaminacionDePS _actualizar = new ActualizarTemperaturasLaminacionDePS();
        try {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            _actualizar.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpOperadorLaminacionDePS)).getSelectedView()).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona1TunelDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona2TunelDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona3TunelDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona4TunelDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona5TunelDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona1PlatoDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona2PlatoDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona3PlatoDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona4PlatoDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona5PlatoDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona1CabezalDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona2CabezalDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona3CabezalDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona4CabezalDePS)).getText().toString(),
                    ((EditText) findViewById(R.id.txtZona5CabezalDePS)).getText().toString(),
                    "");

        } catch (Exception ex) {
            MostrarMensajeDeError(_actualizar.Excepcion, true);
        }
        return true;
    }

    private boolean ActualizarBaseDeDatosConSacosDeColoranteLaminacionDePS(String pSacosDeColorante) {
        if(pSacosDeColorante.compareTo("") != 0) {
            ActualizarSacosDeColoranteLaminacionDePS _actualizar = new ActualizarSacosDeColoranteLaminacionDePS();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                        pSacosDeColorante,
                        "");

            } catch (Exception ex) {
                MostrarMensajeDeError(_actualizar.Excepcion, true);
            }
            return true;
        } else {
            return false;
        }
    }

    private boolean ActualizarBaseDeDatosCoNumeroDeLoteDeColoranteLaminacionDePS(String pNumeroDeLoteDeColorante) {
        if(pNumeroDeLoteDeColorante.compareTo("") != 0) {
            ActualizarLoteDeColoranteLaminacionDePS _actualizar = new ActualizarLoteDeColoranteLaminacionDePS();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                        pNumeroDeLoteDeColorante,
                        "");

            } catch (Exception ex) {
                MostrarMensajeDeError(_actualizar.Excepcion, true);
            }
            return true;
        } else {
            return false;
        }
    }

    private boolean BorrarRegistroDeLoteDeColoranteLaminacionDePS(String pId) {
        if(pId.compareTo("") != 0) {
            BorrarLoteDeColoranteLaminacionDePS _borrar = new BorrarLoteDeColoranteLaminacionDePS();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _borrar.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                        pId,
                        "");

            } catch (Exception ex) {
                MostrarMensajeDeError(_borrar.Excepcion, true);
            }
            return true;
        } else {
            return false;
        }
    }

    private boolean BorrarRegistroDeLoteDePSLaminacionDePS(String pId) {
        if(pId.compareTo("") != 0) {
            BorrarLoteDePSLaminacionDePS _borrar = new BorrarLoteDePSLaminacionDePS();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _borrar.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                        pId,
                        "");

            } catch (Exception ex) {
                MostrarMensajeDeError(_borrar.Excepcion, true);
            }
            return true;
        } else {
            return false;
        }
    }

    private boolean ActualizarBaseDeDatosConEstibasDePSSacadasLaminacionDePS(String pEstibasDePSSacadas) {
        if(pEstibasDePSSacadas.compareTo("") != 0) {
            ActualizarEstibasDePSLaminacionDePS _actualizar = new ActualizarEstibasDePSLaminacionDePS();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                        pEstibasDePSSacadas,
                        "");

            } catch (Exception ex) {
                MostrarMensajeDeError(_actualizar.Excepcion, true);
            }
            return true;
        } else {
            return false;
        }
    }

    private boolean ActualizarBaseDeDatosConSacosDePSUtilizadosLaminacionDePS(String pSacosDePS) {
        if(pSacosDePS.compareTo("") != 0) {
            ActualizarSacosDePSLaminacionDePS _actualizar = new ActualizarSacosDePSLaminacionDePS();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                        pSacosDePS,
                        "");

            } catch (Exception ex) {
                MostrarMensajeDeError(_actualizar.Excepcion, true);
            }
            return true;
        } else {
            return false;
        }
    }

    private boolean ActualizarBaseDeDatosConEstibasDePSYNumeroDeLoteLaminacionDePS(String pEstibsaDePS,
                                                                                   String pNumeroDeLote) {
        if(pEstibsaDePS.compareTo("") != 0 &&
                pNumeroDeLote.compareTo("") != 0) {
            ActualizarEstibasDePSYNumeroDeLoteLaminacionDePS _actualizar = new ActualizarEstibasDePSYNumeroDeLoteLaminacionDePS();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(((EditText) findViewById(R.id.txtFechaLaminacionDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePS)).getSelectedView()).getText().toString(),
                        pEstibsaDePS,
                        pNumeroDeLote,
                        "");

            } catch (Exception ex) {
                MostrarMensajeDeError(_actualizar.Excepcion, true);
            }
            return true;
        } else {
            return false;
        }
    }

    private void OcultarKeyboard(View pView) {
        InputMethodManager imm = (InputMethodManager) getSystemService(Context.INPUT_METHOD_SERVICE);
        imm.hideSoftInputFromWindow(pView.getWindowToken(), 0);
    }

    private void ValidarHoraInicioVSHoraFinLaminacionDePS(TableRow pTr) {
        Time _horaInicio = new Time();
        Time _horaFin = new Time();

        _horaInicio.set(
                0,
                Integer.parseInt(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString().substring(2)),
                Integer.parseInt(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString().substring(0, 1)),
                1,1,2000);
        _horaInicio.set(
                0,
                Integer.parseInt(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString().substring(2)),
                Integer.parseInt(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString().substring(0, 1)),
                1,1,2000);
        if(Time.compare(_horaInicio, _horaFin) >= 0) {
            ((LinearLayout) pTr.getChildAt(0)).getChildAt(3).setBackgroundColor(10);
            ((LinearLayout) pTr.getChildAt(0)).getChildAt(4).setBackgroundColor(20);
        } else {
            ((LinearLayout) pTr.getChildAt(0)).getChildAt(3).setBackgroundResource(R.drawable.cell_shape);
            ((LinearLayout) pTr.getChildAt(0)).getChildAt(4).setBackgroundResource(R.drawable.cell_shape);
        }
    }

    class ActualizarParametosLaminadora extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarParametrosDeLaminadora";
            OPERATION_NAME = "ActualizarParametrosDeLaminadora";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroCodigoDeOperador = new PropertyInfo();
            _parametroCodigoDeOperador.setName("pCodigoDeOperador");
            _parametroCodigoDeOperador.setValue(params[3]);
            PropertyInfo _parametroNumeroDeBobina = new PropertyInfo();
            _parametroNumeroDeBobina.setName("pNumeroDeBobina");
            _parametroNumeroDeBobina.setValue(params[4]);
            PropertyInfo _parametroProducto = new PropertyInfo();
            _parametroProducto.setName("pCodigoDeProducto");
            _parametroProducto.setValue(params[5]);
            PropertyInfo _parametroVelocidadDePulido = new PropertyInfo();
            _parametroVelocidadDePulido.setName("pVelocidadDePulido");
            _parametroVelocidadDePulido.setValue(params[6]);
            PropertyInfo _parametroVelocidadDeGoma = new PropertyInfo();
            _parametroVelocidadDeGoma.setName("pVelocidadDeGoma");
            _parametroVelocidadDeGoma.setValue(params[7]);
            PropertyInfo _parametroVelocidadDeBomba = new PropertyInfo();
            _parametroVelocidadDeBomba.setName("pVelocidadDeBomba");
            _parametroVelocidadDeBomba.setValue(params[8]);
            PropertyInfo _parametroPresionDeBomba = new PropertyInfo();
            _parametroPresionDeBomba.setName("pPresionDeBomba");
            _parametroPresionDeBomba.setValue(params[9]);
            PropertyInfo _parametroPotenciaDeMotor = new PropertyInfo();
            _parametroPotenciaDeMotor.setName("pPotenciaDeMotor");
            _parametroPotenciaDeMotor.setValue(params[10]);
            PropertyInfo _parametroId = new PropertyInfo();
            _parametroId.setName("pId");
            _parametroId.setValue(params[11]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[12]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador);
            request.addProperty(_parametroNumeroDeBobina);
            request.addProperty(_parametroProducto);
            request.addProperty(_parametroVelocidadDePulido);
            request.addProperty(_parametroVelocidadDeGoma);
            request.addProperty(_parametroVelocidadDeBomba);
            request.addProperty(_parametroPresionDeBomba);
            request.addProperty(_parametroPotenciaDeMotor);
            request.addProperty(_parametroId);
            request.addProperty(_parametroUsuario);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
            }
            catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");

                    }
                });
            }
        }
    }

    class ActualizarBobinaLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarBobinaLaminacionDePS";
            OPERATION_NAME = "ActualizarBobinaLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroCodigoDeOperador = new PropertyInfo();
            _parametroCodigoDeOperador.setName("pNombreDeOperador");
            _parametroCodigoDeOperador.setValue(params[3]);
            PropertyInfo _parametroNumeroDeBobina = new PropertyInfo();
            _parametroNumeroDeBobina.setName("pNumeroDeBobina");
            _parametroNumeroDeBobina.setValue(params[4]);
            PropertyInfo _parametroCodigoDeBobina = new PropertyInfo();
            _parametroCodigoDeBobina.setName("pCodigoDeBobina");
            _parametroCodigoDeBobina.setValue(params[5]);
            PropertyInfo _parametroProducto = new PropertyInfo();
            _parametroProducto.setName("pCodigoDeProducto");
            _parametroProducto.setValue(params[6]);
            PropertyInfo _horaInicio = new PropertyInfo();
            _horaInicio.setName("pHoraInicio");
            _horaInicio.setValue(params[7]);
            PropertyInfo _horaFin = new PropertyInfo();
            _horaFin.setName("pHoraFin");
            _horaFin.setValue(params[8]);
            PropertyInfo _anchoDeLamina = new PropertyInfo();
            _anchoDeLamina.setName("pAnchoDeLamina");
            _anchoDeLamina.setValue(params[9]);
            PropertyInfo _pesoDeBobina = new PropertyInfo();
            _pesoDeBobina.setName("pPesoDeBobina");
            _pesoDeBobina.setValue(params[10]);
            PropertyInfo _muestra1ExtremoIzq = new PropertyInfo();
            _muestra1ExtremoIzq.setName("pMuestra1ExtremoIzq");
            _muestra1ExtremoIzq.setValue(params[11]);
            PropertyInfo _muestra1Cen = new PropertyInfo();
            _muestra1Cen.setName("pMuestra1Cen");
            _muestra1Cen.setValue(params[12]);
            PropertyInfo _muestra1ExtremoDer = new PropertyInfo();
            _muestra1ExtremoDer.setName("pMuestra1ExtremoDer");
            _muestra1ExtremoDer.setValue(params[13]);
            PropertyInfo _muestra2ExtremoIzq = new PropertyInfo();
            _muestra2ExtremoIzq.setName("pMuestra2ExtremoIzq");
            _muestra2ExtremoIzq.setValue(params[14]);
            PropertyInfo _muestra2Cen = new PropertyInfo();
            _muestra2Cen.setName("pMuestra2Cen");
            _muestra2Cen.setValue(params[15]);
            PropertyInfo _muestra2ExtremoDer = new PropertyInfo();
            _muestra2ExtremoDer.setName("pMuestra2ExtremoDer");
            _muestra2ExtremoDer.setValue(params[16]);
            PropertyInfo _muestra3ExtremoIzq = new PropertyInfo();
            _muestra3ExtremoIzq.setName("pMuestra3ExtremoIzq");
            _muestra3ExtremoIzq.setValue(params[17]);
            PropertyInfo _muestra3Cen = new PropertyInfo();
            _muestra3Cen.setName("pMuestra3Cen");
            _muestra3Cen.setValue(params[18]);
            PropertyInfo _muestra3ExtremoDer = new PropertyInfo();
            _muestra3ExtremoDer.setName("pMuestra3ExtremoDer");
            _muestra3ExtremoDer.setValue(params[19]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[20]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador);
            request.addProperty(_parametroNumeroDeBobina);
            request.addProperty(_parametroCodigoDeBobina);
            request.addProperty(_parametroProducto);
            request.addProperty(_horaInicio);
            request.addProperty(_horaFin);
            request.addProperty(_anchoDeLamina);
            request.addProperty(_pesoDeBobina);
            request.addProperty(_muestra1ExtremoIzq);
            request.addProperty(_muestra1Cen);
            request.addProperty(_muestra1ExtremoDer);
            request.addProperty(_muestra2ExtremoIzq);
            request.addProperty(_muestra2Cen);
            request.addProperty(_muestra2ExtremoDer);
            request.addProperty(_muestra3ExtremoIzq);
            request.addProperty(_muestra3Cen);
            request.addProperty(_muestra3ExtremoDer);
            request.addProperty(_parametroUsuario);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
            }
            catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ActualizarTemperaturasLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarTemperaturasLaminacionDePS";
            OPERATION_NAME = "ActualizarTemperaturasLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroCodigoDeOperador = new PropertyInfo();
            _parametroCodigoDeOperador.setName("pNombreDeOperador");
            _parametroCodigoDeOperador.setValue(params[3]);
            PropertyInfo _parametroTunelZona1 = new PropertyInfo();
            _parametroTunelZona1.setName("pTunelZona1");
            _parametroTunelZona1.setValue(params[4]);
            PropertyInfo _parametroTunelZona2 = new PropertyInfo();
            _parametroTunelZona2.setName("pTunelZona2");
            _parametroTunelZona2.setValue(params[5]);
            PropertyInfo _parametroTunelZona3 = new PropertyInfo();
            _parametroTunelZona3.setName("pTunelZona3");
            _parametroTunelZona3.setValue(params[6]);
            PropertyInfo _parametroTunelZona4 = new PropertyInfo();
            _parametroTunelZona4.setName("pTunelZona4");
            _parametroTunelZona4.setValue(params[7]);
            PropertyInfo _parametroTunelZona5 = new PropertyInfo();
            _parametroTunelZona5.setName("pTunelZona5");
            _parametroTunelZona5.setValue(params[8]);
            PropertyInfo _parametroPlatoZona1 = new PropertyInfo();
            _parametroPlatoZona1.setName("pPlatoZona1");
            _parametroPlatoZona1.setValue(params[9]);
            PropertyInfo _parametroPlatoZona2 = new PropertyInfo();
            _parametroPlatoZona2.setName("pPlatoZona2");
            _parametroPlatoZona2.setValue(params[10]);
            PropertyInfo _parametroPlatoZona3 = new PropertyInfo();
            _parametroPlatoZona3.setName("pPlatoZona3");
            _parametroPlatoZona3.setValue(params[11]);
            PropertyInfo _parametroPlatoZona4 = new PropertyInfo();
            _parametroPlatoZona4.setName("pPlatoZona4");
            _parametroPlatoZona4.setValue(params[12]);
            PropertyInfo _parametroPlatoZona5 = new PropertyInfo();
            _parametroPlatoZona5.setName("pPlatoZona5");
            _parametroPlatoZona5.setValue(params[13]);
            PropertyInfo _parametroCabezalZona1 = new PropertyInfo();
            _parametroCabezalZona1.setName("pCabezalZona1");
            _parametroCabezalZona1.setValue(params[14]);
            PropertyInfo _parametroCabezalZona2 = new PropertyInfo();
            _parametroCabezalZona2.setName("pCabezalZona2");
            _parametroCabezalZona2.setValue(params[15]);
            PropertyInfo _parametroCabezalZona3 = new PropertyInfo();
            _parametroCabezalZona3.setName("pCabezalZona3");
            _parametroCabezalZona3.setValue(params[16]);
            PropertyInfo _parametroCabezalZona4 = new PropertyInfo();
            _parametroCabezalZona4.setName("pCabezalZona4");
            _parametroCabezalZona4.setValue(params[17]);
            PropertyInfo _parametroCabezalZona5 = new PropertyInfo();
            _parametroCabezalZona5.setName("pCabezalZona5");
            _parametroCabezalZona5.setValue(params[18]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador);
            request.addProperty(_parametroTunelZona1);
            request.addProperty(_parametroTunelZona2);
            request.addProperty(_parametroTunelZona3);
            request.addProperty(_parametroTunelZona4);
            request.addProperty(_parametroTunelZona5);
            request.addProperty(_parametroPlatoZona1);
            request.addProperty(_parametroPlatoZona2);
            request.addProperty(_parametroPlatoZona3);
            request.addProperty(_parametroPlatoZona4);
            request.addProperty(_parametroPlatoZona5);
            request.addProperty(_parametroCabezalZona1);
            request.addProperty(_parametroCabezalZona2);
            request.addProperty(_parametroCabezalZona3);
            request.addProperty(_parametroCabezalZona4);
            request.addProperty(_parametroCabezalZona5);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
            }
            catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ActualizarSacosDeColoranteLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarSacosDeColoranteLaminacionDePS";
            OPERATION_NAME = "ActualizarSacosDeColoranteLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroSacosDeColorante = new PropertyInfo();
            _parametroSacosDeColorante.setName("pSacosDeColorante");
            _parametroSacosDeColorante.setValue(params[3]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[4]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroSacosDeColorante);
            request.addProperty(_parametroUsuario);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
            }
            catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ActualizarLoteDeColoranteLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarLoteDeColoranteLaminacionDePS";
            OPERATION_NAME = "ActualizarLoteDeColoranteLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroNumeroDeLote = new PropertyInfo();
            _parametroNumeroDeLote.setName("pLoteDeColorante");
            _parametroNumeroDeLote.setValue(params[3]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[4]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroNumeroDeLote);
            request.addProperty(_parametroUsuario);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
            }
            catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class BorrarLoteDeColoranteLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/BorrarLoteDeColoranteLaminacionDePS";
            OPERATION_NAME = "BorrarLoteDeColoranteLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroId = new PropertyInfo();
            _parametroId.setName("pId");
            _parametroId.setValue(params[3]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[4]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroId);
            request.addProperty(_parametroUsuario);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
            }
            catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class BorrarLoteDePSLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/BorrarLoteDePSLaminacionDePS";
            OPERATION_NAME = "BorrarLoteDePSLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroId = new PropertyInfo();
            _parametroId.setName("pId");
            _parametroId.setValue(params[3]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[4]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroId);
            request.addProperty(_parametroUsuario);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
            }
            catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ActualizarEstibasDePSLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarEstibasDePSLaminacionDePS";
            OPERATION_NAME = "ActualizarEstibasDePSLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroEstibasDePS = new PropertyInfo();
            _parametroEstibasDePS.setName("pEstibasDePS");
            _parametroEstibasDePS.setValue(params[3]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[4]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroEstibasDePS);
            request.addProperty(_parametroUsuario);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
            }
            catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ActualizarSacosDePSLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarSacosDePSLaminacionDePS";
            OPERATION_NAME = "ActualizarSacosDePSLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroSacosDePS = new PropertyInfo();
            _parametroSacosDePS.setName("pSacosDePS");
            _parametroSacosDePS.setValue(params[3]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[4]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroSacosDePS);
            request.addProperty(_parametroUsuario);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
            }
            catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ActualizarEstibasDePSYNumeroDeLoteLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";
        String _lote = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarEstibasDePSYNumeroDeLoteLaminacionDePS";
            OPERATION_NAME = "ActualizarEstibasDePSYNumeroDeLoteLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroEstibasDePS = new PropertyInfo();
            _parametroEstibasDePS.setName("pNumeroDeEstibas");
            _parametroEstibasDePS.setValue(params[3]);
            PropertyInfo _parametroLoteDePS = new PropertyInfo();
            _parametroLoteDePS.setName("pLoteDePS");
            _parametroLoteDePS.setValue(params[4]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[5]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroEstibasDePS);
            request.addProperty(_parametroLoteDePS);
            request.addProperty(_parametroUsuario);

            //_lote = params[4].toString() + "||" + params[5].toString();

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
            }
            catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerParametrosDeLaminadora extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[50];
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerParametrosDeLaminadora";
            OPERATION_NAME = "ObtenerParametrosDeLaminadora";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroCodigoDeOperador = new PropertyInfo();
            _parametroCodigoDeOperador.setName("pCodigoDeOperador");
            _parametroCodigoDeOperador.setValue(params[3]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                _cantidadDeRegistrosDevueltos = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                    response[i] = x.getProperty(i).toString();
                }
            }
            catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblParametrosLaminacionDePS)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblParametrosLaminacionDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblParametrosLaminacionDePS)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblParametrosLaminacionDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblParametrosLaminacionDePS)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblParametrosLaminacionDePS)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _numeroDeBobina =  result[i].substring(result[i].indexOf("NumeroDeBobina=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("NumeroDeBobina=") + 15).indexOf(";"));
                            String _codigoDeProducto =  result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                            String _velocidadDePulido =  result[i].substring(result[i].indexOf("VelocidadDePulido=") + 18)
                                    .substring(0, result[i].substring(result[i].indexOf("VelocidadDePulido=") + 18).indexOf(";"));
                            String _velocidadDeGoma =  result[i].substring(result[i].indexOf("VelocidadDeGoma=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("VelocidadDeGoma=") + 16).indexOf(";"));
                            String _velocidadDeBomba =  result[i].substring(result[i].indexOf("VelocidadDeBomba=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("VelocidadDeBomba=") + 17).indexOf(";"));
                            String _presionDeBomba =  result[i].substring(result[i].indexOf("PresionDeBomba=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("PresionDeBomba=") + 15).indexOf(";"));
                            String _potenciaDeMotor =  result[i].substring(result[i].indexOf("PotenciaDeMotor=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("PotenciaDeMotor=") + 16).indexOf(";"));
                            String _id =  result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));

                            AgregarLineaDeParametros(
                                    _numeroDeBobina,
                                    _codigoDeProducto,
                                    _velocidadDePulido,
                                    _velocidadDeGoma,
                                    _velocidadDeBomba,
                                    _presionDeBomba,
                                    _potenciaDeMotor,
                                    _id);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerBobinasDeLaminacionDePS extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[50];
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerBobinasDeLaminacionDePS";
            OPERATION_NAME = "ObtenerBobinasDeLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroCodigoDeOperador = new PropertyInfo();
            _parametroCodigoDeOperador.setName("pNombreDeOperador");
            _parametroCodigoDeOperador.setValue(params[3]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                _cantidadDeRegistrosDevueltos = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                    response[i] = x.getProperty(i).toString();
                }
            }
            catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePS)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePS)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePS)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePS)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _numeroDeBobina =  result[i].substring(result[i].indexOf("NumeroDeBobina=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("NumeroDeBobina=") + 15).indexOf(";"));
                            String _codigoDeProducto =  result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                            String _horaInicio =  result[i].substring(result[i].indexOf("HoraInicio=") + 11)
                                    .substring(0, result[i].substring(result[i].indexOf("HoraInicio=") + 11).indexOf(";"));
                            String _horaFin =  result[i].substring(result[i].indexOf("HoraFin=") + 8)
                                    .substring(0, result[i].substring(result[i].indexOf("HoraFin=") + 8).indexOf(";"));
                            String _anchoDeLamina =  result[i].substring(result[i].indexOf("AnchoDeLamina=") + 14)
                                    .substring(0, result[i].substring(result[i].indexOf("AnchoDeLamina=") + 14).indexOf(";"));
                            String _pesoDeBobina =  !result[i].substring(result[i].indexOf("PesoDeBobina=") + 13).startsWith("null")?
                                    result[i].substring(result[i].indexOf("PesoDeBobina=") + 13)
                                    .substring(0, result[i].substring(result[i].indexOf("PesoDeBobina=") + 13).indexOf(";")) : "";
                            String _codigoBobina =  !result[i].substring(result[i].indexOf("CodigoDeBobina=") + 15).startsWith("null")?
                                    result[i].substring(result[i].indexOf("CodigoDeBobina=") + 15)
                                            .substring(0, result[i].substring(result[i].indexOf("CodigoDeBobina=") + 15).indexOf(";")) : "";
                            String _muestra1EspesorDeLaminaExtremoIzq =  !result[i].substring(result[i].indexOf("Muestra1EspesorDeLaminaExtremoIzq=") + 34).startsWith("null")?
                                    result[i].substring(result[i].indexOf("Muestra1EspesorDeLaminaExtremoIzq=") + 34)
                                            .substring(0, result[i].substring(result[i].indexOf("Muestra1EspesorDeLaminaExtremoIzq=") + 34).indexOf(";")) : "";
                            String _muestra1EspesorDeLaminaCentro =  !result[i].substring(result[i].indexOf("Muestra1EspesorDeLaminaCentro=") + 30).startsWith("null")?
                                    result[i].substring(result[i].indexOf("Muestra1EspesorDeLaminaCentro=") + 30)
                                            .substring(0, result[i].substring(result[i].indexOf("Muestra1EspesorDeLaminaCentro=") + 30).indexOf(";")) : "";
                            String _muestra1EspesorDeLaminaExtremoDer =  !result[i].substring(result[i].indexOf("Muestra1EspesorDeLaminaExtremoDer=") + 34).startsWith("null")?
                                    result[i].substring(result[i].indexOf("Muestra1EspesorDeLaminaExtremoDer=") + 34)
                                            .substring(0, result[i].substring(result[i].indexOf("Muestra1EspesorDeLaminaExtremoDer=") + 34).indexOf(";")) : "";
                            String _muestra2EspesorDeLaminaExtremoIzq =  !result[i].substring(result[i].indexOf("Muestra2EspesorDeLaminaExtremoIzq=") + 34).startsWith("null")?
                                    result[i].substring(result[i].indexOf("Muestra2EspesorDeLaminaExtremoIzq=") + 34)
                                            .substring(0, result[i].substring(result[i].indexOf("Muestra2EspesorDeLaminaExtremoIzq=") + 34).indexOf(";")) : "";
                            String _muestra2EspesorDeLaminaCentro =  !result[i].substring(result[i].indexOf("Muestra2EspesorDeLaminaCentro=") + 30).startsWith("null")?
                                    result[i].substring(result[i].indexOf("Muestra2EspesorDeLaminaCentro=") + 30)
                                            .substring(0, result[i].substring(result[i].indexOf("Muestra2EspesorDeLaminaCentro=") + 30).indexOf(";")) : "";
                            String _muestra2EspesorDeLaminaExtremoDer =  !result[i].substring(result[i].indexOf("Muestra2EspesorDeLaminaExtremoDer=") + 34).startsWith("null")?
                                    result[i].substring(result[i].indexOf("Muestra2EspesorDeLaminaExtremoDer=") + 34)
                                            .substring(0, result[i].substring(result[i].indexOf("Muestra2EspesorDeLaminaExtremoDer=") + 34).indexOf(";")) : "";
                            String _muestra3EspesorDeLaminaExtremoIzq =  !result[i].substring(result[i].indexOf("Muestra3EspesorDeLaminaExtremoIzq=") + 34).startsWith("null")?
                                    result[i].substring(result[i].indexOf("Muestra3EspesorDeLaminaExtremoIzq=") + 34)
                                            .substring(0, result[i].substring(result[i].indexOf("Muestra3EspesorDeLaminaExtremoIzq=") + 34).indexOf(";")) : "";
                            String _muestra3EspesorDeLaminaCentro =  !result[i].substring(result[i].indexOf("Muestra3EspesorDeLaminaCentro=") + 30).startsWith("null")?
                                    result[i].substring(result[i].indexOf("Muestra3EspesorDeLaminaCentro=") + 30)
                                            .substring(0, result[i].substring(result[i].indexOf("Muestra3EspesorDeLaminaCentro=") + 30).indexOf(";")) : "";
                            String _muestra3EspesorDeLaminaExtremoDer =  !result[i].substring(result[i].indexOf("Muestra3EspesorDeLaminaExtremoDer=") + 34).startsWith("null")?
                                    result[i].substring(result[i].indexOf("Muestra3EspesorDeLaminaExtremoDer=") + 34)
                                            .substring(0, result[i].substring(result[i].indexOf("Muestra3EspesorDeLaminaExtremoDer=") + 34).indexOf(";")) : "";
                            AgregarLineaDeBobina(
                                    _numeroDeBobina,
                                    _codigoDeProducto,
                                    _horaInicio,
                                    _horaFin,
                                    _anchoDeLamina,
                                    _pesoDeBobina,
                                    _muestra1EspesorDeLaminaExtremoIzq, _muestra1EspesorDeLaminaCentro, _muestra1EspesorDeLaminaExtremoDer,
                                    _muestra2EspesorDeLaminaExtremoIzq, _muestra2EspesorDeLaminaCentro, _muestra2EspesorDeLaminaExtremoDer,
                                    _muestra3EspesorDeLaminaExtremoIzq, _muestra3EspesorDeLaminaCentro, _muestra3EspesorDeLaminaExtremoDer,
                                    _codigoBobina);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso(Excepcion);
                    }
                });
            }
        }
    }

    class ObtenerMuestrasDeBobinaDeLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerMuestrasDeBobinaDeLaminacionDePS";
            OPERATION_NAME = "ObtenerMuestrasDeBobinaDeLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroCodigoDeOperador = new PropertyInfo();
            _parametroCodigoDeOperador.setName("pCodigoDeOperador");
            _parametroCodigoDeOperador.setValue(params[3]);
            PropertyInfo _parametroNumeroDeBobina = new PropertyInfo();
            _parametroNumeroDeBobina.setName("pNumeroDeBobina");
            _parametroNumeroDeBobina.setValue(params[4]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador);
            request.addProperty(_parametroNumeroDeBobina);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                response = x.toString();
            }
            catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        /*((EditText) findViewById(R.id.txtMuestra1ExtremoIzq)).setText(
                                !result.substring(result.indexOf("Muestra1EspesorDeLaminaExtremoIzq=") + 34).startsWith("null") ?
                                result.substring(result.indexOf("Muestra1EspesorDeLaminaExtremoIzq=") + 34)
                                        .substring(0, result.substring(result.indexOf("Muestra1EspesorDeLaminaExtremoIzq=") + 34).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtMuestra1Cen)).setText(
                                !result.substring(result.indexOf("Muestra1EspesorDeLaminaCentro=") + 30).startsWith("null") ?
                                result.substring(result.indexOf("Muestra1EspesorDeLaminaCentro=") + 30)
                                        .substring(0, result.substring(result.indexOf("Muestra1EspesorDeLaminaCentro=") + 30).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtMuestra1ExtremoDer)).setText(
                                !result.substring(result.indexOf("Muestra1EspesorDeLaminaExtremoDer=") + 34).startsWith("null") ?
                                result.substring(result.indexOf("Muestra1EspesorDeLaminaExtremoDer=") + 34)
                                        .substring(0, result.substring(result.indexOf("Muestra1EspesorDeLaminaExtremoDer=") + 34).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtMuestra2ExtremoIzq)).setText(
                                !result.substring(result.indexOf("Muestra2EspesorDeLaminaExtremoIzq=") + 34).startsWith("null") ?
                                result.substring(result.indexOf("Muestra2EspesorDeLaminaExtremoIzq=") + 34)
                                        .substring(0, result.substring(result.indexOf("Muestra2EspesorDeLaminaExtremoIzq=") + 34).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtMuestra2Cen)).setText(
                                !result.substring(result.indexOf("Muestra2EspesorDeLaminaCentro=") + 30).startsWith("null") ?
                                result.substring(result.indexOf("Muestra2EspesorDeLaminaCentro=") + 30)
                                        .substring(0, result.substring(result.indexOf("Muestra2EspesorDeLaminaCentro=") + 30).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtMuestra2ExtremoDer)).setText(
                                !result.substring(result.indexOf("Muestra2EspesorDeLaminaExtremoDer=") + 34).startsWith("null") ?
                                result.substring(result.indexOf("Muestra2EspesorDeLaminaExtremoDer=") + 34)
                                        .substring(0, result.substring(result.indexOf("Muestra2EspesorDeLaminaExtremoDer=") + 34).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtMuestra3ExtremoIzq)).setText(
                                !result.substring(result.indexOf("Muestra3EspesorDeLaminaExtremoIzq=") + 34).startsWith("null") ?
                                result.substring(result.indexOf("Muestra3EspesorDeLaminaExtremoIzq=") + 34)
                                        .substring(0, result.substring(result.indexOf("Muestra3EspesorDeLaminaExtremoIzq=") + 34).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtMuestra3Cen)).setText(
                                !result.substring(result.indexOf("Muestra3EspesorDeLaminaCentro=") + 30).startsWith("null") ?
                                result.substring(result.indexOf("Muestra3EspesorDeLaminaCentro=") + 30)
                                        .substring(0, result.substring(result.indexOf("Muestra3EspesorDeLaminaCentro=") + 30).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtMuestra3ExtremoDer)).setText(
                                !result.substring(result.indexOf("Muestra3EspesorDeLaminaExtremoDer=") + 34).startsWith("null") ?
                                result.substring(result.indexOf("Muestra3EspesorDeLaminaExtremoDer=") + 34)
                                        .substring(0, result.substring(result.indexOf("Muestra3EspesorDeLaminaExtremoDer=") + 34).indexOf(";")) : "");*/

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerTemperaturasDeLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerTemperaturasDeLaminacionDePS";
            OPERATION_NAME = "ObtenerTemperaturasDeLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroCodigoDeOperador = new PropertyInfo();
            _parametroCodigoDeOperador.setName("pCodigoDeOperador");
            _parametroCodigoDeOperador.setValue(params[3]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                response = x.toString();
            }
            catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        ((EditText) findViewById(R.id.txtZona1TunelDePS)).setText(
                                !result.substring(result.indexOf("TunelZona1=") + 11).startsWith("null") ?
                                result.substring(result.indexOf("TunelZona1=") + 11)
                                        .substring(0, result.substring(result.indexOf("TunelZona1=") + 11).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona2TunelDePS)).setText(
                                !result.substring(result.indexOf("TunelZona2=") + 11).startsWith("null") ?
                                result.substring(result.indexOf("TunelZona2=") + 11)
                                        .substring(0, result.substring(result.indexOf("TunelZona2=") + 11).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona3TunelDePS)).setText(
                                !result.substring(result.indexOf("TunelZona3=") + 11).startsWith("null") ?
                                result.substring(result.indexOf("TunelZona3=") + 11)
                                        .substring(0, result.substring(result.indexOf("TunelZona3=") + 11).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona4TunelDePS)).setText(
                                !result.substring(result.indexOf("TunelZona4=") + 11).startsWith("null") ?
                                result.substring(result.indexOf("TunelZona4=") + 11)
                                        .substring(0, result.substring(result.indexOf("TunelZona4=") + 11).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona5TunelDePS)).setText(
                                !result.substring(result.indexOf("TunelZona5=") + 11).startsWith("null") ?
                                result.substring(result.indexOf("TunelZona5=") + 11)
                                        .substring(0, result.substring(result.indexOf("TunelZona5=") + 11).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona1PlatoDePS)).setText(
                                !result.substring(result.indexOf("PlatoZona1=") + 11).startsWith("null") ?
                                result.substring(result.indexOf("PlatoZona1=") + 11)
                                        .substring(0, result.substring(result.indexOf("PlatoZona1=") + 11).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona2PlatoDePS)).setText(
                                !result.substring(result.indexOf("PlatoZona2=") + 11).startsWith("null") ?
                                result.substring(result.indexOf("PlatoZona2=") + 11)
                                        .substring(0, result.substring(result.indexOf("PlatoZona2=") + 11).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona3PlatoDePS)).setText(
                                !result.substring(result.indexOf("PlatoZona3=") + 11).startsWith("null") ?
                                result.substring(result.indexOf("PlatoZona3=") + 11)
                                        .substring(0, result.substring(result.indexOf("PlatoZona3=") + 11).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona4PlatoDePS)).setText(
                                !result.substring(result.indexOf("PlatoZona4=") + 11).startsWith("null") ?
                                result.substring(result.indexOf("PlatoZona4=") + 11)
                                        .substring(0, result.substring(result.indexOf("PlatoZona4=") + 11).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona5PlatoDePS)).setText(
                                !result.substring(result.indexOf("PlatoZona5=") + 11).startsWith("null") ?
                                result.substring(result.indexOf("PlatoZona5=") + 11)
                                        .substring(0, result.substring(result.indexOf("PlatoZona5=") + 11).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona1CabezalDePS)).setText(
                                !result.substring(result.indexOf("CabezalZona1=") + 13).startsWith("null") ?
                                result.substring(result.indexOf("CabezalZona1=") + 13)
                                        .substring(0, result.substring(result.indexOf("CabezalZona1=") + 13).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona2CabezalDePS)).setText(
                                !result.substring(result.indexOf("CabezalZona2=") + 13).startsWith("null") ?
                                result.substring(result.indexOf("CabezalZona2=") + 13)
                                        .substring(0, result.substring(result.indexOf("CabezalZona2=") + 13).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona3CabezalDePS)).setText(
                                !result.substring(result.indexOf("CabezalZona3=") + 13).startsWith("null") ?
                                result.substring(result.indexOf("CabezalZona3=") + 13)
                                        .substring(0, result.substring(result.indexOf("CabezalZona3=") + 13).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona4CabezalDePS)).setText(
                                !result.substring(result.indexOf("CabezalZona4=") + 13).startsWith("null") ?
                                result.substring(result.indexOf("CabezalZona4=") + 13)
                                        .substring(0, result.substring(result.indexOf("CabezalZona4=") + 13).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtZona5CabezalDePS)).setText(
                                !result.substring(result.indexOf("CabezalZona5=") + 13).startsWith("null") ?
                                result.substring(result.indexOf("CabezalZona5=") + 13)
                                        .substring(0, result.substring(result.indexOf("CabezalZona5=") + 13).indexOf(";")) : "");

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerSacosEstibasDeLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerSacosEstibasDeLaminacionDePS";
            OPERATION_NAME = "ObtenerSacosEstibasDeLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroCodigoDeOperador = new PropertyInfo();
            _parametroCodigoDeOperador.setName("pCodigoDeOperador");
            _parametroCodigoDeOperador.setValue(params[3]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                response = x.toString();
            }
            catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        ((EditText) findViewById(R.id.txtSacosUtilizadosLaminacionDePS)).setText(
                                !result.substring(result.indexOf("SacosDeColorante=") + 17).startsWith("null") ?
                                result.substring(result.indexOf("SacosDeColorante=") + 17)
                                        .substring(0, result.substring(result.indexOf("SacosDeColorante=") + 17).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtEstibasSacadasLaminacionDePS)).setText(
                                !result.substring(result.indexOf("EstibasDePS=") + 12).startsWith("null") ?
                                result.substring(result.indexOf("EstibasDePS=") + 12)
                                        .substring(0, result.substring(result.indexOf("EstibasDePS=") + 12).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtSacosPSUtilizadosLaminacionDePS)).setText(
                                !result.substring(result.indexOf("SacosDePS=") + 10).startsWith("null") ?
                                result.substring(result.indexOf("SacosDePS=") + 10)
                                        .substring(0, result.substring(result.indexOf("SacosDePS=") + 10).indexOf(";")) : "");

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerLotesColoranteYPSDeLaminacionDePS extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[50];
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerLotesColoranteYPSDeLaminacionDePS";
            OPERATION_NAME = "ObtenerLotesColoranteYPSDeLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeLaminadora = new PropertyInfo();
            _parametroCodigoDeLaminadora.setName("pCodigoDeLaminadora");
            _parametroCodigoDeLaminadora.setValue(params[2]);
            PropertyInfo _parametroCodigoDeOperador = new PropertyInfo();
            _parametroCodigoDeOperador.setName("pCodigoDeOperador");
            _parametroCodigoDeOperador.setValue(params[3]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador);

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                _cantidadDeRegistrosDevueltos = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                    response[i] = x.getProperty(i).toString();
                }
            }
            catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeaderColorante = (TableRow) ((TableLayout) findViewById(R.id.tblLoteColoranteLaminacionDePS)).getChildAt(0);
                        TableRow _trFooterColorante = (TableRow) ((TableLayout) findViewById(R.id.tblLoteColoranteLaminacionDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblLoteColoranteLaminacionDePS)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblLoteColoranteLaminacionDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblLoteColoranteLaminacionDePS)).addView(_trHeaderColorante);
                        ((TableLayout) findViewById(R.id.tblLoteColoranteLaminacionDePS)).addView(_trFooterColorante);

                        TableRow _trHeaderPS = (TableRow) ((TableLayout) findViewById(R.id.tblLotePSLaminacionDePS)).getChildAt(0);
                        TableRow _trFooterPS = (TableRow) ((TableLayout) findViewById(R.id.tblLotePSLaminacionDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblLotePSLaminacionDePS)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblLotePSLaminacionDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblLotePSLaminacionDePS)).addView(_trHeaderPS);
                        ((TableLayout) findViewById(R.id.tblLotePSLaminacionDePS)).addView(_trFooterPS);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));
                            String _loteDeColorante = result[i].substring(result[i].indexOf("LoteDeColorante=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("LoteDeColorante=") + 16).indexOf(";"));
                            String _estibasDePS = result[i].substring(result[i].indexOf("EstibasDePS=") + 12)
                                    .substring(0, result[i].substring(result[i].indexOf("EstibasDePS=") + 12).indexOf(";"));
                            String _loteDePS = result[i].substring(result[i].indexOf("LoteDePS=") + 9)
                                    .substring(0, result[i].substring(result[i].indexOf("LoteDePS=") + 9).indexOf(";"));

                            if(_loteDeColorante.compareTo("null") != 0)
                                AgregarLineaDeColorante(_loteDeColorante, _id);

                            if(_estibasDePS.compareTo("0") != 0 ||
                                    _loteDePS.compareTo("null") != 0)
                                AgregarLineaDePS(_estibasDePS, _loteDePS, _id);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class BorrarBobinaDeLaminacionDePS extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/BorrarBobinaDeLaminacionDePS";
            OPERATION_NAME = "BorrarBobinaDeLaminacionDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo pCodigoDeBobina = new PropertyInfo();
            pCodigoDeBobina.setName("pCodigoDeBobina");
            pCodigoDeBobina.setValue(params[0]);

            request.addProperty(pCodigoDeBobina);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
            }
            catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if(Excepcion != ""){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    private void MostrarVentanaDeProgreso() {
        if(!_ventanaDeProgreso.isShowing()) {
            _ventanaDeProgreso.setMessage("Actualizando...");
            _ventanaDeProgreso.setCancelable(false);
            _ventanaDeProgreso.show();
        }
    }

    private void CerrarVentanaDeProgreso(String pExcepcion) {
        _lblInfo.setText(pExcepcion.compareTo("") != 0 ? pExcepcion : "Listo");
        _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));

        _ventanaDeProgreso.cancel();
    }
}