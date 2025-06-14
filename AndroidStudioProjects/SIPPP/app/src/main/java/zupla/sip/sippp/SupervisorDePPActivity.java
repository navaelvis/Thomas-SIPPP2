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
import android.text.method.DigitsKeyListener;
import android.view.KeyEvent;
import android.view.View;
import android.view.inputmethod.InputMethodManager;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.CheckBox;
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

import org.ksoap2.SoapEnvelope;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;
import org.ksoap2.serialization.SoapPrimitive;
import org.ksoap2.serialization.SoapSerializationEnvelope;
import org.ksoap2.transport.HttpTransportSE;

import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.List;
import java.util.Locale;


public class SupervisorDePPActivity extends Activity {
    private DatePickerDialog fromDatePickerDialog;
    private TimePickerDialog _seleccionadorDeHora;
    private SimpleDateFormat dateFormatter;
    private Handler mHandler = new Handler();
    //private TimePickerDialog _seleccionadorDeHora;
    private final String[] opciones = {
            "Bobinas",
            "Inventario de bobinas",
            "Control de peso",
            "Cajas por empacador",
            "Paradas",
            "Ausencias",
            "Desperdicio"
    };
    TextView _lblInfo;
    List<DTOCajasporEmpacador> _cajasPorEmpacadores;
    List<DTOResumenDeBobinas> _resumenDeBobinas;
    List<DTODetalleDeBobinas> _detalleDeBobinas;
    List<DTOResumenDeParada> _resumenDeParadas;
    ProgressDialog _ventanaDeProgreso;
    int _llamadasAServiciosWEB = 0;
    List<String> _listaDeProductos = new ArrayList<>();

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_supervisior_de_pp);
        _lblInfo = (TextView) findViewById(R.id.lblInfo);
        _cajasPorEmpacadores = new ArrayList<>();
        _resumenDeBobinas = new ArrayList<>();
        _detalleDeBobinas = new ArrayList<>();
        _resumenDeParadas = new ArrayList<>();
        _ventanaDeProgreso = new ProgressDialog(this, R.style.TemaVentanaDeProgreso);
        dateFormatter = new SimpleDateFormat("dd/MM/yyyy", Locale.US);

        //// agrega el listener para que se muestre el datePicker
        findViewById(R.id.txtFechaSupervisorDePP).setOnClickListener(new View.OnClickListener() {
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
                ((EditText) findViewById(R.id.txtFechaSupervisorDePP)).setText(dateFormatter.format(newDate.getTime()));
            }
        }, newCalendar.get(Calendar.YEAR), newCalendar.get(Calendar.MONTH), newCalendar.get(Calendar.DAY_OF_MONTH));

        //region configuración inicial
        ObtenerListasDeTurnosMaquinasYProductos();
        EstablecerFechaTurnoPorDefecto();
        AgregarListenerEnBotonSalir();
        //AgregarListenerEnBotonConsultar();
        HacerInvisibleLosFrames();
        CargarLaListaDeOpcionesYSusAcciones();
        AgregarListenerEnBotonConsultar();
        AgregarListenerEnBotonAgregarAusencia();
        AgregarListenerEnBotonDeControlDePeso();
        AgregarListenerEnBotonValidarDatos();
        //endregion
    }

    //region ControlDePeso
    private void AgregarListenerEnBotonDeControlDePeso() {
        findViewById(R.id.btnAgregarControlDePesoDeSupervisorDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeControlDePesoDeSupervisorDePP(0, "", "", "", "", "", "");
            }
        });
    }

    private void AgregarLineaDeControlDePesoDeSupervisorDePP(
            final int pPesaje,
            String pCodigoDeProducto, String pCodigoDeMaquina, String pHoraDeMuestra, String pVasosPorEstuche,
            String pPesoDeCaja, final String pId
    ) {
        TableRow _tr = new TableRow(this);
        LinearLayout _ll = new LinearLayout(this);

        EditText txtPesaje = new EditText(this);
        txtPesaje.setBackgroundResource(R.drawable.cell_shape);
        txtPesaje.setFocusable(pPesaje == 0);
        txtPesaje.setWidth(50);
        txtPesaje.setText(pPesaje != 0 ? String.valueOf(pPesaje) : "");
        txtPesaje.setTextSize(20);
        final Spinner drpMaquinas = new Spinner(this);
        drpMaquinas.setMinimumWidth(120);
        drpMaquinas.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _maquinas = new ArrayList<>();
        for (int _maquina = 0; _maquina < ((Spinner) findViewById(R.id.drpMaquinasDeSupervisorDePP)).getCount(); _maquina++) {
            _maquinas.add(((Spinner) findViewById(R.id.drpMaquinasDeSupervisorDePP)).getItemAtPosition(_maquina).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<>(this,
                android.R.layout.simple_spinner_item, _maquinas);
        dataAdapter2.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpMaquinas.setAdapter(dataAdapter2);
        int _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpMaquinas.getCount(); _item++) {

            if (drpMaquinas.getItemAtPosition(_item).toString().compareTo(pCodigoDeMaquina) == 0) {
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpMaquinas.setSelection(_indiceParaSeleccionar);
        final Spinner drpProductos = new Spinner(this);
        drpProductos.setMinimumWidth(120);
        drpProductos.setBackgroundResource(R.drawable.drp_cell_shape);
        ArrayAdapter<String> dataAdapter3 = new ArrayAdapter<>(this,
                android.R.layout.simple_spinner_item, _listaDeProductos);
        dataAdapter3.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpProductos.setAdapter(dataAdapter3);
        for (int _item = 1; _item < drpProductos.getCount(); _item++) {

            if (drpProductos.getItemAtPosition(_item).toString().compareTo(pCodigoDeProducto) == 0) {
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpProductos.setSelection(_indiceParaSeleccionar);
        final EditText txtHoraDeMuestra = new EditText(this);
        txtHoraDeMuestra.setWidth(180);
        txtHoraDeMuestra.setBackgroundResource(R.drawable.cell_shape);
        txtHoraDeMuestra.setText(pHoraDeMuestra);
        txtHoraDeMuestra.setFocusable(false);
        txtHoraDeMuestra.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txtHoraDeParada = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int hour = mcurrentTime.get(Calendar.HOUR_OF_DAY);
                int minute = mcurrentTime.get(Calendar.MINUTE);
                _seleccionadorDeHora = new TimePickerDialog(SupervisorDePPActivity.this, new TimePickerDialog.OnTimeSetListener() {
                    @Override
                    public void onTimeSet(TimePicker timePicker, int selectedHour, int selectedMinute) {
                        timePicker.setIs24HourView(false);
                        _txtHoraDeParada.setText(
                                (selectedHour > 9 ? selectedHour : "0" + selectedHour)
                                        + ":" +
                                        (selectedMinute > 9 ? selectedMinute : "0" + selectedMinute));
                        TableRow _tr = (TableRow) _txtHoraDeParada.getParent().getParent();
                        ActualizarBaseDeDatosConControlDePesoDeSupervisorDePP(_tr);
                    }
                }, hour, minute, false);//Yes 24 hour time
                _seleccionadorDeHora.setTitle("Seleccione la hora de arranque");
                _seleccionadorDeHora.show();
            }
        });
        txtHoraDeMuestra.setTextSize(20);
        EditText txtVasos = new EditText(this);
        txtVasos.setWidth(160);
        txtVasos.setBackgroundResource(R.drawable.cell_shape);
        txtVasos.setText(pVasosPorEstuche);
        txtVasos.setKeyListener(new DigitsKeyListener(false, true));
        txtVasos.setTextSize(20);
        EditText txtPesoDeCaja = new EditText(this);
        txtPesoDeCaja.setWidth(160);
        txtPesoDeCaja.setBackgroundResource(R.drawable.cell_shape);
        txtPesoDeCaja.setText(pVasosPorEstuche);
        txtPesoDeCaja.setKeyListener(new DigitsKeyListener(false, true));
        txtPesoDeCaja.setText(pPesoDeCaja);
        txtPesoDeCaja.setTextSize(20);
        ImageButton btnEliminarControlDePesoDeSupervisorDePP = new ImageButton(this);
        btnEliminarControlDePesoDeSupervisorDePP.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarControlDePesoDeSupervisorDePP.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarControlDePesoDeSupervisorDePP.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeControlDePesoDeSupervisorDePP(
                        pId, String.valueOf(pPesaje)
                );
            }
        });
        TextView txtMaquina = new TextView(this);
        txtMaquina.setText(pCodigoDeMaquina);
        txtMaquina.setVisibility(View.INVISIBLE);
        TextView txtProducto = new TextView(this);
        txtProducto.setText(pCodigoDeProducto);
        txtProducto.setVisibility(View.INVISIBLE);

        txtPesaje.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConControlDePesoDeSupervisorDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        drpMaquinas.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                String _maquinaNueva = ((TextView) view).getText().toString();
                String _maquinaVieja = ((TextView) ((LinearLayout) parent.getParent()).getChildAt(8)).getText().toString();
                TableRow _tr = (TableRow) drpMaquinas.getParent().getParent();
                if (_maquinaNueva.compareTo(_maquinaVieja) != 0 && position > 0)
                    ActualizarBaseDeDatosConControlDePesoDeSupervisorDePP(_tr);
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });
        drpProductos.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                String _productoNuevo = ((TextView) view).getText().toString();
                String _productoViejo = ((TextView) ((LinearLayout) parent.getParent()).getChildAt(7)).getText().toString();
                TableRow _tr = (TableRow) drpProductos.getParent().getParent();
                if (_productoNuevo.compareTo(_productoViejo) != 0 && position > 0)
                    ActualizarBaseDeDatosConControlDePesoDeSupervisorDePP(_tr);
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });
        txtVasos.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConControlDePesoDeSupervisorDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        txtPesoDeCaja.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConControlDePesoDeSupervisorDePP(_tr);
                    return true;
                }
                return false;
            }
        });

        _ll.addView(txtPesaje);
        _ll.addView(drpMaquinas);
        _ll.addView(drpProductos);
        _ll.addView(txtHoraDeMuestra);
        _ll.addView(txtVasos);
        _ll.addView(txtPesoDeCaja);
        _ll.addView(btnEliminarControlDePesoDeSupervisorDePP);
        _ll.addView(txtProducto);
        _ll.addView(txtMaquina);

        _tr.addView(_ll);

        /*((TableLayout) findViewById(R.id.tblControlDePesoDeSupervisorDePP)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblControlDePesoDeSupervisorDePP)).getChildCount() - 1
        );*/
        ((TableLayout) findViewById(R.id.tblControlDePesoDeSupervisorDePP)).addView(_tr);
    }

    private void ActualizarBaseDeDatosConControlDePesoDeSupervisorDePP(TableRow pTr) {
        if (((EditText) findViewById(R.id.txtFechaSupervisorDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosSupervisorDePP)).getSelectedItemPosition() > 0 &&
                /*((Spinner) findViewById(R.id.drpMaquinasDeSupervisorDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedItemPosition() > 0
                ) &&*/
                (
                                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItemPosition() > 0 &&
                                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getSelectedItemPosition() > 0 &&
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString().compareTo("") != 0 &&
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString().compareTo("") != 0 &&
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString().compareTo("") != 0
                )
                ) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarControlDePesoDeSupervisorDePP _control = new ActualizarControlDePesoDeSupervisorDePP();
            try {
                _control.execute(
                        ((EditText) findViewById(R.id.txtFechaSupervisorDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosSupervisorDePP)).getSelectedView()).getText().toString(),
                        /*((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedView()).getText().toString(),*/
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString(),
                        ((TextView) ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    private void BorrarRegistroDeControlDePesoDeSupervisorDePP(String pId, String pPesaje) {
        if (!pId.equals("")) {
            String _exp;
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarControlDePesoDeSupervisorDePP _controlDePeso = new BorrarControlDePesoDeSupervisorDePP();
            try {
                _controlDePeso.execute(pId, pPesaje);
                if (!_controlDePeso.Excepcion.equals("")) {
                    _exp = _controlDePeso.Excepcion;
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

    class BorrarControlDePesoDeSupervisorDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/BorrarControlDePesoDeMaquinaDePP";
            OPERATION_NAME = "BorrarControlDePesoDeMaquinaDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Termoformado.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo pCodigoDeBobina = new PropertyInfo();
            pCodigoDeBobina.setName("pId");
            pCodigoDeBobina.setValue(params[0]);
            PropertyInfo _pesaje = new PropertyInfo();
            _pesaje.setName("pPesaje");
            _pesaje.setValue(params[1]);

            request.addProperty(pCodigoDeBobina);
            request.addProperty(_pesaje);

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

    private void OcultarKeyboard(View pView) {
        InputMethodManager imm = (InputMethodManager) getSystemService(Context.INPUT_METHOD_SERVICE);
        imm.hideSoftInputFromWindow(pView.getWindowToken(), 0);
    }

    class ActualizarControlDePesoDeSupervisorDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarControlDePesoDeMaquinaDePP";
            OPERATION_NAME = "ActualizarControlDePesoDeMaquinaDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Termoformado.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _codigoDeTurno = new PropertyInfo();
            _codigoDeTurno.setName("pCodigoDeTurno");
            _codigoDeTurno.setValue(params[1]);
            PropertyInfo _pesaje = new PropertyInfo();
            _pesaje.setName("pPesaje");
            _pesaje.setValue(params[2]);
            PropertyInfo _codigoDeMaquina = new PropertyInfo();
            _codigoDeMaquina.setName("pCodigoDeMaquina");
            _codigoDeMaquina.setValue(params[3]);
            PropertyInfo _codigoDeProducto = new PropertyInfo();
            _codigoDeProducto.setName("pCodigoDeProducto");
            _codigoDeProducto.setValue(params[4]);
            PropertyInfo _horaDeMuestra = new PropertyInfo();
            _horaDeMuestra.setName("pHoraDeMuestra");
            _horaDeMuestra.setValue(params[5]);
            PropertyInfo _vasosPorEstuche = new PropertyInfo();
            _vasosPorEstuche.setName("pVasosPorEstuche");
            _vasosPorEstuche.setValue(params[6]);
            PropertyInfo _pesoDeCaja = new PropertyInfo();
            _pesoDeCaja.setName("pPesoDeCaja");
            _pesoDeCaja.setValue(params[7]);
            PropertyInfo _usuario = new PropertyInfo();
            _usuario.setName("pUsuario");
            _usuario.setValue(params[8]);

            request.addProperty(_parametroFecha);
            request.addProperty(_codigoDeTurno);
            request.addProperty(_pesaje);
            request.addProperty(_codigoDeMaquina);
            request.addProperty(_codigoDeProducto);
            request.addProperty(_horaDeMuestra);
            request.addProperty(_vasosPorEstuche);
            request.addProperty(_pesoDeCaja);
            request.addProperty(_usuario);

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
                        if (_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerControlDePesoDeSupervisorDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerControlDePesoDeSupervisorDePP";
            OPERATION_NAME = "ObtenerControlDePesoDeSupervisorDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Termoformado.svc";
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

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);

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
                    CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblControlDePesoDeSupervisorDePP)).getChildAt(0);
                        /*TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblControlDePesoDeSupervisorDePP)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblControlDePesoDeSupervisorDePP)).getChildCount() - 1
                        );*/
                        ((TableLayout) findViewById(R.id.tblControlDePesoDeSupervisorDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblControlDePesoDeSupervisorDePP)).addView(_trHeader);
                        //((TableLayout) findViewById(R.id.tblControlDePesoDeSupervisorDePP)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _idPesoProm = result[i].substring(result[i].indexOf("IdPesoProm=") + 11)
                                    .substring(0, result[i].substring(result[i].indexOf("IdPesoProm=") + 11).indexOf(";"));
                            String _pesaje = result[i].substring(result[i].indexOf("Pesaje=") + 7)
                                    .substring(0, result[i].substring(result[i].indexOf("Pesaje=") + 7).indexOf(";"));
                            String _codigoDeProducto = result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                            String _codigoDeMaquina = result[i].substring(result[i].indexOf("CodigoDeMaquina=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeMaquina=") + 16).indexOf(";"));
                            String _horaDeMuestra = result[i].substring(result[i].indexOf("HoraDeMuestra=") + 14)
                                    .substring(0, result[i].substring(result[i].indexOf("HoraDeMuestra=") + 14).indexOf(";") - 3);
                            String _vasosPorEstuche = result[i].substring(result[i].indexOf("VasosPorEstuche=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("VasosPorEstuche=") + 16).indexOf(";"));
                            String _pesoDeCaja = result[i].substring(result[i].indexOf("PesoDeCaja=") + 11)
                                    .substring(0, result[i].substring(result[i].indexOf("PesoDeCaja=") + 11).indexOf(";"));
                            String _idConteoDeVasos = result[i].substring(result[i].indexOf("IdConteoDeVasos=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("IdConteoDeVasos=") + 16).indexOf(";"));

                            AgregarLineaDeControlDePesoDeSupervisorDePP(
                                    Integer.valueOf(_pesaje),
                                    _codigoDeProducto,
                                    _codigoDeMaquina,
                                    _horaDeMuestra,
                                    _vasosPorEstuche,
                                    _pesoDeCaja,
                                    _idPesoProm + "-" + _idConteoDeVasos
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

    private void ObtenerListasDeTurnosMaquinasYProductos() {
        ObtenerTurnos _turnos = new ObtenerTurnos();
        ObtenerMaquinas _maquinas = new ObtenerMaquinas();
        ObtenerProductos _productos = new ObtenerProductos();
        ObtenerEmpacadores _empacadores = new ObtenerEmpacadores();
        ObtenerTiposDeAusencias _tiposDeAusencia = new ObtenerTiposDeAusencias();
        try {
            _turnos.execute("null");
            _maquinas.execute("4");
            _productos.execute("4");
            _empacadores.execute("4");
            _tiposDeAusencia.execute("4");
            if(!_turnos.Excepcion.equals("") ||
                    !_maquinas.Excepcion.equals("") ||
                    !_productos.Excepcion.equals("") ||
                    !_empacadores.Excepcion.equals("") ||
                    !_tiposDeAusencia.Excepcion.equals("")) {
                MostrarMensajeDeError(_turnos.Excepcion + "||" +
                        _maquinas.Excepcion + "||" +
                        _productos.Excepcion + "||" +
                        _empacadores.Excepcion + "||" +
                        _tiposDeAusencia.Excepcion, false);
            }
        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), false);
        }
    }

    private void EstablecerFechaTurnoPorDefecto() {
        Calendar _cal = Calendar.getInstance();
        if(_cal.get(Calendar.HOUR_OF_DAY) <= 6) {
            ((EditText) findViewById(R.id.txtFechaSupervisorDePP)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1)) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        }
        else {
            ((EditText) findViewById(R.id.txtFechaSupervisorDePP)).setText(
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

    private void HacerInvisibleLosFrames(){
        findViewById(R.id.fraBobinaDeSupervisorDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraControlDePesoDeSupervisorDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraSupervisorCajasPorEmpacadorDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraSupervisorParadasDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraSupervisorAusenciasDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraSupervisorInventarioDeBobinasDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraSupervisorDesperdicioDePP).setVisibility(View.INVISIBLE);
    }

    private void CargarLaListaDeOpcionesYSusAcciones() {
        final ListView lstOpciones = (ListView) findViewById(R.id.lstOpcionesDeSupervisorDePP);

        lstOpciones.setAdapter(new ArrayAdapter<>(this, R.layout.item_de_lista_de_opciones, android.R.id.text1, opciones));
        lstOpciones.setOnItemClickListener(new AdapterView.OnItemClickListener() {
            @Override
            public void onItemClick(AdapterView<?> arg0, View arg1, int arg2, long arg3) {
                Enums.OpcionesDeCuerpo _opc = Enums.OpcionesDeCuerpo.valueOf(opciones[arg2].replace(" ", "_"));
                switch (_opc) {
                    case Bobinas:
                        HacerVisibleFrameSeleccionado(R.id.fraBobinaDeSupervisorDePP);
                        break;
                    case Inventario_de_bobinas:
                        HacerVisibleFrameSeleccionado(R.id.fraSupervisorInventarioDeBobinasDePP);
                        break;
                    case Control_de_peso:
                        HacerVisibleFrameSeleccionado(R.id.fraControlDePesoDeSupervisorDePP);
                        break;
                    case Cajas_por_empacador:
                        HacerVisibleFrameSeleccionado(R.id.fraSupervisorCajasPorEmpacadorDePP);
                        break;
                    case Paradas:
                        HacerVisibleFrameSeleccionado(R.id.fraSupervisorParadasDePP);
                        break;
                    case Ausencias:
                        HacerVisibleFrameSeleccionado(R.id.fraSupervisorAusenciasDePP);
                        break;
                    case Desperdicio:
                        HacerVisibleFrameSeleccionado(R.id.fraSupervisorDesperdicioDePP);
                        break;
                }
            }
        });
    }

    private void AgregarListenerEnBotonConsultar() {
        findViewById(R.id.btnConsultarSupervisorDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String _exp = "";

                String _fecha = ((EditText) findViewById(R.id.txtFechaSupervisorDePP)).getText().toString();
                String _turno = ((TextView) ((Spinner) findViewById(R.id.drpTurnosSupervisorDePP)).getSelectedView()).getText().toString();

                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText(R.string.actualizando_puntos_suspensivos);
                //// obtener datos del día, turno y laminadora especificado
                ObtenerBobinasDeSupervisorDePP _bobinas = new ObtenerBobinasDeSupervisorDePP();
                ObtenerControlDePesoDeSupervisorDePP _pesos = new ObtenerControlDePesoDeSupervisorDePP();
                ObtenerCajasPorEmpacadoreSupervisorDePP _cajasPorEmpacador = new ObtenerCajasPorEmpacadoreSupervisorDePP();
                ObtenerParadasDeMaquinaDeSupervisorDePP _paradas = new ObtenerParadasDeMaquinaDeSupervisorDePP();
                ObtenerAusenciasDeSupervisorDePP _ausencias = new ObtenerAusenciasDeSupervisorDePP();
                ObtenerDesperdicioDeSupervisorDePP _desperdicioDeSupervisorDePP = new ObtenerDesperdicioDeSupervisorDePP();
                ObtenerInventarioDeBobinasDeSupervisorDePP _inventarioDeBobinas = new ObtenerInventarioDeBobinasDeSupervisorDePP();
                try {
                    _bobinas.execute(_fecha, _turno);
                    _pesos.execute(_fecha, _turno);
                    _cajasPorEmpacador.execute(_fecha, _turno);
                    _paradas.execute(_fecha, _turno);
                    _ausencias.execute(_fecha, _turno);
                    _desperdicioDeSupervisorDePP.execute(_fecha, _turno, "Laminadora PP");
                    _inventarioDeBobinas.execute(_fecha);
                    if (!_bobinas.Excepcion.equals("") ||
                            _pesos.Excepcion.equals("") ||
                            !_cajasPorEmpacador.Excepcion.equals("") ||
                            !_paradas.Excepcion.equals("") ||
                            !_ausencias.Excepcion.equals("")) {
                        _exp = _bobinas.Excepcion + "-||-" +
                                _pesos.Excepcion + "-||-" +
                                _cajasPorEmpacador.Excepcion + "-||-" +
                                _paradas.Excepcion + "-||-" +
                                _ausencias.Excepcion;
                        MostrarMensajeDeError(_exp, false);
                    } else {
                        _lblInfo.setText(R.string.listo_puntos_suspensivos);
                        _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));
                    }
                } catch (Exception ex) {
                    MostrarMensajeDeError(_exp, true);
                }
            }
        });
    }

    private void AgregarListenerEnBotonValidarDatos() {
        findViewById(R.id.btnValidarDatosDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                ValidarDatos();
            }
        });
    }

    private void AgregarListenerEnBotonAgregarAusencia() {
        findViewById(R.id.btnAgregarAusenciaDeSupervisorDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeAusencia("", "");
            }
        });
    }

    private void HacerVisibleFrameSeleccionado(int pView) {
        findViewById(R.id.fraBobinaDeSupervisorDePP).setVisibility(R.id.fraBobinaDeSupervisorDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraControlDePesoDeSupervisorDePP).setVisibility(R.id.fraControlDePesoDeSupervisorDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraSupervisorCajasPorEmpacadorDePP).setVisibility(R.id.fraSupervisorCajasPorEmpacadorDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraSupervisorParadasDePP).setVisibility(R.id.fraSupervisorParadasDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraSupervisorAusenciasDePP).setVisibility(R.id.fraSupervisorAusenciasDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraSupervisorInventarioDeBobinasDePP).setVisibility(R.id.fraSupervisorInventarioDeBobinasDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraSupervisorDesperdicioDePP).setVisibility(R.id.fraSupervisorDesperdicioDePP == pView ? View.VISIBLE : View.GONE);
    }

    private void AgregarLineaDeCajasPorEmpacador(
            String pCodigoDeMaquina, String pCodigoDeProducto, String pTotalDeCajas
    ) {
        TableRow _tr = new TableRow(SupervisorDePPActivity.this);
        final LinearLayout _ll = new LinearLayout(SupervisorDePPActivity.this);

        Button btn = new Button(SupervisorDePPActivity.this);
        btn.setBackgroundResource(R.drawable.boton_selecionador_en_tabla);
        btn.setText("->");
        btn.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText(R.string.actualizando_puntos_sunpensivos);

                for (int _linea = ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePPEmpacador)).getChildCount() - 1;
                     _linea > 0;
                     _linea--)
                    ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePPEmpacador)).removeViewAt(_linea);

                TableLayout _tbl = (TableLayout) v.getParent().getParent().getParent();
                for (int _linea = 1; _linea < _tbl.getChildCount(); _linea++) {
                    if(((LinearLayout)((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)
                            == v) {
                        ((LinearLayout)((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)
                                .setBackgroundResource(R.drawable.boton_selecionado_en_tabla);
                        ((Button) ((LinearLayout)((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0))
                                .setText("*");

                        for (int _empacador = 0; _empacador < _cajasPorEmpacadores.size(); _empacador++) {
                            if (_cajasPorEmpacadores.get(_empacador).CodigoDeMaquina.compareTo(
                                    ((TextView) ((LinearLayout)((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(1)).getText().toString()) == 0
                                &&
                                    _cajasPorEmpacadores.get(_empacador).CodigoDeProducto.compareTo(
                                            ((TextView) ((LinearLayout)((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(2)).getText().toString()) == 0
                                    ) {
                                TableRow _trCajasPorEmpacador = new TableRow(SupervisorDePPActivity.this);
                                LinearLayout _llCajasPorEmpacador = new LinearLayout(SupervisorDePPActivity.this);

                                EditText txtEmpacador = new EditText(SupervisorDePPActivity.this);
                                txtEmpacador.setWidth(230);
                                txtEmpacador.setBackgroundResource(R.drawable.cell_shape_gray);
                                txtEmpacador.setText(_cajasPorEmpacadores.get(_empacador).NombreDeEmpacador);
                                txtEmpacador.setFocusable(false);
                                EditText txtCajas = new EditText(SupervisorDePPActivity.this);
                                txtCajas.setWidth(100);
                                txtCajas.setBackgroundResource(R.drawable.cell_shape);
                                txtCajas.setText(_cajasPorEmpacadores.get(_empacador).CajasPorEmpacador);

                                _llCajasPorEmpacador.addView(txtEmpacador);
                                _llCajasPorEmpacador.addView(txtCajas);

                                _trCajasPorEmpacador.addView(_llCajasPorEmpacador);
                                ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePPEmpacador)).addView(_trCajasPorEmpacador);
                            }
                        }
                    } else {
                        ((LinearLayout)((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0)
                                .setBackgroundResource(R.drawable.boton_selecionador_en_tabla);
                        ((Button) ((LinearLayout)((TableRow)_tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0))
                                .setText("->");
                    }

                    _lblInfo.setText("Listo");
                    _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));
                }
            }
        });
        EditText txtMaquina = new EditText(SupervisorDePPActivity.this);
        txtMaquina.setWidth(100);
        txtMaquina.setBackgroundResource(R.drawable.cell_shape_gray);
        txtMaquina.setText(pCodigoDeMaquina);
        txtMaquina.setFocusable(false);
        EditText txtProducto = new EditText(SupervisorDePPActivity.this);
        txtProducto.setWidth(100);
        txtProducto.setBackgroundResource(R.drawable.cell_shape_gray);
        txtProducto.setText(pCodigoDeProducto);
        txtProducto.setFocusable(false);
        EditText txtTotalCajas = new EditText(SupervisorDePPActivity.this);
        txtTotalCajas.setWidth(100);
        txtTotalCajas.setBackgroundResource(R.drawable.cell_shape_gray);
        txtTotalCajas.setText(pTotalDeCajas);
        txtTotalCajas.setFocusable(false);

        _ll.addView(btn);
        _ll.addView(txtMaquina);
        _ll.addView(txtProducto);
        _ll.addView(txtTotalCajas);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblSupervisorResumenDeCajasDePP)).addView(
                _tr);
    }

    private void AgregarLineaDeParada(
            String pCodigoDeMaquina, String pCausa, String pHoraDeParada, String pTiempoDeParada, String pObservacion
    ) {
        TableRow _trParadas = new TableRow(this);
        LinearLayout _llParadas = new LinearLayout(this);

        EditText txtMaquinaParada = new EditText(this);
        txtMaquinaParada.setWidth(90);
        txtMaquinaParada.setBackgroundResource(R.drawable.cell_shape_gray);
        txtMaquinaParada.setFocusable(false);
        txtMaquinaParada.setText(pCodigoDeMaquina);
        EditText txtCausaParada = new EditText(this);
        txtCausaParada.setWidth(310);
        txtCausaParada.setBackgroundResource(R.drawable.cell_shape_gray);
        txtCausaParada.setFocusable(false);
        txtCausaParada.setText(pCausa);
        final EditText txtHoraDeParada = new EditText(this);
        txtHoraDeParada.setWidth(100);
        txtHoraDeParada.setBackgroundResource(R.drawable.cell_shape_gray);
        txtHoraDeParada.setText(pHoraDeParada);
        txtHoraDeParada.setFocusable(false);
        txtHoraDeParada.setText(pHoraDeParada.substring(0, 5));
        EditText txtTiempoDeParada = new EditText(this);
        txtTiempoDeParada.setWidth(100);
        txtTiempoDeParada.setBackgroundResource(R.drawable.cell_shape);
        txtTiempoDeParada.setText(pTiempoDeParada);
        /*EditText txtObservacion = new EditText(SupervisorDePPActivity.this);
        txtObservacion.setWidth(300);
        txtObservacion.setBackgroundResource(R.drawable.cell_shape);
        txtObservacion.setText(pObservacion);*/

        _llParadas.addView(txtMaquinaParada);
        _llParadas.addView(txtCausaParada);
        _llParadas.addView(txtHoraDeParada);
        _llParadas.addView(txtTiempoDeParada);
        //_llParadas.addView(txtObservacion);

        _trParadas.addView(_llParadas);
        ((TableLayout) findViewById(R.id.tblSupervisorParadasDePP)).addView(
                _trParadas);
    }

    private void AgregarLineaDeResumanDeParada(
            String pCodigoDeMaquina, String pTiempoDeParada
    ) {
        TableRow _trParadas = new TableRow(this);
        LinearLayout _llParadas = new LinearLayout(this);

        EditText txtMaquinaParada = new EditText(this);
        txtMaquinaParada.setWidth(90);
        txtMaquinaParada.setBackgroundResource(R.drawable.cell_shape_gray);
        txtMaquinaParada.setFocusable(false);
        txtMaquinaParada.setText(pCodigoDeMaquina);
        EditText txtTiempoDeParada = new EditText(this);
        txtTiempoDeParada.setWidth(100);
        txtTiempoDeParada.setBackgroundResource(R.drawable.cell_shape);
        txtTiempoDeParada.setText(pTiempoDeParada);

        _llParadas.addView(txtMaquinaParada);
        _llParadas.addView(txtTiempoDeParada);

        _trParadas.addView(_llParadas);
        ((TableLayout) findViewById(R.id.tblSupervisorResumenDeParadasDePP)).addView(
                _trParadas);
    }

    private void AgregarLineaDeAusencia (
            String pNombreDeEmpleado, String pTipoDeAusencia
    ) {
        TableRow _trAusencias = new TableRow(this);
        LinearLayout _llAusencias = new LinearLayout(this);

        Spinner drpEmpleadoAusencia = new Spinner(this);
        drpEmpleadoAusencia.setMinimumWidth(160);
        drpEmpleadoAusencia.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _empleados = new ArrayList<>();
        for (int _empleado = 0; _empleado < ((Spinner) findViewById(R.id.drpEmpleadosDeSupervisorDePP)).getCount(); _empleado++) {
            _empleados.add(((Spinner) findViewById(R.id.drpEmpleadosDeSupervisorDePP)).getItemAtPosition(_empleado).toString());
        }
        ArrayAdapter<String> dataAdapter1 = new ArrayAdapter<>(this,
                android.R.layout.simple_spinner_item, _empleados);
        dataAdapter1.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpEmpleadoAusencia.setAdapter(dataAdapter1);
        int _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpEmpleadoAusencia.getCount(); _item++) {
            if (drpEmpleadoAusencia.getItemAtPosition(_item).toString().compareTo(pNombreDeEmpleado) == 0) {
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpEmpleadoAusencia.setSelection(_indiceParaSeleccionar);
        Spinner drpTipoDeAusencia = new Spinner(this);
        drpTipoDeAusencia.setMinimumWidth(300);
        drpTipoDeAusencia.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _tiposDeAusencia = new ArrayList<>();
        for (int _tipoDeAusencia = 0; _tipoDeAusencia < ((Spinner) findViewById(R.id.drpTiposDeAusenciaDeSupervisorDePP)).getCount(); _tipoDeAusencia++) {
            _tiposDeAusencia.add(((Spinner) findViewById(R.id.drpTiposDeAusenciaDeSupervisorDePP)).getItemAtPosition(_tipoDeAusencia).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<>(this,
                android.R.layout.simple_spinner_item, _tiposDeAusencia);
        dataAdapter2.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpTipoDeAusencia.setAdapter(dataAdapter2);
        _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpTipoDeAusencia.getCount(); _item++) {
            if (drpTipoDeAusencia.getItemAtPosition(_item).toString().compareTo(pTipoDeAusencia) == 0) {
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpTipoDeAusencia.setSelection(_indiceParaSeleccionar);
        TextView txtEmpleadoAnterio = new TextView(this);
        txtEmpleadoAnterio.setText(pNombreDeEmpleado);
        txtEmpleadoAnterio.setVisibility(View.INVISIBLE);
        TextView txtTipoDeAusencia = new TextView(this);
        txtTipoDeAusencia.setText(pTipoDeAusencia);
        txtTipoDeAusencia.setVisibility(View.INVISIBLE);


        drpEmpleadoAusencia.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                TableRow _tr = (TableRow) parent.getParent().getParent();
                String _empleadoNuevo = ((TextView) ((Spinner) ((LinearLayout) _tr.getChildAt(0)).getChildAt(0)).getSelectedView()).getText().toString();
                String _tipoAusenciaNueva = ((TextView) ((Spinner) ((LinearLayout) _tr.getChildAt(0)).getChildAt(1)).getSelectedView()).getText().toString();
                String _empleadoAnterior = ((TextView) ((LinearLayout) _tr.getChildAt(0)).getChildAt(2)).getText().toString();
                String _tipoAsuenciaAnterior = ((TextView) ((LinearLayout) _tr.getChildAt(0)).getChildAt(3)).getText().toString();
                if(!_empleadoAnterior.equals(_empleadoNuevo) || !_tipoAsuenciaAnterior.equals(_tipoAusenciaNueva))
                    ActualizarBaseDeDatosConAusenciaDeSupervisorDePP(_tr);
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });
        drpTipoDeAusencia.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                TableRow _tr = (TableRow) parent.getParent().getParent();
                String _empleadoNuevo = ((TextView) ((Spinner) ((LinearLayout) _tr.getChildAt(0)).getChildAt(0)).getSelectedView()).getText().toString();
                String _tipoAusenciaNueva = ((TextView) ((Spinner) ((LinearLayout) _tr.getChildAt(0)).getChildAt(1)).getSelectedView()).getText().toString();
                String _empleadoAnterior = ((TextView) ((LinearLayout) _tr.getChildAt(0)).getChildAt(2)).getText().toString();
                String _tipoAsuenciaAnterior = ((TextView) ((LinearLayout) _tr.getChildAt(0)).getChildAt(3)).getText().toString();
                if(!_empleadoAnterior.equals(_empleadoNuevo) || !_tipoAsuenciaAnterior.equals(_tipoAusenciaNueva))
                    ActualizarBaseDeDatosConAusenciaDeSupervisorDePP(_tr);
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });

        _llAusencias.addView(drpEmpleadoAusencia);
        _llAusencias.addView(drpTipoDeAusencia);
        _llAusencias.addView(txtEmpleadoAnterio);
        _llAusencias.addView(txtTipoDeAusencia);

        _trAusencias.addView(_llAusencias);
        ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePP)).addView(
                _trAusencias);
        /*((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePP)).addView(
                _trAusencias,
                ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePP)).getChildCount() - 1);*/
    }

    private void AgregarLineaDeBobina(
            String pNumero, String pCodigoDeProducto, String pHoraInicio, String pHoraFin,
            String pEspesor1, String pEspesor2, String pEspesor3, String pEspesor4,
            String pAnchoDeLamina, String pVelocidadPromedio, String pDiametro,
            String pTiempoDeFabricacion, String pPNC
    ) {
        TableRow _tr = new TableRow(this);
        LinearLayout _ll = new LinearLayout(this);

        EditText txtNumero = new EditText(this);
        txtNumero.setWidth(50);
        txtNumero.setBackgroundResource(R.drawable.cell_shape);
        txtNumero.setInputType(InputType.TYPE_CLASS_NUMBER);
        txtNumero.setText(pNumero);
        txtNumero.setFocusable(false);
        EditText txtProducto = new EditText(this);
        txtProducto.setWidth(120);
        txtProducto.setBackgroundResource(R.drawable.cell_shape);
        txtProducto.setInputType(InputType.TYPE_CLASS_NUMBER);
        txtProducto.setText(pCodigoDeProducto);
        txtProducto.setFocusable(false);
        EditText txtHoraInicio = new EditText(this);
        txtHoraInicio.setWidth(77);
        txtHoraInicio.setBackgroundResource(R.drawable.cell_shape);
        txtHoraInicio.setFocusable(false);
        txtHoraInicio.setText(pHoraInicio);
        EditText txtHoraFin = new EditText(this);
        txtHoraFin.setWidth(77);
        txtHoraFin.setBackgroundResource(R.drawable.cell_shape);
        txtHoraFin.setFocusable(false);
        txtHoraFin.setText(pHoraFin);
        EditText txtEspesor1 = new EditText(this);
        txtEspesor1.setWidth(77);
        txtEspesor1.setBackgroundResource(R.drawable.cell_shape);
        txtEspesor1.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesor1.setText(pEspesor1);
        txtEspesor1.setFocusable(false);
        EditText txtEspesor2 = new EditText(this);
        txtEspesor2.setWidth(77);
        txtEspesor2.setBackgroundResource(R.drawable.cell_shape);
        txtEspesor2.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesor2.setText(pEspesor2);
        txtEspesor2.setFocusable(false);
        EditText txtEspesor3 = new EditText(this);
        txtEspesor3.setWidth(77);
        txtEspesor3.setBackgroundResource(R.drawable.cell_shape);
        txtEspesor3.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesor3.setText(pEspesor3);
        txtEspesor3.setFocusable(false);
        EditText txtEspesor4 = new EditText(this);
        txtEspesor4.setWidth(77);
        txtEspesor4.setBackgroundResource(R.drawable.cell_shape);
        txtEspesor4.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesor4.setText(pEspesor4);
        txtEspesor4.setFocusable(false);
        EditText txtEspesorPromedio = new EditText(this);
        txtEspesorPromedio.setWidth(77);
        txtEspesorPromedio.setBackgroundResource(R.drawable.cell_shape);
        txtEspesorPromedio.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorPromedio.setFocusable(false);
        EditText txtAnchoDeLamina = new EditText(this);
        txtAnchoDeLamina.setWidth(77);
        txtAnchoDeLamina.setBackgroundResource(R.drawable.cell_shape);
        txtAnchoDeLamina.setKeyListener(new DigitsKeyListener(false, true));
        txtAnchoDeLamina.setText(pAnchoDeLamina);
        txtAnchoDeLamina.setFocusable(false);
        EditText txtVelocidadPromedio = new EditText(this);
        txtVelocidadPromedio.setWidth(77);
        txtVelocidadPromedio.setBackgroundResource(R.drawable.cell_shape);
        txtVelocidadPromedio.setKeyListener(new DigitsKeyListener(false, true));
        txtVelocidadPromedio.setText(pVelocidadPromedio);
        txtVelocidadPromedio.setFocusable(false);
        EditText txtDiametro = new EditText(this);
        txtDiametro.setWidth(77);
        txtDiametro.setBackgroundResource(R.drawable.cell_shape);
        txtDiametro.setKeyListener(new DigitsKeyListener(false, true));
        txtDiametro.setText(pDiametro);
        txtDiametro.setFocusable(false);
        EditText txtTiempoDeFabricacion = new EditText(this);
        txtTiempoDeFabricacion.setWidth(77);
        txtTiempoDeFabricacion.setBackgroundResource(R.drawable.cell_shape);
        txtTiempoDeFabricacion.setKeyListener(new DigitsKeyListener(false, true));
        txtTiempoDeFabricacion.setText(pTiempoDeFabricacion);
        txtTiempoDeFabricacion.setFocusable(false);
        CheckBox chkPNC = new CheckBox(this);
        chkPNC.setChecked(pPNC.equals("true"));

        _ll.addView(txtNumero);
        _ll.addView(txtProducto);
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
        if(pPNC.equals("true")) _ll.addView(chkPNC);

        _tr.addView(_ll);

        ((TableLayout) findViewById(R.id.tblBobinasDeSupervisorDePP)).addView(
                _tr);

    }

    private void AgregarLineaDeInventarioDeBobinaDePP(
            String pCodigoDeProducto, String pCantidad, String pPesoTotal
    ) {
        TableRow _tr = new TableRow(this);
        //LinearLayout _ll = new LinearLayout(this);

        Button btnSeleccionarProducto = new Button(this);
        btnSeleccionarProducto.setText("->");
        btnSeleccionarProducto.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String _fecha = ((EditText) findViewById(R.id.txtFechaSupervisorDePP)).getText().toString();
                LinearLayout _ll = (LinearLayout) v.getParent();

                ObtenerInventarioDeBobinasPorProductoDeSupervisorDePP _bobinas = new ObtenerInventarioDeBobinasPorProductoDeSupervisorDePP();
                try {
                    _bobinas.execute(_fecha, ((EditText)_ll.getChildAt(1)).getText().toString());
                } catch (Exception ex) {
                    MostrarMensajeDeError(ex.getMessage(), true);
                }
            }
        });
        EditText txtCodigoDeProducto = new EditText(this);
        txtCodigoDeProducto.setWidth(100);
        txtCodigoDeProducto.setBackgroundResource(R.drawable.cell_shape);
        txtCodigoDeProducto.setInputType(InputType.TYPE_CLASS_NUMBER);
        txtCodigoDeProducto.setText(pCodigoDeProducto);
        txtCodigoDeProducto.setFocusable(false);
        txtCodigoDeProducto.setHeight(42);
        EditText txtCantidad = new EditText(this);
        txtCantidad.setWidth(120);
        txtCantidad.setBackgroundResource(R.drawable.cell_shape);
        txtCantidad.setInputType(InputType.TYPE_CLASS_NUMBER);
        txtCantidad.setText(pCantidad);
        txtCantidad.setFocusable(false);
        txtCantidad.setHeight(42);
        EditText txtPesoTotal = new EditText(this);
        txtPesoTotal.setWidth(100);
        txtPesoTotal.setBackgroundResource(R.drawable.cell_shape);
        txtPesoTotal.setFocusable(false);
        txtPesoTotal.setText(pPesoTotal);
        txtPesoTotal.setHeight(42);

        _tr.addView(btnSeleccionarProducto);
        _tr.addView(txtCodigoDeProducto);
        _tr.addView(txtCantidad);
        _tr.addView(txtPesoTotal);

        ((TableLayout) findViewById(R.id.tblSupervisorInventarioDeBobinasDePP)).addView(
                _tr);
    }

    private void AgregarLineaEnDetalleDeBobina(
            String pNumeroDeBobina, String pFechaDeBobina, String pPeso
    ) {
        TableRow _tr = new TableRow(this);
        //LinearLayout _ll = new LinearLayout(this);

        EditText txtNumeroDebobina = new EditText(this);
        txtNumeroDebobina.setWidth(100);
        txtNumeroDebobina.setBackgroundResource(R.drawable.cell_shape);
        txtNumeroDebobina.setInputType(InputType.TYPE_CLASS_NUMBER);
        txtNumeroDebobina.setText(pNumeroDeBobina);
        txtNumeroDebobina.setFocusable(false);
        EditText txtFechaDeBobina = new EditText(this);
        txtFechaDeBobina.setWidth(100);
        txtFechaDeBobina.setBackgroundResource(R.drawable.cell_shape);
        txtFechaDeBobina.setInputType(InputType.TYPE_CLASS_NUMBER);
        txtFechaDeBobina.setText(pFechaDeBobina);
        txtFechaDeBobina.setFocusable(false);
        EditText txtPeso = new EditText(this);
        txtPeso.setWidth(100);
        txtPeso.setBackgroundResource(R.drawable.cell_shape);
        txtPeso.setFocusable(false);
        txtPeso.setText(pPeso);

        _tr.addView(txtNumeroDebobina);
        _tr.addView(txtFechaDeBobina);
        _tr.addView(txtPeso);

        ((TableLayout) findViewById(R.id.tblSupervisorDetalleDeInventarioDeBobinasDePP)).addView(
                _tr);
    }

    private void AgregarLineaDeDesperdicio(
            String pNumero, String pPeso, final String pId
    ) {
        TableRow _tr = new TableRow(this);
        LinearLayout _ll = new LinearLayout(this);

        /*EditText txtNumero = new EditText(this);
        txtNumero.setWidth(60);
        txtNumero.setBackgroundResource(R.drawable.cell_shape);
        txtNumero.setText(pNumero);
        txtNumero.setKeyListener(new DigitsKeyListener(false, true));
        txtNumero.setTextSize(20);*/
        EditText txtPeso = new EditText(this);
        txtPeso.setWidth(100);
        txtPeso.setBackgroundResource(R.drawable.cell_shape);
        txtPeso.setText(pPeso);
        txtPeso.setPadding(10, 0, 0, 0);
        txtPeso.setTextSize(20);
        txtPeso.setSingleLine(true);
        /*ImageButton btnEliminarDesperdicioDeLaminacionDePP = new ImageButton(this);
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
        });*/

        //// agrega los manejadores para actualizar la base de datos
        /*txtNumero.setOnKeyListener(new View.OnKeyListener() {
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
        });*/

        //_ll.addView(txtNumero);
        _ll.addView(txtPeso);

        _tr.addView(_ll);

        ((TableLayout) findViewById(R.id.tblDesperdicioDeSupervisorDePP)).addView(
                _tr, ((TableLayout) findViewById(R.id.tblDesperdicioDeSupervisorDePP)).getChildCount());
    }

    private void ValidarDatos() {
        //// envia la orden para validar datos del turno
        ActualizarBaseDeDatosConValidarDatosDeSupervisorDePP();
    }
    
    private void MostrarMensajeDeError(String pExcepcion, boolean pInforError) {
        _lblInfo.setText(pExcepcion);
        if (pInforError) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
        } else {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaError));

        }
    }

    private void ActualizarBaseDeDatosConValidarDatosDeSupervisorDePP() {
        String _exp = "";
        _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
        _lblInfo.setText(R.string.actualizando_puntos_sunpensivos);
        ValidarDatosDeSupervisorDePP _validar = new ValidarDatosDeSupervisorDePP();
        try {
            _validar.execute(
                    ((EditText) findViewById(R.id.txtFechaSupervisorDePP)).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpTurnosSupervisorDePP)).getSelectedView()).getText().toString(),
                    "supervisorPP"
            );
        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), true);
        }
    }
    
    private void ActualizarBaseDeDatosConAusenciaDeSupervisorDePP(TableRow pTr) {
        if (((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItemPosition() > 0 &&
            ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItemPosition() > 0
                ) {
            //String _exp = "";
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText(R.string.actualizando_puntos_sunpensivos);
            ActualizarAusenciaDeSupervisorDePP _ausencia = new ActualizarAusenciaDeSupervisorDePP();
            try {
                _ausencia.execute(
                        ((EditText) findViewById(R.id.txtFechaSupervisorDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosSupervisorDePP)).getSelectedView()).getText().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItem().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItem().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    class ValidarDatosDeSupervisorDePP extends AsyncTask<String, Void, String> {
        private String SOAP_ACTION = "";
        private String OPERATION_NAME = "";
        private String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        private String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        //String[] response = new String[50];
        String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        private String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Produccion/ValidarDatosDeSupervisorDePP";
            OPERATION_NAME = "ValidarDatosDeSupervisorDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Produccion.svc";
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
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[1]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
                response = x.toString();
            } catch (Exception exp) {
                response = exp.getMessage();
            }
            return response;
        }

        @Override
        protected void onPostExecute(final String result) {
            if (Excepcion != "") {

            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        if(response.compareTo("false") == 0) {
                            _lblInfo.setText("Error al validar los datos. Revise toda la información y vualva a interntar.");
                            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaError));
                        }
                        else {
                            _lblInfo.setText("Turno validado con éxito.");
                            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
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
            if (!Excepcion.equals("")) {
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(SupervisorDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpTurnos = (Spinner) findViewById(R.id.drpTurnosSupervisorDePP);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpTurnos.setAdapter(dataAdapter);

                        Calendar _cal = Calendar.getInstance();
                        int _turno = _cal.get(Calendar.HOUR_OF_DAY) <= 14 ? 1 :
                                (_cal.get(Calendar.HOUR_OF_DAY) >= 15 && _cal.get(Calendar.HOUR_OF_DAY) <= 22 ? 2 : 3);
                        ((Spinner) findViewById(R.id.drpTurnosSupervisorDePP)).setSelection(_turno);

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
            if (!Excepcion.equals("")) {
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(SupervisorDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpMaquinas = (Spinner) findViewById(R.id.drpMaquinasDeSupervisorDePP);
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
            if (!Excepcion.equals("")) {
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
                    CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<>();
                        _lista.add("...");
                        _listaDeProductos.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                            _listaDeProductos.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(SupervisorDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpProductos = (Spinner) findViewById(R.id.drpProductosDeSupervisorDePP);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpProductos.setAdapter(dataAdapter);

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
        String[] response = new String[200];
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Trabajador/ObtenerEmpacadoresActivosPorFecha";
            OPERATION_NAME = "ObtenerEmpacadoresActivosPorFecha";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/RRHH/Trabajador.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(((EditText) findViewById(R.id.txtFechaSupervisorDePP)).getText().toString());

            request.addProperty(_parametroFecha);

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
            if (!Excepcion.equals("")) {
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(SupervisorDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpEmpacadores = (Spinner) findViewById(R.id.drpEmpleadosDeSupervisorDePP);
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

    class ObtenerTiposDeAusencias extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Produccion/ObtenerTiposDeAusencias";
            OPERATION_NAME = "ObtenerTiposDeAusencias";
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
            if (!Excepcion.equals("")) {
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
                    CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("CodigoTipoDeAusencia=") + 21);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(SupervisorDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpTiposDeAusencias = (Spinner) findViewById(R.id.drpTiposDeAusenciaDeSupervisorDePP);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpTiposDeAusencias.setAdapter(dataAdapter);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerBobinasDeSupervisorDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerBobinasDeSupervisorDePP";
            OPERATION_NAME = "ObtenerBobinasDeSupervisorDePP";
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

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);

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
            if (!Excepcion.equals("")) {
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
                    CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasDeSupervisorDePP)).getChildAt(0);
                        /*TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePP)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblBobinasLaminacionDePP)).getChildCount() - 1
                        );*/
                        ((TableLayout) findViewById(R.id.tblBobinasDeSupervisorDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblBobinasDeSupervisorDePP)).addView(_trHeader);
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
                            String _pnc =  result[i].substring(result[i].indexOf("PNC=") + 20)
                                    .substring(0, result[i].substring(result[i].indexOf("PNC=") + 20).indexOf(";"));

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
                                    _pnc);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerCajasPorEmpacadoreSupervisorDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/ObtenerCajasProducidasDeSupervisorDePP";
            OPERATION_NAME = "ObtenerCajasProducidasDeSupervisorDePP";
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

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);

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
                    CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _cajasPorEmpacadores = new ArrayList<>();

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorResumenDeCajasDePP)).getChildAt(0);
                            ((TableLayout) findViewById(R.id.tblSupervisorResumenDeCajasDePP)).removeAllViews();
                            ((TableLayout) findViewById(R.id.tblSupervisorResumenDeCajasDePP)).addView(_trHeader);

                            String _codigoDeMaquina = result[i].substring(result[i].indexOf("CodigoDeMaquina=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeMaquina=") + 16).indexOf(";"));
                            String _codigoDeProducto = result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                            String _nombreDeEmpacador = !result[i].substring(result[i].indexOf("NombreDeEmpacador=") + 18).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("NombreDeEmpacador=") + 18)
                                            .substring(0, result[i].substring(result[i].indexOf("NombreDeEmpacador=") + 18).indexOf(";")) : "";
                            String _cajasPorEmpacador = !result[i].substring(result[i].indexOf("CajasProducidas=") + 16).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("CajasProducidas=") + 16)
                                            .substring(0, result[i].substring(result[i].indexOf("CajasProducidas=") + 16).indexOf(";")) : "";
                            String _totalPorMaquina = result[i].substring(result[i].indexOf("TotalPorMaquina=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("TotalPorMaquina=") + 16).indexOf(";"));

                            DTOCajasporEmpacador _dtoCajasPorEmpacador = new DTOCajasporEmpacador();
                            _dtoCajasPorEmpacador.CodigoDeMaquina = _codigoDeMaquina;
                            _dtoCajasPorEmpacador.CodigoDeProducto = _codigoDeProducto;
                            _dtoCajasPorEmpacador.NombreDeEmpacador = _nombreDeEmpacador;
                            _dtoCajasPorEmpacador.CajasPorEmpacador = _cajasPorEmpacador;
                            _dtoCajasPorEmpacador.TotalPorMaquina = _totalPorMaquina;

                            _cajasPorEmpacadores.add(_dtoCajasPorEmpacador);
                        }

                        List<String> _maquinas = new ArrayList<>();
                        for (int _maquina = 0; _maquina < _cajasPorEmpacadores.size(); _maquina++) {
                            if(_maquinas.lastIndexOf(_cajasPorEmpacadores.get(_maquina).CodigoDeMaquina) < 0) {
                                _maquinas.add(_cajasPorEmpacadores.get(_maquina).CodigoDeMaquina);
                            }
                        }
                        List<String> _productos = new ArrayList<>();
                        for (int _producto = 0; _producto < _cajasPorEmpacadores.size(); _producto++) {
                            if(_productos.lastIndexOf(_cajasPorEmpacadores.get(_producto).CodigoDeProducto) < 0) {
                                _productos.add(_cajasPorEmpacadores.get(_producto).CodigoDeProducto);
                            }
                        }

                        List<DTOCajasporEmpacador> _cajasPorMaquinaPorProducto = new ArrayList<>();
                        for (int i = 0; i < _cajasPorEmpacadores.size(); i++) {
                            if(_cajasPorMaquinaPorProducto.size() == 0) {
                                DTOCajasporEmpacador _registro = new DTOCajasporEmpacador();
                                _registro.CodigoDeMaquina = _cajasPorEmpacadores.get(i).CodigoDeMaquina;
                                _registro.CodigoDeProducto = _cajasPorEmpacadores.get(i).CodigoDeProducto;
                                _registro.TotalPorMaquina = _cajasPorEmpacadores.get(i).TotalPorMaquina;
                                _cajasPorMaquinaPorProducto.add(_registro);
                            }
                            else {
                                boolean _existe = false;
                                for (int j = 0; j < _cajasPorMaquinaPorProducto.size(); j++) {
                                    if(_cajasPorMaquinaPorProducto.get(j).CodigoDeMaquina.compareTo(_cajasPorEmpacadores.get(i).CodigoDeMaquina) == 0 &&
                                            _cajasPorMaquinaPorProducto.get(j).CodigoDeProducto.compareTo(_cajasPorEmpacadores.get(i).CodigoDeProducto) == 0)
                                        _existe = true;
                                }

                                if(!_existe) {
                                    DTOCajasporEmpacador _registro = new DTOCajasporEmpacador();
                                    _registro.CodigoDeMaquina = _cajasPorEmpacadores.get(i).CodigoDeMaquina;
                                    _registro.CodigoDeProducto = _cajasPorEmpacadores.get(i).CodigoDeProducto;
                                    _registro.TotalPorMaquina = _cajasPorEmpacadores.get(i).TotalPorMaquina;
                                    _cajasPorMaquinaPorProducto.add(_registro);
                                }
                            }

                        }

                        for (int i = 0; i < _cajasPorMaquinaPorProducto.size(); i++) {
                            AgregarLineaDeCajasPorEmpacador(
                                    _cajasPorMaquinaPorProducto.get(i).CodigoDeMaquina,
                                    _cajasPorMaquinaPorProducto.get(i).CodigoDeProducto,
                                    String.valueOf(_cajasPorMaquinaPorProducto.get(i).TotalPorMaquina)
                            );
                        }

                        /*for (int _maquina = 0; _maquina < _maquinas.size(); _maquina++) {
                            for (int _producto = 0; _producto < _productos.size(); _producto++) {
                                int _totalCajas = 0;
                                for (int _cajas = 0; _cajas < _cajasPorEmpacadores.size(); _cajas++) {
                                    if (_cajasPorEmpacadores.get(_cajas).CodigoDeMaquina.equals(_maquinas.get(_maquina)) &&
                                            _cajasPorEmpacadores.get(_cajas).CodigoDeProducto.equals(_productos.get(_producto))) {
                                        _totalCajas += Integer.parseInt(_cajasPorEmpacadores.get(_cajas).CajasPorEmpacador);
                                    }
                                }
                                AgregarLineaDeCajasPorEmpacador(
                                        _maquinas.get(_maquina),
                                        _productos.get(_producto),
                                        String.valueOf(_cajasPorEmpacadores.get(0).TotalPorMaquina)
                                );
                            }
                        }*/

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerParadasDeMaquinaDeSupervisorDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerParadasDeMaquinaDeSupervisorDePP";
            OPERATION_NAME = "ObtenerParadasDeMaquinaDeSupervisorDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Termoformado.svc";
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

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);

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
                    CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorParadasDePP)).getChildAt(0);
                        ((TableLayout) findViewById(R.id.tblSupervisorParadasDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblSupervisorParadasDePP)).addView(_trHeader);

                        TableRow _trHeaderResumen = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorResumenDeParadasDePP)).getChildAt(0);
                        ((TableLayout) findViewById(R.id.tblSupervisorResumenDeParadasDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblSupervisorResumenDeParadasDePP)).addView(_trHeaderResumen);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _codigoDeMaquina = result[i].substring(result[i].indexOf("CodigoDeMaquina=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeMaquina=") + 16).indexOf(";"));
                            String _horaDeParada = result[i].substring(result[i].indexOf("HoraDeParada=") + 13)
                                    .substring(0, result[i].substring(result[i].indexOf("HoraDeParada=") + 13).indexOf(";"));
                            String _tiempoDeParada = result[i].substring(result[i].indexOf("TiempoDeParada=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("TiempoDeParada=") + 15).indexOf(";"));
                            String _causa = result[i].substring(result[i].indexOf("CausasDeParada=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("CausasDeParada=") + 15).indexOf(";"));
                            String _observacion = !result[i].substring(result[i].indexOf("Observacion=") + 12).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("Observacion=") + 12)
                                    .substring(0, result[i].substring(result[i].indexOf("Observacion=") + 12).indexOf(";")) : "";

                            AgregarLineaDeParada(
                                    _codigoDeMaquina,
                                    _causa,
                                    _horaDeParada,
                                    _tiempoDeParada,
                                    _observacion
                            );

                            boolean _existe = false;
                            int _registrosDeResumen = _resumenDeParadas.size();
                            for (int _parada = 0; _parada < _registrosDeResumen; _parada++){
                                if(_resumenDeParadas.get(_parada).Maquina.compareTo(_codigoDeMaquina) == 0){
                                    int _acumulado = _resumenDeParadas.get(_parada).TiempoTotalDeParada;
                                    _resumenDeParadas.get(_parada).TiempoTotalDeParada = _acumulado + Integer.valueOf(_tiempoDeParada);
                                    _existe = true;
                                    break;
                                }
                            }
                            if(!_existe) {
                                DTOResumenDeParada _parada = new DTOResumenDeParada();
                                _parada.Maquina = _codigoDeMaquina;
                                _parada.TiempoTotalDeParada = Integer.valueOf(_tiempoDeParada);
                                _resumenDeParadas.add(_parada);
                            }
                        }

                        for (int _item = 0; _item < _resumenDeParadas.size(); _item++) {
                            AgregarLineaDeResumanDeParada(_resumenDeParadas.get(_item).Maquina, String.valueOf(_resumenDeParadas.get(_item).TiempoTotalDeParada));
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerAusenciasDeSupervisorDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Produccion/ObtenerAusenciasDeSupervisorDePP";
            OPERATION_NAME = "ObtenerAusenciasDeSupervisorDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Produccion.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroIdPlanta = new PropertyInfo();
            _parametroIdPlanta.setName("pIdPlanta");
            _parametroIdPlanta.setValue("4");
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroIdPlanta);
            request.addProperty(_parametroCodigoDeTurno);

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
                    CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePP)).getChildAt(0);
                        //TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePP)).getChildAt(1);
                        ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePP)).addView(_trHeader);
                        //((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePP)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _nombreDeEmpleado = result[i].substring(result[i].indexOf("NombreDeEmpleado=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("NombreDeEmpleado=") + 17).indexOf(";"));
                            String _tipoDeAusencia = result[i].substring(result[i].indexOf("TipoDeAusencia=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("TipoDeAusencia=") + 15).indexOf(";"));

                            AgregarLineaDeAusencia(_nombreDeEmpleado, _tipoDeAusencia);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerDesperdicioDeSupervisorDePP extends AsyncTask<String, Void, String[]> {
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
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblDesperdicioDeSupervisorDePP)).getChildAt(0);
                        /*TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblDesperdicioDeSupervisorDePP)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblDesperdicioDeSupervisorDePP)).getChildCount() - 1
                        );*/
                        ((TableLayout) findViewById(R.id.tblDesperdicioDeSupervisorDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblDesperdicioDeSupervisorDePP)).addView(_trHeader);
                        //((TableLayout) findViewById(R.id.tblDesperdicioDeSupervisorDePP)).addView(_trFooter);

                        float _totalPedoDeDesperdicio = 0;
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

                            _totalPedoDeDesperdicio += Float.parseFloat(_peso);
                        }

                        ((EditText) findViewById(R.id.txtTotalPesoDeDesperdicioDeSupervisorDePP)).setText(String.valueOf(_totalPedoDeDesperdicio));

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerInventarioDeBobinasDeSupervisorDePP extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[1000000];
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Bobinas/ObtenerInventarioDeBobinasDeSupervisorDePP";
            OPERATION_NAME = "ObtenerInventarioDeBobinasDeSupervisorDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Inventario/Bobinas.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);

            request.addProperty(_parametroFecha);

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
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorInventarioDeBobinasDePP)).getChildAt(0);
                        ((TableLayout) findViewById(R.id.tblSupervisorInventarioDeBobinasDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblSupervisorInventarioDeBobinasDePP)).addView(_trHeader);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _codigoDeProducto =  result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                            String _cantidad =  result[i].substring(result[i].indexOf("Cantidad=") + 9)
                                    .substring(0, result[i].substring(result[i].indexOf("Cantidad=") + 9).indexOf(";"));
                            String _pesoTotal =  result[i].substring(result[i].indexOf("PesoTotal=") + 10)
                                    .substring(0, result[i].substring(result[i].indexOf("PesoTotal=") + 10).indexOf(";"));

                            AgregarLineaDeInventarioDeBobinaDePP(
                                    _codigoDeProducto,
                                    _cantidad,
                                    _pesoTotal);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso(Excepcion);
                    }
                });
            }
        }
    }

    class ObtenerInventarioDeBobinasPorProductoDeSupervisorDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Bobinas/ObtenerInventarioDeBobinasPorProductoDeSupervisorDePP";
            OPERATION_NAME = "ObtenerInventarioDeBobinasPorProductoDeSupervisorDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Inventario/Bobinas.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroCodigoDeProducto = new PropertyInfo();
            _parametroCodigoDeProducto.setName("pCodigoDeProducto");
            _parametroCodigoDeProducto.setValue(params[1]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeProducto);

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
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorDetalleDeInventarioDeBobinasDePP)).getChildAt(0);
                        ((TableLayout) findViewById(R.id.tblSupervisorDetalleDeInventarioDeBobinasDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblSupervisorDetalleDeInventarioDeBobinasDePP)).addView(_trHeader);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _fechaDeBobina =  result[i].substring(result[i].indexOf("FechaDeBobina=") + 14)
                                    .substring(0, result[i].substring(result[i].indexOf("FechaDeBobina=") + 14).indexOf(";"));
                            String _numeroDeBobina =  result[i].substring(result[i].indexOf("NumeroDeBobina=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("NumeroDeBobina=") + 15).indexOf(";"));
                            String _peso =  result[i].substring(result[i].indexOf("Peso=") + 5)
                                    .substring(0, result[i].substring(result[i].indexOf("Peso=") + 5).indexOf(";"));

                            AgregarLineaDeInventarioDeBobinaPorProductoDePP(
                                    _fechaDeBobina,
                                    _numeroDeBobina,
                                    _peso);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso(Excepcion);
                    }
                });
            }
        }
    }

    private void AgregarLineaDeInventarioDeBobinaPorProductoDePP(String pFechaDeBobina, String pNumeroDeBobina, String pPeso){
        TableRow _tr = new TableRow(this);
        LinearLayout _ll = new LinearLayout(SupervisorDePPActivity.this);

        EditText txtFechaDeBobina = new EditText(SupervisorDePPActivity.this);
        txtFechaDeBobina.setWidth(220);
        txtFechaDeBobina.setBackgroundResource(R.drawable.cell_shape);
        txtFechaDeBobina.setFocusable(false);
        txtFechaDeBobina.setText(pFechaDeBobina);
        txtFechaDeBobina.setTextSize(20);
        EditText txtNumeroDeBobina = new EditText(SupervisorDePPActivity.this);
        txtNumeroDeBobina.setWidth(160);
        txtNumeroDeBobina.setBackgroundResource(R.drawable.cell_shape);
        txtNumeroDeBobina.setFocusable(false);
        txtNumeroDeBobina.setText(pNumeroDeBobina);
        txtNumeroDeBobina.setTextSize(20);
        EditText txtPeso = new EditText(SupervisorDePPActivity.this);
        txtPeso.setWidth(160);
        txtPeso.setBackgroundResource(R.drawable.cell_shape);
        txtPeso.setFocusable(false);
        txtPeso.setText(pPeso);
        txtPeso.setTextSize(20);

        _ll.addView(txtFechaDeBobina);
        _ll.addView(txtNumeroDeBobina);
        _ll.addView(txtPeso);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblSupervisorDetalleDeInventarioDeBobinasDePP)).addView(
                _tr);
    }

    class ActualizarAusenciaDeSupervisorDePP extends AsyncTask<String, Void, String> {
        private String SOAP_ACTION = "";
        private String OPERATION_NAME = "";
        private String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        private String SOAP_ADDRESS;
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
            SOAP_ACTION = "http://tempuri.org/Produccion/ActualizarAusenciaDeSupervisorDePP";
            OPERATION_NAME = "ActualizarAusenciaDeSupervisorDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Produccion.svc";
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
            PropertyInfo _parametroNombreDeEmpleado = new PropertyInfo();
            _parametroNombreDeEmpleado.setName("pNombreDeEmpleado");
            _parametroNombreDeEmpleado.setValue(params[2]);
            PropertyInfo _parametroTipoDeAusencia = new PropertyInfo();
            _parametroTipoDeAusencia.setName("pTipoDeAusencia");
            _parametroTipoDeAusencia.setValue(params[3]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[4]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroNombreDeEmpleado);
            request.addProperty(_parametroTipoDeAusencia);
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

    class DTOCajasporEmpacador {
        public String CodigoDeMaquina;
        public String CodigoDeProducto;
        public String NombreDeEmpacador;
        public String CajasPorEmpacador;
        public String TotalPorMaquina;
    }

    class DTOResumenDeBobinas {
        public String CodigoDeProducto;
        public int Cantidad;
        public float PesoTotal;
    }

    class DTODetalleDeBobinas {
        public String CodigoDeProducto;
        public int NumeroDeBobina;
        public String FechaDeBobina;
        public float Peso;
    }

    class DTOResumenDeParada {
        public String Maquina;
        public int TiempoTotalDeParada;
    }
}