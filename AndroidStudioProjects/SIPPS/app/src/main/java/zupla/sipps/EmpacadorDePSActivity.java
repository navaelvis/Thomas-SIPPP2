package zupla.sipps;

import android.app.Activity;
import android.app.DatePickerDialog;
import android.app.ProgressDialog;
import android.content.Context;
import android.content.res.ColorStateList;
import android.os.AsyncTask;
import android.os.Bundle;
import android.os.Handler;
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
import android.widget.Toast;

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


public class EmpacadorDePSActivity extends Activity {
    private DatePickerDialog _seleccionadorDeFecha;
    private SimpleDateFormat dateFormatter;
    private Handler mHandler = new Handler();
    private final String[] opciones = {
            "Cajas producidas",
            "Conteo de vasos por estuche"
    };
    TextView _lblInfo;
    ProgressDialog _ventanaDeProgreso;
    int _llamadasAServiciosWEB = 0;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_empacador_ps);
        _lblInfo = (TextView) findViewById(R.id.lblInfo);
        _ventanaDeProgreso = new ProgressDialog(this, R.style.TemaVentanaDeProgreso);
        dateFormatter = new SimpleDateFormat("dd/MM/yyyy", Locale.US);

        //// agrega el listener para que se muestre el datePicker
        ((EditText) findViewById(R.id.txtFechaEmpacadorDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                _seleccionadorDeFecha.show();
            }
        });
        Calendar newCalendar = Calendar.getInstance();

        _seleccionadorDeFecha = new DatePickerDialog(
                this,
                new DatePickerDialog.OnDateSetListener() {
                    public void onDateSet(DatePicker view, int year, int monthOfYear, int dayOfMonth) {
                        Calendar newDate = Calendar.getInstance();
                        newDate.set(year, monthOfYear, dayOfMonth);
                        ((EditText) findViewById(R.id.txtFechaEmpacadorDePS)).setText(dateFormatter.format(newDate.getTime()));
                    }
                },
                newCalendar.get(Calendar.YEAR),
                newCalendar.get(Calendar.MONTH),
                newCalendar.get(Calendar.DAY_OF_MONTH));

        EstablecerFechaTurnoPorDefecto();
        AgregarListenerEnBotonSalir();
        AgregarListenerEnBotonConsultar();
        AgregarListenerEnBotonAregarCajasProducidas();
        AgregarListenerEnBotonAregarConteoDeVasosPorEstuche();
        HacerInvisibleLosFrames();
        CargarLaListaDeOpcionesYSusAcciones();
        ObtenerListasDeTurnosMaquinasEmpacadoresYProductos();
    }

    private void EstablecerFechaTurnoPorDefecto() {
        Calendar _cal = Calendar.getInstance();
        if(_cal.get(Calendar.HOUR_OF_DAY) <= 6) {
            ((EditText) findViewById(R.id.txtFechaEmpacadorDePS)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1)) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        }
        else {
            ((EditText) findViewById(R.id.txtFechaEmpacadorDePS)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH)) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH))) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        }
    }

    private void AgregarListenerEnBotonSalir() {
        ((Button) findViewById(R.id.btnSalirDeEmpacadorDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                finish();
            }
        });
    }

    private void AgregarListenerEnBotonConsultar() {
        //LimpiarControles();

        ((Button) findViewById(R.id.btnConsultarEmpacadorDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String _exp = "";

                String _fecha = ((EditText) findViewById(R.id.txtFechaEmpacadorDePS)).getText().toString();
                String _turno = ((TextView) ((Spinner) findViewById(R.id.drpTurnosEmpacadorDePS)).getSelectedView()).getText().toString();
                String _maquina = ((TextView) ((Spinner) findViewById(R.id.drpMaquinasEmpacadorDePS)).getSelectedView()).getText().toString();

                _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                //// obtener datos del día, turno y laminadora especificado
                ObtenerCajasProducidasDeEmpacadorDePS _cajasProducidas = new ObtenerCajasProducidasDeEmpacadorDePS();
                ObtenerConteoDeVasosPorEstucheDeEmpacadorDePS _conteos = new ObtenerConteoDeVasosPorEstucheDeEmpacadorDePS();
                try {
                    _cajasProducidas.execute(new String[] {
                            _fecha,
                            _turno,
                            _maquina
                    });
                    _conteos.execute(new String[] {
                            _fecha,
                            _turno,
                            _maquina
                    });
                    if (_cajasProducidas.Excepcion != "" ||
                            _conteos.Excepcion != "") {
                        _exp = _cajasProducidas.Excepcion + "-||-" +
                                _conteos.Excepcion;
                        MostrarMensajeDeError(_exp, false);
                    } else {
                        _lblInfo.setText("Listo");
                        _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaStandBy));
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
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
        } else {
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaError));

        }
    }

    private void OcultarKeyboard(View pView) {
        InputMethodManager imm = (InputMethodManager) getSystemService(Context.INPUT_METHOD_SERVICE);
        imm.hideSoftInputFromWindow(((EditText) pView).getWindowToken(), 0);
    }

    private void AgregarListenerEnBotonAregarCajasProducidas() {
        ((Button) findViewById(R.id.btnAgregarCajasPorEmpacadorDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeCajasProducidas("", "", "", "");
            }
        });
    }

    private void AgregarLineaDeCajasProducidas(
            final String pId, String pCodigoDeEmpacador, String pCodigoDeProducto, String pCantidadDeCajas
    ) {
        TableRow _tr = new TableRow(EmpacadorDePSActivity.this);
        LinearLayout _ll = new LinearLayout(EmpacadorDePSActivity.this);

        Spinner drpEmpacadores = new Spinner(EmpacadorDePSActivity.this);
        drpEmpacadores.setMinimumWidth(300);
        drpEmpacadores.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _empacadores = new ArrayList<String>();
        for (int _empacador = 0; _empacador < ((Spinner) findViewById(R.id.drpEmpacadoresDePS)).getCount(); _empacador++) {
            _empacadores.add(((Spinner) findViewById(R.id.drpEmpacadoresDePS)).getItemAtPosition(_empacador).toString());
        }
        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(EmpacadorDePSActivity.this,
                android.R.layout.simple_spinner_item, _empacadores);
        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpEmpacadores.setAdapter(dataAdapter);
        int _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpEmpacadores.getCount(); _item++) {

            if (drpEmpacadores.getItemAtPosition(_item).toString().compareTo(pCodigoDeEmpacador) == 0) {
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpEmpacadores.setSelection(_indiceParaSeleccionar);
        Spinner drpProductos = new Spinner(EmpacadorDePSActivity.this);
        drpProductos.setMinimumWidth(300);
        drpProductos.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _productos = new ArrayList<String>();
        for (int _producto = 0; _producto < ((Spinner) findViewById(R.id.drpProductosDePS)).getCount(); _producto++) {
            _productos.add(((Spinner) findViewById(R.id.drpProductosDePS)).getItemAtPosition(_producto).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<String>(EmpacadorDePSActivity.this,
                android.R.layout.simple_spinner_item, _productos);
        dataAdapter2.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpProductos.setAdapter(dataAdapter2);
        int _indiceParaSeleccionarProducto = 0;
        for (int _item = 1; _item < drpProductos.getCount(); _item++) {

            if (drpProductos.getItemAtPosition(_item).toString().compareTo(pCodigoDeProducto) == 0) {
                _indiceParaSeleccionarProducto = _item;
                break;
            }
        }
        drpProductos.setSelection(_indiceParaSeleccionarProducto);
        EditText txtCantidadDeCajas = new EditText(EmpacadorDePSActivity.this);
        txtCantidadDeCajas.setWidth(100);
        txtCantidadDeCajas.setBackgroundResource(R.drawable.cell_shape);
        txtCantidadDeCajas.setKeyListener(new DigitsKeyListener(false, true));
        txtCantidadDeCajas.setText(pCantidadDeCajas);
        ImageButton btnEliminarCajasPorEmpacador = new ImageButton(EmpacadorDePSActivity.this);
        btnEliminarCajasPorEmpacador.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarCajasPorEmpacador.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarCajasPorEmpacador.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeCajasPorEmpacadorDeEmpacadorDePS(
                        pId
                );
            }
        });
        EditText txtId = new EditText(EmpacadorDePSActivity.this);
        txtId.setWidth(120);
        txtId.setBackgroundResource(R.drawable.cell_shape);
        txtId.setText(pId);
        txtId.setVisibility(View.INVISIBLE);

        txtCantidadDeCajas.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasProducidasDeEmpacadorDePS(_tr);
                    return true;
                }
                return false;
            }
        });

        _ll.addView(drpEmpacadores);
        _ll.addView(drpProductos);
        _ll.addView(txtCantidadDeCajas);
        _ll.addView(btnEliminarCajasPorEmpacador);
        _ll.addView(txtId);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePS)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePS)).getChildCount() - 1);
    }

    private void AgregarListenerEnBotonAregarConteoDeVasosPorEstuche() {
        ((Button) findViewById(R.id.btnAgregarVasosPorEstucheDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeConteoDeVasosPorEstuche("", "", "");
            }
        });
    }

    private void AgregarLineaDeConteoDeVasosPorEstuche(final String pId, String pCodigoDeProducto, String pVasosPorEstuche) {
        TableRow _tr = new TableRow(EmpacadorDePSActivity.this);
        LinearLayout _ll = new LinearLayout(EmpacadorDePSActivity.this);

        Spinner drpProductos = new Spinner(EmpacadorDePSActivity.this);
        drpProductos.setMinimumWidth(250);
        drpProductos.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _productos = new ArrayList<String>();
        for (int _producto = 0; _producto < ((Spinner) findViewById(R.id.drpProductosDePS)).getCount(); _producto++) {
            _productos.add(((Spinner) findViewById(R.id.drpProductosDePS)).getItemAtPosition(_producto).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<String>(EmpacadorDePSActivity.this,
                android.R.layout.simple_spinner_item, _productos);
        dataAdapter2.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpProductos.setAdapter(dataAdapter2);
        int _indiceParaSeleccionarProducto = 0;
        for (int _item = 1; _item < drpProductos.getCount(); _item++) {

            if (drpProductos.getItemAtPosition(_item).toString().compareTo(pCodigoDeProducto) == 0) {
                _indiceParaSeleccionarProducto = _item;
                break;
            }
        }
        drpProductos.setSelection(_indiceParaSeleccionarProducto);
        EditText txtVasosPorEstuche = new EditText(EmpacadorDePSActivity.this);
        txtVasosPorEstuche.setWidth(100);
        txtVasosPorEstuche.setBackgroundResource(R.drawable.cell_shape);
        txtVasosPorEstuche.setKeyListener(new DigitsKeyListener(false, true));
        txtVasosPorEstuche.setText(pVasosPorEstuche);
        ImageButton btnEliminarConteo = new ImageButton(EmpacadorDePSActivity.this);
        btnEliminarConteo.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarConteo.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarConteo.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeConteoDeVasosPorEstucheDeEmpacadorDePS(
                        pId
                );
            }
        });
        EditText txtId = new EditText(EmpacadorDePSActivity.this);
        txtId.setWidth(70);
        txtId.setBackgroundResource(R.drawable.cell_shape);
        txtId.setText(pId);
        txtId.setVisibility(View.INVISIBLE);

        txtVasosPorEstuche.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConConteoDeCajasPorEstucheDeEmpacadorDePS(_tr);
                    return true;
                }
                return false;
            }
        });

        _ll.addView(drpProductos);
        _ll.addView(txtVasosPorEstuche);
        _ll.addView(btnEliminarConteo);
        _ll.addView(txtId);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePS)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePS)).getChildCount() - 1);
    }

    private void CargarLaListaDeOpcionesYSusAcciones() {
        final ListView lstOpciones = (ListView) findViewById(R.id.lstOpcionesDeEmpacadorDePS);

        lstOpciones.setAdapter(new ArrayAdapter<String>(this, R.layout.item_de_lista_de_opciones, android.R.id.text1, opciones));
        lstOpciones.setOnItemClickListener(new AdapterView.OnItemClickListener() {
            @Override
            public void onItemClick(AdapterView<?> arg0, View arg1, int arg2, long arg3) {
                Enums.OpcionesDeCuerpo _opc = Enums.OpcionesDeCuerpo.valueOf(opciones[arg2].replace(" ", "_"));
                switch (_opc) {
                    case Cajas_producidas:
                        HacerVisibleFrameSeleccionado(R.id.fraCajasProducidasDePS);
                        break;
                    case Conteo_de_vasos_por_estuche:
                        HacerVisibleFrameSeleccionado(R.id.fraConteoDeVasosPorEstucheDePS);
                        break;
                }
            }
        });
    }

    private void HacerInvisibleLosFrames(){
        ((FrameLayout) findViewById(R.id.fraCajasProducidasDePS)).setVisibility(View.INVISIBLE);
        ((FrameLayout) findViewById(R.id.fraConteoDeVasosPorEstucheDePS)).setVisibility(View.INVISIBLE);
    }

    private void HacerVisibleFrameSeleccionado(int pView){
        ((FrameLayout) findViewById(R.id.fraCajasProducidasDePS)).setVisibility(R.id.fraCajasProducidasDePS == pView ? View.VISIBLE : View.GONE);
        ((FrameLayout) findViewById(R.id.fraConteoDeVasosPorEstucheDePS)).setVisibility(R.id.fraConteoDeVasosPorEstucheDePS == pView ? View.VISIBLE : View.GONE);
    }

    private void ObtenerListasDeTurnosMaquinasEmpacadoresYProductos() {
        String _exp = "";

        ObtenerTurnos _turnos = new ObtenerTurnos();
        ObtenerMaquinas _maquinas = new ObtenerMaquinas();
        ObtenerProductos _productos = new ObtenerProductos();
        ObtenerEmpacadores _empacadores = new ObtenerEmpacadores();
        try {
            _turnos.execute(new String[]{"null"});
            _maquinas.execute(new String[]{ "1" });
            _productos.execute(new String[]{ "1" });
            _empacadores.execute(new String[]{ "1" });
            if(_turnos.Excepcion != "" ||
                    _maquinas.Excepcion != "" ||
                    _productos.Excepcion != "" ||
                    _empacadores.Excepcion != "") {
                _exp = _turnos.Excepcion + "||" +
                        _maquinas.Excepcion + "||" +
                        _productos.Excepcion + "||" +
                        _empacadores.Excepcion;
                MostrarMensajeDeErrorPorPantalla(_exp);
            }
        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), true);
        }
    }

    private void MostrarMensajeDeErrorPorPantalla(String pExcepcion){
        Toast.makeText(EmpacadorDePSActivity.this, pExcepcion.toString(), Toast.LENGTH_LONG).show();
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(EmpacadorDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpTurnos = (Spinner) findViewById(R.id.drpTurnosEmpacadorDePS);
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
            if(Excepcion != ""){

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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(EmpacadorDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpMaquinas = (Spinner) findViewById(R.id.drpMaquinasEmpacadorDePS);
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
            if(Excepcion != ""){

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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(EmpacadorDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpLaminadoras = (Spinner) findViewById(R.id.drpProductosDePS);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpLaminadoras.setAdapter(dataAdapter);

                        Calendar _cal = Calendar.getInstance();
                        int _turno = _cal.get(Calendar.HOUR_OF_DAY) <= 14 ? 1 :
                                (_cal.get(Calendar.HOUR_OF_DAY) >= 15 && _cal.get(Calendar.HOUR_OF_DAY) <= 22 ? 2 : 3);
                        ((Spinner) findViewById(R.id.drpTurnosEmpacadorDePS)).setSelection(_turno);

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
            SOAP_ACTION = "http://tempuri.org/Trabajador/ObtenerEmpacadoresPorPlanta";
            OPERATION_NAME = "ObtenerEmpacadoresPorPlanta";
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(EmpacadorDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpEmpacadores = (Spinner) findViewById(R.id.drpEmpacadoresDePS);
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

    private void ActualizarBaseDeDatosConCajasProducidasDeEmpacadorDePS(TableRow pTr) {
        if (((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItemPosition() > 0 &&
                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItemPosition() > 0 &&
                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString() != ""
                ) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarCajasProducidasDeEmpacadorDePS _cajasProducidas = new ActualizarCajasProducidasDeEmpacadorDePS();
            try {
                _cajasProducidas.execute(new String[]{
                        ((EditText) findViewById(R.id.txtFechaEmpacadorDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosEmpacadorDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasEmpacadorDePS)).getSelectedView()).getText().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItem().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItem().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString(),
                        ""
                });
                if (_cajasProducidas.Excepcion != "") {
                    _exp = _cajasProducidas.Excepcion;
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

    private void ActualizarBaseDeDatosConConteoDeCajasPorEstucheDeEmpacadorDePS(TableRow pTr) {
        if (((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItemPosition() > 0 &&
                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString() != ""
                ) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarConteoDeVasosPorEstucheDeEmpacadorDePS _conteo = new ActualizarConteoDeVasosPorEstucheDeEmpacadorDePS();
            try {
                _conteo.execute(new String[]{
                        ((EditText) findViewById(R.id.txtFechaEmpacadorDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosEmpacadorDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasEmpacadorDePS)).getSelectedView()).getText().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItem().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString(),
                        ""
                });
                if (_conteo.Excepcion != "") {
                    _exp = _conteo.Excepcion;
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

    private void BorrarRegistroDeCajasPorEmpacadorDeEmpacadorDePS(String pId) {
        if (pId != ""
                ) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarCajasPorEmpacadorDeEmpacadorDePS _cajasPorEmpacador = new BorrarCajasPorEmpacadorDeEmpacadorDePS();
            try {
                _cajasPorEmpacador.execute(new String[]{
                        pId
                });
                if (_cajasPorEmpacador.Excepcion != "") {
                    _exp = _cajasPorEmpacador.Excepcion;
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

    private void BorrarRegistroDeConteoDeVasosPorEstucheDeEmpacadorDePS(String pId) {
        if (pId != ""
                ) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarConteoDeVasosPorEstucheDeEmpacadorDePS _conteo = new BorrarConteoDeVasosPorEstucheDeEmpacadorDePS();
            try {
                _conteo.execute(new String[]{
                        pId
                });
                if (_conteo.Excepcion != "") {
                    _exp = _conteo.Excepcion;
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

    class ActualizarCajasProducidasDeEmpacadorDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/ActualizarCajasProducidasDeEmpacadorDePS";
            OPERATION_NAME = "ActualizarCajasProducidasDeEmpacadorDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Empacado.svc";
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
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[6]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroCodigoDeEmpacador);
            request.addProperty(_parametroCodigoDeProducto);
            request.addProperty(_parametroCantidadDeCajas);
            request.addProperty(_parametroUsuario);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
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
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ActualizarConteoDeVasosPorEstucheDeEmpacadorDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/ActualizarConteoDeVasosPorEstucheDeEmpacadorDePS";
            OPERATION_NAME = "ActualizarConteoDeVasosPorEstucheDeEmpacadorDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Empacado.svc";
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
            PropertyInfo _parametroId = new PropertyInfo();
            _parametroId.setName("pId");
            _parametroId.setValue(params[5]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[6]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroCodigoDeProducto);
            request.addProperty(_parametroVasosPorEstuche);
            request.addProperty(_parametroId);
            request.addProperty(_parametroUsuario);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapPrimitive x = (SoapPrimitive) envelope.getResponse();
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
                        _lblInfo.setText(response);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class BorrarCajasPorEmpacadorDeEmpacadorDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/BorrarCajasPorEmpacadorDeEmpacadorDePS";
            OPERATION_NAME = "BorrarCajasPorEmpacadorDeEmpacadorDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Empacado.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroId = new PropertyInfo();
            _parametroId.setName("pId");
            _parametroId.setValue(params[0]);

            request.addProperty(_parametroId);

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

    class BorrarConteoDeVasosPorEstucheDeEmpacadorDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/BorrarConteoDeVasosPorEstucheDeEmpacadorDePS";
            OPERATION_NAME = "BorrarConteoDeVasosPorEstucheDeEmpacadorDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Empacado.svc";
            request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroId = new PropertyInfo();
            _parametroId.setName("pId");
            _parametroId.setValue(params[0]);

            request.addProperty(_parametroId);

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

    class ObtenerCajasProducidasDeEmpacadorDePS extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[50];
        //String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Empacado/ObtenerCajasProducidasDeEmpacadorDePS";
            OPERATION_NAME = "ObtenerCajasProducidasDeEmpacadorDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Empacado.svc";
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
            if (Excepcion != "") {

            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePS)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePS)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePS)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblEmpacadoresPorCajaDePS)).addView(_trFooter);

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
                                    _id,
                                    _empacador, _producto,_cajas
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

    class ObtenerConteoDeVasosPorEstucheDeEmpacadorDePS extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[50];
        //String response = "";
        boolean resp = false;
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Empacado/ObtenerConteoDeVasosPorEstucheDeEmpacadorDePS";
            OPERATION_NAME = "ObtenerConteoDeVasosPorEstucheDeEmpacadorDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Empacado.svc";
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
            if (Excepcion != "") {

            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePS)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePS)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePS)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblConteoPorEstucheDePS)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));
                            String _producto = result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                            String _cajas = result[i].substring(result[i].indexOf("VasosPorEstuche=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("VasosPorEstuche=") + 16).indexOf(";"));

                            AgregarLineaDeConteoDeVasosPorEstuche(
                                    _id, _producto,_cajas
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
