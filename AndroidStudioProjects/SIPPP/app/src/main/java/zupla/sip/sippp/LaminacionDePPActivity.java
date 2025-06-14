package zupla.sip.sippp;

import android.app.Activity;
import android.app.DatePickerDialog;
import android.app.ProgressDialog;
import android.app.TimePickerDialog;
import android.content.Context;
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
import android.widget.DatePicker;
import android.widget.EditText;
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
import org.ksoap2.serialization.SoapSerializationEnvelope;
import org.ksoap2.transport.HttpTransportSE;

import java.text.DecimalFormat;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.Date;
import java.util.List;
import java.util.Locale;
import java.util.concurrent.TimeUnit;

public class LaminacionDePPActivity extends Activity {
    TextView _lblInfo;
    ProgressDialog _ventanaDeProgreso;
    private SimpleDateFormat dateFormatter;
    private DatePickerDialog fromDatePickerDialog;
    int _llamadasAServiciosWEB = 0;
    private Handler mHandler = new Handler();
    private final String[] opciones = {
            "Control de Materia Prima",
            "Bobinas",
            "Control de temperatura",
            "Desperdicio",
            "Observación"
    };
    private TimePickerDialog seleccionadorDeHora;
    List<String> _lista = new ArrayList<>();

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_laminacion_de_pp);

        _lblInfo = (TextView) findViewById(R.id.lblInfo);
        _ventanaDeProgreso = new ProgressDialog(this, R.style.TemaVentanaDeProgreso);
        dateFormatter = new SimpleDateFormat("dd/MM/yyyy", Locale.US);

        EstablecerFechaPorDefecto();
        HacerInvisibleLosFrames();
        ObtenerListasDeTurnosLaminadorasOperadoresYProductos();
        CargarLaListaDeOpcionesYSusAcciones();

        //// agrega el listener para que se muestre el datePicker
        findViewById(R.id.txtFechaLaminacionDePP).setOnClickListener(new View.OnClickListener() {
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
                ((EditText) findViewById(R.id.txtFechaLaminacionDePP)).setText(dateFormatter.format(newDate.getTime()));

                ObtenerOperadores _operadores = new ObtenerOperadores();
                try {
                    _operadores.execute("4");
                    if (!_operadores.Excepcion.equals("")) {
                        MostrarMensajeDeErrorPorPantalla(_operadores.Excepcion);
                    }
                } catch (Exception ex) {
                    MostrarMensajeDeError(ex.getMessage(), true);
                }
            }
        }, newCalendar.get(Calendar.YEAR), newCalendar.get(Calendar.MONTH), newCalendar.get(Calendar.DAY_OF_MONTH));

        AgregarListenerEnBotonSalir();
        AgregarListenerEnBotonConsultar();
        AgregarListenerEnTextosyComboDeMateriaPrima();
        AgregarListenerEnBotonAgregarLoteDeMateriaPrima();
        AgregarListanerEnBotonAgregarBobina();
        AgregarListenerEnBotonAgregarDesperdicio();
        AgregarListenerEnControlDeTemperatura();
        AgregarListenerEnObservacion();
    }

    private void MostrarMensajeDeErrorPorPantalla(String pExcepcion) {
        Toast.makeText(LaminacionDePPActivity.this, pExcepcion, Toast.LENGTH_LONG).show();
    }

    private void EstablecerFechaPorDefecto() {
        Calendar _cal = Calendar.getInstance();
        if (_cal.get(Calendar.HOUR_OF_DAY) <= 6) {
            ((EditText) findViewById(R.id.txtFechaLaminacionDePP)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1)) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        } else {
            ((EditText) findViewById(R.id.txtFechaLaminacionDePP)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH)) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH))) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        }

        ObtenerOperadores _operadores = new ObtenerOperadores();
        try {
            _operadores.execute("4");
            if (!_operadores.Excepcion.equals("")) {
                MostrarMensajeDeErrorPorPantalla(_operadores.Excepcion);
            }
        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), true);
        }
    }

    private void HacerInvisibleLosFrames() {
        findViewById(R.id.fraBobinaDeLaminacionPP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraControlDeTemperaturaDeLaminacionPP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraControlDeMateriaPrimaDeLaminacionPP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraObservacionDeLaminacionPP).setVisibility(View.INVISIBLE);
    }

    private void ObtenerListasDeTurnosLaminadorasOperadoresYProductos() {
        String _exp;

        ObtenerTurnos _turnos = new ObtenerTurnos();
        ObtenerLaminadoras _laminadoras = new ObtenerLaminadoras();
        //ObtenerOperadores _operadores = new ObtenerOperadores();
        ObtenerProductos _productos = new ObtenerProductos();
        ObtenerTiposDeMateriaPrima _tiposDeMateriaPrima = new ObtenerTiposDeMateriaPrima();
        try {
            _turnos.execute("null");
            _laminadoras.execute("4");
            //_operadores.execute("4");
            _productos.execute("4");
            _tiposDeMateriaPrima.execute("4");
            if (!_turnos.Excepcion.equals("") ||
                    !_laminadoras.Excepcion.equals("") ||
                    //!_operadores.Excepcion.equals("") ||
                    !_productos.Excepcion.equals("") ||
                    !_tiposDeMateriaPrima.Excepcion.equals("")) {
                _exp = _turnos.Excepcion + "||" +
                        _laminadoras.Excepcion + "||" +
                        //_operadores.Excepcion + "||" +
                        _productos.Excepcion + "||" +
                        _tiposDeMateriaPrima.Excepcion;
                MostrarMensajeDeError(_exp, false);
            }
        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), true);
        }
    }

    private void CargarLaListaDeOpcionesYSusAcciones() {
        final ListView lstOpciones = (ListView) findViewById(R.id.lstOpcionesDeLaminacionDePP);

        lstOpciones.setAdapter(new ArrayAdapter<>(this, R.layout.item_de_lista_de_opciones, android.R.id.text1, opciones));
        lstOpciones.setOnItemClickListener(new AdapterView.OnItemClickListener() {
            @Override
            public void onItemClick(AdapterView<?> arg0, View arg1, int arg2, long arg3) {
                Enums.OpcionesDeCuerpo _opc = Enums.OpcionesDeCuerpo.valueOf(opciones[arg2].replace(" ", "_"));
                switch (_opc) {
                    case Bobinas:
                        HacerVisibleFrameSeleccionado(R.id.fraBobinaDeLaminacionPP);
                        break;
                    case Control_de_temperatura:
                        HacerVisibleFrameSeleccionado(R.id.fraControlDeTemperaturaDeLaminacionPP);
                        break;
                    case Control_de_Materia_Prima:
                        HacerVisibleFrameSeleccionado(R.id.fraControlDeMateriaPrimaDeLaminacionPP);
                        break;
                    case Desperdicio:
                        HacerVisibleFrameSeleccionado(R.id.fraDesperdicioDeLaminacionDePP);
                        break;
                    case Observación:
                        HacerVisibleFrameSeleccionado(R.id.fraObservacionDeLaminacionPP);
                        break;
                }
            }
        });
    }

    private void HacerVisibleFrameSeleccionado(int pView) {
        findViewById(R.id.fraBobinaDeLaminacionPP).setVisibility(R.id.fraBobinaDeLaminacionPP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraControlDeTemperaturaDeLaminacionPP).setVisibility(R.id.fraControlDeTemperaturaDeLaminacionPP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraControlDeMateriaPrimaDeLaminacionPP).setVisibility(R.id.fraControlDeMateriaPrimaDeLaminacionPP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraDesperdicioDeLaminacionDePP).setVisibility(R.id.fraDesperdicioDeLaminacionDePP== pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraObservacionDeLaminacionPP).setVisibility(R.id.fraObservacionDeLaminacionPP == pView ? View.VISIBLE : View.GONE);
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
            } catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if (!Excepcion.equals("")) {
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("CodigoTurno=") + 12);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(LaminacionDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpTurnos = (Spinner) findViewById(R.id.drpTurnosLaminacionDePP);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpTurnos.setAdapter(dataAdapter);

                        Calendar _cal = Calendar.getInstance();
                        int _turno = _cal.get(Calendar.HOUR_OF_DAY) <= 14 ? 1 :
                                (_cal.get(Calendar.HOUR_OF_DAY) >= 15 && _cal.get(Calendar.HOUR_OF_DAY) <= 22 ? 2 : 3);
                        ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).setSelection(_turno);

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
            } catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if (!Excepcion.equals("")) {
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(LaminacionDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpLaminadoras = (Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpLaminadoras.setAdapter(dataAdapter);
                        drpLaminadoras.setSelection(1);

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
            /*SOAP_ACTION = "http://tempuri.org/Trabajador/ObtenerOperadoresPorPlanta";
            OPERATION_NAME = "ObtenerOperadoresPorPlanta";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/RRHH/Trabajador.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);*/

            SOAP_ACTION = "http://tempuri.org/Trabajador/ObtenerOperadores";
            OPERATION_NAME = "ObtenerOperadores";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/RRHH/Trabajador.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            /*PropertyInfo _parametroIdPlanta = new PropertyInfo();
            _parametroIdPlanta.setName("pIdPlanta");
            _parametroIdPlanta.setValue(params[0]);
            request.addProperty(_parametroIdPlanta);*/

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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lista.clear();
                        _lista.add("...");
                        SimpleDateFormat _sdfHoy = new SimpleDateFormat("dd/MM/yyyy");
                        SimpleDateFormat _sdf = new SimpleDateFormat("yyyy-MM-dd");
                        //SimpleDateFormat _sdf = new SimpleDateFormat("dd/MM/yyyy");
                        Date _hoy;
                        try {
                            _hoy = _sdfHoy.parse(((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString());
                            for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                                String _temp1 = result[i].substring(result[i].indexOf("FechaDesactivacion=") + 19);
                                Date _fechaDeDesactivacion = _temp1.startsWith("null") ? _hoy : _sdf.parse(_temp1.substring(0, 10));

                                if (_hoy.compareTo(_fechaDeDesactivacion) <= 0) {
                                    String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                                    _lista.add(_temp.substring(0, _temp.indexOf(";")));
                                }
                            }

                            ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(LaminacionDePPActivity.this,
                                    android.R.layout.simple_spinner_item, _lista);
                            Spinner drpOperadores1 = (Spinner) findViewById(R.id.drpOperador1LaminacionDePP);
                            Spinner drpOperadores2 = (Spinner) findViewById(R.id.drpOperador2LaminacionDePP);
                            Spinner drpOperadores3 = (Spinner) findViewById(R.id.drpOperador3LaminacionDePP);
                            dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                            drpOperadores1.setAdapter(dataAdapter);
                            drpOperadores2.setAdapter(dataAdapter);
                            drpOperadores3.setAdapter(dataAdapter);


                        } catch (ParseException e) {
                            MostrarMensajeDeErrorPorPantalla(e.getMessage());;
                        } finally {
                            _llamadasAServiciosWEB -= 1;
                            if (_llamadasAServiciosWEB <= 0)
                                CerrarVentanaDeProgreso("");
                        }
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
            } catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if (!Excepcion.equals("")) {
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(LaminacionDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpLaminadoras = (Spinner) findViewById(R.id.drpProductosLaminacionDePP);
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

    class ObtenerTiposDeMateriaPrima extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Produccion/ObtenerTiposDeMateriaPrima";
            OPERATION_NAME = "ObtenerTiposDeMateriaPrima";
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
            } catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String[] result) {
            if (!Excepcion.equals("")) {
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("CodigoDeTipoDeMateriaPrima=") + 27);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(LaminacionDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpTiposDeMateriaPrima = (Spinner) findViewById(R.id.drpTipoDeMateriaPrimaDeLaminacionDePP);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpTiposDeMateriaPrima.setAdapter(dataAdapter);

                        _llamadasAServiciosWEB -= 1;
                        if (_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    private void AgregarListenerEnBotonSalir() {
        findViewById(R.id.btnSalirDeLaminacionDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                finish();
            }
        });
    }

    private void AgregarListenerEnBotonConsultar() {
        findViewById(R.id.btnConsultarLaminacionDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String _exp;

                String _fecha = ((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString();
                String _turno = ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedView()).getText().toString();
                String _laminadora = ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedView()).getText().toString();
                String _operador1 = ((TextView) ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedView()).getText().toString();
                String _operador2 = ((TextView) ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedView()).getText().toString();
                String _operador3 = ((TextView) ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedView()).getText().toString();

                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                //// obtener datos del día, turno y laminadora especificado
                ObtenerMolidoVirgenTipoDeMateriaPrimaYObservacionDeLaminacionDePP _tipoMateriaPrima = new ObtenerMolidoVirgenTipoDeMateriaPrimaYObservacionDeLaminacionDePP();
                ObtenerLotesMateriaPrimaDeLaminacionDePP _lotes = new ObtenerLotesMateriaPrimaDeLaminacionDePP();
                ObtenerBobinasDeLaminacionDePP _bobinasDeLaminacionDePP = new ObtenerBobinasDeLaminacionDePP();
                ObtenerTemperaturasDeLaminacionDePP _temperaturasDeLaminacionDePP = new ObtenerTemperaturasDeLaminacionDePP();
                ObtenerDesperdicioDeLaminacionDePP _desperdicioDeLaminacionDePP = new ObtenerDesperdicioDeLaminacionDePP();
                try {
                    _tipoMateriaPrima.execute(_fecha, _turno, _laminadora, _operador1, _operador2, _operador3);
                    _lotes.execute(_fecha, _turno, _laminadora, _operador1, _operador2, _operador3);
                    _bobinasDeLaminacionDePP.execute(_fecha, _turno, _laminadora, _operador1, _operador2, _operador3);
                    _temperaturasDeLaminacionDePP.execute(_fecha, _turno, _laminadora, _operador1, _operador2, _operador3);
                    _desperdicioDeLaminacionDePP.execute(_fecha, _turno, _laminadora);
                    if (!_lotes.Excepcion.equals("") ||
                            !_bobinasDeLaminacionDePP.Excepcion.equals("") ||
                            !_temperaturasDeLaminacionDePP.Excepcion.equals("") ||
                            !_tipoMateriaPrima.Excepcion.equals("")) {
                        _exp = _lotes.Excepcion + "-||-" +
                                _bobinasDeLaminacionDePP.Excepcion + "-||-" +
                                _temperaturasDeLaminacionDePP.Excepcion + "-||-" +
                                _tipoMateriaPrima.Excepcion;
                        MostrarMensajeDeError(_exp, false);
                    } else {
                        _lblInfo.setText("Listo");
                        _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));
                    }
                } catch (Exception ex) {
                    MostrarMensajeDeError(ex.getMessage(), true);
                }
            }
        });
    }

    private void AgregarListenerEnTextosyComboDeMateriaPrima() {
        findViewById(R.id.txtMolidoDeLaminacionDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    CalcularProporcionMolidoVirgen(
                            Integer.valueOf(((EditText) findViewById(R.id.txtMolidoDeLaminacionDePP)).getText().toString()),
                            0);
                    ActualizarBaseDeDatosConProporcionDeMateriaPrima();
                    return true;
                }
                return false;
            }
        });

        findViewById(R.id.txtVirgenDeLaminacionDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    CalcularProporcionMolidoVirgen(
                            0,
                            Integer.valueOf(((EditText) findViewById(R.id.txtVirgenDeLaminacionDePP)).getText().toString()));
                    ActualizarBaseDeDatosConProporcionDeMateriaPrima();
                    return true;
                }
                return false;
            }
        });

        ((Spinner) findViewById(R.id.drpTipoDeMateriaPrimaDeLaminacionDePP)).setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                if (position <= 0 || ((TextView) view).getText().toString().equals(((TextView) findViewById(R.id.txtTipoDeMateriaPrimaDeLaminacionDePP)).getText().toString()))
                    return;

                String _tipoSeleccionado = ((TextView) view).getText().toString();
                ActualizarBaseDeDatosConTipoDeMateriaPrima(_tipoSeleccionado);
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });
    }

    private void AgregarListenerEnBotonAgregarLoteDeMateriaPrima() {
        findViewById(R.id.btnAgregarLoteDeMateriaPrimaDeLaminacionDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeMateriaPrimaLoteDeLaminacionDePP("", "", "");
            }
        });
    }

    private void AgregarListanerEnBotonAgregarBobina() {
        findViewById(R.id.btnAgregarBobinaDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeBobina("", "", "", "", "", "",
                        "", "", "", "", "", "", false, "");
            }
        });
    }

    private void AgregarListenerEnBotonAgregarDesperdicio() {
        findViewById(R.id.btnAgregarTortaDeLaminacionDePP).setOnClickListener(new View.OnClickListener() {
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
        ImageButton btnEliminarDesperdicioDeLaminacionDePP = new ImageButton(this);
        btnEliminarDesperdicioDeLaminacionDePP.setContentDescription(pId);
        btnEliminarDesperdicioDeLaminacionDePP.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarDesperdicioDeLaminacionDePP.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarDesperdicioDeLaminacionDePP.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeDesperdicioDeLaminacionDePP(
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
                    ActualizarBaseDeDatosConDesperdicioDeLaminacionDePP(_tr);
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
                    ActualizarBaseDeDatosConDesperdicioDeLaminacionDePP(_tr);
                    return true;
                }
                return false;
            }
        });

        //_ll.addView(txtNumero);
        _ll.addView(txtPeso);
        _ll.addView(btnEliminarDesperdicioDeLaminacionDePP);

        _tr.addView(_ll);

        ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePP)).addView(
                _tr, ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePP)).getChildCount() -1);
    }

    private void BorrarRegistroDeDesperdicioDeLaminacionDePP(String pId) {
        if (!pId.equals("")) {
            String _exp;
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarDesperdicioDeLaminacionDePP _desperdicio = new BorrarDesperdicioDeLaminacionDePP();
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

    private void ActualizarBaseDeDatosConDesperdicioDeLaminacionDePP(TableRow pTr) {
        if (((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedItemPosition() > 0
                ) &&
                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString().compareTo("") != 0
                ) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarDesperdicioDeLaminacionDePP _desperdicio = new ActualizarDesperdicioDeLaminacionDePP();
            try {
                _desperdicio.execute(
                        ((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedView()).getText().toString(),
                        "0",
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0 )).getText().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    class ActualizarDesperdicioDeLaminacionDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarDesperdicioDeLaminacionDePP";
            OPERATION_NAME = "ActualizarDesperdicioDeLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador1");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroNombreDeOperador2 = new PropertyInfo();
            _parametroNombreDeOperador2.setName("pNombreDeOperador2");
            _parametroNombreDeOperador2.setValue(params[4]);
            PropertyInfo _parametroNombreDeOperador3 = new PropertyInfo();
            _parametroNombreDeOperador3.setName("pNombreDeOperador3");
            _parametroNombreDeOperador3.setValue(params[5]);
            PropertyInfo _parametroNumero = new PropertyInfo();
            _parametroNumero.setName("pNumero");
            _parametroNumero.setValue(params[6]);
            PropertyInfo _parametroPeso = new PropertyInfo();
            _parametroPeso.setName("pPeso");
            _parametroPeso.setValue(params[7]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[8]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroNombreDeOperador2);
            request.addProperty(_parametroNombreDeOperador3);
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

    private void AgregarListenerEnControlDeTemperatura() {
        findViewById(R.id.txtEntradaDeLaminacionDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConControlDeTemperaturaDeLaminacionDePP();
                    return true;
                }
                return false;
            }
        });
        findViewById(R.id.txtCilindroDeLaminacionDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConControlDeTemperaturaDeLaminacionDePP();
                    return true;
                }
                return false;
            }
        });
        findViewById(R.id.txtFiltroDeLaminacionDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConControlDeTemperaturaDeLaminacionDePP();
                    return true;
                }
                return false;
            }
        });
        findViewById(R.id.txtBombaDeLaminacionDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConControlDeTemperaturaDeLaminacionDePP();
                    return true;
                }
                return false;
            }
        });
        findViewById(R.id.txtCabezalDeFundicionDeLaminacionDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConControlDeTemperaturaDeLaminacionDePP();
                    return true;
                }
                return false;
            }
        });
        findViewById(R.id.txtLabioToberaDeLaminacionDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConControlDeTemperaturaDeLaminacionDePP();
                    return true;
                }
                return false;
            }
        });
        findViewById(R.id.txtCilindro1DeLaminacionDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConControlDeTemperaturaDeLaminacionDePP();
                    return true;
                }
                return false;
            }
        });
        findViewById(R.id.txtCilindro2DeLaminacionDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConControlDeTemperaturaDeLaminacionDePP();
                    return true;
                }
                return false;
            }
        });
        findViewById(R.id.txtCilindro3DeLaminacionDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConControlDeTemperaturaDeLaminacionDePP();
                    return true;
                }
                return false;
            }
        });
    }

    private void AgregarListenerEnObservacion() {
        findViewById(R.id.txtObservacionDeLaminacionDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConOnservacionDeLaminacionDePP();
                    return true;
                }
                return false;
            }
        });
    }

    private void AgregarLineaDeMateriaPrimaLoteDeLaminacionDePP(String pLoteDeMateriaPrima, String pNumeroDeSacos, final String pId) {
        TableRow _tr = new TableRow(this);

        EditText txtLoteDeMateriaPrima = new EditText(this);
        txtLoteDeMateriaPrima.setBackgroundResource(R.drawable.cell_shape);
        txtLoteDeMateriaPrima.setText(pLoteDeMateriaPrima);
        txtLoteDeMateriaPrima.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent();
                    ActualizarBaseDeDatosConMateriaPrimaLoteDeLaminacionDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        EditText txtNumeroDeSacos = new EditText(this);
        txtNumeroDeSacos.setBackgroundResource(R.drawable.cell_shape);
        txtNumeroDeSacos.setInputType(InputType.TYPE_CLASS_NUMBER);
        txtNumeroDeSacos.setText(pNumeroDeSacos);
        txtNumeroDeSacos.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent();
                    ActualizarBaseDeDatosConMateriaPrimaLoteDeLaminacionDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        ImageButton btnEliminarLoteDeMateriaPrimaDeLaminacionDePP = new ImageButton(LaminacionDePPActivity.this);
        btnEliminarLoteDeMateriaPrimaDeLaminacionDePP.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarLoteDeMateriaPrimaDeLaminacionDePP.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarLoteDeMateriaPrimaDeLaminacionDePP.setContentDescription(pId);
        btnEliminarLoteDeMateriaPrimaDeLaminacionDePP.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeLoteDeMateriaPrimaDeLaminacionDePP(
                        pId
                );
            }
        });

        _tr.addView(txtLoteDeMateriaPrima);
        _tr.addView(txtNumeroDeSacos);
        _tr.addView(btnEliminarLoteDeMateriaPrimaDeLaminacionDePP);

        ((TableLayout) findViewById(R.id.tblMateriaPrimaDeLaminacionDePP)).addView(_tr);
    }

    private void AgregarLineaDeBobina(
            String pNumero, String pCodigoDeProducto, String pHoraInicio, String pHoraFin,
            String pEspesor1, String pEspesor2, String pEspesor3, String pEspesor4,
            String pAnchoDeLamina, String pVelocidadPromedio, String pDiametro,
            String pTiempoDeFabricacion, boolean pPNC, final String pCodigoDeBobina) {
        TableRow _tr = new TableRow(this);
        LinearLayout _ll = new LinearLayout(this);

        EditText txtNumero = new EditText(this);
        txtNumero.setWidth(50);
        txtNumero.setBackgroundResource(R.drawable.cell_shape);
        txtNumero.setInputType(InputType.TYPE_CLASS_NUMBER);
        txtNumero.setText(pNumero);
        txtNumero.setTextSize(20);
        Spinner drpProductos = new Spinner(this);
        drpProductos.setMinimumWidth(120);
        drpProductos.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _productos = new ArrayList<>();
        for (int _producto = 0; _producto < ((Spinner) findViewById(R.id.drpProductosLaminacionDePP)).getCount(); _producto++) {
            _productos.add(((Spinner) findViewById(R.id.drpProductosLaminacionDePP)).getItemAtPosition(_producto).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<>(this,
                android.R.layout.simple_spinner_item, _productos);
        dataAdapter2.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpProductos.setAdapter(dataAdapter2);
        int _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpProductos.getCount(); _item++) {
            if (drpProductos.getItemAtPosition(_item).toString().compareTo(pCodigoDeProducto) == 0) {
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpProductos.setSelection(_indiceParaSeleccionar);
        EditText txtHoraInicio = new EditText(this);
        txtHoraInicio.setWidth(77);
        txtHoraInicio.setBackgroundResource(R.drawable.cell_shape);
        txtHoraInicio.setFocusable(false);
        txtHoraInicio.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txt = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int hour = mcurrentTime.get(Calendar.HOUR_OF_DAY);
                int minute = mcurrentTime.get(Calendar.MINUTE);
                seleccionadorDeHora = new TimePickerDialog(LaminacionDePPActivity.this, new TimePickerDialog.OnTimeSetListener() {
                    @Override
                    public void onTimeSet(TimePicker timePicker, int selectedHour, int selectedMinute) {
                        timePicker.setIs24HourView(false);
                        _txt.setText(
                                (selectedHour > 9 ? selectedHour : "0" + selectedHour)
                                        + ":" +
                                        (selectedMinute > 9 ? selectedMinute : "0" + selectedMinute));
                        CalcularTiempoDeFabricacion((LinearLayout) _txt.getParent());
                        TableRow _tr = (TableRow) _txt.getParent().getParent();
                        ActualizarBaseDeDatosConBobinaDeLaminacionDePP(_tr);
                    }
                }, hour, minute, false);//Yes 24 hour time
                seleccionadorDeHora.setTitle("Seleccione la hora de arranque");
                seleccionadorDeHora.show();
            }
        });
        txtHoraInicio.setText(pHoraInicio);
        txtHoraInicio.setTextSize(20);
        EditText txtHoraFin = new EditText(this);
        txtHoraFin.setWidth(77);
        txtHoraFin.setBackgroundResource(R.drawable.cell_shape);
        txtHoraFin.setFocusable(false);
        txtHoraFin.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txt = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int hour = mcurrentTime.get(Calendar.HOUR_OF_DAY);
                int minute = mcurrentTime.get(Calendar.MINUTE);
                seleccionadorDeHora = new TimePickerDialog(LaminacionDePPActivity.this, new TimePickerDialog.OnTimeSetListener() {
                    @Override
                    public void onTimeSet(TimePicker timePicker, int selectedHour, int selectedMinute) {
                        timePicker.setIs24HourView(false);
                        _txt.setText(
                                (selectedHour > 9 ? selectedHour : "0" + selectedHour)
                                        + ":" +
                                        (selectedMinute > 9 ? selectedMinute : "0" + selectedMinute));
                        CalcularTiempoDeFabricacion((LinearLayout) _txt.getParent());
                        TableRow _tr = (TableRow) _txt.getParent().getParent();
                        ActualizarBaseDeDatosConBobinaDeLaminacionDePP(_tr);
                    }
                }, hour, minute, false);//Yes 24 hour time
                seleccionadorDeHora.setTitle("Seleccione la hora de arranque");
                seleccionadorDeHora.show();
            }
        });
        txtHoraFin.setText(pHoraFin);
        txtHoraFin.setTextSize(20);
        final EditText txtEspesor1 = new EditText(this);
        txtEspesor1.setWidth(77);
        txtEspesor1.setBackgroundResource(R.drawable.cell_shape);
        txtEspesor1.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesor1.setText(pEspesor1);
        txtEspesor1.setTextSize(20);
        final EditText txtEspesor2 = new EditText(this);
        txtEspesor2.setWidth(77);
        txtEspesor2.setBackgroundResource(R.drawable.cell_shape);
        txtEspesor2.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesor2.setText(pEspesor2);
        txtEspesor2.setTextSize(20);
        EditText txtEspesor3 = new EditText(this);
        txtEspesor3.setWidth(77);
        txtEspesor3.setBackgroundResource(R.drawable.cell_shape);
        txtEspesor3.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesor3.setText(pEspesor3.replace("null", ""));
        txtEspesor3.setTextSize(20);
        EditText txtEspesor4 = new EditText(this);
        txtEspesor4.setWidth(77);
        txtEspesor4.setBackgroundResource(R.drawable.cell_shape);
        txtEspesor4.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesor4.setText(pEspesor4.replace("null", ""));
        txtEspesor4.setTextSize(20);
        EditText txtEspesorPromedio = new EditText(this);
        txtEspesorPromedio.setWidth(77);
        txtEspesorPromedio.setBackgroundResource(R.drawable.cell_shape);
        txtEspesorPromedio.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorPromedio.setText(CalcularEspesorPromedio(
                pEspesor1, pEspesor2, pEspesor3, pEspesor4
        ));
        txtEspesorPromedio.setTextSize(20);
        EditText txtAnchoDeLamina = new EditText(this);
        txtAnchoDeLamina.setWidth(77);
        txtAnchoDeLamina.setBackgroundResource(R.drawable.cell_shape);
        txtAnchoDeLamina.setKeyListener(new DigitsKeyListener(false, true));
        txtAnchoDeLamina.setText(pAnchoDeLamina);
        txtAnchoDeLamina.setTextSize(20);
        EditText txtVelocidadPromedio = new EditText(this);
        txtVelocidadPromedio.setWidth(77);
        txtVelocidadPromedio.setBackgroundResource(R.drawable.cell_shape);
        txtVelocidadPromedio.setKeyListener(new DigitsKeyListener(false, true));
        txtVelocidadPromedio.setText(pVelocidadPromedio);
        txtVelocidadPromedio.setTextSize(20);
        EditText txtDiametro = new EditText(this);
        txtDiametro.setWidth(77);
        txtDiametro.setBackgroundResource(R.drawable.cell_shape);
        txtDiametro.setKeyListener(new DigitsKeyListener(false, true));
        txtDiametro.setText(pDiametro);
        txtDiametro.setTextSize(20);
        EditText txtTiempoDeFabricacion = new EditText(this);
        txtTiempoDeFabricacion.setWidth(77);
        txtTiempoDeFabricacion.setBackgroundResource(R.drawable.cell_shape);
        txtTiempoDeFabricacion.setKeyListener(new DigitsKeyListener(false, true));
        txtTiempoDeFabricacion.setText(pTiempoDeFabricacion);
        txtTiempoDeFabricacion.setTextSize(20);
        Spinner drpPNC = new Spinner(this);
        drpPNC.setBackgroundResource(R.drawable.drp_cell_shape);
        ArrayAdapter<String> _adapterPNC = new ArrayAdapter<>(this, android.R.layout.simple_spinner_item, new String[] { "...", " √ " });
        _adapterPNC.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpPNC.setAdapter(_adapterPNC);
        drpPNC.setSelection(pPNC ? 1 : 0);
        ImageButton btnEliminarBobinaDeLaminacionDePP = new ImageButton(LaminacionDePPActivity.this);
        btnEliminarBobinaDeLaminacionDePP.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarBobinaDeLaminacionDePP.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarBobinaDeLaminacionDePP.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeBobinaDeLaminacionDePP(
                        pCodigoDeBobina
                );
            }
        });
        EditText txtCodigoDebobina = new EditText(this);
        txtCodigoDebobina.setWidth(100);
        txtCodigoDebobina.setVisibility(View.GONE);
        txtCodigoDebobina.setText(pCodigoDeBobina);

        //// agrega los manejadores para actualizar la base de datos
        txtNumero.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        txtEspesor1.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();

                    /*((TextView) ((LinearLayout) v.getParent()).getChildAt(5)).setText(txtEspesor1.getText());
                    ((TextView) ((LinearLayout) v.getParent()).getChildAt(6)).setText(txtEspesor1.getText());
                    ((TextView) ((LinearLayout) v.getParent()).getChildAt(7)).setText(txtEspesor1.getText());*/

                    CalcularEspesorPromedio(_tr);
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        txtEspesor2.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();

                    /*((TextView) ((LinearLayout) v.getParent()).getChildAt(6)).setText(txtEspesor1.getText());
                    ((TextView) ((LinearLayout) v.getParent()).getChildAt(7)).setText(txtEspesor1.getText());*/

                    CalcularEspesorPromedio(_tr);
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        txtEspesor3.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();

                    /*((TextView) ((LinearLayout) v.getParent()).getChildAt(7)).setText(txtEspesor1.getText());*/

                    CalcularEspesorPromedio(_tr);
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        txtEspesor4.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();

                    CalcularEspesorPromedio(_tr);
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        txtAnchoDeLamina.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        txtVelocidadPromedio.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        txtDiametro.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinaDeLaminacionDePP(_tr);
                    return true;
                }
                return false;
            }
        });

        _ll.addView(txtNumero);
        _ll.addView(drpProductos);
        _ll.addView(txtHoraInicio);
        _ll.addView(txtHoraFin);
        _ll.addView(txtEspesor1);
        _ll.addView(txtEspesor2);
        _ll.addView(txtEspesor3);
        _ll.addView(txtEspesor4);
        _ll.addView(txtEspesorPromedio);
        _ll.addView(txtAnchoDeLamina);
        _ll.addView(txtVelocidadPromedio);
        _ll.addView(txtDiametro);
        _ll.addView(txtTiempoDeFabricacion);
        _ll.addView(drpPNC);
        _ll.addView(btnEliminarBobinaDeLaminacionDePP);
        _ll.addView(txtCodigoDebobina);

        _tr.addView(_ll);

        ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePP)).addView(
                _tr);
    }

    class ObtenerMolidoVirgenTipoDeMateriaPrimaYObservacionDeLaminacionDePP extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response;
        //private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerMolidoVirgenTipoDeMateriaPrimaYObservacionDeLaminacionDePP";
            OPERATION_NAME = "ObtenerMolidoVirgenTipoDeMateriaPrimaYObservacionDeLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
            /*PropertyInfo _parametroCodigoDeOperador1 = new PropertyInfo();
            _parametroCodigoDeOperador1.setName("pNombreDeOperador1");
            _parametroCodigoDeOperador1.setValue(params[3]);
            PropertyInfo _parametroCodigoDeOperador2 = new PropertyInfo();
            _parametroCodigoDeOperador2.setName("pNombreDeOperador2");
            _parametroCodigoDeOperador2.setValue(params[4]);
            PropertyInfo _parametroCodigoDeOperador3 = new PropertyInfo();
            _parametroCodigoDeOperador3.setName("pNombreDeOperador3");
            _parametroCodigoDeOperador3.setValue(params[5]);*/

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            /*request.addProperty(_parametroCodigoDeOperador1);
            request.addProperty(_parametroCodigoDeOperador2);
            request.addProperty(_parametroCodigoDeOperador3);*/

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
            if(!Excepcion.equals("")){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        ((Spinner) findViewById(R.id.drpTipoDeMateriaPrimaDeLaminacionDePP)).setSelection(0);
                        ((EditText) findViewById(R.id.txtMolidoDeLaminacionDePP)).setText(
                                result.substring(result.indexOf("Molido=") + 7).compareTo("0") != 0 ?
                                        result.substring(result.indexOf("Molido=") + 7)
                                                .substring(0, result.substring(result.indexOf("Molido=") + 7).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtVirgenDeLaminacionDePP)).setText(
                                result.substring(result.indexOf("Virgen=") + 7).compareTo("0") != 0 ?
                                        result.substring(result.indexOf("Virgen=") + 7)
                                                .substring(0, result.substring(result.indexOf("Virgen=") + 7).indexOf(";")) : "");
                        String _tipoDeMateriaPrimaDevuelto = result.substring(result.indexOf("CodigoTipoDeMateriaPrima=") + 25)
                                .substring(0, result.substring(result.indexOf("CodigoTipoDeMateriaPrima=") + 25).indexOf(";"));
                        int _cantidadDeTiposDeMateriaPrima = ((Spinner) findViewById(R.id.drpTipoDeMateriaPrimaDeLaminacionDePP)).getCount();
                        for (int _tipo = 0; _tipo < _cantidadDeTiposDeMateriaPrima; _tipo++) {
                            String _tipoDeMateriaPrimaEnDrp = String.valueOf(((Spinner) findViewById(R.id.drpTipoDeMateriaPrimaDeLaminacionDePP)).getItemAtPosition(_tipo));

                            if(_tipoDeMateriaPrimaEnDrp.compareTo(_tipoDeMateriaPrimaDevuelto) == 0) {
                                ((Spinner) findViewById(R.id.drpTipoDeMateriaPrimaDeLaminacionDePP)).setSelection(_tipo);
                                break;
                            }
                        }
                        ((TextView) findViewById(R.id.txtTipoDeMateriaPrimaDeLaminacionDePP)).setText(_tipoDeMateriaPrimaDevuelto);

                        ((EditText) findViewById(R.id.txtObservacionDeLaminacionDePP)).setText(
                                !(response.substring(response.indexOf("Observacion=") + 12).startsWith("anyType") || response.substring(response.indexOf("Observacion=") + 12).startsWith("null")) ?
                                        response.substring(response.indexOf("Observacion=") + 12)
                                                .substring(0, response.substring(response.indexOf("Observacion=") + 12).indexOf(";")) : "");
                        String _operador1 = !(response.substring(response.indexOf("Operador1=") + 10).startsWith("anyType") || response.substring(response.indexOf("Operador1=") + 10).startsWith("null")) ?
                                response.substring(response.indexOf("Operador1=") + 10)
                                        .substring(0, response.substring(response.indexOf("Operador1=") + 10).indexOf(";")) : "...";
                        String _operador2 = !(response.substring(response.indexOf("Operador2=") + 10).startsWith("anyType") || response.substring(response.indexOf("Operador2=") + 10).startsWith("null")) ?
                                response.substring(response.indexOf("Operador2=") + 10)
                                        .substring(0, response.substring(response.indexOf("Operador2=") + 10).indexOf(";")) : "...";
                        String _operador3 = !(response.substring(response.indexOf("Operador3=") + 10).startsWith("anyType") || response.substring(response.indexOf("Operador3=") + 10).startsWith("null")) ?
                                response.substring(response.indexOf("Operador3=") + 10)
                                        .substring(0, response.substring(response.indexOf("Operador3=") + 10).indexOf(";")) : "...";
                        int _posicion;
                        for (_posicion = 0; _posicion < _lista.size(); _posicion++ ) {
                            if(_lista.get(_posicion).compareTo(_operador1) == 0) {
                                break;
                            }
                        }
                        ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).setSelection(_posicion);
                        for (_posicion = 0; _posicion < _lista.size(); _posicion++ ) {
                            if(_lista.get(_posicion).compareTo(_operador2) == 0) {
                                break;
                            }
                        }
                        ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).setSelection(_posicion);
                        for (_posicion = 0; _posicion < _lista.size(); _posicion++ ) {
                            if(_lista.get(_posicion).compareTo(_operador3) == 0) {
                                break;
                            }
                        }
                        ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).setSelection(_posicion);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerLotesMateriaPrimaDeLaminacionDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerLotesMateriaPrimaDeLaminacionDePP";
            OPERATION_NAME = "ObtenerLotesMateriaPrimaDeLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
            /*PropertyInfo _parametroCodigoDeOperador1 = new PropertyInfo();
            _parametroCodigoDeOperador1.setName("pNombreDeOperador1");
            _parametroCodigoDeOperador1.setValue(params[3]);
            PropertyInfo _parametroCodigoDeOperador2 = new PropertyInfo();
            _parametroCodigoDeOperador2.setName("pNombreDeOperador2");
            _parametroCodigoDeOperador2.setValue(params[4]);
            PropertyInfo _parametroCodigoDeOperador3 = new PropertyInfo();
            _parametroCodigoDeOperador3.setName("pNombreDeOperador3");
            _parametroCodigoDeOperador3.setValue(params[5]);*/

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            /*request.addProperty(_parametroCodigoDeOperador1);
            request.addProperty(_parametroCodigoDeOperador2);
            request.addProperty(_parametroCodigoDeOperador3);*/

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
            if(!Excepcion.equals("")){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblMateriaPrimaDeLaminacionDePP)).getChildAt(0);
                        ((TableLayout) findViewById(R.id.tblMateriaPrimaDeLaminacionDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblMateriaPrimaDeLaminacionDePP)).addView(_trHeader);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _loteDeMateriaPrima = result[i].substring(result[i].indexOf("NumeroDeLote=") + 13)
                                    .substring(0, result[i].substring(result[i].indexOf("NumeroDeLote=") + 13).indexOf(";"));
                            String _sacosPorcentaje = result[i].substring(result[i].indexOf("SacosPorcentaje=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("SacosPorcentaje=") + 16).indexOf(";"));
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                   .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));

                            AgregarLineaDeMateriaPrimaLoteDeLaminacionDePP(_loteDeMateriaPrima, _sacosPorcentaje, _id);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerBobinasDeLaminacionDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerBobinasDeLaminacionDePP";
            OPERATION_NAME = "ObtenerBobinasDeLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
            /*PropertyInfo _parametroCodigoDeOperador1 = new PropertyInfo();
            _parametroCodigoDeOperador1.setName("pNombreDeOperador1");
            _parametroCodigoDeOperador1.setValue(params[3]);
            PropertyInfo _parametroCodigoDeOperador2 = new PropertyInfo();
            _parametroCodigoDeOperador2.setName("pNombreDeOperador2");
            _parametroCodigoDeOperador2.setValue(params[4]);
            PropertyInfo _parametroCodigoDeOperador3 = new PropertyInfo();
            _parametroCodigoDeOperador3.setName("pNombreDeOperador3");
            _parametroCodigoDeOperador3.setValue(params[5]);*/

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            /*request.addProperty(_parametroCodigoDeOperador1);
            request.addProperty(_parametroCodigoDeOperador2);
            request.addProperty(_parametroCodigoDeOperador3);*/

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
            if(!Excepcion.equals("")){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePP)).getChildAt(0);
                        /*TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePP)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePP)).getChildCount() - 1
                        );*/
                        ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePP)).addView(_trHeader);
                        //((TableLayout) findViewById(R.id.tblBobinasLaminacionDePP)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _numeroDeBobina =  result[i].substring(result[i].indexOf("NumeroDeBobina=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("NumeroDeBobina=") + 15).indexOf(";"));
                            String _codigoDeProducto =  result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                            String _horaInicio =  result[i].substring(result[i].indexOf("HoraInicio=") + 11)
                                    .substring(0, result[i].substring(result[i].indexOf("HoraInicio=") + 11).indexOf(";"));
                            String _horaFin =  result[i].substring(result[i].indexOf("HoraFin=") + 8)
                                    .substring(0, result[i].substring(result[i].indexOf("HoraFin=") + 8).indexOf(";"));
                            String _espesor1 =  result[i].substring(result[i].indexOf("Espesor1=") + 9)
                                    .substring(0, result[i].substring(result[i].indexOf("Espesor1=") + 9).indexOf(";"));
                            String _espesor2 =  result[i].substring(result[i].indexOf("Espesor2=") + 9)
                                    .substring(0, result[i].substring(result[i].indexOf("Espesor2=") + 9).indexOf(";"));
                            String _espesor3 =  result[i].substring(result[i].indexOf("Espesor3=") + 9)
                                    .substring(0, result[i].substring(result[i].indexOf("Espesor3=") + 9).indexOf(";"));
                            String _espesor4 =  result[i].substring(result[i].indexOf("Espesor4=") + 9)
                                    .substring(0, result[i].substring(result[i].indexOf("Espesor4=") + 9).indexOf(";"));
                            String _anchoDeLamina =  result[i].substring(result[i].indexOf("AnchoDeLamina=") + 14)
                                    .substring(0, result[i].substring(result[i].indexOf("AnchoDeLamina=") + 14).indexOf(";"));
                            String _velocidadPromedio =  result[i].substring(result[i].indexOf("VelocidadPromedio=") + 18)
                                    .substring(0, result[i].substring(result[i].indexOf("VelocidadPromedio=") + 18).indexOf(";"));
                            String _diametro =  result[i].substring(result[i].indexOf("Diametro=") + 9)
                                    .substring(0, result[i].substring(result[i].indexOf("Diametro=") + 9).indexOf(";"));
                            String _tiempoDeFabricacion =  result[i].substring(result[i].indexOf("TiempoDeFabricacion=") + 20)
                                    .substring(0, result[i].substring(result[i].indexOf("TiempoDeFabricacion=") + 20).indexOf(";"));
                            String _pnc =  result[i].substring(result[i].indexOf("PNC=") + 4)
                                    .substring(0, result[i].substring(result[i].indexOf("PNC=") + 4).indexOf(";"));
                            String _codigoDeBobina =  !result[i].substring(result[i].indexOf("CodigoDeBobina=") + 15).startsWith("null")?
                                    result[i].substring(result[i].indexOf("CodigoDeBobina=") + 15)
                                            .substring(0, result[i].substring(result[i].indexOf("CodigoDeBobina=") + 15).indexOf(";")) : "";

                            AgregarLineaDeBobina(
                                    _numeroDeBobina,
                                    _codigoDeProducto,
                                    _horaInicio,
                                    _horaFin,
                                    _espesor1,
                                    _espesor2,
                                    _espesor3,
                                    _espesor4,
                                    _anchoDeLamina,
                                    _velocidadPromedio,
                                    _diametro,
                                    _tiempoDeFabricacion,
                                    _pnc.equals("true"),
                                    _codigoDeBobina);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerTemperaturasDeLaminacionDePP extends AsyncTask<String, Void, String> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        //private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerParametrosDeLaminacionDePP";
            OPERATION_NAME = "ObtenerParametrosDeLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
            /*PropertyInfo _parametroCodigoDeOperador1 = new PropertyInfo();
            _parametroCodigoDeOperador1.setName("pNombreDeOperador1");
            _parametroCodigoDeOperador1.setValue(params[3]);
            PropertyInfo _parametroCodigoDeOperador2 = new PropertyInfo();
            _parametroCodigoDeOperador2.setName("pNombreDeOperador2");
            _parametroCodigoDeOperador2.setValue(params[4]);
            PropertyInfo _parametroCodigoDeOperador3 = new PropertyInfo();
            _parametroCodigoDeOperador3.setName("pNombreDeOperador3");
            _parametroCodigoDeOperador3.setValue(params[5]);*/

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            /*request.addProperty(_parametroCodigoDeOperador1);
            request.addProperty(_parametroCodigoDeOperador2);
            request.addProperty(_parametroCodigoDeOperador3);*/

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
            if(!Excepcion.equals("")){
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        ((EditText) findViewById(R.id.txtEntradaDeLaminacionDePP)).setText(
                                !(response.substring(response.indexOf("Entrada=") + 8).startsWith("anyType") || response.substring(response.indexOf("Entrada=") + 8).startsWith("null")) ?
                                        response.substring(response.indexOf("Entrada=") + 8)
                                                .substring(0, response.substring(response.indexOf("Entrada=") + 8).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtCilindroDeLaminacionDePP)).setText(
                                !(response.substring(response.indexOf("Cilindro=") + 9).startsWith("anyType") || response.substring(response.indexOf("Cilindro=") + 9).startsWith("null")) ?
                                        response.substring(response.indexOf("Cilindro=") + 9)
                                                .substring(0, response.substring(response.indexOf("Cilindro=") + 9).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtFiltroDeLaminacionDePP)).setText(
                                !(response.substring(response.indexOf("Filtro=") + 7).startsWith("anyType") || response.substring(response.indexOf("Filtro=") + 7).startsWith("null")) ?
                                        response.substring(response.indexOf("Filtro=") + 7)
                                                .substring(0, response.substring(response.indexOf("Filtro=") + 7).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtBombaDeLaminacionDePP)).setText(
                                !(response.substring(response.indexOf("Bomba=") + 6).startsWith("anyType") || response.substring(response.indexOf("Bomba=") + 6).startsWith("null")) ?
                                        response.substring(response.indexOf("Bomba=") + 6)
                                                .substring(0, response.substring(response.indexOf("Bomba=") + 6).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtCabezalDeFundicionDeLaminacionDePP)).setText(
                                !(response.substring(response.indexOf("Cabezal=") + 8).startsWith("anyType") || response.substring(response.indexOf("Cabezal=") + 8).startsWith("null")) ?
                                        response.substring(response.indexOf("Cabezal=") + 8)
                                                .substring(0, response.substring(response.indexOf("Cabezal=") + 8).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtLabioToberaDeLaminacionDePP)).setText(
                                !(response.substring(response.indexOf("LabioTobera=") + 12).startsWith("anyType") || response.substring(response.indexOf("LabioTobera=") + 12).startsWith("null")) ?
                                        response.substring(response.indexOf("LabioTobera=") + 12)
                                                .substring(0, response.substring(response.indexOf("LabioTobera=") + 12).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtCilindro1DeLaminacionDePP)).setText(
                                !(response.substring(response.indexOf("Cilindro1=") + 10).startsWith("anyType") || response.substring(response.indexOf("Cilindro1=") + 10).startsWith("null")) ?
                                        response.substring(response.indexOf("Cilindro1=") + 10)
                                                .substring(0, response.substring(response.indexOf("Cilindro1=") + 10).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtCilindro2DeLaminacionDePP)).setText(
                                !(response.substring(response.indexOf("Cilindro2=") + 10).startsWith("anyType") || response.substring(response.indexOf("Cilindro2=") + 10).startsWith("null")) ?
                                        response.substring(response.indexOf("Cilindro2=") + 10)
                                                .substring(0, response.substring(response.indexOf("Cilindro2=") + 10).indexOf(";")) : "");
                        ((EditText) findViewById(R.id.txtCilindro3DeLaminacionDePP)).setText(
                                !(response.substring(response.indexOf("Cilindro3=") + 10).startsWith("anyType") || response.substring(response.indexOf("Cilindro3=") + 10).startsWith("null")) ?
                                        response.substring(response.indexOf("Cilindro3=") + 10)
                                                .substring(0, response.substring(response.indexOf("Cilindro3=") + 10).indexOf(";")) : "");


                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerDesperdicioDeLaminacionDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerDesperdicioDeLaminacionDePP";
            OPERATION_NAME = "ObtenerDesperdicioDeLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePP)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePP)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePP)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePP)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblDesperdicioDeLaminacioDePP)).addView(_trFooter);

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

    private boolean ActualizarBaseDeDatosConProporcionDeMateriaPrima() {
        if (((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedItemPosition() > 0
                ) &&
                ((EditText) findViewById(R.id.txtMolidoDeLaminacionDePP)).getText().toString().compareTo("") != 0 &&
                ((EditText) findViewById(R.id.txtVirgenDeLaminacionDePP)).getText().toString().compareTo("") != 0) {
            ActualizarProporcionDeMateriaPrima _actualizar = new ActualizarProporcionDeMateriaPrima();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(
                        ((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((EditText) findViewById(R.id.txtMolidoDeLaminacionDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtVirgenDeLaminacionDePP)).getText().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
            return true;
        } else
            return false;
    }

    private boolean ActualizarBaseDeDatosConTipoDeMateriaPrima(String pTipoDeMateriaPrima) {
        if (((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedItemPosition() > 0
                ) &&
                ((Spinner) findViewById(R.id.drpTipoDeMateriaPrimaDeLaminacionDePP)).getSelectedItemPosition() > 0) {
            ActualizarTipoDeMateriaPrima _actualizar = new ActualizarTipoDeMateriaPrima();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(
                        ((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedView()).getText().toString(),
                        pTipoDeMateriaPrima,
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
            return true;
        } else
            return false;
    }

    private boolean ActualizarBaseDeDatosConControlDeTemperaturaDeLaminacionDePP() {
        if (((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedItemPosition() > 0
                ) &&
                (
                        !((EditText) findViewById(R.id.txtEntradaDeLaminacionDePP)).getText().toString().isEmpty() ||
                                !((EditText) findViewById(R.id.txtCilindroDeLaminacionDePP)).getText().toString().isEmpty() ||
                                !((EditText) findViewById(R.id.txtFiltroDeLaminacionDePP)).getText().toString().isEmpty() ||
                                !((EditText) findViewById(R.id.txtBombaDeLaminacionDePP)).getText().toString().isEmpty() ||
                                !((EditText) findViewById(R.id.txtCabezalDeFundicionDeLaminacionDePP)).getText().toString().isEmpty() ||
                                !((EditText) findViewById(R.id.txtLabioToberaDeLaminacionDePP)).getText().toString().isEmpty() ||
                                !((EditText) findViewById(R.id.txtCilindro1DeLaminacionDePP)).getText().toString().isEmpty() ||
                                !((EditText) findViewById(R.id.txtCilindro2DeLaminacionDePP)).getText().toString().isEmpty() ||
                                !((EditText) findViewById(R.id.txtCilindro3DeLaminacionDePP)).getText().toString().isEmpty()
                )
                ) {
            ActualizarControlDeTemperaturaDeLaminacionDePP _actualizar = new ActualizarControlDeTemperaturaDeLaminacionDePP();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(
                        ((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((EditText) findViewById(R.id.txtEntradaDeLaminacionDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCilindroDeLaminacionDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtFiltroDeLaminacionDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtBombaDeLaminacionDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCabezalDeFundicionDeLaminacionDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtLabioToberaDeLaminacionDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCilindro1DeLaminacionDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCilindro2DeLaminacionDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCilindro3DeLaminacionDePP)).getText().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
            return true;
        } else
            return false;
    }

    private boolean ActualizarBaseDeDatosConOnservacionDeLaminacionDePP() {
        if (((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedItemPosition() > 0
                ) &&
                !((EditText) findViewById(R.id.txtObservacionDeLaminacionDePP)).getText().toString().isEmpty()
                ) {
            ActualizarObservacionDeLaminacionDePP _actualizar = new ActualizarObservacionDeLaminacionDePP();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(
                        ((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((EditText) findViewById(R.id.txtObservacionDeLaminacionDePP)).getText().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
            return true;
        } else
            return false;
    }

    private boolean ActualizarBaseDeDatosConMateriaPrimaLoteDeLaminacionDePP(TableRow pTr) {
        if (((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedItemPosition() > 0
                ) &&
                (!((EditText) pTr.getChildAt(0)).getText().toString().isEmpty() &&
                        !((EditText) pTr.getChildAt(1)).getText().toString().isEmpty())) {
            ActualizarMateriaPrimaLoteDeLaminacionDePP _actualizar = new ActualizarMateriaPrimaLoteDeLaminacionDePP();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(
                        ((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((EditText) pTr.getChildAt(0)).getText().toString(),
                        ((EditText) pTr.getChildAt(1)).getText().toString(),
                        pTr.getChildAt(2).getContentDescription().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
            return true;
        } else
            return false;
    }

    private boolean ActualizarBaseDeDatosConBobinaDeLaminacionDePP(TableRow pTr) {
        if (((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedItemPosition() > 0
                ) &&
                (!((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString().equals("") &&
                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItemPosition() > 0 &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString().equals("") &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString().equals("") &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString().equals("") &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString().equals("") &&
                //!((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(6)).getText().toString().equals("") &&
                //!((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(7)).getText().toString().equals("") &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(8)).getText().toString().equals("") &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(9)).getText().toString().equals("") &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(10)).getText().toString().equals("") &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(11)).getText().toString().equals("") &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(12)).getText().toString().equals(""))
                ) {
            ActualizarBobinaLaminacionDePP _actualizar = new ActualizarBobinaLaminacionDePP();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(
                        ((EditText) findViewById(R.id.txtFechaLaminacionDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpLaminadorasLaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador1LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador2LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperador3LaminacionDePP)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString(),
                        ((TextView) ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(6)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(7)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(9)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(10)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(11)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(12)).getText().toString(),
                        (((TextView) ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(13)).getSelectedView()).getText().toString().compareTo(" √ ") == 0) ? "true" : "false",
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(15)).getText().toString(),
                        "usuarioPP"
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
            return true;
        } else
            return false;
    }

    class ActualizarBobinaLaminacionDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarBobinaLaminacionDePP";
            OPERATION_NAME = "ActualizarBobinaLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
            PropertyInfo _parametroCodigoDeOperador1 = new PropertyInfo();
            _parametroCodigoDeOperador1.setName("pNombreDeOperador1");
            _parametroCodigoDeOperador1.setValue(params[3]);
            PropertyInfo _parametroCodigoDeOperador2 = new PropertyInfo();
            _parametroCodigoDeOperador2.setName("pNombreDeOperador2");
            _parametroCodigoDeOperador2.setValue(params[4]);
            PropertyInfo _parametroCodigoDeOperador3 = new PropertyInfo();
            _parametroCodigoDeOperador3.setName("pNombreDeOperador3");
            _parametroCodigoDeOperador3.setValue(params[5]);
            PropertyInfo _parametroNumeroDeBobina = new PropertyInfo();
            _parametroNumeroDeBobina.setName("pNumeroDeBobina");
            _parametroNumeroDeBobina.setValue(params[6]);
            PropertyInfo _parametroProducto = new PropertyInfo();
            _parametroProducto.setName("pCodigoDeProducto");
            _parametroProducto.setValue(params[7]);
            PropertyInfo _horaInicio = new PropertyInfo();
            _horaInicio.setName("pHoraInicio");
            _horaInicio.setValue(params[8]);
            PropertyInfo _horaFin = new PropertyInfo();
            _horaFin.setName("pHoraFin");
            _horaFin.setValue(params[9]);
            PropertyInfo _espesor1 = new PropertyInfo();
            _espesor1.setName("pEspesor1");
            _espesor1.setValue(params[10]);
            PropertyInfo _espesor2 = new PropertyInfo();
            _espesor2.setName("pEspesor2");
            _espesor2.setValue(params[11]);
            PropertyInfo _espesor3 = new PropertyInfo();
            _espesor3.setName("pEspesor3");
            _espesor3.setValue(params[12]);
            PropertyInfo _espesor4 = new PropertyInfo();
            _espesor4.setName("pEspesor4");
            _espesor4.setValue(params[13]);
            PropertyInfo _anchoDeLamina = new PropertyInfo();
            _anchoDeLamina.setName("pAnchoDeLamina");
            _anchoDeLamina.setValue(params[14]);
            PropertyInfo _velocidad = new PropertyInfo();
            _velocidad.setName("pVelocidad");
            _velocidad.setValue(params[15]);
            PropertyInfo _diametro = new PropertyInfo();
            _diametro.setName("pDiametro");
            _diametro.setValue(params[16]);
            PropertyInfo _tiempoDeFabricacion = new PropertyInfo();
            _tiempoDeFabricacion.setName("pTiempoDeFabricacion");
            _tiempoDeFabricacion.setValue(params[17]);
            PropertyInfo _pnc = new PropertyInfo();
            _pnc.setName("pPNC");
            _pnc.setValue(params[18]);
            PropertyInfo _codigoDeBobina = new PropertyInfo();
            _codigoDeBobina.setName("pCodigoDeBobina");
            _codigoDeBobina.setValue(params[19]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[20]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador1);
            request.addProperty(_parametroCodigoDeOperador2);
            request.addProperty(_parametroCodigoDeOperador3);
            request.addProperty(_parametroNumeroDeBobina);
            request.addProperty(_parametroProducto);
            request.addProperty(_horaInicio);
            request.addProperty(_horaFin);
            request.addProperty(_espesor1);
            request.addProperty(_espesor2);
            request.addProperty(_espesor3);
            request.addProperty(_espesor4);
            request.addProperty(_anchoDeLamina);
            request.addProperty(_velocidad);
            request.addProperty(_diametro);
            request.addProperty(_tiempoDeFabricacion);
            request.addProperty(_pnc);
            request.addProperty(_codigoDeBobina);
            request.addProperty(_parametroUsuario);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                //SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso(response);
                    }
                });
            }
        }
    }

    class ActualizarProporcionDeMateriaPrima extends AsyncTask<String, Void, String> {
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
        //String _lote = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarProporcionDeMateriaPrima";
            OPERATION_NAME = "ActualizarProporcionDeMateriaPrima";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
            PropertyInfo _parametroCodigoDeOperador1 = new PropertyInfo();
            _parametroCodigoDeOperador1.setName("pNombreDeOperador1");
            _parametroCodigoDeOperador1.setValue(params[3]);
            PropertyInfo _parametroCodigoDeOperador2 = new PropertyInfo();
            _parametroCodigoDeOperador2.setName("pNombreDeOperador2");
            _parametroCodigoDeOperador2.setValue(params[4]);
            PropertyInfo _parametroCodigoDeOperador3 = new PropertyInfo();
            _parametroCodigoDeOperador3.setName("pNombreDeOperador3");
            _parametroCodigoDeOperador3.setValue(params[5]);
            PropertyInfo _parametroMolido = new PropertyInfo();
            _parametroMolido.setName("pMolido");
            _parametroMolido.setValue(params[6]);
            PropertyInfo _parametroVirgen = new PropertyInfo();
            _parametroVirgen.setName("pVirgen");
            _parametroVirgen.setValue(params[7]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[8]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador1);
            request.addProperty(_parametroCodigoDeOperador2);
            request.addProperty(_parametroCodigoDeOperador3);
            request.addProperty(_parametroMolido);
            request.addProperty(_parametroVirgen);
            request.addProperty(_parametroUsuario);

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
                CerrarVentanaDeProgreso(response);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso(response);
                    }
                });
            }
        }
    }

    class ActualizarTipoDeMateriaPrima extends AsyncTask<String, Void, String> {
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
        //String _lote = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarTipoDeMateriaPrima";
            OPERATION_NAME = "ActualizarTipoDeMateriaPrima";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
            PropertyInfo _parametroCodigoDeOperador1 = new PropertyInfo();
            _parametroCodigoDeOperador1.setName("pNombreDeOperador1");
            _parametroCodigoDeOperador1.setValue(params[3]);
            PropertyInfo _parametroCodigoDeOperador2 = new PropertyInfo();
            _parametroCodigoDeOperador2.setName("pNombreDeOperador2");
            _parametroCodigoDeOperador2.setValue(params[4]);
            PropertyInfo _parametroCodigoDeOperador3 = new PropertyInfo();
            _parametroCodigoDeOperador3.setName("pNombreDeOperador3");
            _parametroCodigoDeOperador3.setValue(params[5]);
            PropertyInfo _parametroTipoDeMateriaPrima = new PropertyInfo();
            _parametroTipoDeMateriaPrima.setName("pCodigoDeTipoDeMateriaPrima");
            _parametroTipoDeMateriaPrima.setValue(params[6]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[7]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador1);
            request.addProperty(_parametroCodigoDeOperador2);
            request.addProperty(_parametroCodigoDeOperador3);
            request.addProperty(_parametroTipoDeMateriaPrima);
            request.addProperty(_parametroUsuario);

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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso(response);
                    }
                });
            }
        }
    }

    class ActualizarMateriaPrimaLoteDeLaminacionDePP extends AsyncTask<String, Void, String> {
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
        //String _lote = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarMateriaPrimaLoteDeLaminacionDePP";
            OPERATION_NAME = "ActualizarMateriaPrimaLoteDeLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
            PropertyInfo _parametroCodigoDeOperador1 = new PropertyInfo();
            _parametroCodigoDeOperador1.setName("pNombreDeOperador1");
            _parametroCodigoDeOperador1.setValue(params[3]);
            PropertyInfo _parametroCodigoDeOperador2 = new PropertyInfo();
            _parametroCodigoDeOperador2.setName("pNombreDeOperador2");
            _parametroCodigoDeOperador2.setValue(params[4]);
            PropertyInfo _parametroCodigoDeOperador3 = new PropertyInfo();
            _parametroCodigoDeOperador3.setName("pNombreDeOperador3");
            _parametroCodigoDeOperador3.setValue(params[5]);
            PropertyInfo _parametroLote = new PropertyInfo();
            _parametroLote.setName("pLote");
            _parametroLote.setValue(params[6]);
            PropertyInfo _parametroSacosPorcentaje = new PropertyInfo();
            _parametroSacosPorcentaje.setName("pSacosPorcentaje");
            _parametroSacosPorcentaje.setValue(params[7]);
            PropertyInfo _parametroId = new PropertyInfo();
            _parametroId.setName("pId");
            _parametroId.setValue(params[8]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[9]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador1);
            request.addProperty(_parametroCodigoDeOperador2);
            request.addProperty(_parametroCodigoDeOperador3);
            request.addProperty(_parametroLote);
            request.addProperty(_parametroSacosPorcentaje);
            request.addProperty(_parametroId);
            request.addProperty(_parametroUsuario);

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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso(response);
                    }
                });
            }
        }
    }

    class ActualizarControlDeTemperaturaDeLaminacionDePP extends AsyncTask<String, Void, String> {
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
        //String _lote = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarControlDeTemperaturaDeLaminacionDePP";
            OPERATION_NAME = "ActualizarControlDeTemperaturaDeLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
            PropertyInfo _parametroCodigoDeOperador1 = new PropertyInfo();
            _parametroCodigoDeOperador1.setName("pNombreDeOperador1");
            _parametroCodigoDeOperador1.setValue(params[3]);
            PropertyInfo _parametroCodigoDeOperador2 = new PropertyInfo();
            _parametroCodigoDeOperador2.setName("pNombreDeOperador2");
            _parametroCodigoDeOperador2.setValue(params[4]);
            PropertyInfo _parametroCodigoDeOperador3 = new PropertyInfo();
            _parametroCodigoDeOperador3.setName("pNombreDeOperador3");
            _parametroCodigoDeOperador3.setValue(params[5]);
            PropertyInfo _entrada = new PropertyInfo();
            _entrada.setName("pEntrada");
            _entrada.setValue(params[6]);
            PropertyInfo _cilindro = new PropertyInfo();
            _cilindro.setName("pCilindro");
            _cilindro.setValue(params[7]);
            PropertyInfo _filtro = new PropertyInfo();
            _filtro.setName("pFiltro");
            _filtro.setValue(params[8]);
            PropertyInfo _bomba = new PropertyInfo();
            _bomba.setName("pBomba");
            _bomba.setValue(params[9]);
            PropertyInfo _cabezal = new PropertyInfo();
            _cabezal.setName("pCabezal");
            _cabezal.setValue(params[10]);
            PropertyInfo _labio = new PropertyInfo();
            _labio.setName("pLabioTobera");
            _labio.setValue(params[11]);
            PropertyInfo _cilindro1 = new PropertyInfo();
            _cilindro1.setName("pCilindro1");
            _cilindro1.setValue(params[12]);
            PropertyInfo _cilindro2 = new PropertyInfo();
            _cilindro2.setName("pCilindro2");
            _cilindro2.setValue(params[13]);
            PropertyInfo _cilindro3 = new PropertyInfo();
            _cilindro3.setName("pCilindro3");
            _cilindro3.setValue(params[14]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[15]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador1);
            request.addProperty(_parametroCodigoDeOperador2);
            request.addProperty(_parametroCodigoDeOperador3);
            request.addProperty(_entrada);
            request.addProperty(_cilindro);
            request.addProperty(_filtro);
            request.addProperty(_bomba);
            request.addProperty(_cabezal);
            request.addProperty(_labio);
            request.addProperty(_cilindro1);
            request.addProperty(_cilindro2);
            request.addProperty(_cilindro3);
            request.addProperty(_parametroUsuario);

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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso(response);
                    }
                });
            }
        }
    }

    class ActualizarObservacionDeLaminacionDePP extends AsyncTask<String, Void, String> {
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
        //String _lote = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Laminacion/ActualizarObservacionDeLaminacionDePP";
            OPERATION_NAME = "ActualizarObservacionDeLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
            PropertyInfo _parametroCodigoDeOperador1 = new PropertyInfo();
            _parametroCodigoDeOperador1.setName("pNombreDeOperador1");
            _parametroCodigoDeOperador1.setValue(params[3]);
            PropertyInfo _parametroCodigoDeOperador2 = new PropertyInfo();
            _parametroCodigoDeOperador2.setName("pNombreDeOperador2");
            _parametroCodigoDeOperador2.setValue(params[4]);
            PropertyInfo _parametroCodigoDeOperador3 = new PropertyInfo();
            _parametroCodigoDeOperador3.setName("pNombreDeOperador3");
            _parametroCodigoDeOperador3.setValue(params[5]);
            PropertyInfo _parametroObservacion = new PropertyInfo();
            _parametroObservacion.setName("pObservacion");
            _parametroObservacion.setValue(params[6]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[7]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeLaminadora);
            request.addProperty(_parametroCodigoDeOperador1);
            request.addProperty(_parametroCodigoDeOperador2);
            request.addProperty(_parametroCodigoDeOperador3);
            request.addProperty(_parametroObservacion);
            request.addProperty(_parametroUsuario);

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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso(response);
                    }
                });
            }
        }
    }

    private void BorrarRegistroDeBobinaDeLaminacionDePP(String pId) {
        if (!pId.equals("")) {
            String _exp;
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarBobinaDeLaminacionDePP _bobina = new BorrarBobinaDeLaminacionDePP();
            try {
                _bobina.execute(pId);
                if (!_bobina.Excepcion.equals("")) {
                    _exp = _bobina.Excepcion;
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

    private void BorrarRegistroDeLoteDeMateriaPrimaDeLaminacionDePP(String pId) {
        if (!pId.equals("")) {
            String _exp;
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarLoteDeMateriaPrimaDeLaminacionDePP _bobina = new BorrarLoteDeMateriaPrimaDeLaminacionDePP();
            try {
                _bobina.execute(pId);
                if (!_bobina.Excepcion.equals("")) {
                    _exp = _bobina.Excepcion;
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

    class BorrarBobinaDeLaminacionDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Laminacion/BorrarBobinaDeLaminacionDePP";
            OPERATION_NAME = "BorrarBobinaDeLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso(response);
                    }
                });
            }
        }
    }

    class BorrarLoteDeMateriaPrimaDeLaminacionDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Laminacion/BorrarLoteDeMateriaPrimaDeLaminacionDePP";
            OPERATION_NAME = "BorrarLoteDeMateriaPrimaDeLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo pCodigoDeBobina = new PropertyInfo();
            pCodigoDeBobina.setName("pId");
            pCodigoDeBobina.setValue(params[0]);

            request.addProperty(pCodigoDeBobina);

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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso(response);
                    }
                });
            }
        }
    }

    class BorrarDesperdicioDeLaminacionDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Laminacion/BorrarDesperdicioDeLaminacionDePP";
            OPERATION_NAME = "BorrarDesperdicioDeLaminacionDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Laminacion.svc";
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

    private void MostrarMensajeDeError(String pExcepcion, boolean pInforError) {
        _lblInfo.setText(pExcepcion);
        if (pInforError) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
        } else {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaError));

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

    private void OcultarKeyboard(View pView) {
        InputMethodManager imm = (InputMethodManager) getSystemService(Context.INPUT_METHOD_SERVICE);
        imm.hideSoftInputFromWindow(pView.getWindowToken(), 0);
    }

    private void CalcularProporcionMolidoVirgen(int pMolido, int pVirgen) {
        pMolido = pMolido > 100 ? 100 : pMolido;
        pVirgen = pVirgen > 100 ? 100 : pVirgen;
        if(pMolido == 0) {
            ((EditText) findViewById(R.id.txtMolidoDeLaminacionDePP)).setText(
                    String.valueOf(100 - pVirgen)
            );
        }
        if(pVirgen == 0) {
            ((EditText) findViewById(R.id.txtVirgenDeLaminacionDePP)).setText(
                    String.valueOf(100 - pMolido)
            );
        }
    }

    private void CalcularTiempoDeFabricacion(LinearLayout pLl) {
        if(((EditText) pLl.getChildAt(2)).getText().toString().compareTo("") == 0 ||
                ((EditText) pLl.getChildAt(3)).getText().toString().compareTo("") == 0)
            return;

        int _horaInicio = Integer.parseInt (((EditText) pLl.getChildAt(2)).getText().toString().substring(0, 2));
        int _horaFin = Integer.parseInt (((EditText) pLl.getChildAt(3)).getText().toString().substring(0, 2));

        String dateStart = "";
        String dateStop = "";
        if(_horaFin - _horaInicio >= 24) {
            dateStart = "01/01/2000 " + ((EditText) pLl.getChildAt(2)).getText().toString() + ":00";
            dateStop = "01/02/2000 " + ((EditText) pLl.getChildAt(3)).getText().toString() + ":00";
        } else {
            dateStart = "01/01/2000 " + ((EditText) pLl.getChildAt(2)).getText().toString() + ":00";
            dateStop = "01/02/2000 " + ((EditText) pLl.getChildAt(3)).getText().toString() + ":00";
        }

        //HH converts hour in 24 hours format (0-23), day calculation
        SimpleDateFormat format = new SimpleDateFormat("dd/MM/yyyy HH:mm:ss");

        try {
            Date d1 = format.parse(dateStart);
            Date d2 = format.parse(dateStop);

            //in milliseconds
            long diff = d2.getTime() - d1.getTime();

            //long diffSeconds = diff / 1000 % 60;
            long diffMinutes = diff / (60 * 1000) % 60;
            long diffHours = diff / (60 * 60 * 1000) % 24;
            //long diffDays = diff / (24 * 60 * 60 * 1000);

            ((EditText) pLl.getChildAt(12)).setText(
                    (diffHours < 10 ? "0" + String.valueOf(diffHours) : String.valueOf(diffHours)) + ":" +
                            (diffMinutes < 10 ? "0" + String.valueOf(diffMinutes) : String.valueOf(diffMinutes)));

        } catch (Exception e) {
            MostrarMensajeDeErrorPorPantalla(e.getMessage());;
        }
    }

    private String CalcularEspesorPromedio(
            String pEspesor1, String pEspesor2, String pEspesor3, String pEspesor4
    ) {
        if(pEspesor1.isEmpty() || pEspesor2.isEmpty() || pEspesor3.isEmpty() || pEspesor4.isEmpty())
            return "";

        float _totalEnEspesores = 0;
        float _cantidadDeEspesores = 0;

        if(!pEspesor1.isEmpty())
        {
            _totalEnEspesores += Float.valueOf(pEspesor1);
            _cantidadDeEspesores++;
        }
        if(!pEspesor2.isEmpty())
        {
            _totalEnEspesores += Float.valueOf(pEspesor2);
            _cantidadDeEspesores++;
        }
        if(!pEspesor3.isEmpty() && pEspesor3.compareTo("null") != 0)
        {
            _totalEnEspesores += Float.valueOf(pEspesor3);
            _cantidadDeEspesores++;
        }
        if(!pEspesor4.isEmpty() && pEspesor4.compareTo("null") != 0)
        {
            _totalEnEspesores += Float.valueOf(pEspesor4);
            _cantidadDeEspesores++;
        }

        return String.valueOf(
                new DecimalFormat("#.##")
                        .format(_totalEnEspesores / _cantidadDeEspesores)
        );
    }

    private void CalcularEspesorPromedio(TableRow pTr) {
        int _cantidadDePeso = 0;

        Float _espesor1 = Float.valueOf(0);
        Float _espesor2 = Float.valueOf(0);
        Float _espesor3 = Float.valueOf(0);
        Float _espesor4 = Float.valueOf(0);

        if(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString().compareTo("") != 0) {
            _espesor1 = Float.valueOf(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString());
            _cantidadDePeso += 1;
        }
        if(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString().compareTo("") != 0) {
            _espesor2 = Float.valueOf(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString());
            _cantidadDePeso += 1;
        }
        if(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(6)).getText().toString().compareTo("") != 0) {
            _espesor3 = Float.valueOf(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(6)).getText().toString());
            _cantidadDePeso += 1;
        }
        if(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(7)).getText().toString().compareTo("") != 0) {
            _espesor4 = Float.valueOf(((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(7)).getText().toString());
            _cantidadDePeso += 1;
        }


        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(8)).setText(
                /*String.valueOf(
                        new DecimalFormat("#.##")
                                .format((_espesor1 + _espesor2 + _espesor3 + _espesor4) / 4)
                )*/
                String.valueOf(
                        new DecimalFormat("#.##")
                                .format((_espesor1 + _espesor2 + _espesor3 + _espesor4) / _cantidadDePeso)
                )
        );
    }
}