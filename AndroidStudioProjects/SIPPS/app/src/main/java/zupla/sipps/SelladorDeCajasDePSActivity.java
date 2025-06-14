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
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.DatePicker;
import android.widget.EditText;
import android.widget.ImageButton;
import android.widget.LinearLayout;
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


public class SelladorDeCajasDePSActivity extends Activity {
    private DatePickerDialog _seleccionadorDeFecha;
    private SimpleDateFormat dateFormatter;
    private Handler mHandler = new Handler();
    TextView _lblInfo;
    ProgressDialog _ventanaDeProgreso;
    int _llamadasAServiciosWEB = 0;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_sellador_de_cajas_de_ps);
        _lblInfo = (TextView) findViewById(R.id.lblInfo);
        _ventanaDeProgreso = new ProgressDialog(this, R.style.TemaVentanaDeProgreso);
        dateFormatter = new SimpleDateFormat("dd/MM/yyyy", Locale.US);

        //// agrega el listener para que se muestre el datePicker
        ((EditText) findViewById(R.id.txtFechaSelladorDeCajasDePS)).setOnClickListener(new View.OnClickListener() {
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
                        ((EditText) findViewById(R.id.txtFechaSelladorDeCajasDePS)).setText(dateFormatter.format(newDate.getTime()));
                    }
                },
                newCalendar.get(Calendar.YEAR),
                newCalendar.get(Calendar.MONTH),
                newCalendar.get(Calendar.DAY_OF_MONTH));

        EstablecerFechaTurnoPorDefecto();
        ObtenerListasDeTurnosMaquinasOperadoresYProductos();
        AgregarListenerEnBotonSalir();
        AgregarListenerEnBotonConsultar();
        AgregarListenerEnBotonAregarCajasSelladas();
    }

    private void EstablecerFechaTurnoPorDefecto() {
        Calendar _cal = Calendar.getInstance();
        if(_cal.get(Calendar.HOUR_OF_DAY) <= 6) {
            ((EditText) findViewById(R.id.txtFechaSelladorDeCajasDePS)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1)) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        }
        else {
            ((EditText) findViewById(R.id.txtFechaSelladorDeCajasDePS)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH)) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH))) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        }
    }

    private void AgregarListenerEnBotonSalir() {
        ((Button) findViewById(R.id.btnSalirDeSelladorDeCajasDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                finish();
            }
        });
    }

    private void AgregarListenerEnBotonConsultar() {
        ((Button) findViewById(R.id.btnConsultarSelladorDeCajasDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String _exp = "";

                String _fecha = ((EditText) findViewById(R.id.txtFechaSelladorDeCajasDePS)).getText().toString();
                String _turno = ((TextView) ((Spinner) findViewById(R.id.drpTurnosSelladorDeCajasDePS)).getSelectedView()).getText().toString();
                String _operador = ((TextView) ((Spinner) findViewById(R.id.drpOperadoresSelladorDeCajasDePS)).getSelectedView()).getText().toString();

                _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                //// obtener datos del día, turno y laminadora especificado
                ObtenerCajasSelladasDeSelladorDeCajasDePS _cajasSelladas = new ObtenerCajasSelladasDeSelladorDeCajasDePS();
                try {
                    _cajasSelladas.execute(new String[]{
                            _fecha,
                            _turno,
                            _operador
                    });
                    if (_cajasSelladas.Excepcion != "") {
                        _exp = _cajasSelladas.Excepcion;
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

    private void AgregarListenerEnBotonAregarCajasSelladas() {
        ((Button) findViewById(R.id.btnAgregarControlDePesoSelladorDeCajasDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeCajasSelladas("", "",
                        "", "", "", "", "", "", "", "", "", "", "", "");
            }
        });
    }

    private void AgregarLineaDeCajasSelladas(
            String pCodigoDeMaquina, String pCodigoDeProducto,
            String pPeso1, String pPeso2, String pPeso3, String pPeso4, String pPeso5,
            String pPeso6, String pPeso7, String pPeso8, String pPeso9, String pPeso10,
            String pTotalDeCajas, final String pId
    ) {
        TableRow _tr = new TableRow(SelladorDeCajasDePSActivity.this);
        LinearLayout _ll = new LinearLayout(SelladorDeCajasDePSActivity.this);

        Spinner drpMaquinas = new Spinner(SelladorDeCajasDePSActivity.this);
        drpMaquinas.setMinimumWidth(180);
        drpMaquinas.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _maquinas = new ArrayList<String>();
        for (int _maquina = 0; _maquina < ((Spinner) findViewById(R.id.drpMaquinasDeSelladorDeCajasDePS)).getCount(); _maquina++) {
            _maquinas.add(((Spinner) findViewById(R.id.drpMaquinasDeSelladorDeCajasDePS)).getItemAtPosition(_maquina).toString());
        }
        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(SelladorDeCajasDePSActivity.this,
                android.R.layout.simple_spinner_item, _maquinas);
        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpMaquinas.setAdapter(dataAdapter);
        int _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpMaquinas.getCount(); _item++) {
            if (drpMaquinas.getItemAtPosition(_item).toString().compareTo(pCodigoDeMaquina) == 0) {
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpMaquinas.setSelection(_indiceParaSeleccionar);
        Spinner drpProductos = new Spinner(SelladorDeCajasDePSActivity.this);
        drpProductos.setMinimumWidth(200);
        drpProductos.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _productos = new ArrayList<String>();
        for (int _producto = 0; _producto < ((Spinner) findViewById(R.id.drpProductosDeSelladorDeCajasDePS)).getCount(); _producto++) {
            _productos.add(((Spinner) findViewById(R.id.drpProductosDeSelladorDeCajasDePS)).getItemAtPosition(_producto).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<String>(SelladorDeCajasDePSActivity.this,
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
        EditText txtPeso1 = new EditText(SelladorDeCajasDePSActivity.this);
        txtPeso1.setWidth(85);
        txtPeso1.setBackgroundResource(R.drawable.cell_shape);
        txtPeso1.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso1.setText(pPeso1);
        txtPeso1.setTextSize(20);
        EditText txtPeso2 = new EditText(SelladorDeCajasDePSActivity.this);
        txtPeso2.setWidth(85);
        txtPeso2.setBackgroundResource(R.drawable.cell_shape);
        txtPeso2.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso2.setText(pPeso2);
        txtPeso2.setTextSize(20);
        EditText txtPeso3 = new EditText(SelladorDeCajasDePSActivity.this);
        txtPeso3.setWidth(85);
        txtPeso3.setBackgroundResource(R.drawable.cell_shape);
        txtPeso3.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso3.setText(pPeso3);
        txtPeso3.setTextSize(20);
        EditText txtPeso4 = new EditText(SelladorDeCajasDePSActivity.this);
        txtPeso4.setWidth(85);
        txtPeso4.setBackgroundResource(R.drawable.cell_shape);
        txtPeso4.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso4.setText(pPeso4);
        txtPeso4.setTextSize(20);
        EditText txtPeso5 = new EditText(SelladorDeCajasDePSActivity.this);
        txtPeso5.setWidth(85);
        txtPeso5.setBackgroundResource(R.drawable.cell_shape);
        txtPeso5.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso5.setText(pPeso5);
        txtPeso5.setTextSize(20);
        EditText txtPeso6 = new EditText(SelladorDeCajasDePSActivity.this);
        txtPeso6.setWidth(85);
        txtPeso6.setBackgroundResource(R.drawable.cell_shape);
        txtPeso6.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso6.setText(pPeso6);
        txtPeso6.setTextSize(20);
        EditText txtPeso7 = new EditText(SelladorDeCajasDePSActivity.this);
        txtPeso7.setWidth(85);
        txtPeso7.setBackgroundResource(R.drawable.cell_shape);
        txtPeso7.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso7.setText(pPeso7);
        txtPeso7.setTextSize(20);
        EditText txtPeso8 = new EditText(SelladorDeCajasDePSActivity.this);
        txtPeso8.setWidth(85);
        txtPeso8.setBackgroundResource(R.drawable.cell_shape);
        txtPeso8.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso8.setText(pPeso8);
        txtPeso8.setTextSize(20);
        EditText txtPeso9 = new EditText(SelladorDeCajasDePSActivity.this);
        txtPeso9.setWidth(85);
        txtPeso9.setBackgroundResource(R.drawable.cell_shape);
        txtPeso9.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso9.setText(pPeso9);
        txtPeso9.setTextSize(20);
        EditText txtPeso10 = new EditText(SelladorDeCajasDePSActivity.this);
        txtPeso10.setWidth(85);
        txtPeso10.setBackgroundResource(R.drawable.cell_shape);
        txtPeso10.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso10.setText(pPeso10);
        txtPeso10.setTextSize(20);
        ImageButton btnEliminarCajasSelladasDePS = new ImageButton(SelladorDeCajasDePSActivity.this);
        btnEliminarCajasSelladasDePS.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarCajasSelladasDePS.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarCajasSelladasDePS.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeCajasSelladasDePS(
                        pId
                );
            }
        });

        txtPeso1.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasSelladasDeSelladorDeCajasDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        txtPeso2.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasSelladasDeSelladorDeCajasDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        txtPeso3.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasSelladasDeSelladorDeCajasDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        txtPeso4.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasSelladasDeSelladorDeCajasDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        txtPeso5.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasSelladasDeSelladorDeCajasDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        txtPeso6.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasSelladasDeSelladorDeCajasDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        txtPeso7.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasSelladasDeSelladorDeCajasDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        txtPeso8.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasSelladasDeSelladorDeCajasDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        txtPeso9.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasSelladasDeSelladorDeCajasDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        txtPeso10.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasSelladasDeSelladorDeCajasDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        /*txtTotalCajas.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasSelladasDeSelladorDeCajasDePS(_tr);
                    return true;
                }
                return false;
            }
        });*/

        _ll.addView(drpMaquinas);
        _ll.addView(drpProductos);
        _ll.addView(txtPeso1);
        _ll.addView(txtPeso2);
        _ll.addView(txtPeso3);
        _ll.addView(txtPeso4);
        _ll.addView(txtPeso5);
        _ll.addView(txtPeso6);
        _ll.addView(txtPeso7);
        _ll.addView(txtPeso8);
        _ll.addView(txtPeso9);
        _ll.addView(txtPeso10);
        _ll.addView(btnEliminarCajasSelladasDePS);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblPesoPromedioDePS)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblPesoPromedioDePS)).getChildCount() - 1);
    }

    private void ObtenerListasDeTurnosMaquinasOperadoresYProductos() {
        ObtenerTurnos _turnos = new ObtenerTurnos();
        try {
            _turnos.execute(new String[]{"null"});
            if(_turnos.Excepcion != "") {
                MostrarMensajeDeErrorPorPantalla(_turnos.Excepcion);
            }
        } catch (Exception ex) {

        }

        ObtenerMaquinas _maquinas = new ObtenerMaquinas();
        try {
            _maquinas.execute(new String[]{ "1" });
            if(_maquinas.Excepcion != "") {
                MostrarMensajeDeErrorPorPantalla(_maquinas.Excepcion);
            }
        } catch (Exception ex) {

        }

        ObtenerOperadores _operadores = new ObtenerOperadores();
        try {
            _operadores.execute(new String[]{ "1" });
            if(_operadores.Excepcion != "") {
                MostrarMensajeDeErrorPorPantalla(_operadores.Excepcion);
            }
        } catch (Exception ex) {

        }

        ObtenerProductos _productos = new ObtenerProductos();
        try {
            _productos.execute(new String[]{ "1" });
            if(_productos.Excepcion != "") {
                MostrarMensajeDeErrorPorPantalla(_productos.Excepcion);
            }
        } catch (Exception ex) {

        }
    }

    private void OcultarKeyboard(View pView) {
        InputMethodManager imm = (InputMethodManager) getSystemService(Context.INPUT_METHOD_SERVICE);
        imm.hideSoftInputFromWindow(((EditText) pView).getWindowToken(), 0);
    }

    private void MostrarMensajeDeErrorPorPantalla(String pExcepcion){
        Toast.makeText(SelladorDeCajasDePSActivity.this, pExcepcion.toString(), Toast.LENGTH_LONG).show();
    }

    private void MostrarMensajeDeError(String pExcepcion, boolean pInforError) {
        _lblInfo.setText(pExcepcion);
        if (pInforError) {
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
        } else {
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaError));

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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(SelladorDeCajasDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpTurnos = (Spinner) findViewById(R.id.drpTurnosSelladorDeCajasDePS);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpTurnos.setAdapter(dataAdapter);

                        Calendar _cal = Calendar.getInstance();
                        int _turno = _cal.get(Calendar.HOUR_OF_DAY) <= 14 ? 1 :
                                (_cal.get(Calendar.HOUR_OF_DAY) >= 15 && _cal.get(Calendar.HOUR_OF_DAY) <= 22 ? 2 : 3);
                        ((Spinner) findViewById(R.id.drpTurnosSelladorDeCajasDePS)).setSelection(_turno);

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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(SelladorDeCajasDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpMaquinas = (Spinner) findViewById(R.id.drpMaquinasDeSelladorDeCajasDePS);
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(SelladorDeCajasDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpProductos = (Spinner) findViewById(R.id.drpProductosDeSelladorDeCajasDePS);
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(SelladorDeCajasDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpOperadores = (Spinner) findViewById(R.id.drpOperadoresSelladorDeCajasDePS);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpOperadores.setAdapter(dataAdapter);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    private void BorrarRegistroDeCajasSelladasDePS(String pId) {
        if (pId != ""
                ) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarCajasSelladasDeSelladorDeCajasDePS _cajasSelladas = new BorrarCajasSelladasDeSelladorDeCajasDePS();
            try {
                _cajasSelladas.execute(new String[]{
                        pId
                });
                if (_cajasSelladas.Excepcion != "") {
                    _exp = _cajasSelladas.Excepcion;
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

    private void ActualizarBaseDeDatosConCajasSelladasDeSelladorDeCajasDePS(TableRow pTr) {
        if(((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItemPosition() > 0 &&
                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItemPosition() > 0) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarConCajasSelladasDeSelladorDeCajasDePS _cajasSelladas = new ActualizarConCajasSelladasDeSelladorDeCajasDePS();
            try {
                _cajasSelladas.execute(new String[]{
                        ((EditText) findViewById(R.id.txtFechaSelladorDeCajasDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosSelladorDeCajasDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadoresSelladorDeCajasDePS)).getSelectedView()).getText().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItem().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItem().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(6)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(7)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(8)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(9)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(10)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(11)).getText().toString(),
                        "0",
                        ""
                });
                if (_cajasSelladas.Excepcion != "") {
                    _exp = _cajasSelladas.Excepcion;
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

    class ActualizarConCajasSelladasDeSelladorDeCajasDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/ActualizarConCajasSelladasDeSelladorDeCajasDePS";
            OPERATION_NAME = "ActualizarConCajasSelladasDeSelladorDeCajasDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[2]);
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[3]);
            PropertyInfo _parametroCodigoDeProducto = new PropertyInfo();
            _parametroCodigoDeProducto.setName("pCodigoDeProducto");
            _parametroCodigoDeProducto.setValue(params[4]);
            PropertyInfo _parametroPeso1 = new PropertyInfo();
            _parametroPeso1.setName("pPeso1");
            _parametroPeso1.setValue(params[5]);
            PropertyInfo _parametroPeso2 = new PropertyInfo();
            _parametroPeso2.setName("pPeso2");
            _parametroPeso2.setValue(params[6]);
            PropertyInfo _parametroPeso3 = new PropertyInfo();
            _parametroPeso3.setName("pPeso3");
            _parametroPeso3.setValue(params[7]);
            PropertyInfo _parametroPeso4 = new PropertyInfo();
            _parametroPeso4.setName("pPeso4");
            _parametroPeso4.setValue(params[8]);
            PropertyInfo _parametroPeso5 = new PropertyInfo();
            _parametroPeso5.setName("pPeso5");
            _parametroPeso5.setValue(params[9]);
            PropertyInfo _parametroPeso6 = new PropertyInfo();
            _parametroPeso6.setName("pPeso6");
            _parametroPeso6.setValue(params[10]);
            PropertyInfo _parametroPeso7 = new PropertyInfo();
            _parametroPeso7.setName("pPeso7");
            _parametroPeso7.setValue(params[11]);
            PropertyInfo _parametroPeso8 = new PropertyInfo();
            _parametroPeso8.setName("pPeso8");
            _parametroPeso8.setValue(params[12]);
            PropertyInfo _parametroPeso9 = new PropertyInfo();
            _parametroPeso9.setName("pPeso9");
            _parametroPeso9.setValue(params[13]);
            PropertyInfo _parametroPeso10 = new PropertyInfo();
            _parametroPeso10.setName("pPeso10");
            _parametroPeso10.setValue(params[14]);
            PropertyInfo _parametroTotalCajas = new PropertyInfo();
            _parametroTotalCajas.setName("pTotalCajas");
            _parametroTotalCajas.setValue(params[15]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[16]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroCodigoDeProducto);
            request.addProperty(_parametroPeso1);
            request.addProperty(_parametroPeso2);
            request.addProperty(_parametroPeso3);
            request.addProperty(_parametroPeso4);
            request.addProperty(_parametroPeso5);
            request.addProperty(_parametroPeso6);
            request.addProperty(_parametroPeso7);
            request.addProperty(_parametroPeso8);
            request.addProperty(_parametroPeso9);
            request.addProperty(_parametroPeso10);
            request.addProperty(_parametroTotalCajas);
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

    class ObtenerCajasSelladasDeSelladorDeCajasDePS extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/ObtenerCajasSelladasDeSelladorDeCajasDePS";
            OPERATION_NAME = "ObtenerCajasSelladasDeSelladorDeCajasDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[2]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroNombreDeOperador);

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
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblPesoPromedioDePS)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblPesoPromedioDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblPesoPromedioDePS)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblPesoPromedioDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblPesoPromedioDePS)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblPesoPromedioDePS)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("IdDeCajasSelladas=") + 18)
                                    .substring(0, result[i].substring(result[i].indexOf("IdDeCajasSelladas=") + 18).indexOf(";"));
                            String _codigoDeMaquina = result[i].substring(result[i].indexOf("CodigoDeMaquina=") + 16)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeMaquina=") + 16).indexOf(";"));
                            String _codigoDeProducto = result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                            String _peso1 = !result[i].substring(result[i].indexOf("Peso1=") + 6).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("Peso1=") + 6)
                                    .substring(0, result[i].substring(result[i].indexOf("Peso1=") + 6).indexOf(";")) : "";
                            String _peso2 = !result[i].substring(result[i].indexOf("Peso2=") + 6).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("Peso2=") + 6)
                                            .substring(0, result[i].substring(result[i].indexOf("Peso2=") + 6).indexOf(";")) : "";
                            String _peso3 = !result[i].substring(result[i].indexOf("Peso3=") + 6).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("Peso3=") + 6)
                                            .substring(0, result[i].substring(result[i].indexOf("Peso3=") + 6).indexOf(";")) : "";
                            String _peso4 = !result[i].substring(result[i].indexOf("Peso4=") + 6).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("Peso4=") + 6)
                                            .substring(0, result[i].substring(result[i].indexOf("Peso4=") + 6).indexOf(";")) : "";
                            String _peso5 = !result[i].substring(result[i].indexOf("Peso5=") + 6).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("Peso5=") + 6)
                                            .substring(0, result[i].substring(result[i].indexOf("Peso5=") + 6).indexOf(";")) : "";
                            String _peso6 = !result[i].substring(result[i].indexOf("Peso6=") + 6).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("Peso6=") + 6)
                                            .substring(0, result[i].substring(result[i].indexOf("Peso6=") + 6).indexOf(";")) : "";
                            String _peso7 = !result[i].substring(result[i].indexOf("Peso7=") + 6).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("Peso7=") + 6)
                                            .substring(0, result[i].substring(result[i].indexOf("Peso7=") + 6).indexOf(";")) : "";
                            String _peso8 = !result[i].substring(result[i].indexOf("Peso8=") + 6).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("Peso8=") + 6)
                                            .substring(0, result[i].substring(result[i].indexOf("Peso8=") + 6).indexOf(";")) : "";
                            String _peso9 = !result[i].substring(result[i].indexOf("Peso9=") + 6).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("Peso9=") + 6)
                                            .substring(0, result[i].substring(result[i].indexOf("Peso9=") + 6).indexOf(";")) : "";
                            String _peso10 = !result[i].substring(result[i].indexOf("Peso10=") + 7).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("Peso10=") + 7)
                                            .substring(0, result[i].substring(result[i].indexOf("Peso10=") + 7).indexOf(";")) : "";
                            String _totalCajas = !result[i].substring(result[i].indexOf("TotalCajas=") + 11).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("TotalCajas=") + 11)
                                            .substring(0, result[i].substring(result[i].indexOf("TotalCajas=") + 11).indexOf(";")) : "";

                            AgregarLineaDeCajasSelladas(
                                    _codigoDeMaquina,
                                    _codigoDeProducto,
                                    _peso1,
                                    _peso2,
                                    _peso3,
                                    _peso4,
                                    _peso5,
                                    _peso6,
                                    _peso7,
                                    _peso8,
                                    _peso9,
                                    _peso10,
                                    _totalCajas,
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

    class BorrarCajasSelladasDeSelladorDeCajasDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/BorrarCajasSelladasDeSelladorDeCajasDePS";
            OPERATION_NAME = "BorrarCajasSelladasDeSelladorDeCajasDePS";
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