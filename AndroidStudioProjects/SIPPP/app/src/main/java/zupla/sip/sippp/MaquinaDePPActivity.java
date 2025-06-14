package zupla.sip.sippp;

import android.app.Activity;
import android.app.DatePickerDialog;
import android.app.ProgressDialog;
import android.app.TimePickerDialog;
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
import android.widget.CheckBox;
import android.widget.CompoundButton;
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

import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.Date;
import java.util.List;
import java.util.Locale;

public class MaquinaDePPActivity extends Activity {
    //List<String> _listaCausasDeParadaPorGrupo = new ArrayList<>();
    private TimePickerDialog _seleccionadorDeHora;
    private DatePickerDialog _seleccionadorDeFecha;
    private SimpleDateFormat dateFormatter;
    private Handler mHandler = new Handler();
    private final String[] opciones = {
            "Arranque de máquina",
            "Bobinas utilizadas",
            "Bobinas no conforme",
            "Parámetros de máquina",
            "Parada de máquina",
            //"Control de peso",
            "Cajas producidas",
            "Observaciones"
    };
    TextView _lblInfo;
    ProgressDialog _ventanaDeProgreso;
    int _llamadasAServiciosWEB = 0;
    List<DTOCausasDeParada> _causasDeParada;
    List<String> _lista = new ArrayList<>();

    //region BobinaNoConforme
    private void AgregarLineaDeBobinaNoConforme(
            String pBobina, String pFecha, String pCaracteristica, final String pId
    ) {
        TableRow _tr = new TableRow(this);
        LinearLayout _ll = new LinearLayout(this);

        EditText txtBobina = new EditText(this);
        txtBobina.setWidth(80);
        txtBobina.setBackgroundResource(R.drawable.cell_shape);
        txtBobina.setText(pBobina);
        txtBobina.setKeyListener(new DigitsKeyListener(false, true));
        txtBobina.setTextSize(20);
        final EditText txtFecha = new EditText(this);
        txtFecha.setWidth(130);
        txtFecha.setBackgroundResource(R.drawable.cell_shape);
        txtFecha.setText(pFecha);
        txtFecha.setFocusable(false);
        txtFecha.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txtFecha = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int dia = mcurrentTime.get(Calendar.DAY_OF_MONTH);
                int mes = mcurrentTime.get(Calendar.MONTH);
                int ano = mcurrentTime.get(Calendar.YEAR);
                _seleccionadorDeFecha = new DatePickerDialog(
                        MaquinaDePPActivity.this,
                        new DatePickerDialog.OnDateSetListener() {
                            @Override
                            public void onDateSet(DatePicker datePicker, int year, int monthOfYear, int dayOfMonth) {
                                _txtFecha.setText(
                                        (dayOfMonth < 10 ? "0" + dayOfMonth : dayOfMonth)
                                                + "/" +
                                                (monthOfYear < 9 ? "0" + (monthOfYear + 1) : (monthOfYear + 1))
                                                + "/" +
                                                year
                                );

                                TableRow _tr = (TableRow) _txtFecha.getParent().getParent();
                                ActualizarBaseDeDatosConBobinasNoConformeDeMaquinaDePP(_tr);
                            }
                        }, ano, mes, dia);
                _seleccionadorDeFecha.setTitle("Seleccione la fecha");
                _seleccionadorDeFecha.show();
            }
        });
        txtFecha.setTextSize(20);
        EditText txtCaracteristica = new EditText(MaquinaDePPActivity.this);
        txtCaracteristica.setWidth(600);
        txtCaracteristica.setBackgroundResource(R.drawable.cell_shape);
        txtCaracteristica.setText(pCaracteristica);
        txtCaracteristica.setPadding(10, 0, 0, 0);
        txtCaracteristica.setTextSize(20);
        txtCaracteristica.setSingleLine(true);
        ImageButton btnEliminarBobinaNoConformeDeMaquinaDePP = new ImageButton(this);
        btnEliminarBobinaNoConformeDeMaquinaDePP.setContentDescription(pId);
        btnEliminarBobinaNoConformeDeMaquinaDePP.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarBobinaNoConformeDeMaquinaDePP.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarBobinaNoConformeDeMaquinaDePP.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeBobinaNoConformeDeMaquinaDePP(
                        pId
                );
            }
        });

        //// agrega los manejadores para actualizar la base de datos
        txtBobina.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinasNoConformeDeMaquinaDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        txtCaracteristica.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinasNoConformeDeMaquinaDePP(_tr);
                    return true;
                }
                return false;
            }
        });

        _ll.addView(txtBobina);
        _ll.addView(txtFecha);
        _ll.addView(txtCaracteristica);
        _ll.addView(btnEliminarBobinaNoConformeDeMaquinaDePP);

        _tr.addView(_ll);

        ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePP)).addView(
                _tr, ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePP)).getChildCount() -1);
    }

    private void AgregarListenerEnBotonAgregarBobinaNoConforme() {
        findViewById(R.id.btnAgregarBobinaNoConformeMaquinaDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeBobinaNoConforme("", "", "", "");
            }
        });
    }

    private void ActualizarBaseDeDatosConBobinasNoConformeDeMaquinaDePP(TableRow pTr) {
        if (((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedItemPosition() > 0
                ) &&
                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString().compareTo("") != 0 &&
                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString().compareTo("") != 0
                ) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarBobinasNoConformeDeMaquinaDePP _bobinasNoConforme = new ActualizarBobinasNoConformeDeMaquinaDePP();
            try {
                _bobinasNoConforme.execute(
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    private void BorrarRegistroDeBobinaNoConformeDeMaquinaDePP(String pId) {
        if (!pId.equals("")) {
            String _exp;
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarBobinaNoConformeDeMaquinaDePP _bobinaNoConforme = new BorrarBobinaNoConformeDeMaquinaDePP();
            try {
                _bobinaNoConforme.execute(pId);
                if (!_bobinaNoConforme.Excepcion.equals("")) {
                    _exp = _bobinaNoConforme.Excepcion;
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

    class ObtenerBobinasNoConformeDeMaquinaDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerBobinasNoConformeDeMaquinaDePP";
            OPERATION_NAME = "ObtenerBobinasNoConformeDeMaquinaDePP";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            /*PropertyInfo _parametroNombreDeOperador1 = new PropertyInfo();
            _parametroNombreDeOperador1.setName("pNombreDeOperador1");
            _parametroNombreDeOperador1.setValue(params[3]);
            PropertyInfo _parametroNombreDeOperador2 = new PropertyInfo();
            _parametroNombreDeOperador2.setName("pNombreDeOperador2");
            _parametroNombreDeOperador2.setValue(params[4]);
            PropertyInfo _parametroNombreDeOperador3 = new PropertyInfo();
            _parametroNombreDeOperador3.setName("pNombreDeOperador3");
            _parametroNombreDeOperador3.setValue(params[5]);*/

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            /*request.addProperty(_parametroNombreDeOperador1);
            request.addProperty(_parametroNombreDeOperador2);
            request.addProperty(_parametroNombreDeOperador3);*/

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
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePP)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePP)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePP)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePP)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePP)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));
                            String _bobina = result[i].substring(result[i].indexOf("Bobina=") + 7)
                                    .substring(0, result[i].substring(result[i].indexOf("Bobina=") + 7).indexOf(";"));
                            String _fechaDeBobina = result[i].substring(result[i].indexOf("FechaDeBobina=") + 14)
                                    .substring(0, result[i].substring(result[i].indexOf("FechaDeBobina=") + 14).indexOf(";"));
                            String _caracteristica = !result[i].substring(result[i].indexOf("Caracteristica=") + 15).startsWith("anyType") ?
                                    result[i].substring(result[i].indexOf("Caracteristica=") + 15).substring(0, result[i].substring(result[i].indexOf("Caracteristica=") + 15).indexOf(";")) :
                                    "";

                            AgregarLineaDeBobinaNoConforme(
                                    _bobina,
                                    _fechaDeBobina,
                                    _caracteristica,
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

    class ActualizarBobinasNoConformeDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarBobinasNoConformeDeMaquinaDePP";
            OPERATION_NAME = "ActualizarBobinasNoConformeDeMaquinaDePP";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador1");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroNombreDeOperador2 = new PropertyInfo();
            _parametroNombreDeOperador2.setName("pNombreDeOperador2");
            _parametroNombreDeOperador2.setValue(params[4]);
            PropertyInfo _parametroNombreDeOperador3 = new PropertyInfo();
            _parametroNombreDeOperador3.setName("pNombreDeOperador3");
            _parametroNombreDeOperador3.setValue(params[5]);
            PropertyInfo _parametroBobina = new PropertyInfo();
            _parametroBobina.setName("pBobina");
            _parametroBobina.setValue(params[6]);
            PropertyInfo _parametroFechaDeBobina = new PropertyInfo();
            _parametroFechaDeBobina.setName("pFechaDeBobina");
            _parametroFechaDeBobina.setValue(params[7]);
            PropertyInfo _parametroCaracteristica = new PropertyInfo();
            _parametroCaracteristica.setName("pCaracteristica");
            _parametroCaracteristica.setValue(params[8]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[9]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroNombreDeOperador2);
            request.addProperty(_parametroNombreDeOperador3);
            request.addProperty(_parametroBobina);
            request.addProperty(_parametroFechaDeBobina);
            request.addProperty(_parametroCaracteristica);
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

    class BorrarBobinaNoConformeDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/BorrarBobinaNoConformeDeMaquinaDePP";
            OPERATION_NAME = "BorrarBobinaNoConformeDeMaquinaDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Termoformado.svc";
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
    //endregion

    //region BobinaUtilizada
    private void AgregarLineaDeBobinaUtilizada(
            String pBobinaUtilizada, String pFecha, String pHoraDeRollo, String pProduccionDeRollo,
            String pHoraDeParada, String pTiempoDeParada, boolean pContinuacionDeBobina, boolean pFinDeLamina, boolean pCambioPorDefecto, boolean pConcesion, final String pId
    ) {
        TableRow _tr = new TableRow(MaquinaDePPActivity.this);
        LinearLayout _ll = new LinearLayout(MaquinaDePPActivity.this);

        EditText txtBobinaUtilizada = new EditText(this);
        txtBobinaUtilizada.setWidth(80);
        txtBobinaUtilizada.setBackgroundResource(R.drawable.cell_shape);
        txtBobinaUtilizada.setText(pBobinaUtilizada);
        txtBobinaUtilizada.setKeyListener(new DigitsKeyListener(false, true));
        txtBobinaUtilizada.setTextSize(20);
        final EditText txtFecha = new EditText(this);
        txtFecha.setWidth(130);
        txtFecha.setBackgroundResource(R.drawable.cell_shape);
        txtFecha.setText(pFecha);
        txtFecha.setFocusable(false);
        txtFecha.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txtFecha = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int dia = mcurrentTime.get(Calendar.DAY_OF_MONTH);
                int mes = mcurrentTime.get(Calendar.MONTH);
                int ano = mcurrentTime.get(Calendar.YEAR);
                _seleccionadorDeFecha = new DatePickerDialog(
                        MaquinaDePPActivity.this,
                        new DatePickerDialog.OnDateSetListener() {
                            @Override
                            public void onDateSet(DatePicker datePicker, int year, int monthOfYear, int dayOfMonth) {
                                _txtFecha.setText(
                                        (dayOfMonth < 10 ? "0" + dayOfMonth : dayOfMonth)
                                                + "/" +
                                                (monthOfYear < 9 ? "0" + (monthOfYear + 1) : (monthOfYear + 1))
                                                + "/" +
                                                year
                                );

                                TableRow _tr = (TableRow) _txtFecha.getParent().getParent();
                                ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePP(_tr);
                            }
                        }, ano, mes, dia);
                _seleccionadorDeFecha.setTitle("Seleccione la fecha");
                _seleccionadorDeFecha.show();
            }
        });
        txtFecha.setTextSize(20);
        final EditText txtHoraDeRollo = new EditText(this);
        txtHoraDeRollo.setBackgroundResource(R.drawable.cell_shape);
        txtHoraDeRollo.setWidth(120);
        txtHoraDeRollo.setTextSize(20);
        txtHoraDeRollo.setText(pHoraDeRollo);
        txtHoraDeRollo.setFocusable(false);
        txtHoraDeRollo.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txtHoraDeParada = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int hour = mcurrentTime.get(Calendar.HOUR_OF_DAY);
                int minute = mcurrentTime.get(Calendar.MINUTE);
                _seleccionadorDeHora = new TimePickerDialog(MaquinaDePPActivity.this, new TimePickerDialog.OnTimeSetListener() {
                    @Override
                    public void onTimeSet(TimePicker timePicker, int selectedHour, int selectedMinute) {
                        timePicker.setIs24HourView(false);
                        _txtHoraDeParada.setText(
                                (selectedHour > 9 ? selectedHour : "0" + selectedHour)
                                        + ":" +
                                        (selectedMinute > 9 ? selectedMinute : "0" + selectedMinute));
                        TableRow _tr = (TableRow) _txtHoraDeParada.getParent().getParent();
                        ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePP(_tr);
                    }
                }, hour, minute, false);//Yes 24 hour time
                _seleccionadorDeHora.setTitle("Seleccione la hora del rollo");
                _seleccionadorDeHora.show();
            }
        });
        EditText txtProduccionDeRollo = new EditText(this);
        txtProduccionDeRollo.setBackgroundResource(R.drawable.cell_shape);
        txtProduccionDeRollo.setWidth(105);
        txtProduccionDeRollo.setTextSize(20);
        txtProduccionDeRollo.setText(pProduccionDeRollo);
        txtProduccionDeRollo.setKeyListener(new DigitsKeyListener(false, true));
        final EditText txtHoraDeParada = new EditText(this);
        txtHoraDeParada.setBackgroundResource(R.drawable.cell_shape);
        txtHoraDeParada.setWidth(70);
        txtHoraDeParada.setTextSize(20);
        txtHoraDeParada.setText(pHoraDeParada);
        txtHoraDeParada.setFocusable(false);
        txtHoraDeParada.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txtHoraDeParada = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int hour = mcurrentTime.get(Calendar.HOUR_OF_DAY);
                int minute = mcurrentTime.get(Calendar.MINUTE);
                _seleccionadorDeHora = new TimePickerDialog(MaquinaDePPActivity.this, new TimePickerDialog.OnTimeSetListener() {
                    @Override
                    public void onTimeSet(TimePicker timePicker, int selectedHour, int selectedMinute) {
                        timePicker.setIs24HourView(false);
                        _txtHoraDeParada.setText(
                                (selectedHour > 9 ? selectedHour : "0" + selectedHour)
                                        + ":" +
                                        (selectedMinute > 9 ? selectedMinute : "0" + selectedMinute));
                        TableRow _tr = (TableRow) _txtHoraDeParada.getParent().getParent();
                        ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePP(_tr);
                    }
                }, hour, minute, false);//Yes 24 hour time
                _seleccionadorDeHora.setTitle("Seleccione la hora de parada");
                _seleccionadorDeHora.show();
            }
        });
        EditText txtTiempoDeParada = new EditText(this);
        txtTiempoDeParada.setBackgroundResource(R.drawable.cell_shape);
        txtTiempoDeParada.setWidth(100);
        txtTiempoDeParada.setTextSize(20);
        txtTiempoDeParada.setText(pTiempoDeParada);
        txtTiempoDeParada.setKeyListener(new DigitsKeyListener(false, true));
        CheckBox chkContiniacionDeBobina = new CheckBox(this);
        chkContiniacionDeBobina.setWidth(100);
        chkContiniacionDeBobina.setChecked(pContinuacionDeBobina);
        CheckBox chkFinDeLamina = new CheckBox(this);
        chkFinDeLamina.setWidth(100);
        chkFinDeLamina.setChecked(pFinDeLamina);
        CheckBox chkCambioPorDefecto = new CheckBox(this);
        chkCambioPorDefecto.setWidth(100);
        chkCambioPorDefecto.setChecked(pCambioPorDefecto);
        CheckBox chkConcesion = new CheckBox(this);
        chkConcesion.setWidth(100);
        chkConcesion.setChecked(pConcesion);
        ImageButton btnEliminarBobinaUtilizadaDeMaquinaDePP = new ImageButton(this);
        btnEliminarBobinaUtilizadaDeMaquinaDePP.setContentDescription(pId);
        btnEliminarBobinaUtilizadaDeMaquinaDePP.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarBobinaUtilizadaDeMaquinaDePP.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarBobinaUtilizadaDeMaquinaDePP.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeBobinaUtilizadaDeMaquinaDePP(
                        pId
                );
            }
        });

        //// agrega los manejadores para actualizar la base de datos
        txtBobinaUtilizada.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    //((TextView) v).setText(((TextView) v).getText().toString().replaceFirst("0", ""));
                    ((TextView) v).setText(((TextView) v).getText().toString());
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        txtFecha.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        txtProduccionDeRollo.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        txtTiempoDeParada.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        chkContiniacionDeBobina.setOnCheckedChangeListener(new CompoundButton.OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                TableRow _tr = (TableRow) buttonView.getParent().getParent();
                ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePP(_tr);
            }
        });
        chkFinDeLamina.setOnCheckedChangeListener(new CompoundButton.OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                TableRow _tr = (TableRow) buttonView.getParent().getParent();
                ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePP(_tr);
            }
        });
        chkCambioPorDefecto.setOnCheckedChangeListener(new CompoundButton.OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                TableRow _tr = (TableRow) buttonView.getParent().getParent();
                ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePP(_tr);
            }
        });
        chkConcesion.setOnCheckedChangeListener(new CompoundButton.OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                TableRow _tr = (TableRow) buttonView.getParent().getParent();
                ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePP(_tr);
            }
        });

        _ll.addView(txtBobinaUtilizada);
        _ll.addView(txtFecha);
        _ll.addView(txtHoraDeRollo);
        _ll.addView(txtProduccionDeRollo);
        _ll.addView(txtHoraDeParada);
        _ll.addView(txtTiempoDeParada);
        _ll.addView(chkContiniacionDeBobina);
        _ll.addView(chkFinDeLamina);
        _ll.addView(chkCambioPorDefecto);
        _ll.addView(chkConcesion);
        _ll.addView(btnEliminarBobinaUtilizadaDeMaquinaDePP);

        _tr.addView(_ll);

        ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePP)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePP)).getChildCount() - 1);
    }

    private void AgregarListenerEnBotonAgregarBobinaUtilizada() {
        findViewById(R.id.btnAgregarBobinaUtilizadaMaquinaDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeBobinaUtilizada("", "", "", "", "", "", false, false, false, false, "");
            }
        });
    }

    private void ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePP(TableRow pTr) {
        if (((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedItemPosition() > 0
                ) &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString().equals("") &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString().equals("") &&
                //!((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString().equals("") &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString().equals("")// &&
            //!((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString().equals("") &&
            //!((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString().equals("")
                ) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarBobinasUtilizadasDeMaquinaDePP _bobinasUtilizadas = new ActualizarBobinasUtilizadasDeMaquinaDePP();
            try {
                _bobinasUtilizadas.execute(
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(5)).getText().toString(),
                        ((CheckBox) ((LinearLayout) pTr.getChildAt(0)).getChildAt(6)).isChecked() ? "true" : "false",
                        ((CheckBox) ((LinearLayout) pTr.getChildAt(0)).getChildAt(7)).isChecked() ? "true" : "false",
                        ((CheckBox) ((LinearLayout) pTr.getChildAt(0)).getChildAt(8)).isChecked() ? "true" : "false",
                        ((CheckBox) ((LinearLayout) pTr.getChildAt(0)).getChildAt(9)).isChecked() ? "true" : "false",
                        ((LinearLayout) pTr.getChildAt(0)).getChildAt(10).getContentDescription().toString(),
                        ""
                );

                AccionDeBotonConsultar();
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    private void BorrarRegistroDeBobinaUtilizadaDeMaquinaDePP(String pId) {
        if (!pId.equals("")) {
            String _exp;
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarBobinaUtilizadaDeMaquinaDePP _bobinaUtilizada = new BorrarBobinaUtilizadaDeMaquinaDePP();
            try {
                _bobinaUtilizada.execute(pId);
                if (!_bobinaUtilizada.Excepcion.equals("")) {
                    _exp = _bobinaUtilizada.Excepcion;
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

    class ObtenerBobinasUtilizadasDeMaquinaDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerBobinasUtilizadasDeMaquinaDePP";
            OPERATION_NAME = "ObtenerBobinasUtilizadasDeMaquinaDePP";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            /*PropertyInfo _parametroNombreDeOperador1 = new PropertyInfo();
            _parametroNombreDeOperador1.setName("pNombreDeOperador1");
            _parametroNombreDeOperador1.setValue(params[3]);
            PropertyInfo _parametroNombreDeOperador2 = new PropertyInfo();
            _parametroNombreDeOperador2.setName("pNombreDeOperador2");
            _parametroNombreDeOperador2.setValue(params[4]);
            PropertyInfo _parametroNombreDeOperador3 = new PropertyInfo();
            _parametroNombreDeOperador3.setName("pNombreDeOperador3");
            _parametroNombreDeOperador3.setValue(params[5]);*/

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            /*request.addProperty(_parametroNombreDeOperador1);
            request.addProperty(_parametroNombreDeOperador2);
            request.addProperty(_parametroNombreDeOperador3);*/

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
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePP)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePP)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePP)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePP)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePP)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));
                            String _bobinaUtilizada = result[i].substring(result[i].indexOf("NumeroDeBobina=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("NumeroDeBobina=") + 15).indexOf(";"));
                            String _fechaDeBobina = result[i].substring(result[i].indexOf("FechaDeBobina=") + 14)
                                    .substring(0, result[i].substring(result[i].indexOf("FechaDeBobina=") + 14).indexOf(";"));
                            String _horaDeRollo = !(result[i].substring(result[i].indexOf("HoraDeRollo=") + 12).startsWith("anyType") || result[i].substring(result[i].indexOf("HoraDeRollo=") + 12).startsWith("null")) ?
                                    result[i].substring(result[i].indexOf("HoraDeRollo=") + 12)
                                            .substring(0, result[i].substring(result[i].indexOf("HoraDeRollo=") + 12).indexOf(";")).substring(0, 5) : "";
                            String _produccionDeRollo = !(result[i].substring(result[i].indexOf("ProduccionDeRollo=") + 18).startsWith("anyType") || result[i].substring(result[i].indexOf("ProduccionDeRollo=") + 18).startsWith("null")) ?
                                    result[i].substring(result[i].indexOf("ProduccionDeRollo=") + 18)
                                            .substring(0, result[i].substring(result[i].indexOf("ProduccionDeRollo=") + 18).indexOf(";")) : "";
                            String _horaDeParada = !(result[i].substring(result[i].indexOf("HoraDeParada=") + 13).startsWith("anyType") || result[i].substring(result[i].indexOf("HoraDeParada=") + 13).startsWith("null")) ?
                                    result[i].substring(result[i].indexOf("HoraDeParada=") + 13)
                                            .substring(0, result[i].substring(result[i].indexOf("HoraDeParada=") + 13).indexOf(";")).substring(0, 5) : "";
                            String _tiempoDeParada = !(result[i].substring(result[i].indexOf("TiempoDeParada=") + 15).startsWith("anyType") || result[i].substring(result[i].indexOf("TiempoDeParada=") + 15).startsWith("null")) ?
                                    result[i].substring(result[i].indexOf("TiempoDeParada=") + 15)
                                            .substring(0, result[i].substring(result[i].indexOf("TiempoDeParada=") + 15).indexOf(";")) : "";
                            String _continuacionDeBobina = !(result[i].substring(result[i].indexOf("ContinuacionDeBobina=") + 21).startsWith("anyType") || result[i].substring(result[i].indexOf("ContinuacionDeBobina=") + 21).startsWith("null")) ?
                                    result[i].substring(result[i].indexOf("ContinuacionDeBobina=") + 21)
                                            .substring(0, result[i].substring(result[i].indexOf("ContinuacionDeBobina=") + 21).indexOf(";")) : "";
                            String _finDeLamina = !(result[i].substring(result[i].indexOf("FinDeLamina=") + 12).startsWith("anyType") || result[i].substring(result[i].indexOf("FinDeLamina=") + 12).startsWith("null")) ?
                                    result[i].substring(result[i].indexOf("FinDeLamina=") + 12)
                                            .substring(0, result[i].substring(result[i].indexOf("FinDeLamina=") + 12).indexOf(";")) : "";
                            String _cambioPorDefecto = !(result[i].substring(result[i].indexOf("CambioPorDefecto=") + 17).startsWith("anyType") || result[i].substring(result[i].indexOf("CambioPorDefecto=") + 17).startsWith("null")) ?
                                    result[i].substring(result[i].indexOf("CambioPorDefecto=") + 17)
                                            .substring(0, result[i].substring(result[i].indexOf("CambioPorDefecto=") + 17).indexOf(";")) : "";
                            String _concesion = !(result[i].substring(result[i].indexOf("Concesion=") + 10).startsWith("anyType") || result[i].substring(result[i].indexOf("Concesion=") + 10).startsWith("null")) ?
                                    result[i].substring(result[i].indexOf("Concesion=") + 10)
                                            .substring(0, result[i].substring(result[i].indexOf("Concesion=") + 10).indexOf(";")) : "";

                            AgregarLineaDeBobinaUtilizada(
                                    _bobinaUtilizada,
                                    _fechaDeBobina,
                                    _horaDeRollo,
                                    _produccionDeRollo,
                                    _horaDeParada,
                                    _tiempoDeParada,
                                    _continuacionDeBobina.compareTo("true") == 0,
                                    _finDeLamina.compareTo("true") == 0,
                                    _cambioPorDefecto.compareTo("true") == 0,
                                    _concesion.compareTo("true") == 0,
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

    class ActualizarBobinasUtilizadasDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarBobinasUtilizadasDeMaquinaDePP";
            OPERATION_NAME = "ActualizarBobinasUtilizadasDeMaquinaDePP";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador1");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroNombreDeOperador2 = new PropertyInfo();
            _parametroNombreDeOperador2.setName("pNombreDeOperador2");
            _parametroNombreDeOperador2.setValue(params[4]);
            PropertyInfo _parametroNombreDeOperador3 = new PropertyInfo();
            _parametroNombreDeOperador3.setName("pNombreDeOperador3");
            _parametroNombreDeOperador3.setValue(params[5]);
            PropertyInfo _parametroBobinaUtilizada = new PropertyInfo();
            _parametroBobinaUtilizada.setName("pBobinaUtilizada");
            _parametroBobinaUtilizada.setValue(params[6]);
            PropertyInfo _parametroFechaDeBobina = new PropertyInfo();
            _parametroFechaDeBobina.setName("pFechaDeBobina");
            _parametroFechaDeBobina.setValue(params[7]);
            PropertyInfo _parametroHoraDeRollo = new PropertyInfo();
            _parametroHoraDeRollo.setName("pHoraDeRollo");
            _parametroHoraDeRollo.setValue(params[8]);
            PropertyInfo _parametroProduccionDeRollo = new PropertyInfo();
            _parametroProduccionDeRollo.setName("pProduccionDeRollo");
            _parametroProduccionDeRollo.setValue(params[9]);
            PropertyInfo _parametroHoraDeParada = new PropertyInfo();
            _parametroHoraDeParada.setName("pHoraDeParada");
            _parametroHoraDeParada.setValue(params[10]);
            PropertyInfo _parametroTiempoDeParada = new PropertyInfo();
            _parametroTiempoDeParada.setName("pTiempoDeParada");
            _parametroTiempoDeParada.setValue(params[11]);
            PropertyInfo _parametroContinuiacionDeBobina = new PropertyInfo();
            _parametroContinuiacionDeBobina.setName("pContinuacionDeBobina");
            _parametroContinuiacionDeBobina.setValue(params[12]);
            PropertyInfo _parametroFinDeLamina = new PropertyInfo();
            _parametroFinDeLamina.setName("pFinDeLamina");
            _parametroFinDeLamina.setValue(params[13]);
            PropertyInfo _parametroCambioPorDefecto = new PropertyInfo();
            _parametroCambioPorDefecto.setName("pCambioPorDefecto");
            _parametroCambioPorDefecto.setValue(params[14]);
            PropertyInfo _parametroConcesion = new PropertyInfo();
            _parametroConcesion.setName("pConcesion");
            _parametroConcesion.setValue(params[15]);
            PropertyInfo _parametroId = new PropertyInfo();
            _parametroId.setName("pId");
            _parametroId.setValue(params[16]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[17]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroNombreDeOperador2);
            request.addProperty(_parametroNombreDeOperador3);
            request.addProperty(_parametroBobinaUtilizada);
            request.addProperty(_parametroFechaDeBobina);
            request.addProperty(_parametroHoraDeRollo);
            request.addProperty(_parametroProduccionDeRollo);
            request.addProperty(_parametroHoraDeParada);
            request.addProperty(_parametroTiempoDeParada);
            request.addProperty(_parametroContinuiacionDeBobina);
            request.addProperty(_parametroFinDeLamina);
            request.addProperty(_parametroCambioPorDefecto);
            request.addProperty(_parametroConcesion);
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
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
                    CerrarVentanaDeProgreso("");
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _lblInfo.setText(response);

                        ObtenerBobinasUtilizadasDeMaquinaDePP _bobinasUtilizadas = new ObtenerBobinasUtilizadasDeMaquinaDePP();
                        try {
                            String _fecha = ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString();
                            String _turno = ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedView()).getText().toString();
                            String _maquina = ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedView()).getText().toString();

                            _bobinasUtilizadas.execute(_fecha, _turno, _maquina);
                            if (!_bobinasUtilizadas.Excepcion.equals("")) {
                                MostrarMensajeDeError(_bobinasUtilizadas.Excepcion, false);
                            } else {
                                _lblInfo.setText("Listo");
                                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));
                            }
                        } catch (Exception ex) {
                            MostrarMensajeDeError(_bobinasUtilizadas.Excepcion, true);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class BorrarBobinaUtilizadaDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/BorrarBobinaUtilizadaDeMaquinaDePP";
            OPERATION_NAME = "BorrarBobinaUtilizadaDeMaquinaDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Termoformado.svc";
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
    //endregion
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_maquina_de_pp);
        _lblInfo = (TextView) findViewById(R.id.lblInfo);
        _ventanaDeProgreso = new ProgressDialog(this, R.style.TemaVentanaDeProgreso);
        dateFormatter = new SimpleDateFormat("dd/MM/yyyy", Locale.US);
        _causasDeParada = new ArrayList<>();

        EstablecerFechaPorDefecto();
        HacerInvisibleLosFrames();
        CargarLaListaDeOpcionesYSusAcciones();
        ObtenerListasDeTurnosMaquinasOperadoresProductosGruposYCausasDeParada();

        //// agrega el listener para que se muestre el datePicker
        findViewById(R.id.txtFechaMaquinaDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                _seleccionadorDeFecha.show();
            }
        });
        Calendar newCalendar = Calendar.getInstance();
        _seleccionadorDeFecha = new DatePickerDialog(this, new DatePickerDialog.OnDateSetListener() {
            public void onDateSet(DatePicker view, int year, int monthOfYear, int dayOfMonth) {
                Calendar newDate = Calendar.getInstance();
                newDate.set(year, monthOfYear, dayOfMonth);
                ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).setText(dateFormatter.format(newDate.getTime()));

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
        AgregarListenerEnBotonHoraDeArranque();
        AgregarListenerEnBotonAgregarParada();
        AgregarListenerEnBotonAgregarBobinaUtilizada();
        AgregarListenerEnBotonAgregarBobinaNoConforme();
        AgregarListenerEnTextosDeParametros();
        //AgregarListenerEnBotonDeControlDePeso();
        AgregarListenerEnBotonDeCajasProducidas();
        AgregarListenerEnObservacion();
    }

    private void EstablecerFechaPorDefecto() {
        Calendar _cal = Calendar.getInstance();
        if (_cal.get(Calendar.HOUR_OF_DAY) <= 6) {
            ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1)) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        } else {
            ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).setText(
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
        findViewById(R.id.fraHoraDeArranqueMaquinaDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraParadaDeMaquinaDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraBobinaUtilizadaMaquinaDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraBobinaNoConformeMaquinaDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraParametrosMaquinaDePP).setVisibility(View.INVISIBLE);
        //findViewById(R.id.fraControlDePesoDeMaquinaDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraCajasProducidasMaquinaDePP).setVisibility(View.INVISIBLE);
        findViewById(R.id.fraObservacionDeMaquinaDePP).setVisibility(View.INVISIBLE);
    }

    private void CargarLaListaDeOpcionesYSusAcciones() {
        final ListView lstOpciones = (ListView) findViewById(R.id.lstOpcionesMaquinaDePP);

        lstOpciones.setAdapter(new ArrayAdapter<>(this, R.layout.item_de_lista_de_opciones, android.R.id.text1, opciones));
        lstOpciones.setOnItemClickListener(new AdapterView.OnItemClickListener() {
            @Override
            public void onItemClick(AdapterView<?> arg0, View arg1, int arg2, long arg3) {
                Enums.OpcionesDeCuerpo _opc = Enums.OpcionesDeCuerpo.valueOf(opciones[arg2].replace(" ", "_"));
                switch (_opc) {
                    case Arranque_de_máquina:
                        HacerVisibleFrameSeleccionado(R.id.fraHoraDeArranqueMaquinaDePP);
                        break;
                    case Parada_de_máquina:
                        HacerVisibleFrameSeleccionado(R.id.fraParadaDeMaquinaDePP);
                        break;
                    case Bobinas_utilizadas:
                        HacerVisibleFrameSeleccionado(R.id.fraBobinaUtilizadaMaquinaDePP);
                        break;
                    case Bobinas_no_conforme:
                        HacerVisibleFrameSeleccionado(R.id.fraBobinaNoConformeMaquinaDePP);
                        break;
                    case Parámetros_de_máquina:
                        HacerVisibleFrameSeleccionado(R.id.fraParametrosMaquinaDePP);
                        break;
                    /*case Control_de_peso:
                        HacerVisibleFrameSeleccionado(R.id.fraControlDePesoDeMaquinaDePP);
                        break;*/
                    case Cajas_producidas:
                        HacerVisibleFrameSeleccionado(R.id.fraCajasProducidasMaquinaDePP);
                        break;
                    case Observaciones:
                        HacerVisibleFrameSeleccionado(R.id.fraObservacionDeMaquinaDePP);
                        break;
                }
            }
        });
    }

    private void ObtenerListasDeTurnosMaquinasOperadoresProductosGruposYCausasDeParada() {
        ObtenerTurnos _turnos = new ObtenerTurnos();
        ObtenerMaquinas _maquinas = new ObtenerMaquinas();
        ObtenerProductos _productos = new ObtenerProductos();
        //ObtenerOperadores _operadores = new ObtenerOperadores();
        ObtenerGruposDeCausaDeParada _gruposDeCausaDeParada = new ObtenerGruposDeCausaDeParada();
        ObtenerCausasDeParada _causasDeParadas = new ObtenerCausasDeParada();
        try {
            _turnos.execute("null");
            _maquinas.execute("4");
            _productos.execute("4");
            //_operadores.execute("4");
            _gruposDeCausaDeParada.execute("1");
            _causasDeParadas.execute("1");
            if (!_turnos.Excepcion.equals("") ||
                    !_maquinas.Excepcion.equals("") ||
                    !_productos.Excepcion.equals("") ||
                    //!_operadores.Excepcion.equals("") ||
                    !_gruposDeCausaDeParada.Excepcion.equals("")||
                    !_causasDeParadas.Excepcion.equals("")) {
                MostrarMensajeDeErrorPorPantalla(_turnos.Excepcion);
            }
        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), true);
        }
    }

    private void MostrarMensajeDeErrorPorPantalla(String pExcepcion) {
        Toast.makeText(MaquinaDePPActivity.this, pExcepcion, Toast.LENGTH_LONG).show();
    }

    private void HacerVisibleFrameSeleccionado(int pView) {
        findViewById(R.id.fraHoraDeArranqueMaquinaDePP).setVisibility(R.id.fraHoraDeArranqueMaquinaDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraParadaDeMaquinaDePP).setVisibility(R.id.fraParadaDeMaquinaDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraBobinaUtilizadaMaquinaDePP).setVisibility(R.id.fraBobinaUtilizadaMaquinaDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraBobinaNoConformeMaquinaDePP).setVisibility(R.id.fraBobinaNoConformeMaquinaDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraParametrosMaquinaDePP).setVisibility(R.id.fraParametrosMaquinaDePP == pView ? View.VISIBLE : View.GONE);
        //findViewById(R.id.fraControlDePesoDeMaquinaDePP).setVisibility(R.id.fraControlDePesoDeMaquinaDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraCajasProducidasMaquinaDePP).setVisibility(R.id.fraCajasProducidasMaquinaDePP == pView ? View.VISIBLE : View.GONE);
        findViewById(R.id.fraObservacionDeMaquinaDePP).setVisibility(R.id.fraObservacionDeMaquinaDePP == pView ? View.VISIBLE : View.GONE);
    }

    private void AgregarListenerEnBotonSalir() {
        findViewById(R.id.btnSalirDeMaquinaDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                finish();
            }
        });
    }

    private void AgregarListenerEnBotonConsultar() {
        LimpiarControles();

        findViewById(R.id.btnConsultarMaquinaDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AccionDeBotonConsultar();
            }
        });
    }

    private void LimpiarControles() {
        ((EditText) findViewById(R.id.txtHoraDeArranqueDePP)).setText("");
    }

    private void AgregarListenerEnBotonHoraDeArranque() {
        final EditText txtHoraDeParada = (EditText) findViewById(R.id.txtHoraDeArranqueDePP);
        txtHoraDeParada.setWidth(50);
        txtHoraDeParada.setBackgroundResource(R.drawable.cell_shape);
        txtHoraDeParada.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txtHoraDeParada = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int hour = mcurrentTime.get(Calendar.HOUR_OF_DAY);
                int minute = mcurrentTime.get(Calendar.MINUTE);
                _seleccionadorDeHora = new TimePickerDialog(MaquinaDePPActivity.this, new TimePickerDialog.OnTimeSetListener() {
                    @Override
                    public void onTimeSet(TimePicker timePicker, int selectedHour, int selectedMinute) {
                        timePicker.setIs24HourView(false);
                        _txtHoraDeParada.setText(
                                (selectedHour > 9 ? selectedHour : "0" + selectedHour)
                                        + ":" +
                                        (selectedMinute > 9 ? selectedMinute : "0" + selectedMinute));
                        if (_txtHoraDeParada.getText().toString().compareTo("") != 0) {
                            ActualizarBaseDeDatosConHoraDeArranqueMaquinaDePP(
                                    _txtHoraDeParada.getText().toString(),
                                    ((TextView) ((Spinner) findViewById(R.id.drpSupervisorMaquinaDePP)).getSelectedView()).getText().toString()
                            );
                        }
                    }
                }, hour, minute, false);//Yes 24 hour time
                _seleccionadorDeHora.setTitle("Seleccione la hora de arranque");
                _seleccionadorDeHora.show();
            }
        });

        final Spinner drpSupervisor = (Spinner) findViewById(R.id.drpSupervisorMaquinaDePP);
        drpSupervisor.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                if (position > 0)
                    ActualizarBaseDeDatosConHoraDeArranqueMaquinaDePP(
                            ((EditText) findViewById(R.id.txtHoraDeArranqueDePP)).getText().toString(),
                            ((TextView) ((Spinner) findViewById(R.id.drpSupervisorMaquinaDePP)).getSelectedView()).getText().toString()
                    );
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });
    }

    private void AgregarListenerEnBotonAgregarParada() {
        //// agrega el listener para agregar parada de máquina
        findViewById(R.id.btnAgregarParadaMaquinaDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeParada("", "", "", "", "");
            }
        });
    }

    private void AgregarLineaDeParada(
            final String pId, String pHoraDeParada, String pTiempoDeParada, String pGrupoDeCausa, String pCausa
    ) {
        TableRow _tr = new TableRow(this);
        LinearLayout _ll = new LinearLayout(this);

        final EditText txtHoraDeParada = new EditText(this);
        txtHoraDeParada.setBackgroundResource(R.drawable.cell_shape);
        txtHoraDeParada.setWidth(100);
        txtHoraDeParada.setTextSize(20);
        txtHoraDeParada.setText(pHoraDeParada);
        txtHoraDeParada.setFocusable(false);
        txtHoraDeParada.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txtHoraDeParada = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int hour = mcurrentTime.get(Calendar.HOUR_OF_DAY);
                int minute = mcurrentTime.get(Calendar.MINUTE);
                _seleccionadorDeHora = new TimePickerDialog(MaquinaDePPActivity.this, new TimePickerDialog.OnTimeSetListener() {
                    @Override
                    public void onTimeSet(TimePicker timePicker, int selectedHour, int selectedMinute) {
                        timePicker.setIs24HourView(false);
                        _txtHoraDeParada.setText(
                                (selectedHour > 9 ? selectedHour : "0" + selectedHour)
                                        + ":" +
                                        (selectedMinute > 9 ? selectedMinute : "0" + selectedMinute));
                        TableRow _tr = (TableRow) _txtHoraDeParada.getParent().getParent();
                        ActualizarBaseDeDatosConParadasDeMaquinaDePP(_tr);
                    }
                }, hour, minute, false);//Yes 24 hour time
                _seleccionadorDeHora.setTitle("Seleccione la hora de parada");
                _seleccionadorDeHora.show();
            }
        });
        EditText txtTiempoDeParada = new EditText(this);
        txtTiempoDeParada.setBackgroundResource(R.drawable.cell_shape);
        txtTiempoDeParada.setWidth(100);
        txtTiempoDeParada.setTextSize(20);
        txtTiempoDeParada.setText(pTiempoDeParada);
        txtTiempoDeParada.setKeyListener(new DigitsKeyListener(false, true));
        final Spinner drpGruposDeCausaDeParada = new Spinner(this);
        drpGruposDeCausaDeParada.setBackgroundResource(R.drawable.drp_cell_shape);
        drpGruposDeCausaDeParada.setMinimumWidth(350);
        List<String> _grupos = new ArrayList<>();
        for (int _grupo = 0; _grupo < ((Spinner) findViewById(R.id.drpGruposDeCausasDeParadaMaquinaDePP)).getCount(); _grupo++) {
            _grupos.add(((Spinner) findViewById(R.id.drpGruposDeCausasDeParadaMaquinaDePP)).getItemAtPosition(_grupo).toString());
        }
        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(this,
                android.R.layout.simple_spinner_item, _grupos);
        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpGruposDeCausaDeParada.setAdapter(dataAdapter);
        int _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpGruposDeCausaDeParada.getCount(); _item++) {

            if (drpGruposDeCausaDeParada.getItemAtPosition(_item).toString().compareTo(pGrupoDeCausa) == 0) {
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpGruposDeCausaDeParada.setSelection(_indiceParaSeleccionar);
        final Spinner drpCausasDeParada = new Spinner(this);
        drpCausasDeParada.setBackgroundResource(R.drawable.drp_cell_shape);
        drpCausasDeParada.setMinimumWidth(350);
        TextView txtCausaDeParada = new TextView(this);
        txtCausaDeParada.setVisibility(View.INVISIBLE);
        txtCausaDeParada.setText(pCausa);
        ImageButton btnEliminarCausaDeParada = new ImageButton(this);
        btnEliminarCausaDeParada.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarCausaDeParada.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarCausaDeParada.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeParadaDeMaquinaDePP(
                        pId
                );
            }
        });
        EditText txtId = new EditText(this);
        //txtId.setWidth(120);
        txtId.setBackgroundResource(R.drawable.cell_shape);
        txtId.setText(pId);
        txtId.setVisibility(View.INVISIBLE);

        _ll.addView(txtHoraDeParada);
        _ll.addView(txtTiempoDeParada);
        _ll.addView(drpGruposDeCausaDeParada);
        _ll.addView(drpCausasDeParada);
        _ll.addView(btnEliminarCausaDeParada);
        _ll.addView(txtId);
        _ll.addView(txtCausaDeParada);

        //// agrega los manejadores para actualizar la base de datos
        txtTiempoDeParada.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConParadasDeMaquinaDePP(_tr);
                    return true;
                }
                return false;
            }
        });
        drpGruposDeCausaDeParada.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                if(position > 0) {
                    List<String> _causas = new ArrayList<>();
                    _causas.add("...");
                    for (int _causa = 0; _causa < _causasDeParada.size(); _causa++) {
                        if (((TextView) view).getText().toString().compareTo(_causasDeParada.get(_causa).GrupoDeCausa) == 0) {
                            _causas.add(_causasDeParada.get(_causa).CausaDeParada);
                        }
                    }

                    ArrayAdapter<String> dataAdapterCausas = new ArrayAdapter<>(MaquinaDePPActivity.this,
                            android.R.layout.simple_spinner_item, _causas);
                    dataAdapterCausas.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                    drpCausasDeParada.setAdapter(dataAdapterCausas);

                    int _indiceParaSeleccionarCausa = 0;
                    LinearLayout _linParada = (LinearLayout) view.getParent().getParent();
                    for (int _item = 1; _item < drpCausasDeParada.getCount(); _item++) {
                        if (drpCausasDeParada.getItemAtPosition(_item).toString().compareTo(((TextView) _linParada.getChildAt(6)).getText().toString()) == 0) {
                            _indiceParaSeleccionarCausa = _item;
                            break;
                        }
                    }
                    drpCausasDeParada.setSelection(_indiceParaSeleccionarCausa);
                }
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });
        drpCausasDeParada.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                TableRow _tr = (TableRow) parent.getParent().getParent();
                String _causaNueva = ((TextView) view).getText().toString();
                String _causaVieja = ((TextView) ((LinearLayout) parent.getParent()).getChildAt(6)).getText().toString();
                if(_causaNueva.compareTo(_causaVieja) != 0 &&
                        position > 0) {
                    ActualizarBaseDeDatosConParadasDeMaquinaDePP(_tr);
                }
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });

        _tr.addView(_ll);

        ((TableLayout) findViewById(R.id.tblParadasMaquinaDePP)).addView(_tr,
                ((TableLayout) findViewById(R.id.tblParadasMaquinaDePP)).getChildCount() - 1);
    }

    private void AgregarListenerEnTextosDeParametros() {
        findViewById(R.id.btnGuardarParametros).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                ActualizarBaseDeDatosConParametrosDeMaquinaDePP();
            }
        });
    }

    private void AgregarListenerEnBotonDeCajasProducidas() {
        findViewById(R.id.btnCajasProducidasMaquinaDePP).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeCajasProducidasDeMaquinaDePP("", "", "", "", "");
            }
        });
    }

    private void AgregarLineaDeCajasProducidasDeMaquinaDePP(
            String pCodigoDeProducto, String pCantidad, String pProductoAnterior, String pCantidadAnterior, final String pId
    ) {
        TableRow _tr = new TableRow(this);

        final Spinner drpProductos = new Spinner(this);
        drpProductos.setMinimumWidth(120);
        drpProductos.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _productos = new ArrayList<>();
        for (int _producto = 0; _producto < ((Spinner) findViewById(R.id.drpProductosMaquinaDePP)).getCount(); _producto++) {
            _productos.add(((Spinner) findViewById(R.id.drpProductosMaquinaDePP)).getItemAtPosition(_producto).toString());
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
        EditText txtCantidad = new EditText(this);
        txtCantidad.setWidth(160);
        txtCantidad.setBackgroundResource(R.drawable.cell_shape);
        txtCantidad.setText(pCantidad);
        txtCantidad.setKeyListener(new DigitsKeyListener(false, true));
        txtCantidad.setTextSize(20);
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
        txtId.setText(pId);
        txtId.setBackgroundResource(R.drawable.cell_shape);
        txtId.setVisibility(View.INVISIBLE);
        EditText txtProductoAnterior = new EditText(this);
        txtProductoAnterior.setText(pProductoAnterior);
        txtProductoAnterior.setBackgroundResource(R.drawable.cell_shape);
        txtProductoAnterior.setVisibility(View.INVISIBLE);
        EditText txtCantidadAnterior = new EditText(this);
        txtCantidadAnterior.setText(pCantidadAnterior);
        txtCantidadAnterior.setBackgroundResource(R.drawable.cell_shape);
        txtCantidadAnterior.setVisibility(View.INVISIBLE);

        drpProductos.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                TableRow _tr = (TableRow) drpProductos.getParent();
                if (position > 0)
                    ActualizarBaseDeDatosConCajasProducidasDeMaquinaDePP(_tr);
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });
        txtCantidad.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent();
                    ActualizarBaseDeDatosConCajasProducidasDeMaquinaDePP(_tr);
                    return true;
                }
                return false;
            }
        });

        _tr.addView(drpProductos);
        _tr.addView(txtCantidad);
        _tr.addView(btnEliminarCajasProducidasDeMaquinaDePP);
        _tr.addView(txtId);
        _tr.addView(txtProductoAnterior);
        _tr.addView(txtCantidadAnterior);

        ((TableLayout) findViewById(R.id.tblCajasProducidasDeMaquinaDePP)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblCajasProducidasDeMaquinaDePP)).getChildCount()
        );
    }

    private void AgregarListenerEnObservacion() {
        findViewById(R.id.txtObservacionDeMaquinaDePP).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConObservacionDeMaquinaDePP();
                    return true;
                }
                return false;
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
            SOAP_ADDRESS = "http://intranet.zupla.com.ve/Intranet/Servicios/Operaciones/Produccion.svc";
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
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
                    CerrarVentanaDeProgreso("");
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(MaquinaDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpTurnos = (Spinner) findViewById(R.id.drpTurnosMaquinaDePP);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpTurnos.setAdapter(dataAdapter);

                        Calendar _cal = Calendar.getInstance();
                        int _turno = _cal.get(Calendar.HOUR_OF_DAY) <= 14 ? 1 :
                                (_cal.get(Calendar.HOUR_OF_DAY) >= 15 && _cal.get(Calendar.HOUR_OF_DAY) <= 22 ? 2 : 3);
                        ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).setSelection(_turno);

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
                        List<String> _lista = new ArrayList<>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(MaquinaDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpMaquinas = (Spinner) findViewById(R.id.drpMaquinasMaquinaDePP);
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
                        List<String> _lista = new ArrayList<>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(MaquinaDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpProductos = (Spinner) findViewById(R.id.drpProductosMaquinaDePP);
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
            SOAP_ACTION = "http://tempuri.org/Trabajador/ObtenerOperadores";
            OPERATION_NAME = "ObtenerOperadores";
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
                        _lista.clear();
                        _lista.add("...");
                        SimpleDateFormat _sdfHoy = new SimpleDateFormat("dd/MM/yyyy");
                        SimpleDateFormat _sdf = new SimpleDateFormat("yyyy-MM-dd");
                        //SimpleDateFormat _sdf = new SimpleDateFormat("dd/MM/yyyy");
                        Date _hoy;
                        try {
                            _hoy = _sdfHoy.parse(((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString());
                            for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                                String _temp1 = result[i].substring(result[i].indexOf("FechaDesactivacion=") + 19);
                                Date _fechaDeDesactivacion = _temp1.startsWith("null") ? _hoy : _sdf.parse(_temp1.substring(0, 10));

                                if(_hoy.compareTo(_fechaDeDesactivacion) <= 0) {
                                    String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                                    _lista.add(_temp.substring(0, _temp.indexOf(";")));
                                }
                            }

                            ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(MaquinaDePPActivity.this,
                                    android.R.layout.simple_spinner_item, _lista);
                            Spinner drpOperadores1 = (Spinner) findViewById(R.id.drpOperadores1MaquinaDePP);
                            Spinner drpOperadores2 = (Spinner) findViewById(R.id.drpOperadores2MaquinaDePP);
                            Spinner drpOperadores3 = (Spinner) findViewById(R.id.drpOperadores3MaquinaDePP);
                            Spinner drpSupervisor = (Spinner) findViewById(R.id.drpSupervisorMaquinaDePP);
                            dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                            drpOperadores1.setAdapter(dataAdapter);
                            drpOperadores2.setAdapter(dataAdapter);
                            drpOperadores3.setAdapter(dataAdapter);
                            drpSupervisor.setAdapter(dataAdapter);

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

    class ObtenerGruposDeCausaDeParada extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[500];
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Produccion/ObtenerGruposCausaParada";
            OPERATION_NAME = "ObtenerGruposCausaParada";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Produccion.svc";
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
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
                    CerrarVentanaDeProgreso("");
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<>();
                        _lista.add("Seleccione...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("CodigoGrupoCausaParada=") + 23);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<>(MaquinaDePPActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpGruposDeCausaDeParada = (Spinner) findViewById(R.id.drpGruposDeCausasDeParadaMaquinaDePP);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpGruposDeCausaDeParada.setAdapter(dataAdapter);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerCausasDeParada extends AsyncTask<String, Void, String[]> {
        public String SOAP_ACTION = "";
        public String OPERATION_NAME = "";
        public String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        public String SOAP_ADDRESS;
        private SoapObject request;
        private HttpTransportSE httpTransport;
        private SoapSerializationEnvelope envelope;
        String[] response = new String[500];
        private int _cantidadDeRegistrosDevueltos = 0;
        public String Excepcion = "";

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            SOAP_ACTION = "http://tempuri.org/Produccion/ObtenerCausasParada";
            OPERATION_NAME = "ObtenerCausasParada";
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
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
                    CerrarVentanaDeProgreso("");
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _causaDeParada = result[i].substring(result[i].indexOf("CodigoCausaParada=") + 18)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoCausaParada=") + 18).indexOf(";")) ;
                            String _grupoDeCausa = !result[i].substring(result[i].indexOf("CodigoGrupoCausaParada=") + 18).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("CodigoGrupoCausaParada=") + 23)
                                            .substring(0, result[i].substring(result[i].indexOf("CodigoGrupoCausaParada=") + 23).indexOf(";")) : "";

                            DTOCausasDeParada _causa = new DTOCausasDeParada();
                            _causa.CausaDeParada = _causaDeParada;
                            _causa.GrupoDeCausa = _grupoDeCausa;
                            _causasDeParada.add(_causa);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    private void ActualizarBaseDeDatosConHoraDeArranqueMaquinaDePP(String pHoraDeArranque, String pSupervisor) {
        ActualizarHoraDeArranqueMaquinaDePP _horaDeArranque = new ActualizarHoraDeArranqueMaquinaDePP();
        try {
            _horaDeArranque.execute(
                    ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedView()).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedView()).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedView()).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedView()).getText().toString(),
                    pHoraDeArranque,
                    pSupervisor,
                    ""
            );
            if (!_horaDeArranque.Excepcion.equals("")) {
                MostrarMensajeDeError(_horaDeArranque.Excepcion, false);
            } else {
                _lblInfo.setText("Listo");
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));
            }
        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), true);
        }
    }

    private void ActualizarBaseDeDatosConParadasDeMaquinaDePP(TableRow pTr) {
        if (((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedItemPosition() > 0
                ) &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString().equals("") &&
                !((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString().equals("") &&
                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getSelectedItemPosition() > 0 &&
                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getSelectedItemPosition() > 0
                ) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarParadasDeMaquinaDePP _paradas = new ActualizarParadasDeMaquinaDePP();
            try {
                _paradas.execute(
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getSelectedItem().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getSelectedItem().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    private void ActualizarBaseDeDatosConParametrosDeMaquinaDePP() {
        if (((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedItemPosition() > 0
                )) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarParametrosDeMaquinaDePP _parametros = new ActualizarParametrosDeMaquinaDePP();
            try {
                _parametros.execute(
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((EditText) findViewById(R.id.txtPistonSuperiorConDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtAireDeMoldeoConDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtPisadorConDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtExpulsorSopladoConDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtVacioConDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtExpulsorAdelanteConDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtExpulsorAtrasConDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtPresionDeMoldeoConDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtPresionDePisadorConDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtPistonSuperiorDescDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtAireDeMoldeoDescDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtPisadorDescDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtExpulsorSopladoDescDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtVacioDescDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtAireDeMoldeoDespuesDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtAlturaDelPistonDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtVelocidadHaciaArribaDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtVelocidadHaciaAbajoDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtUnoSuperiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtDosSuperiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtTresSuperiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCuatroSuperiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCincoSuperiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtSeisSuperiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtSieteSuperiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtOchoSuperiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtNueveSuperiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtUnoInferiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtDosInferiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtTresInferiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCuatroInferiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCincoInferiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtSeisInferiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtSieteInferiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtOchoInferiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtNueveInferiorCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtTemperaturaDeAguaCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtPresionDeAguaCalefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCargaMMDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtEsperaMMDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtVelocidadPorcentajeDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtDescargaMMDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtRodillo1DeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtRodillo2DeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtRefaccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCiclosDeArranqueDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtLongitudDeAvanceDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtVelocidadDeAvanceDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtRegulacionDeMesaDespuesDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtSectorDeMoldeoAnguloDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtHaciaAbajoAnguloDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtBascularAnguloDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtHaciaArribaAnguloDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCerrarAnguloDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtFinAnguloDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtSectorDeMoldeoVelocidadDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtHaciaAbajoVelocidadDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtBascularVelocidadDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtHaciaArribaVelocidadDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCerrarVelocidadDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtFinVelocidadDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCiclosPorMinutosDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtTiempoDeProduccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ((EditText) findViewById(R.id.txtCiclosDeProduccionDeParametrosDeMaquinaDePP)).getText().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    private void ActualizarBaseDeDatosConControlDePesoDeMaquinaDePP(TableRow pTr) {
        if (((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedItemPosition() > 0
                ) &&
                (
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItemPosition() > 0 &&
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString().compareTo("") != 0 &&
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString().compareTo("") != 0 &&
                                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString().compareTo("") != 0
                )
                ) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarControlDePesoDeMaquinaDePP _control = new ActualizarControlDePesoDeMaquinaDePP();
            try {
                //TableRow _trTermoformado = (TableRow) ((TableLayout) findViewById(R.id.tblParametrosTermoformadoraMaquinaDePP)).getChildAt(1);
                _control.execute(
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString(),
                        ((TextView) ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    private void ActualizarBaseDeDatosConCajasProducidasDeMaquinaDePP(TableRow pTr) {
        if (((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedItemPosition() > 0
                ) &&
                (
                        ((Spinner) pTr.getChildAt(0)).getSelectedItemPosition() > 0 &&
                                ((EditText) pTr.getChildAt(1)).getText().toString().compareTo("") != 0
                ) &&
                (
                        ((TextView)((Spinner) pTr.getChildAt(0)).getSelectedView()).getText().toString().compareTo(((EditText) pTr.getChildAt(4)).getText().toString()) != 0 ||
                        ((EditText) pTr.getChildAt(1)).getText().toString().compareTo(((EditText) pTr.getChildAt(5)).getText().toString()) != 0
                        )
                ) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarCajasProducidasDeMaquinaDePP _control = new ActualizarCajasProducidasDeMaquinaDePP();
            try {
                _control.execute(
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) pTr.getChildAt(0)).getSelectedView()).getText().toString(),
                        ((EditText) pTr.getChildAt(1)).getText().toString(),
                        ((EditText) pTr.getChildAt(3)).getText().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    private void ActualizarBaseDeDatosConObservacionDeMaquinaDePP() {
        if (((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString().compareTo("") != 0 &&
                ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedItemPosition() > 0 &&
                ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedItemPosition() > 0 &&
                (
                        ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedItemPosition() > 0 ||
                                ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedItemPosition() > 0
                ) &&
                !((EditText) findViewById(R.id.txtObservacionDeMaquinaDePP)).getText().toString().isEmpty()
                ) {
            ActualizarObservacionDeMaquinaDePP _actualizar = new ActualizarObservacionDeMaquinaDePP();
            try {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedView()).getText().toString(),
                        ((EditText) findViewById(R.id.txtObservacionDeMaquinaDePP)).getText().toString(),
                        ""
                );
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    class ActualizarHoraDeArranqueMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarHoraDeArranqueMaquinaDePP";
            OPERATION_NAME = "ActualizarHoraDeArranqueMaquinaDePP";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador1");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroNombreDeOperador2 = new PropertyInfo();
            _parametroNombreDeOperador2.setName("pNombreDeOperador2");
            _parametroNombreDeOperador2.setValue(params[4]);
            PropertyInfo _parametroNombreDeOperador3 = new PropertyInfo();
            _parametroNombreDeOperador3.setName("pNombreDeOperador3");
            _parametroNombreDeOperador3.setValue(params[5]);
            PropertyInfo _parametroHoraDeArranque = new PropertyInfo();
            _parametroHoraDeArranque.setName("pHoraDeArranque");
            _parametroHoraDeArranque.setValue(params[6]);
            PropertyInfo _parametroSupervisor = new PropertyInfo();
            _parametroSupervisor.setName("pSupervisor");
            _parametroSupervisor.setValue(params[7]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[8]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroNombreDeOperador2);
            request.addProperty(_parametroNombreDeOperador3);
            request.addProperty(_parametroHoraDeArranque);
            request.addProperty(_parametroSupervisor);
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

    class ActualizarParadasDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarParadasDeMaquinaDePP";
            OPERATION_NAME = "ActualizarParadasDeMaquinaDePP";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador1");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroNombreDeOperador2 = new PropertyInfo();
            _parametroNombreDeOperador2.setName("pNombreDeOperador2");
            _parametroNombreDeOperador2.setValue(params[4]);
            PropertyInfo _parametroNombreDeOperador3 = new PropertyInfo();
            _parametroNombreDeOperador3.setName("pNombreDeOperador3");
            _parametroNombreDeOperador3.setValue(params[5]);
            PropertyInfo _parametroHoraDeParada = new PropertyInfo();
            _parametroHoraDeParada.setName("pHoraDeParada");
            _parametroHoraDeParada.setValue(params[6]);
            PropertyInfo _parametroTiempoDeParada = new PropertyInfo();
            _parametroTiempoDeParada.setName("pTiempoDeParada");
            _parametroTiempoDeParada.setValue(params[7]);
            PropertyInfo _parametroGrupoDeCausa = new PropertyInfo();
            _parametroGrupoDeCausa.setName("pGrupoDeCausa");
            _parametroGrupoDeCausa.setValue(params[8]);
            PropertyInfo _parametroCausa = new PropertyInfo();
            _parametroCausa.setName("pCausa");
            _parametroCausa.setValue(params[9]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[10]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroNombreDeOperador2);
            request.addProperty(_parametroNombreDeOperador3);
            request.addProperty(_parametroHoraDeParada);
            request.addProperty(_parametroTiempoDeParada);
            request.addProperty(_parametroGrupoDeCausa);
            request.addProperty(_parametroCausa);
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

    class ActualizarParametrosDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarParametrosDeMaquinaDePP";
            OPERATION_NAME = "ActualizarParametrosDeMaquinaDePP";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador1");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroNombreDeOperador2 = new PropertyInfo();
            _parametroNombreDeOperador2.setName("pNombreDeOperador2");
            _parametroNombreDeOperador2.setValue(params[4]);
            PropertyInfo _parametroNombreDeOperador3 = new PropertyInfo();
            _parametroNombreDeOperador3.setName("pNombreDeOperador3");
            _parametroNombreDeOperador3.setValue(params[5]);
            PropertyInfo _parametroPistonSuperiorCon = new PropertyInfo();
            _parametroPistonSuperiorCon.setName("pPistonSuperiorCon");
            _parametroPistonSuperiorCon.setValue(params[6]);
            PropertyInfo _parametroAireDeMoldeoCon = new PropertyInfo();
            _parametroAireDeMoldeoCon.setName("pAireDeMoldeoCon");
            _parametroAireDeMoldeoCon.setValue(params[7]);
            PropertyInfo _parametroPisadorCon = new PropertyInfo();
            _parametroPisadorCon.setName("pPisadorCon");
            _parametroPisadorCon.setValue(params[8]);
            PropertyInfo _parametroExpulsorSopladoCon = new PropertyInfo();
            _parametroExpulsorSopladoCon.setName("pExpulsorSopladoCon");
            _parametroExpulsorSopladoCon.setValue(params[9]);
            PropertyInfo _parametroVacioCon = new PropertyInfo();
            _parametroVacioCon.setName("pVacioCon");
            _parametroVacioCon.setValue(params[10]);
            PropertyInfo _parametroExpulsorAdelanteCon = new PropertyInfo();
            _parametroExpulsorAdelanteCon.setName("pExpulsorAdelanteCon");
            _parametroExpulsorAdelanteCon.setValue(params[11]);
            PropertyInfo _parametroExpulsorAtrasCon = new PropertyInfo();
            _parametroExpulsorAtrasCon.setName("pExpulsorAtrasCon");
            _parametroExpulsorAtrasCon.setValue(params[12]);
            PropertyInfo _parametroPresionDeMoldeoCon = new PropertyInfo();
            _parametroPresionDeMoldeoCon.setName("pPresionDeMoldeoCon");
            _parametroPresionDeMoldeoCon.setValue(params[13]);
            PropertyInfo _parametroPresionDePisadorCon = new PropertyInfo();
            _parametroPresionDePisadorCon.setName("pPresionDePisadorCon");
            _parametroPresionDePisadorCon.setValue(params[14]);
            PropertyInfo _parametroPistonSuperiorDesc = new PropertyInfo();
            _parametroPistonSuperiorDesc.setName("pPistonSuperiorDesc");
            _parametroPistonSuperiorDesc.setValue(params[15]);
            PropertyInfo _parametroAireDeMoldeoDesc = new PropertyInfo();
            _parametroAireDeMoldeoDesc.setName("pAireDeMoldeoDesc");
            _parametroAireDeMoldeoDesc.setValue(params[16]);
            PropertyInfo _parametroPisadorDesc = new PropertyInfo();
            _parametroPisadorDesc.setName("pPisadorDesc");
            _parametroPisadorDesc.setValue(params[17]);
            PropertyInfo _parametroExpulsorSopladoDesc = new PropertyInfo();
            _parametroExpulsorSopladoDesc.setName("pExpulsorSopladoDesc");
            _parametroExpulsorSopladoDesc.setValue(params[18]);
            PropertyInfo _parametroVacioDesc = new PropertyInfo();
            _parametroVacioDesc.setName("pVacioDesc");
            _parametroVacioDesc.setValue(params[19]);
            PropertyInfo _parametroAireDeMoldeoDespues = new PropertyInfo();
            _parametroAireDeMoldeoDespues.setName("pAireDeMoldeoDespues");
            _parametroAireDeMoldeoDespues.setValue(params[20]);
            PropertyInfo _parametroAlturaDelPiston = new PropertyInfo();
            _parametroAlturaDelPiston.setName("pAlturaDelPiston");
            _parametroAlturaDelPiston.setValue(params[21]);
            PropertyInfo _parametroVelocidadHaciaArriba = new PropertyInfo();
            _parametroVelocidadHaciaArriba.setName("pVelocidadHaciaArriba");
            _parametroVelocidadHaciaArriba.setValue(params[22]);
            PropertyInfo _parametroVelocidadHaciaAbajo = new PropertyInfo();
            _parametroVelocidadHaciaAbajo.setName("pVelocidadHaciaAbajo");
            _parametroVelocidadHaciaAbajo.setValue(params[23]);
            PropertyInfo _parametroUnoSuperiorCalefaccion = new PropertyInfo();
            _parametroUnoSuperiorCalefaccion.setName("pUnoSuperiorCalefaccion");
            _parametroUnoSuperiorCalefaccion.setValue(params[24]);
            PropertyInfo _parametroDosSuperiorCalefaccion = new PropertyInfo();
            _parametroDosSuperiorCalefaccion.setName("pDosSuperiorCalefaccion");
            _parametroDosSuperiorCalefaccion.setValue(params[25]);
            PropertyInfo _parametroTresSuperiorCalefaccion = new PropertyInfo();
            _parametroTresSuperiorCalefaccion.setName("pTresSuperiorCalefaccion");
            _parametroTresSuperiorCalefaccion.setValue(params[26]);
            PropertyInfo _parametroCuatroSuperiorCalefaccion = new PropertyInfo();
            _parametroCuatroSuperiorCalefaccion.setName("pCuatroSuperiorCalefaccion");
            _parametroCuatroSuperiorCalefaccion.setValue(params[27]);
            PropertyInfo _parametroCincoSuperiorCalefaccion = new PropertyInfo();
            _parametroCincoSuperiorCalefaccion.setName("pCincoSuperiorCalefaccion");
            _parametroCincoSuperiorCalefaccion.setValue(params[28]);
            PropertyInfo _parametroSeisSuperiorCalefaccion = new PropertyInfo();
            _parametroSeisSuperiorCalefaccion.setName("pSeisSuperiorCalefaccion");
            _parametroSeisSuperiorCalefaccion.setValue(params[29]);
            PropertyInfo _parametroSieteSuperiorCalefaccion = new PropertyInfo();
            _parametroSieteSuperiorCalefaccion.setName("pSieteSuperiorCalefaccion");
            _parametroSieteSuperiorCalefaccion.setValue(params[30]);
            PropertyInfo _parametroOchoSuperiorCalefaccion = new PropertyInfo();
            _parametroOchoSuperiorCalefaccion.setName("pOchoSuperiorCalefaccion");
            _parametroOchoSuperiorCalefaccion.setValue(params[31]);
            PropertyInfo _parametroNueveSuperiorCalefaccion = new PropertyInfo();
            _parametroNueveSuperiorCalefaccion.setName("pNueveSuperiorCalefaccion");
            _parametroNueveSuperiorCalefaccion.setValue(params[32]);
            PropertyInfo _parametroUnoInferiorCalefaccion = new PropertyInfo();
            _parametroUnoInferiorCalefaccion.setName("pUnoInferiorCalefaccion");
            _parametroUnoInferiorCalefaccion.setValue(params[33]);
            PropertyInfo _parametroDosInferiorCalefaccion = new PropertyInfo();
            _parametroDosInferiorCalefaccion.setName("pDosInferiorCalefaccion");
            _parametroDosInferiorCalefaccion.setValue(params[34]);
            PropertyInfo _parametroTresInferiorCalefaccion = new PropertyInfo();
            _parametroTresInferiorCalefaccion.setName("pTresInferiorCalefaccion");
            _parametroTresInferiorCalefaccion.setValue(params[35]);
            PropertyInfo _parametroCuatroInferiorCalefaccion = new PropertyInfo();
            _parametroCuatroInferiorCalefaccion.setName("pCuatroInferiorCalefaccion");
            _parametroCuatroInferiorCalefaccion.setValue(params[36]);
            PropertyInfo _parametroCincoInferiorCalefaccion = new PropertyInfo();
            _parametroCincoInferiorCalefaccion.setName("pCincoInferiorCalefaccion");
            _parametroCincoInferiorCalefaccion.setValue(params[37]);
            PropertyInfo _parametroSeisInferiorCalefaccion = new PropertyInfo();
            _parametroSeisInferiorCalefaccion.setName("pSeisInferiorCalefaccion");
            _parametroSeisInferiorCalefaccion.setValue(params[38]);
            PropertyInfo _parametroSieteInferiorCalefaccion = new PropertyInfo();
            _parametroSieteInferiorCalefaccion.setName("pSieteInferiorCalefaccion");
            _parametroSieteInferiorCalefaccion.setValue(params[39]);
            PropertyInfo _parametroOchoInferiorCalefaccion = new PropertyInfo();
            _parametroOchoInferiorCalefaccion.setName("pOchoInferiorCalefaccion");
            _parametroOchoInferiorCalefaccion.setValue(params[40]);
            PropertyInfo _parametroNueveInferiorCalefaccion = new PropertyInfo();
            _parametroNueveInferiorCalefaccion.setName("pNueveInferiorCalefaccion");
            _parametroNueveInferiorCalefaccion.setValue(params[41]);
            PropertyInfo _parametroTemperaturaDeAguaCalefaccion = new PropertyInfo();
            _parametroTemperaturaDeAguaCalefaccion.setName("pTemperaturaDeAguaCalefaccion");
            _parametroTemperaturaDeAguaCalefaccion.setValue(params[42]);
            PropertyInfo _parametroPresionDeAguaCalefaccion = new PropertyInfo();
            _parametroPresionDeAguaCalefaccion.setName("pPresionDeAguaCalefaccion");
            _parametroPresionDeAguaCalefaccion.setValue(params[43]);
            PropertyInfo _parametroCargaMM = new PropertyInfo();
            _parametroCargaMM.setName("pCargaMM");
            _parametroCargaMM.setValue(params[44]);
            PropertyInfo _parametroEsperaMM = new PropertyInfo();
            _parametroEsperaMM.setName("pEsperaMM");
            _parametroEsperaMM.setValue(params[45]);
            PropertyInfo _parametroVelocidadPorcentaje = new PropertyInfo();
            _parametroVelocidadPorcentaje.setName("pVelocidadPorcentaje");
            _parametroVelocidadPorcentaje.setValue(params[46]);
            PropertyInfo _parametroDescargaMM = new PropertyInfo();
            _parametroDescargaMM.setName("pDescargaMM");
            _parametroDescargaMM.setValue(params[47]);
            PropertyInfo _parametroRodillo1 = new PropertyInfo();
            _parametroRodillo1.setName("pRodillo1");
            _parametroRodillo1.setValue(params[48]);
            PropertyInfo _parametroRodillo2 = new PropertyInfo();
            _parametroRodillo2.setName("pRodillo2");
            _parametroRodillo2.setValue(params[49]);
            PropertyInfo _parametroRefaccion = new PropertyInfo();
            _parametroRefaccion.setName("pRefaccion");
            _parametroRefaccion.setValue(params[50]);
            PropertyInfo _parametroCiclosDeArranque = new PropertyInfo();
            _parametroCiclosDeArranque.setName("pCiclosDeArranque");
            _parametroCiclosDeArranque.setValue(params[51]);
            PropertyInfo _parametroLongitudDeAvance = new PropertyInfo();
            _parametroLongitudDeAvance.setName("pLongitudDeAvance");
            _parametroLongitudDeAvance.setValue(params[52]);
            PropertyInfo _parametroVelocidadDeAvance = new PropertyInfo();
            _parametroVelocidadDeAvance.setName("pVelocidadDeAvance");
            _parametroVelocidadDeAvance.setValue(params[53]);
            PropertyInfo _parametroRegulacionDeMesaDespues = new PropertyInfo();
            _parametroRegulacionDeMesaDespues.setName("pRegulacionDeMesaDespues");
            _parametroRegulacionDeMesaDespues.setValue(params[54]);
            PropertyInfo _parametroSectorDeMoldeoAngulo = new PropertyInfo();
            _parametroSectorDeMoldeoAngulo.setName("pSectorDeMoldeoAngulo");
            _parametroSectorDeMoldeoAngulo.setValue(params[55]);
            PropertyInfo _parametroHaciaAbajoAngulo = new PropertyInfo();
            _parametroHaciaAbajoAngulo.setName("pHaciaAbajoAngulo");
            _parametroHaciaAbajoAngulo.setValue(params[56]);
            PropertyInfo _parametroBascularAngulo = new PropertyInfo();
            _parametroBascularAngulo.setName("pBascularAngulo");
            _parametroBascularAngulo.setValue(params[57]);
            PropertyInfo _parametroHaciaArribaAngulo = new PropertyInfo();
            _parametroHaciaArribaAngulo.setName("pHaciaArribaAngulo");
            _parametroHaciaArribaAngulo.setValue(params[58]);
            PropertyInfo _parametroCerrarAngulo = new PropertyInfo();
            _parametroCerrarAngulo.setName("pCerrarAngulo");
            _parametroCerrarAngulo.setValue(params[59]);
            PropertyInfo _parametroFinAngulo = new PropertyInfo();
            _parametroFinAngulo.setName("pFinAngulo");
            _parametroFinAngulo.setValue(params[60]);
            PropertyInfo _parametroSectorDeMoldeoVelocidad = new PropertyInfo();
            _parametroSectorDeMoldeoVelocidad.setName("pSectorDeMoldeoVelocidad");
            _parametroSectorDeMoldeoVelocidad.setValue(params[61]);
            PropertyInfo _parametroHaciaAbajoVelocidad = new PropertyInfo();
            _parametroHaciaAbajoVelocidad.setName("pHaciaAbajoVelocidad");
            _parametroHaciaAbajoVelocidad.setValue(params[62]);
            PropertyInfo _parametroBascularVelocidad = new PropertyInfo();
            _parametroBascularVelocidad.setName("pBascularVelocidad");
            _parametroBascularVelocidad.setValue(params[63]);
            PropertyInfo _parametroHaciaArribaVelocidad = new PropertyInfo();
            _parametroHaciaArribaVelocidad.setName("pHaciaArribaVelocidad");
            _parametroHaciaArribaVelocidad.setValue(params[64]);
            PropertyInfo _parametroCerrarVelocidad = new PropertyInfo();
            _parametroCerrarVelocidad.setName("pCerrarVelocidad");
            _parametroCerrarVelocidad.setValue(params[65]);
            PropertyInfo _parametroFinVelocidad = new PropertyInfo();
            _parametroFinVelocidad.setName("pFinVelocidad");
            _parametroFinVelocidad.setValue(params[66]);
            PropertyInfo _parametroCiclosPorMinutos = new PropertyInfo();
            _parametroCiclosPorMinutos.setName("pCiclosPorMinutos");
            _parametroCiclosPorMinutos.setValue(params[67]);
            PropertyInfo _parametroTiempoDeProduccion = new PropertyInfo();
            _parametroTiempoDeProduccion.setName("pTiempoDeProduccion");
            _parametroTiempoDeProduccion.setValue(params[68]);
            PropertyInfo _parametroCiclosDeProduccion = new PropertyInfo();
            _parametroCiclosDeProduccion.setName("pCiclosDeProduccion");
            _parametroCiclosDeProduccion.setValue(params[69]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[70]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroNombreDeOperador2);
            request.addProperty(_parametroNombreDeOperador3);
            request.addProperty(_parametroPistonSuperiorCon);
            request.addProperty(_parametroAireDeMoldeoCon);
            request.addProperty(_parametroPisadorCon);
            request.addProperty(_parametroExpulsorSopladoCon);
            request.addProperty(_parametroVacioCon);
            request.addProperty(_parametroExpulsorAdelanteCon);
            request.addProperty(_parametroExpulsorAtrasCon);
            request.addProperty(_parametroPresionDeMoldeoCon);
            request.addProperty(_parametroPresionDePisadorCon);
            request.addProperty(_parametroPistonSuperiorDesc);
            request.addProperty(_parametroAireDeMoldeoDesc);
            request.addProperty(_parametroPisadorDesc);
            request.addProperty(_parametroExpulsorSopladoDesc);
            request.addProperty(_parametroVacioDesc);
            request.addProperty(_parametroAireDeMoldeoDespues);
            request.addProperty(_parametroAlturaDelPiston);
            request.addProperty(_parametroVelocidadHaciaArriba);
            request.addProperty(_parametroVelocidadHaciaAbajo);
            request.addProperty(_parametroUnoSuperiorCalefaccion);
            request.addProperty(_parametroDosSuperiorCalefaccion);
            request.addProperty(_parametroTresSuperiorCalefaccion);
            request.addProperty(_parametroCuatroSuperiorCalefaccion);
            request.addProperty(_parametroCincoSuperiorCalefaccion);
            request.addProperty(_parametroSeisSuperiorCalefaccion);
            request.addProperty(_parametroSieteSuperiorCalefaccion);
            request.addProperty(_parametroOchoSuperiorCalefaccion);
            request.addProperty(_parametroNueveSuperiorCalefaccion);
            request.addProperty(_parametroUnoInferiorCalefaccion);
            request.addProperty(_parametroDosInferiorCalefaccion);
            request.addProperty(_parametroTresInferiorCalefaccion);
            request.addProperty(_parametroCuatroInferiorCalefaccion);
            request.addProperty(_parametroCincoInferiorCalefaccion);
            request.addProperty(_parametroSeisInferiorCalefaccion);
            request.addProperty(_parametroSieteInferiorCalefaccion);
            request.addProperty(_parametroOchoInferiorCalefaccion);
            request.addProperty(_parametroNueveInferiorCalefaccion);
            request.addProperty(_parametroTemperaturaDeAguaCalefaccion);
            request.addProperty(_parametroPresionDeAguaCalefaccion);
            request.addProperty(_parametroCargaMM);
            request.addProperty(_parametroEsperaMM);
            request.addProperty(_parametroVelocidadPorcentaje);
            request.addProperty(_parametroDescargaMM);
            request.addProperty(_parametroRodillo1);
            request.addProperty(_parametroRodillo2);
            request.addProperty(_parametroRefaccion);
            request.addProperty(_parametroCiclosDeArranque);
            request.addProperty(_parametroLongitudDeAvance);
            request.addProperty(_parametroVelocidadDeAvance);
            request.addProperty(_parametroRegulacionDeMesaDespues);
            request.addProperty(_parametroSectorDeMoldeoAngulo);
            request.addProperty(_parametroHaciaAbajoAngulo);
            request.addProperty(_parametroBascularAngulo);
            request.addProperty(_parametroHaciaArribaAngulo);
            request.addProperty(_parametroCerrarAngulo);
            request.addProperty(_parametroFinAngulo);
            request.addProperty(_parametroSectorDeMoldeoVelocidad);
            request.addProperty(_parametroHaciaAbajoVelocidad);
            request.addProperty(_parametroBascularVelocidad);
            request.addProperty(_parametroHaciaArribaVelocidad);
            request.addProperty(_parametroCerrarVelocidad);
            request.addProperty(_parametroFinVelocidad);
            request.addProperty(_parametroCiclosPorMinutos);
            request.addProperty(_parametroTiempoDeProduccion);
            request.addProperty(_parametroCiclosDeProduccion);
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
                        if (_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ActualizarControlDePesoDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador1");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroNombreDeOperador2 = new PropertyInfo();
            _parametroNombreDeOperador2.setName("pNombreDeOperador2");
            _parametroNombreDeOperador2.setValue(params[4]);
            PropertyInfo _parametroNombreDeOperador3 = new PropertyInfo();
            _parametroNombreDeOperador3.setName("pNombreDeOperador3");
            _parametroNombreDeOperador3.setValue(params[5]);
            PropertyInfo _pesaje = new PropertyInfo();
            _pesaje.setName("pPesaje");
            _pesaje.setValue(params[6]);
            PropertyInfo _codigoDeProducto = new PropertyInfo();
            _codigoDeProducto.setName("pCodigoDeProducto");
            _codigoDeProducto.setValue(params[7]);
            PropertyInfo _horaDeMuestra = new PropertyInfo();
            _horaDeMuestra.setName("pHoraDeMuestra");
            _horaDeMuestra.setValue(params[8]);
            PropertyInfo _vasosPorEstuche = new PropertyInfo();
            _vasosPorEstuche.setName("pVasosPorEstuche");
            _vasosPorEstuche.setValue(params[9]);
            PropertyInfo _pesoDeCaja = new PropertyInfo();
            _pesoDeCaja.setName("pPesoDeCaja");
            _pesoDeCaja.setValue(params[10]);
            /*PropertyInfo _observacion = new PropertyInfo();
            _observacion.setName("pObservacion");
            _observacion.setValue(params[11]);*/
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[11]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroNombreDeOperador2);
            request.addProperty(_parametroNombreDeOperador3);
            request.addProperty(_pesaje);
            request.addProperty(_codigoDeProducto);
            request.addProperty(_horaDeMuestra);
            request.addProperty(_vasosPorEstuche);
            request.addProperty(_pesoDeCaja);
            //request.addProperty(_observacion);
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
                        if (_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ActualizarCajasProducidasDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarCajasProducidasDeMaquinaDePP";
            OPERATION_NAME = "ActualizarCajasProducidasDeMaquinaDePP";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador1");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroNombreDeOperador2 = new PropertyInfo();
            _parametroNombreDeOperador2.setName("pNombreDeOperador2");
            _parametroNombreDeOperador2.setValue(params[4]);
            PropertyInfo _parametroNombreDeOperador3 = new PropertyInfo();
            _parametroNombreDeOperador3.setName("pNombreDeOperador3");
            _parametroNombreDeOperador3.setValue(params[5]);
            PropertyInfo _codigoDeProducto = new PropertyInfo();
            _codigoDeProducto.setName("pCodigoDeProducto");
            _codigoDeProducto.setValue(params[6]);
            PropertyInfo _cantidad = new PropertyInfo();
            _cantidad.setName("pCantidad");
            _cantidad.setValue(params[7]);
            PropertyInfo _id = new PropertyInfo();
            _id.setName("pId");
            _id.setValue(params[8]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[9]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroNombreDeOperador2);
            request.addProperty(_parametroNombreDeOperador3);
            request.addProperty(_codigoDeProducto);
            request.addProperty(_cantidad);
            request.addProperty(_id);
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
                        if (_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ActualizarObservacionDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarObservacionDeMaquinaDePP";
            OPERATION_NAME = "ActualizarObservacionDeMaquinaDePP";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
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
            request.addProperty(_parametroCodigoDeMaquina);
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

    class ObtenerHoraDeArranqueParametrosObservacionDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerHoraDeArranqueParametrosObservacionDeMaquinaDePP";
            OPERATION_NAME = "ObtenerHoraDeArranqueParametrosObservacionDeMaquinaDePP";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            /*PropertyInfo _parametroNombreDeOperador1 = new PropertyInfo();
            _parametroNombreDeOperador1.setName("pNombreDeOperador1");
            _parametroNombreDeOperador1.setValue(params[3]);
            PropertyInfo _parametroNombreDeOperador2 = new PropertyInfo();
            _parametroNombreDeOperador2.setName("pNombreDeOperador2");
            _parametroNombreDeOperador2.setValue(params[4]);
            PropertyInfo _parametroNombreDeOperador3 = new PropertyInfo();
            _parametroNombreDeOperador3.setName("pNombreDeOperador3");
            _parametroNombreDeOperador3.setValue(params[5]);*/

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            /*request.addProperty(_parametroNombreDeOperador1);
            request.addProperty(_parametroNombreDeOperador2);
            request.addProperty(_parametroNombreDeOperador3);*/

            try {
                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                response = x.toString();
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
                        ((EditText) findViewById(R.id.txtHoraDeArranqueDePP)).setText(
                                !(response.substring(response.indexOf("HoraDeArranque=") + 15).startsWith("anyType") || response.substring(response.indexOf("HoraDeArranque=") + 15).startsWith("null")) ?
                                        response.substring(response.indexOf("HoraDeArranque=") + 15)
                                                .substring(0, response.substring(response.indexOf("HoraDeArranque=") + 15).indexOf(";")).substring(0, 5) : ""
                        );
                        ((EditText) findViewById(R.id.txtCiclosPorMinutosDeParametrosDeMaquinaDePP)).setText(
                                !(response.substring(response.indexOf("CiclosPorMinuto=") + 16).startsWith("anyType") || response.substring(response.indexOf("CiclosPorMinuto=") + 16).startsWith("null")) ?
                                        response.substring(response.indexOf("CiclosPorMinuto=") + 16)
                                                .substring(0, response.substring(response.indexOf("CiclosPorMinuto=") + 16).indexOf(";")) : ""
                        );
                        ((EditText) findViewById(R.id.txtTiempoDeProduccionDeParametrosDeMaquinaDePP)).setText(
                                !(response.substring(response.indexOf("TiempoDeProduccion=") + 19).startsWith("anyType") || response.substring(response.indexOf("TiempoDeProduccion=") + 19).startsWith("null")) ?
                                        response.substring(response.indexOf("TiempoDeProduccion=") + 19)
                                                .substring(0, response.substring(response.indexOf("TiempoDeProduccion=") + 19).indexOf(";")) : ""
                        );
                        ((EditText) findViewById(R.id.txtCiclosDeProduccionDeParametrosDeMaquinaDePP)).setText(
                                !(response.substring(response.indexOf("CiclosDeProduccion=") + 19).startsWith("anyType") || response.substring(response.indexOf("CiclosDeProduccion=") + 19).startsWith("null")) ?
                                        response.substring(response.indexOf("CiclosDeProduccion=") + 19)
                                                .substring(0, response.substring(response.indexOf("CiclosDeProduccion=") + 19).indexOf(";")) : ""
                        );
                        String _x1 = response.substring(response.indexOf("Observacion=") + 12);
                        String _x2 = _x1.substring(0, response.substring(response.indexOf("Observacion=") + 12).indexOf(";"));
                        String _x3 = !(response.substring(response.indexOf("Observacion=") + 12).startsWith("anyType") || response.substring(response.indexOf("Observacion=") + 12).startsWith("null")) ?
                                response.substring(response.indexOf("Observacion=") + 12)
                                        .substring(0, response.substring(response.indexOf("Observacion=") + 12).indexOf(";")) : "";
                        ((EditText) findViewById(R.id.txtObservacionDeMaquinaDePP)).setText(
                                !(response.substring(response.indexOf("Observacion=") + 12).startsWith("anyType") || response.substring(response.indexOf("Observacion=") + 12).startsWith("null")) ?
                                        response.substring(response.indexOf("Observacion=") + 12)
                                                .substring(0, response.substring(response.indexOf("Observacion=") + 12).indexOf(";")) : ""
                        );
                        ((EditText) findViewById(R.id.txtPistonSuperiorConDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "PistonSuperiorCon"));
                        ((EditText) findViewById(R.id.txtAireDeMoldeoConDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "AireDeMoldeoCon"));
                        ((EditText) findViewById(R.id.txtPisadorConDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "PisadorCon"));
                        ((EditText) findViewById(R.id.txtExpulsorSopladoConDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "ExpulsorSopladoCon"));
                        ((EditText) findViewById(R.id.txtVacioConDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "VacioCon"));
                        ((EditText) findViewById(R.id.txtExpulsorAdelanteConDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "ExpulsorAdelanteCon"));
                        ((EditText) findViewById(R.id.txtExpulsorAtrasConDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "ExpulsorAtrasCon"));
                        ((EditText) findViewById(R.id.txtPresionDeMoldeoConDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "PresionDeMoldeoCon"));
                        ((EditText) findViewById(R.id.txtPresionDePisadorConDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "PresionDePisadorCon"));
                        ((EditText) findViewById(R.id.txtPistonSuperiorDescDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "PistonSuperiorDesc"));
                        ((EditText) findViewById(R.id.txtAireDeMoldeoDescDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "AireDeMoldeoDesc"));
                        ((EditText) findViewById(R.id.txtPisadorDescDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "PisadorDesc"));
                        ((EditText) findViewById(R.id.txtExpulsorSopladoDescDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "ExpulsorSopladoDesc"));
                        ((EditText) findViewById(R.id.txtVacioDescDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "VacioDesc"));
                        ((EditText) findViewById(R.id.txtAireDeMoldeoDespuesDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "AireDeMoldeoDespues"));
                        ((EditText) findViewById(R.id.txtAlturaDelPistonDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "AlturaDelPiston"));
                        ((EditText) findViewById(R.id.txtVelocidadHaciaArribaDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "VelocidadHaciaArriba"));
                        ((EditText) findViewById(R.id.txtVelocidadHaciaAbajoDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "VelocidadHaciaAbajo"));
                        ((EditText) findViewById(R.id.txtUnoSuperiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "UnoSuperiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtDosSuperiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "DosSuperiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtTresSuperiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "TresSuperiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtCuatroSuperiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "CuatroSuperiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtCincoSuperiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "CincoSuperiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtSeisSuperiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "SeisSuperiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtSieteSuperiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "SieteSuperiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtOchoSuperiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "OchoSuperiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtNueveSuperiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "NueveSuperiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtUnoInferiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "UnoInferiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtDosInferiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "DosInferiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtTresInferiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "TresInferiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtCuatroInferiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "CuatroInferiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtCincoInferiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "CincoInferiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtSeisInferiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "SeisInferiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtSieteInferiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "SieteInferiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtOchoInferiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "OchoInferiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtNueveInferiorCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "NueveInferiorCalefaccion"));
                        ((EditText) findViewById(R.id.txtTemperaturaDeAguaCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "TemperaturaDeAguaCalefaccion"));
                        ((EditText) findViewById(R.id.txtPresionDeAguaCalefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "PresionDeAguaCalefaccion"));
                        ((EditText) findViewById(R.id.txtCargaMMDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "CargaMM"));
                        ((EditText) findViewById(R.id.txtEsperaMMDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "EsperaMM"));
                        ((EditText) findViewById(R.id.txtVelocidadPorcentajeDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "VelocidadPorcentaje"));
                        ((EditText) findViewById(R.id.txtDescargaMMDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "DescargaMM"));
                        ((EditText) findViewById(R.id.txtRodillo1DeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "Rodillo1"));
                        ((EditText) findViewById(R.id.txtRodillo2DeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "Rodillo2"));
                        ((EditText) findViewById(R.id.txtRefaccionDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "Refaccion"));
                        ((EditText) findViewById(R.id.txtCiclosDeArranqueDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "CiclosDeArranque"));
                        ((EditText) findViewById(R.id.txtLongitudDeAvanceDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "LongitudDeAvance"));
                        ((EditText) findViewById(R.id.txtVelocidadDeAvanceDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "VelocidadDeAvance"));
                        ((EditText) findViewById(R.id.txtRegulacionDeMesaDespuesDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "RegulacionDeMesaDespues"));
                        ((EditText) findViewById(R.id.txtSectorDeMoldeoAnguloDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "SectorDeMoldeoAngulo"));
                        ((EditText) findViewById(R.id.txtHaciaAbajoAnguloDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "HaciaAbajoAngulo"));
                        ((EditText) findViewById(R.id.txtBascularAnguloDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "BascularAngulo"));
                        ((EditText) findViewById(R.id.txtHaciaArribaAnguloDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "HaciaArribaAngulo"));
                        ((EditText) findViewById(R.id.txtCerrarAnguloDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "CerrarAngulo"));
                        ((EditText) findViewById(R.id.txtFinAnguloDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "FinAngulo"));
                        ((EditText) findViewById(R.id.txtSectorDeMoldeoVelocidadDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "SectorDeMoldeoVelocidad"));
                        ((EditText) findViewById(R.id.txtHaciaAbajoVelocidadDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "HaciaAbajoVelocidad"));
                        ((EditText) findViewById(R.id.txtBascularVelocidadDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "BascularVelocidad"));
                        ((EditText) findViewById(R.id.txtHaciaArribaVelocidadDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "HaciaArribaVelocidad"));
                        ((EditText) findViewById(R.id.txtCerrarVelocidadDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "CerrarVelocidad"));
                        ((EditText) findViewById(R.id.txtFinVelocidadDeParametrosDeMaquinaDePP)).setText(ObtenerVariable(response, "FinVelocidad"));

                        String _operador1 = !(response.substring(response.indexOf("Operador1=") + 10).startsWith("anyType") || response.substring(response.indexOf("Operador1=") + 10).startsWith("null")) ?
                                response.substring(response.indexOf("Operador1=") + 10)
                                        .substring(0, response.substring(response.indexOf("Operador1=") + 10).indexOf(";")) : "...";
                        String _operador2 = !(response.substring(response.indexOf("Operador2=") + 10).startsWith("anyType") || response.substring(response.indexOf("Operador2=") + 10).startsWith("null")) ?
                                response.substring(response.indexOf("Operador2=") + 10)
                                        .substring(0, response.substring(response.indexOf("Operador2=") + 10).indexOf(";")) : "...";
                        String _operador3 = !(response.substring(response.indexOf("Operador3=") + 10).startsWith("anyType") || response.substring(response.indexOf("Operador3=") + 10).startsWith("null")) ?
                                response.substring(response.indexOf("Operador3=") + 10)
                                        .substring(0, response.substring(response.indexOf("Operador3=") + 10).indexOf(";")) : "...";
                        String _supervisor = !(response.substring(response.indexOf("Supervisor=") + 11).startsWith("anyType") || response.substring(response.indexOf("Supervisor=") + 11).startsWith("null")) ?
                                response.substring(response.indexOf("Supervisor=") + 11)
                                        .substring(0, response.substring(response.indexOf("Supervisor=") + 11).indexOf(";")) : "...";
                        int _posicion;
                        for (_posicion = 0; _posicion < _lista.size(); _posicion++ ) {
                            if(_lista.get(_posicion).compareTo(_operador1) == 0) {
                                break;
                            }
                        }
                        ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).setSelection(_posicion);
                        for (_posicion = 0; _posicion < _lista.size(); _posicion++ ) {
                            if(_lista.get(_posicion).compareTo(_operador2) == 0) {
                                break;
                            }
                        }
                        ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).setSelection(_posicion);
                        for (_posicion = 0; _posicion < _lista.size(); _posicion++ ) {
                            if(_lista.get(_posicion).compareTo(_operador3) == 0) {
                                break;
                            }
                        }
                        ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).setSelection(_posicion);
                        for (_posicion = 0; _posicion < _lista.size(); _posicion++ ) {
                            if(_lista.get(_posicion).compareTo(_supervisor) == 0) {
                                break;
                            }
                        }
                        ((Spinner) findViewById(R.id.drpSupervisorMaquinaDePP)).setSelection(_posicion);

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerParadasDeMaquinaDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerParadasDeMaquinaDePP";
            OPERATION_NAME = "ObtenerParadasDeMaquinaDePP";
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
            PropertyInfo _parametroCodigoDeMaquina = new PropertyInfo();
            _parametroCodigoDeMaquina.setName("pCodigoDeMaquina");
            _parametroCodigoDeMaquina.setValue(params[2]);
            /*PropertyInfo _parametroNombreDeOperador1 = new PropertyInfo();
            _parametroNombreDeOperador1.setName("pNombreDeOperador1");
            _parametroNombreDeOperador1.setValue(params[3]);
            PropertyInfo _parametroNombreDeOperador2 = new PropertyInfo();
            _parametroNombreDeOperador2.setName("pNombreDeOperador2");
            _parametroNombreDeOperador2.setValue(params[4]);
            PropertyInfo _parametroNombreDeOperador3 = new PropertyInfo();
            _parametroNombreDeOperador3.setName("pNombreDeOperador3");
            _parametroNombreDeOperador3.setValue(params[5]);*/

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            /*request.addProperty(_parametroNombreDeOperador1);
            request.addProperty(_parametroNombreDeOperador2);
            request.addProperty(_parametroNombreDeOperador3);*/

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
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblParadasMaquinaDePP)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblParadasMaquinaDePP)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblParadasMaquinaDePP)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblParadasMaquinaDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblParadasMaquinaDePP)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblParadasMaquinaDePP)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));
                            String _horaDePArada = result[i].substring(result[i].indexOf("HoraDeParada=") + 13)
                                    .substring(0, result[i].substring(result[i].indexOf("HoraDeParada=") + 13).indexOf(";") - 3);
                            String _tiempoDeParada = result[i].substring(result[i].indexOf("TiempoDeParada=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("TiempoDeParada=") + 15).indexOf(";"));
                            String _grupoDeCausa = result[i].substring(result[i].indexOf("GrupoDeCausa=") + 13)
                                    .substring(0, result[i].substring(result[i].indexOf("GrupoDeCausa=") + 13).indexOf(";"));
                            String _causa = result[i].substring(result[i].indexOf("CausasDeParada=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("CausasDeParada=") + 15).indexOf(";"));

                            AgregarLineaDeParada(
                                    _id,
                                    _horaDePArada,
                                    _tiempoDeParada,
                                    _grupoDeCausa,
                                    _causa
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

    class ObtenerCajasProducidasDeMaquinaDePP extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerCajasProducidasDeMaquinaDePP";
            OPERATION_NAME = "ObtenerCajasProducidasDeMaquinaDePP";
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
                _llamadasAServiciosWEB -= 1;
                if(_llamadasAServiciosWEB <= 0)
                    CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblCajasProducidasDeMaquinaDePP)).getChildAt(0);

                        ((TableLayout) findViewById(R.id.tblCajasProducidasDeMaquinaDePP)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblCajasProducidasDeMaquinaDePP)).addView(_trHeader);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _codigoDeProducto = result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                            String _cantidad = !result[i].substring(result[i].indexOf("TotalDeCajas=") + 13).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("TotalDeCajas=") + 13)
                                    .substring(0, result[i].substring(result[i].indexOf("TotalDeCajas=") + 13).indexOf(";")) : "";
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));

                            AgregarLineaDeCajasProducidasDeMaquinaDePP(
                                    _codigoDeProducto,
                                    _cantidad,
                                    _codigoDeProducto,
                                    _cantidad,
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

    private void BorrarRegistroDeControlDePesoDeMaquinaDePP(String pId, String pPesaje) {
        if (!pId.equals("")) {
            String _exp;
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarControlDePesoDeMaquinaDePP _controlDePeso = new BorrarControlDePesoDeMaquinaDePP();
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

    private void BorrarRegistroDeCajasProducidasDeMaquinaDePP(String pId) {
        if (!pId.equals("")) {
            String _exp;
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarCajasProducidasDeMaquinaDePP _controlDePeso = new BorrarCajasProducidasDeMaquinaDePP();
            try {
                _controlDePeso.execute(pId);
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

    private void BorrarRegistroDeParadaDeMaquinaDePP(String pId) {
        if (!pId.equals("")) {
            String _exp;
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarParadaDeMaquinaDePP _parada = new BorrarParadaDeMaquinaDePP();
            try {
                _parada.execute(pId);
                if (!_parada.Excepcion.equals("")) {
                    _exp = _parada.Excepcion;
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

    class BorrarControlDePesoDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/BorrarCajasProducidasDeMaquinaDePP";
            OPERATION_NAME = "BorrarCajasProducidasDeMaquinaDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Termoformado.svc";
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

    class BorrarParadaDeMaquinaDePP extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/BorrarParadaDeMaquinaDePP";
            OPERATION_NAME = "BorrarParadaDeMaquinaDePP";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Polipropileno/Termoformado.svc";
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

    class DTOCausasDeParada {
        public String GrupoDeCausa;
        public String CausaDeParada;
    }
    
    private String ObtenerVariable(String pResponse, String pNombreDeLaVariable) {
        return !(pResponse.substring(pResponse.indexOf(pNombreDeLaVariable + "=") + (pNombreDeLaVariable.length() + 1)).startsWith("anyType") || pResponse.substring(pResponse.indexOf(pNombreDeLaVariable + "=") + (pNombreDeLaVariable.length() + 1)).startsWith("null"))
                ?
                pResponse.substring(pResponse.indexOf(pNombreDeLaVariable + "=") + (pNombreDeLaVariable.length() + 1))
                        .substring(0, pResponse.substring(pResponse.indexOf(pNombreDeLaVariable + "=") + (pNombreDeLaVariable.length() + 1)).indexOf(";")) : "";
    }

    private void AccionDeBotonConsultar() {
        if (((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedItemPosition() <= 0 ||
                ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedItemPosition() <= 0)
            return;

        /*ObtenerOperadores _operadores = new ObtenerOperadores();
        try {
            _operadores.execute("4");
            if (!_operadores.Excepcion.equals("")) {
                MostrarMensajeDeErrorPorPantalla(_operadores.Excepcion);
            }
        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), true);
        }*/

        String _exp = "";

        String _fecha = ((EditText) findViewById(R.id.txtFechaMaquinaDePP)).getText().toString();
        String _turno = ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePP)).getSelectedView()).getText().toString();
        String _maquina = ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePP)).getSelectedView()).getText().toString();
                /*String _operador1 = ((TextView) ((Spinner) findViewById(R.id.drpOperadores1MaquinaDePP)).getSelectedView()).getText().toString();
                String _operador2 = ((TextView) ((Spinner) findViewById(R.id.drpOperadores2MaquinaDePP)).getSelectedView()).getText().toString();
                String _operador3 = ((TextView) ((Spinner) findViewById(R.id.drpOperadores3MaquinaDePP)).getSelectedView()).getText().toString();*/

        _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
        _lblInfo.setText("Actualizando...");
        //// obtener datos del día, turno y laminadora especificado
        ObtenerHoraDeArranqueParametrosObservacionDeMaquinaDePP _horaDeArranque = new ObtenerHoraDeArranqueParametrosObservacionDeMaquinaDePP();
        ObtenerParadasDeMaquinaDePP _paradas = new ObtenerParadasDeMaquinaDePP();
        ObtenerBobinasUtilizadasDeMaquinaDePP _bobinasUtilizadas = new ObtenerBobinasUtilizadasDeMaquinaDePP();
        ObtenerBobinasNoConformeDeMaquinaDePP _bobinasNoConformes = new ObtenerBobinasNoConformeDeMaquinaDePP();
        //ObtenerControlDePesoDeMaquinaDePP _pesos = new ObtenerControlDePesoDeMaquinaDePP();
        ObtenerCajasProducidasDeMaquinaDePP _cajasProducidas = new ObtenerCajasProducidasDeMaquinaDePP();
        try {
            _horaDeArranque.execute(_fecha, _turno, _maquina);
            _bobinasUtilizadas.execute(_fecha, _turno, _maquina);
            _bobinasNoConformes.execute(_fecha, _turno, _maquina);
            _paradas.execute(_fecha, _turno, _maquina);
            //_pesos.execute(_fecha, _turno, _maquina);
            _cajasProducidas.execute(_fecha, _turno, _maquina);
            if (!_horaDeArranque.Excepcion.equals("") ||
                    !_paradas.Excepcion.equals("") ||
                    !_bobinasUtilizadas.Excepcion.equals("") ||
                    !_bobinasNoConformes.Excepcion.equals("") ||
                    //!_pesos.Excepcion.equals("") ||
                    !_cajasProducidas.Excepcion.equals("")) {
                _exp = _horaDeArranque.Excepcion + "-||-" +
                        _paradas.Excepcion + "-||-" +
                        _bobinasUtilizadas.Excepcion + "-||-" +
                        _bobinasNoConformes.Excepcion + "-||-" +
                        //_pesos.Excepcion + "-||-" +
                        _cajasProducidas.Excepcion;
                MostrarMensajeDeError(_exp, false);
            } else {
                _lblInfo.setText("Listo");
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));
            }
        } catch (Exception ex) {
            MostrarMensajeDeError(_exp, true);
        }
    }
}