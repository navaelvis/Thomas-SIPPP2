package zupla.sip.sippp;

import android.app.Activity;
import android.app.DatePickerDialog;
import android.app.ProgressDialog;
import android.content.Context;
import android.os.AsyncTask;
import android.os.Bundle;
import android.os.Handler;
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
import android.widget.Toast;

import org.ksoap2.SoapEnvelope;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;
import org.ksoap2.serialization.SoapSerializationEnvelope;
import org.ksoap2.transport.HttpTransportSE;

import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.List;
import java.util.Locale;


public class EmpacadorDePPActivity extends Activity {
    private DatePickerDialog fromDatePickerDialog;
    private SimpleDateFormat dateFormatter;
    private Handler mHandler = new Handler();
    private final String[] opciones = {
            "Cajas producidas"/*,
            "Conteo de vasos por estuche"*/
    };
    TextView _lblInfo;
    ProgressDialog _ventanaDeProgreso;
    int _llamadasAServiciosWEB = 0;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_empacador_pp);
        _lblInfo = (TextView) findViewById(R.id.lblInfo);
        _ventanaDeProgreso = new ProgressDialog(this, R.style.TemaVentanaDeProgreso);
        dateFormatter = new SimpleDateFormat("dd/MM/yyyy", Locale.US);

        //// agrega el listener para que se muestre el datePicker
        findViewById(R.id.txtFechaEmpacadorDePP).setOnClickListener(new View.OnClickListener() {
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
                ((EditText) findViewById(R.id.txtFechaEmpacadorDePP)).setText(dateFormatter.format(newDate.getTime()));
            }
        },newCalendar.get(Calendar.YEAR), newCalendar.get(Calendar.MONTH), newCalendar.get(Calendar.DAY_OF_MONTH));

        EstablecerFechaPorDefecto();
        AgregarListenerEnBotonSalir();
        AgregarListenerEnBotonConsultar();
        AgregarListenerEnBotonAregarCajasProducidas();
        AgregarListenerEnBotonAregarConteoDeVasosPorEstuche();
        HacerInvisibleLosFrames();
        CargarLaListaDeOpcionesYSusAcciones();
        ObtenerListasDeTurnosMaquinasEmpacadoresYProductos();
    }

    private void EstablecerFechaPorDefecto() {
        Calendar _cal = Calendar.getInstance();
        if (_cal.get(Calendar.HOUR_OF_DAY) <= 6) {
            ((EditText) findViewById(R.id.txtFechaEmpacadorDePP)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1)) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        } else {
            ((EditText) findViewById(R.id.txtFechaEmpacadorDePP)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH)) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH))) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        }
    }

    private void AgregarListenerEnBotonSalir() {
        findViewById(R.id.btnSalirDeEmpacadorDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                finish();
            }
        });
    }

    private void AgregarListenerEnBotonConsultar() {
        //LimpiarControles();

        findViewById(R.id.btnConsultarEmpacadorDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String _exp = "";

                String _fecha = ((EditText) findViewById(R.id.txtFechaEmpacadorDePP)).getText().toString();
                String _turno = ((TextView) ((Spinner) findViewById(R.id.drpTurnosEmpacadorDePP)).getSelectedView()).getText().toString();
                String _maquina = ((TextView) ((Spinner) findViewById(R.id.drpMaquinasEmpacadorDePP)).getSelectedView()).getText().toString();

                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                //// obtener datos del día, turno y laminadora especificado
                ObtenerCajasProducidasDeEmpacadorDePP _cajasProducidas = new ObtenerCajasProducidasDeEmpacadorDePP();
                ObtenerConteoDeVasosPorEstucheDeEmpacadorDePP _conteos = new ObtenerConteoDeVasosPorEstucheDeEmpacadorDePP();
                try {
                    _cajasProducidas.execute(_fecha, _turno, _maquina);
                    /*_conteos.execute(new String[] {
                            _fecha,
                            _turno,
                            _maquina
                    });*/
                    if (_cajasProducidas.Excepcion.equals("") ||
                            _conteos.Excepcion.equals("")) {
                        _exp = _cajasProducidas.Excepcion + "-||-" +
                                _conteos.Excepcion;
                        MostrarMensajeDeError(_exp, false);
                    } else {
                        _lblInfo.setText("Listo");
                        _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));
                    }
                } catch (Exception ex) {
                    MostrarMensajeDeError(_exp, true);
                }
            }
        });
    }

    private void MostrarMensajeDeError(String pExcepcion, boolean pInforError) {
        _lblInfo.setText(pExcepcion);
        if (pInforError) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
        } else {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaError));

        }
    }

    private void OcultarKeyboard(View pView) {
        InputMethodManager imm = (InputMethodManager) getSystemService(Context.INPUT_METHOD_SERVICE);
        imm.hideSoftInputFromWindow(pView.getWindowToken(), 0);
    }

    private void AgregarListenerEnBotonAregarCajasProducidas() {
        findViewById(R.id.btnAgregarCajasPorEmpacadorDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeCajasProducidas("", "", "", "");
            }
        });
    }

    private void AgregarLineaDeCajasProducidas(
            String pCodigoDeEmpacador, String pCodigoDeProducto, String pCantidadDeCajas, final String pId
    ) {
        TableRow _tr = new TableRow(this);
        LinearLayout _ll = new LinearLayout(this);

        Spinner drpEmpacadores = new Spinner(this);
        drpEmpacadores.setMinimumWidth(220);
        drpEmpacadores.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _empacadores = new ArrayList<>();
        for (int _empacador = 0; _empacador < ((Spinner) findViewById(R.id.drpEmpacadoresDePP)).getCount(); _empacador++) {
            _empacadores.add(((Spinner) findViewById(R.id.drpEmpacadoresDePP)).getItemAtPosition(_empacador).toString());
        }
        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(EmpacadorDePPActivity.this,
                android.R.layout.simple_spinner_item, _empacadores);
        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpEmpacadores.setAdapter(dataAdapter);
        int _indiceParaSeleccionarEmpacador = 0;
        for (int _item = 1; _item < drpEmpacadores.getCount(); _item++) {

            if (drpEmpacadores.getItemAtPosition(_item).toString().compareTo(pCodigoDeEmpacador) == 0) {
                _indiceParaSeleccionarEmpacador = _item;
                break;
            }
        }
        drpEmpacadores.setSelection(_indiceParaSeleccionarEmpacador);
        Spinner drpProductos = new Spinner(this);
        drpProductos.setMinimumWidth(150);
        drpProductos.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _productos = new ArrayList<>();
        for (int _producto = 0; _producto < ((Spinner) findViewById(R.id.drpProductosDePP)).getCount(); _producto++) {
            _productos.add(((Spinner) findViewById(R.id.drpProductosDePP)).getItemAtPosition(_producto).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<>(EmpacadorDePPActivity.this,
                android.R.layout.simple_spinner_item, _productos);
        dataAdapter2.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpProductos.setAdapter(dataAdapter2);
        int _indiceParaSeleccionarProducto = 0;
        for (int _item = 1; _item < drpProductos.getCount(); _item++) {

            if (drpProductos.getItemAtPosition(_item).toString().compareTo(pCodigoDeProducto) == 0) {
                _indiceParaSeleccionarProducto= _item;
                break;
            }
        }
        drpProductos.setSelection(_indiceParaSeleccionarProducto);
        EditText txtCantidadDeCajas = new EditText(this);
        txtCantidadDeCajas.setWidth(100);
        txtCantidadDeCajas.setBackgroundResource(R.drawable.cell_shape);
        txtCantidadDeCajas.setKeyListener(new DigitsKeyListener(false, true));
        txtCantidadDeCajas.setText(pCantidadDeCajas);
        txtCantidadDeCajas.setTextSize(20);
        ImageButton btnEliminarCajasProducidasDeMaquinaDePP = new ImageButton(this);
        btnEliminarCajasProducidasDeMaquinaDePP.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarCajasProducidasDeMaquinaDePP.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarCajasProducidasDeMaquinaDePP.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeCajasProducidasDeMaquinaDePP(
                        pId
                );
            }
        });
        EditText txtId = new EditText(this);
        txtId.setVisibility(View.INVISIBLE);
        txtId.setBackgroundResource(R.drawable.cell_shape);
        txtId.setText(pId);

        txtCantidadDeCajas.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasProducidasDeEmpacadorDePP(_tr);
                    return true;
                }
                return false;
            }
        });

        _ll.addView(drpEmpacadores);
        _ll.addView(drpProductos);
        _ll.addView(txtCantidadDeCajas);
        _ll.addView(btnEliminarCajasProducidasDeMaquinaDePP);
        _ll.addView(txtId);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePP)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePP)).getChildCount() - 1);
    }

    private void AgregarListenerEnBotonAregarConteoDeVasosPorEstuche() {
        findViewById(R.id.btnAgregarVasosPorEstucheDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeConteoDeVasosPorEstuche("", "");
            }
        });
    }

    private void AgregarLineaDeConteoDeVasosPorEstuche(String pCodigoDeProducto, String pVasosPorEstuche) {
        TableRow _tr = new TableRow(EmpacadorDePPActivity.this);
        LinearLayout _ll = new LinearLayout(EmpacadorDePPActivity.this);

        Spinner drpProductos = new Spinner(EmpacadorDePPActivity.this);
        drpProductos.setMinimumWidth(200);
        drpProductos.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _productos = new ArrayList<>();
        for (int _producto = 0; _producto < ((Spinner) findViewById(R.id.drpProductosDePP)).getCount(); _producto++) {
            _productos.add(((Spinner) findViewById(R.id.drpProductosDePP)).getItemAtPosition(_producto).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<>(EmpacadorDePPActivity.this,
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
        EditText txtVasosPorEstuche = new EditText(EmpacadorDePPActivity.this);
        txtVasosPorEstuche.setWidth(80);
        txtVasosPorEstuche.setBackgroundResource(R.drawable.cell_shape);
        txtVasosPorEstuche.setKeyListener(new DigitsKeyListener(false, true));
        txtVasosPorEstuche.setText(pVasosPorEstuche);

        txtVasosPorEstuche.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConConteoDeCajasPorEstucheDeEmpacadorDePP(_tr);
                    return true;
                }
                return false;
            }
        });

        _ll.addView(drpProductos);
        _ll.addView(txtVasosPorEstuche);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePP)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePP)).getChildCount() - 1);
    }

    private void CargarLaListaDeOpcionesYSusAcciones() {
        final ListView lstOpciones = (ListView) findViewById(R.id.lstOpcionesDeEmpacadorDePP);

        lstOpciones.setAdapter(new ArrayAdapter<>(this, R.layout.item_de_lista_de_opciones, android.R.id.text1, opciones));
        lstOpciones.setOnItemClickListener(new AdapterView.OnItemClickListener() {
            @Override
            public void onItemClick(AdapterView<?> arg0, View arg1, int arg2, long arg3) {
                Enums.OpcionesDeCuerpo _opc = Enums.OpcionesDeCuerpo.valueOf(opciones[arg2].replace(" ", "_"));
                switch (_opc) {
                    case Cajas_producidas:
                        HacerVisibleFrameSeleccionado(R.id.fraCajasProducidasDePP);
                        break;
                    case Conteo_de_vasos_por_estuche:
                        HacerVisibleFrameSeleccionado(R.id.fraConteoDeVasosPorEstucheDePP);
                        break;
                }
            }
        });
    }

    private void HacerInvisibleLosFrames(){
        findViewById(R.id.fraCajasProducidasDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraConteoDeVasosPorEstucheDePP).setVisibility(View.INVISIBLE);
    }

    private void HacerVisibleFrameSeleccionado(int pView){
        findViewById(R.id.fraCajasProducidasDePP).setVisibility(R.id.fraCajasProducidasDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraConteoDeVasosPorEstucheDePP).setVisibility(R.id.fraConteoDeVasosPorEstucheDePP == pView ? View.VISIBLE : View.GONE);
    }

    private void ObtenerListasDeTurnosMaquinasEmpacadoresYProductos() {

        try {
            ObtenerTurnos _turnos = new ObtenerTurnos();
            _turnos.execute("null");
            if (_turnos.Excepcion.equals("")) {
                //MostrarMensajeDeErrorPorPantalla(_turnos.Excepcion);
            }

            ObtenerMaquinas _maquinas = new ObtenerMaquinas();
            _maquinas.execute("4");
            if (_maquinas.Excepcion.equals("")) {
                //MostrarMensajeDeErrorPorPantalla(_maquinas.Excepcion);
            }

            ObtenerProductos _productos = new ObtenerProductos();
            _productos.execute("4");
            if (_productos.Excepcion.equals("")) {
                //MostrarMensajeDeErrorPorPantalla(_productos.Excepcion);
            }

            ObtenerEmpacadores _empacadores = new ObtenerEmpacadores();
            _empacadores.execute("4");
            if (_empacadores.Excepcion.equals("")) {
                //MostrarMensajeDeErrorPorPantalla(_empacadores.Excepcion);
            }
        } catch (Exception ex) {
            //MostrarMensajeDeErrorPorPantalla(ex.getMessage());
        }
    }

    private void MostrarMensajeDeErrorPorPantalla(String pExcepcion){
        Toast.makeText(EmpacadorDePPActivity.this, pExcepcion, Toast.LENGTH_LONG).show();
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
            if(!Excepcion.equals("")){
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(EmpacadorDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpTurnos = (Spinner) findViewById(R.id.drpTurnosEmpacadorDePP);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpTurnos.setAdapter(dataAdapter);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerMaquinas extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Produccion/ObtenerMaquinasPorPlanta";
            OPERATION_NAME = "ObtenerMaquinasPorPlanta";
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
            if(!Excepcion.equals("")){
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(EmpacadorDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpMaquinas = (Spinner) findViewById(R.id.drpMaquinasEmpacadorDePP);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpMaquinas.setAdapter(dataAdapter);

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
            if(!Excepcion.equals("")){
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(EmpacadorDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpLaminadoras = (Spinner) findViewById(R.id.drpProductosDePP);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpLaminadoras.setAdapter(dataAdapter);

                        Calendar _cal = Calendar.getInstance();
                        int _turno = _cal.get(Calendar.HOUR_OF_DAY) <= 14 ? 1 :
                                (_cal.get(Calendar.HOUR_OF_DAY) >= 15 && _cal.get(Calendar.HOUR_OF_DAY) <= 22 ? 2 : 3);
                        ((Spinner) findViewById(R.id.drpTurnosEmpacadorDePP)).setSelection(_turno);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerEmpacadores extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Trabajador/ObtenerEmpacadores";
            OPERATION_NAME = "ObtenerEmpacadores";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/RRHH/Trabajador.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

//            PropertyInfo _parametroIdPlanta = new PropertyInfo();
//            _parametroIdPlanta.setName("pIdPlanta");
//            _parametroIdPlanta.setValue(params[0]);
//            request.addProperty(_parametroIdPlanta);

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
                        List<String> _lista = new ArrayList<>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(EmpacadorDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpEmpacadores = (Spinner) findViewById(R.id.drpEmpacadoresDePP);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpEmpacadores.setAdapter(dataAdapter);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    private void ActualizarBaseDeDatosConCajasProducidasDeEmpacadorDePP(TableRow pTr) {
        if (((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItemPosition() > 0 &&
                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItemPosition() > 0 &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString().equals("")
                ) {
            String _exp;// = "";
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarCajasProducidasDeEmpacadorDePP _cajasProducidas = new ActualizarCajasProducidasDeEmpacadorDePP();
            try {
                _cajasProducidas.execute(
                        ((EditText) findViewById(R.id.txtFechaEmpacadorDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosEmpacadorDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasEmpacadorDePP)).getSelectedView()).getText().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItem().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItem().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString(),
                        ""
                );
                if (_cajasProducidas.Excepcion.equals("")) {
                    _exp = _cajasProducidas.Excepcion;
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

    private void ActualizarBaseDeDatosConConteoDeCajasPorEstucheDeEmpacadorDePP(TableRow pTr) {
        if (((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItemPosition() > 0 &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString().equals("")
                ) {
            String _exp;// = "";
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarConteoDeVasosPorEstucheDeEmpacadorDePP _conteo = new ActualizarConteoDeVasosPorEstucheDeEmpacadorDePP();
            try {
                _conteo.execute(
                        ((EditText) findViewById(R.id.txtFechaEmpacadorDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosEmpacadorDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasEmpacadorDePP)).getSelectedView()).getText().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItem().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString(),
                        ""
                );
                if (_conteo.Excepcion.equals("")) {
                    _exp = _conteo.Excepcion;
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

    class ActualizarCajasProducidasDeEmpacadorDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/ActualizarCajasProducidasDeEmpacadorDePP";
            OPERATION_NAME = "ActualizarCajasProducidasDeEmpacadorDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Empacado.svc";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            PropertyInfo _parametroCodigoDeEmpacador = new PropertyInfo();
            _parametroCodigoDeEmpacador.setName("pNombreDeEmpacador");
            _parametroCodigoDeEmpacador.setValue(params[3]);
            PropertyInfo _parametroCodigoDeProducto = new PropertyInfo();
            _parametroCodigoDeProducto.setName("pCodigoDeProducto");
            _parametroCodigoDeProducto.setValue(params[4]);
            PropertyInfo _parametroCantidadDeCajas = new PropertyInfo();
            _parametroCantidadDeCajas.setName("pCajasProducidas");
            _parametroCantidadDeCajas.setValue(params[5]);
            PropertyInfo _parametroId = new PropertyInfo();
            _parametroId.setName("pId");
            _parametroId.setValue(params[6]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[7]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroCodigoDeEmpacador);
            request.addProperty(_parametroCodigoDeProducto);
            request.addProperty(_parametroCantidadDeCajas);
            request.addProperty(_parametroId);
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

    class ActualizarConteoDeVasosPorEstucheDeEmpacadorDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/ActualizarConteoDeVasosPorEstucheDeEmpacadorDePP";
            OPERATION_NAME = "ActualizarConteoDeVasosPorEstucheDeEmpacadorDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Empacado.svc";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            PropertyInfo _parametroCodigoDeProducto = new PropertyInfo();
            _parametroCodigoDeProducto.setName("pCodigoDeProducto");
            _parametroCodigoDeProducto.setValue(params[3]);
            PropertyInfo _parametroVasosPorEstuche = new PropertyInfo();
            _parametroVasosPorEstuche.setName("pVasosPorEstuche");
            _parametroVasosPorEstuche.setValue(params[4]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[5]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroCodigoDeProducto);
            request.addProperty(_parametroVasosPorEstuche);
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

    class ObtenerCajasProducidasDeEmpacadorDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/ObtenerCajasProducidasDeEmpacadorDePP";
            OPERATION_NAME = "ObtenerCajasProducidasDeEmpacadorDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Empacado.svc";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);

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
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePP)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePP)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePP)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePP)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePP)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));
                            String _empacador = result[i].substring(result[i].indexOf("NombreDeEmpacador=") + 18)
                                    .substring(0, result[i].substring(result[i].indexOf("NombreDeEmpacador=") + 18).indexOf(";"));
                            String _producto = result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                            String _cajas = result[i].substring(result[i].indexOf("CajasProducidas=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("CajasProducidas=") + 16).indexOf(";"));

                            AgregarLineaDeCajasProducidas(
                                    _empacador, _producto,_cajas, _id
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

    class ObtenerConteoDeVasosPorEstucheDeEmpacadorDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/ObtenerConteoDeVasosPorEstucheDeEmpacadorDePP";
            OPERATION_NAME = "ObtenerConteoDeVasosPorEstucheDeEmpacadorDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Empacado.svc";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);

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
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePP)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePP)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePP)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePP)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePP)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _producto = result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                            String _cajas = result[i].substring(result[i].indexOf("VasosPorEstuche=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("VasosPorEstuche=") + 16).indexOf(";"));

                            AgregarLineaDeConteoDeVasosPorEstuche(
                                    _producto,_cajas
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

    private void BorrarRegistroDeCajasProducidasDeMaquinaDePP(String pId) {
        if (!pId.equals("")) {
            String _exp;
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarCajasProducidasDeMaquinaDePP _cajasProducidas = new BorrarCajasProducidasDeMaquinaDePP();
            try {
                _cajasProducidas.execute(pId);
                if (_cajasProducidas.Excepcion.equals("")) {
                    _exp = _cajasProducidas.Excepcion;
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

    class BorrarCajasProducidasDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/BorrarCajasPorEmpacadorDeEmpacadorDePP";
            OPERATION_NAME = "BorrarCajasPorEmpacadorDeEmpacadorDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Empacado.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo pId = new PropertyInfo();
            pId.setName("pId");
            pId.setValue(params[0]);

            request.addProperty(pId);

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
