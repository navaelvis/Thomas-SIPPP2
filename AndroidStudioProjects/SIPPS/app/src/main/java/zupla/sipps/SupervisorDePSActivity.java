package zupla.sipps;

import android.app.Activity;
import android.app.DatePickerDialog;
import android.app.ProgressDialog;
import android.app.TimePickerDialog;
import android.content.Context;
import android.os.AsyncTask;
import android.os.Bundle;
import android.os.Handler;
import android.text.Editable;
import android.text.InputType;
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

public class SupervisorDePSActivity extends Activity {
    private Handler mHandler = new Handler();
    private DatePickerDialog fromDatePickerDialog;
    private SimpleDateFormat dateFormatter;
    private TimePickerDialog _seleccionadorDeHora;
    private final String[] opciones = {
            "Bobinas",
            "Cajas producidas",
            "Cajas por empacador",
            "Paradas",
            "Ausencias",
            "Inventario de bobinas"
    };
    TextView _lblInfo;
    List<DTOCajasporEmpacador> _cajasPorEmpacadores;
    ProgressDialog _ventanaDeProgreso;
    int _llamadasAServiciosWEB = 0;
    boolean _empleadoEnAusenciallenadaPorBotonConsultar = true;
    boolean _tipoDeAusenciaEnAusenciallenadaPorBotonConsultar = true;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_supervisior_de_ps);
        _lblInfo = (TextView) findViewById(R.id.lblInfo);
        _cajasPorEmpacadores = new ArrayList<DTOCajasporEmpacador>();
        _ventanaDeProgreso = new ProgressDialog(this, R.style.TemaVentanaDeProgreso);
        dateFormatter = new SimpleDateFormat("dd/MM/yyyy", Locale.US);

        //// agrega el listener para que se muestre el datePicker
        ((EditText) findViewById(R.id.txtFechaSupervisorDePS)).setOnClickListener(new View.OnClickListener() {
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
                ((EditText) findViewById(R.id.txtFechaSupervisorDePS)).setText(dateFormatter.format(newDate.getTime()));
            }
        },newCalendar.get(Calendar.YEAR), newCalendar.get(Calendar.MONTH), newCalendar.get(Calendar.DAY_OF_MONTH));


        ObtenerListasDeTurnosMaquinasYProductos();
        EstablecerFechaTurnoPorDefecto();
        AgregarListenerEnBotonSalir();
        AgregarListenerEnBotonConsultar();
        HacerInvisibleLosFrames();
        CargarLaListaDeOpcionesYSusAcciones();
        AgregarListenerEnBotonConsultar();
        AgregarListenerEnBotonAgregarAusencia();
        AgregarListenerEnBotonValidarDatos();
    }

    private void ObtenerListasDeTurnosMaquinasYProductos() {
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

        ObtenerProductos _productos = new ObtenerProductos();
        try {
            _productos.execute(new String[]{ "1" });
            if(_productos.Excepcion != "") {
                MostrarMensajeDeErrorPorPantalla(_productos.Excepcion);
            }
        } catch (Exception ex) {

        }

        ObtenerEmpacadores _empacadores = new ObtenerEmpacadores();
        try {
            _empacadores.execute(new String[]{ "1" });
            if(_empacadores.Excepcion != "") {
                MostrarMensajeDeErrorPorPantalla(_productos.Excepcion);
            }
        } catch (Exception ex) {

        }

        ObtenerTiposDeAusencias _tiposDeAusencia = new ObtenerTiposDeAusencias();
        try {
            _tiposDeAusencia.execute(new String[]{ "1" });
            if(_tiposDeAusencia.Excepcion != "") {
                MostrarMensajeDeErrorPorPantalla(_productos.Excepcion);
            }
        } catch (Exception ex) {

        }
    }

    private void EstablecerFechaTurnoPorDefecto() {
        Calendar _cal = Calendar.getInstance();
        if(_cal.get(Calendar.HOUR_OF_DAY) <= 6) {
            ((EditText) findViewById(R.id.txtFechaSupervisorDePS)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1)) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        }
        else {
            ((EditText) findViewById(R.id.txtFechaSupervisorDePS)).setText(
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

    private void HacerInvisibleLosFrames(){
        ((FrameLayout) findViewById(R.id.fraSupervisorBobinaDePS)).setVisibility(View.INVISIBLE);
        ((FrameLayout) findViewById(R.id.fraSupervisorCajasProducidasDePS)).setVisibility(View.INVISIBLE);
        ((FrameLayout) findViewById(R.id.fraSupervisorCajasPorEmpacadorDePS)).setVisibility(View.INVISIBLE);
        ((FrameLayout) findViewById(R.id.fraSupervisorParadasDePS)).setVisibility(View.INVISIBLE);
        ((FrameLayout) findViewById(R.id.fraSupervisorAusenciasDePS)).setVisibility(View.INVISIBLE);
    }

    private void CargarLaListaDeOpcionesYSusAcciones() {
        final ListView lstOpciones = (ListView) findViewById(R.id.lstOpcionesDeSupervisorDePS);

        lstOpciones.setAdapter(new ArrayAdapter<String>(this, R.layout.item_de_lista_de_opciones, android.R.id.text1, opciones));
        lstOpciones.setOnItemClickListener(new AdapterView.OnItemClickListener() {
            @Override
            public void onItemClick(AdapterView<?> arg0, View arg1, int arg2, long arg3) {
                Enums.OpcionesDeCuerpo _opc = Enums.OpcionesDeCuerpo.valueOf(opciones[arg2].replace(" ", "_"));
                switch (_opc) {
                    case Bobinas:
                        HacerVisibleFrameSeleccionado(R.id.fraSupervisorBobinaDePS);
                        break;
                    case Cajas_producidas:
                        HacerVisibleFrameSeleccionado(R.id.fraSupervisorCajasProducidasDePS);
                        break;
                    case Cajas_por_empacador:
                        HacerVisibleFrameSeleccionado(R.id.fraSupervisorCajasPorEmpacadorDePS);
                        break;
                    case Paradas:
                        HacerVisibleFrameSeleccionado(R.id.fraSupervisorParadasDePS);
                        break;
                    case Ausencias:
                        HacerVisibleFrameSeleccionado(R.id.fraSupervisorAusenciasDePS);
                        break;
                    case Inventario_de_bobinas:
                        HacerVisibleFrameSeleccionado(R.id.fraSupervisorInventarioDeBobinasDePS);
                        break;
                }
            }
        });
    }

    private void AgregarListenerEnBotonConsultar() {
        ((Button) findViewById(R.id.btnConsultarSupervisorDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String _exp = "";
                _empleadoEnAusenciallenadaPorBotonConsultar = true;
                _tipoDeAusenciaEnAusenciallenadaPorBotonConsultar = true;
                _cajasPorEmpacadores.clear();

                TableRow _header = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePSEmpacador)).getChildAt(0);
                ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePSEmpacador)).removeAllViews();
                ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePSEmpacador)).addView(_header);

                String _fecha = ((EditText) findViewById(R.id.txtFechaSupervisorDePS)).getText().toString();
                String _turno = ((TextView) ((Spinner) findViewById(R.id.drpTurnosSupervisorDePS)).getSelectedView()).getText().toString();

                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                //// obtener datos del día, turno y laminadora especificado
                ObtenerDatosParaSupervisorDePS _datos = new ObtenerDatosParaSupervisorDePS();
                ObtenerInventarioDeBobinasDeSupervisorDePS _bobinas = new ObtenerInventarioDeBobinasDeSupervisorDePS();
                //ObtenerBobinasDeSupervisorDePS _bobinas = new ObtenerBobinasDeSupervisorDePS();
                //ObtenerCajasSelladasDeSupervisorDePS _pesosPromedio = new ObtenerCajasSelladasDeSupervisorDePS();
                //ObtenerCajasPorEmpacadoreSupervisorDePS _cajasPorEmpacador = new ObtenerCajasPorEmpacadoreSupervisorDePS();
                //ObtenerParadasDeMaquinaDeSupervisorDePS _paradas = new ObtenerParadasDeMaquinaDeSupervisorDePS();
                //ObtenerAusenciasDeSupervisorDePS _ausencias = new ObtenerAusenciasDeSupervisorDePS();
                try {
                    _datos.execute(_fecha, _turno);
                    _bobinas.execute(_fecha);
                    /*_pesosPromedio.execute(new String[]{
                            _fecha,
                            _turno
                    });
                    _cajasPorEmpacador.execute(new String[]{
                            _fecha,
                            _turno
                    });
                    _paradas.execute(new String[]{
                            _fecha,
                            _turno
                    });
                    _ausencias.execute(new String[]{
                            _fecha,
                            _turno
                    });*/
                } catch (Exception ex) {
                    MostrarMensajeDeError(_exp, true);
                }
            }
        });
    }

    private void AgregarLineaDeBobina(String pNumero, String pCodigoDeProducto,
                                      String pHoraInicio, String pHoraFin, String pAnchoDeLamina, String pPesoDeBobina,
                                      String pMuestra1ExtIzq, String pMuestra1Cen, String pMuestra1ExtDer,
                                      String pMuestra2ExtIzq, String pMuestra2Cen, String pMuestra2ExtDer,
                                      String pMuestra3ExtIzq, String pMuestra3Cen, String pMuestra3ExtDer,
                                      final String pCodigoDeBobina){
        TableRow _tr = new TableRow(SupervisorDePSActivity.this);
        LinearLayout _ll = new LinearLayout(SupervisorDePSActivity.this);

        Button btnNumero = new Button(SupervisorDePSActivity.this);
        btnNumero.setBackgroundResource(R.drawable.boton_selecionador_en_tabla);
        btnNumero.setText("->");
        EditText txtNumero = new EditText(SupervisorDePSActivity.this);
        txtNumero.setWidth(50);
        txtNumero.setBackgroundResource(R.drawable.cell_shape);
        txtNumero.setInputType(InputType.TYPE_CLASS_NUMBER);
        txtNumero.setText(pNumero);
        txtNumero.setTextSize(20);
        Spinner drpProductos = new Spinner(SupervisorDePSActivity.this);
        drpProductos.setMinimumWidth(120);
        drpProductos.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _productos = new ArrayList<String>();
        for (int _producto = 0; _producto < ((Spinner) findViewById(R.id.drpProductosDeSupervisorDePS)).getCount(); _producto++) {
            _productos.add(((Spinner) findViewById(R.id.drpProductosDeSupervisorDePS)).getItemAtPosition(_producto).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<String>(SupervisorDePSActivity.this,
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
        EditText txtHoraInicio = new EditText(SupervisorDePSActivity.this);
        txtHoraInicio.setWidth(70);
        txtHoraInicio.setBackgroundResource(R.drawable.cell_shape);
        txtHoraInicio.setFocusable(false);
        txtHoraInicio.setText(pHoraInicio);
        txtHoraInicio.setTextSize(20);
        EditText txtHoraFin = new EditText(SupervisorDePSActivity.this);
        txtHoraFin.setWidth(70);
        txtHoraFin.setBackgroundResource(R.drawable.cell_shape);
        txtHoraFin.setFocusable(false);
        txtHoraFin.setText(pHoraFin);
        txtHoraFin.setTextSize(20);
        EditText txtAnchoDeLamina = new EditText(SupervisorDePSActivity.this);
        txtAnchoDeLamina.setWidth(80);
        txtAnchoDeLamina.setBackgroundResource(R.drawable.cell_shape);
        txtAnchoDeLamina.setKeyListener(new DigitsKeyListener(false, true));
        txtAnchoDeLamina.setText(pAnchoDeLamina);
        txtAnchoDeLamina.setTextSize(20);
        EditText txtPesoDeBobina = new EditText(SupervisorDePSActivity.this);
        txtPesoDeBobina.setWidth(80);
        txtPesoDeBobina.setBackgroundResource(R.drawable.cell_shape);
        txtPesoDeBobina.setKeyListener(new DigitsKeyListener(false, true));
        txtPesoDeBobina.setText(pPesoDeBobina);
        txtPesoDeBobina.setTextSize(20);
        EditText txtEspesorLaminaExtremoIzq1 = new EditText(SupervisorDePSActivity.this);
        txtEspesorLaminaExtremoIzq1.setWidth(66);
        txtEspesorLaminaExtremoIzq1.setBackgroundResource(R.drawable.cell_shape_gray);
        txtEspesorLaminaExtremoIzq1.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoIzq1.setText(pMuestra1ExtIzq);
        txtEspesorLaminaExtremoIzq1.setTextSize(20);
        EditText txtEspesorLaminaExtremoCentro1 = new EditText(SupervisorDePSActivity.this);
        txtEspesorLaminaExtremoCentro1.setWidth(66);
        txtEspesorLaminaExtremoCentro1.setBackgroundResource(R.drawable.cell_shape_gray);
        txtEspesorLaminaExtremoCentro1.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoCentro1.setText(pMuestra1Cen);
        txtEspesorLaminaExtremoCentro1.setTextSize(20);
        EditText txtEspesorLaminaExtremoDer1 = new EditText(SupervisorDePSActivity.this);
        txtEspesorLaminaExtremoDer1.setWidth(66);
        txtEspesorLaminaExtremoDer1.setBackgroundResource(R.drawable.cell_shape_gray);
        txtEspesorLaminaExtremoDer1.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoDer1.setText(pMuestra1ExtDer);
        txtEspesorLaminaExtremoDer1.setTextSize(20);
        EditText txtEspesorLaminaExtremoIzq2 = new EditText(SupervisorDePSActivity.this);
        txtEspesorLaminaExtremoIzq2.setWidth(66);
        txtEspesorLaminaExtremoIzq2.setBackgroundResource(R.drawable.cell_shape);
        txtEspesorLaminaExtremoIzq2.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoIzq2.setText(pMuestra2ExtIzq);
        txtEspesorLaminaExtremoIzq2.setTextSize(20);
        EditText txtEspesorLaminaExtremoCentro2 = new EditText(SupervisorDePSActivity.this);
        txtEspesorLaminaExtremoCentro2.setWidth(66);
        txtEspesorLaminaExtremoCentro2.setBackgroundResource(R.drawable.cell_shape);
        txtEspesorLaminaExtremoCentro2.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoCentro2.setText(pMuestra2Cen);
        txtEspesorLaminaExtremoCentro2.setTextSize(20);
        EditText txtEspesorLaminaExtremoDer2 = new EditText(SupervisorDePSActivity.this);
        txtEspesorLaminaExtremoDer2.setWidth(66);
        txtEspesorLaminaExtremoDer2.setBackgroundResource(R.drawable.cell_shape);
        txtEspesorLaminaExtremoDer2.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoDer2.setText(pMuestra2ExtDer);
        txtEspesorLaminaExtremoDer2.setTextSize(20);
        EditText txtEspesorLaminaExtremoIzq3 = new EditText(SupervisorDePSActivity.this);
        txtEspesorLaminaExtremoIzq3.setWidth(66);
        txtEspesorLaminaExtremoIzq3.setBackgroundResource(R.drawable.cell_shape_gray);
        txtEspesorLaminaExtremoIzq3.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoIzq3.setText(pMuestra3ExtIzq);
        txtEspesorLaminaExtremoIzq3.setTextSize(20);
        EditText txtEspesorLaminaExtremoCentro3 = new EditText(SupervisorDePSActivity.this);
        txtEspesorLaminaExtremoCentro3.setWidth(66);
        txtEspesorLaminaExtremoCentro3.setBackgroundResource(R.drawable.cell_shape_gray);
        txtEspesorLaminaExtremoCentro3.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoCentro3.setText(pMuestra3Cen);
        txtEspesorLaminaExtremoCentro3.setTextSize(20);
        EditText txtEspesorLaminaExtremoDer3 = new EditText(SupervisorDePSActivity.this);
        txtEspesorLaminaExtremoDer3.setWidth(66);
        txtEspesorLaminaExtremoDer3.setBackgroundResource(R.drawable.cell_shape_gray);
        txtEspesorLaminaExtremoDer3.setKeyListener(new DigitsKeyListener(false, true));
        txtEspesorLaminaExtremoDer3.setText(pMuestra3ExtDer);
        txtEspesorLaminaExtremoDer3.setTextSize(20);

        TextView txtCodigoBobina = new TextView(SupervisorDePSActivity.this);
        txtCodigoBobina.setVisibility(View.GONE);
        txtCodigoBobina.setText(pCodigoDeBobina);
        txtCodigoBobina.setWidth(1);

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

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblBobinasDeSupervisorDePS)).addView(
                _tr);
    }

    private void AgregarLineaDeInventarioDeBobinaDePS(String pCodigoDeProducto, String pCantidad, String pPesoTotal){
        TableRow _tr = new TableRow(this);
        LinearLayout _ll = new LinearLayout(SupervisorDePSActivity.this);

        Button btnNumero = new Button(SupervisorDePSActivity.this);
        btnNumero.setBackgroundResource(R.drawable.boton_selecionador_en_tabla);
        btnNumero.setWidth(60);
        btnNumero.setText("->");
        btnNumero.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                String _fecha = ((EditText) findViewById(R.id.txtFechaSupervisorDePS)).getText().toString();
                LinearLayout _ll = (LinearLayout) view.getParent();

                ObtenerInventarioDeBobinasPorProductoDeSupervisorDePS _bobinas = new ObtenerInventarioDeBobinasPorProductoDeSupervisorDePS();
                try {
                    _bobinas.execute(_fecha, ((EditText)_ll.getChildAt(1)).getText().toString());
                } catch (Exception ex) {
                    MostrarMensajeDeError(ex.getMessage(), true);
                }
            }
        });
        EditText txtCodigoDeProducto = new EditText(SupervisorDePSActivity.this);
        txtCodigoDeProducto.setWidth(220);
        txtCodigoDeProducto.setBackgroundResource(R.drawable.cell_shape);
        txtCodigoDeProducto.setFocusable(false);
        txtCodigoDeProducto.setText(pCodigoDeProducto);
        txtCodigoDeProducto.setTextSize(20);
        EditText txtCantidad = new EditText(SupervisorDePSActivity.this);
        txtCantidad.setWidth(100);
        txtCantidad.setBackgroundResource(R.drawable.cell_shape);
        txtCantidad.setFocusable(false);
        txtCantidad.setText(pCantidad);
        txtCantidad.setTextSize(20);
        EditText txtPesoTotal = new EditText(SupervisorDePSActivity.this);
        txtPesoTotal.setWidth(100);
        txtPesoTotal.setBackgroundResource(R.drawable.cell_shape);
        txtPesoTotal.setFocusable(false);
        txtPesoTotal.setText(pPesoTotal);
        txtPesoTotal.setTextSize(20);

        _ll.addView(btnNumero);
        _ll.addView(txtCodigoDeProducto);
        _ll.addView(txtCantidad);
        _ll.addView(txtPesoTotal);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblSupervisorInventarioDeBobinasDePS)).addView(
                _tr);
    }

    private void AgregarLineaDeInventarioDeBobinaPorProductoDePS(String pFechaDeBobina, String pNumeroDeBobina, String pPeso){
        TableRow _tr = new TableRow(this);
        LinearLayout _ll = new LinearLayout(SupervisorDePSActivity.this);

        EditText txtFechaDeBobina = new EditText(SupervisorDePSActivity.this);
        txtFechaDeBobina.setWidth(220);
        txtFechaDeBobina.setBackgroundResource(R.drawable.cell_shape);
        txtFechaDeBobina.setFocusable(false);
        txtFechaDeBobina.setText(pFechaDeBobina);
        txtFechaDeBobina.setTextSize(20);
        EditText txtNumeroDeBobina = new EditText(SupervisorDePSActivity.this);
        txtNumeroDeBobina.setWidth(160);
        txtNumeroDeBobina.setBackgroundResource(R.drawable.cell_shape);
        txtNumeroDeBobina.setFocusable(false);
        txtNumeroDeBobina.setText(pNumeroDeBobina);
        txtNumeroDeBobina.setTextSize(20);
        EditText txtPeso = new EditText(SupervisorDePSActivity.this);
        txtPeso.setWidth(160);
        txtPeso.setBackgroundResource(R.drawable.cell_shape);
        txtPeso.setFocusable(false);
        txtPeso.setText(pPeso);
        txtPeso.setTextSize(20);

        _ll.addView(txtFechaDeBobina);
        _ll.addView(txtNumeroDeBobina);
        _ll.addView(txtPeso);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblSupervisorDetalleDeInventarioDeBobinasDePS)).addView(
                _tr);
    }

    private void AgregarListenerEnBotonAgregarAusencia() {
        ((Button) findViewById(R.id.btnAgregarAusenciaDeSupervisorDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeAusencia("", "", "");
            }
        });
    }

    private void AgregarListenerEnBotonValidarDatos() {
        ((Button) findViewById(R.id.btnValidarDatosDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                ValidarDatos();
            }
        });
    }

    private void HacerVisibleFrameSeleccionado(int pView){
        ((FrameLayout) findViewById(R.id.fraSupervisorBobinaDePS)).setVisibility(R.id.fraSupervisorBobinaDePS == pView ? View.VISIBLE : View.GONE);
        ((FrameLayout) findViewById(R.id.fraSupervisorCajasProducidasDePS)).setVisibility(R.id.fraSupervisorCajasProducidasDePS == pView ? View.VISIBLE : View.GONE);
        ((FrameLayout) findViewById(R.id.fraSupervisorCajasPorEmpacadorDePS)).setVisibility(R.id.fraSupervisorCajasPorEmpacadorDePS == pView ? View.VISIBLE : View.GONE);
        ((FrameLayout) findViewById(R.id.fraSupervisorParadasDePS)).setVisibility(R.id.fraSupervisorParadasDePS == pView ? View.VISIBLE : View.GONE);
        ((FrameLayout) findViewById(R.id.fraSupervisorAusenciasDePS)).setVisibility(R.id.fraSupervisorAusenciasDePS == pView ? View.VISIBLE : View.GONE);
        ((FrameLayout) findViewById(R.id.fraSupervisorInventarioDeBobinasDePS)).setVisibility(R.id.fraSupervisorInventarioDeBobinasDePS == pView ? View.VISIBLE : View.GONE);
    }

    private void AgregarLineaDePesoPromedio(
            String pCodigoDeMaquina, String pCodigoDeProducto,
            String pPeso1, String pPeso2, String pPeso3, String pPeso4, String pPeso5,
            String pPeso6, String pPeso7, String pPeso8, String pPeso9, String pPeso10,
            String pTotalDeCajas
    ) {
        TableRow _tr = new TableRow(SupervisorDePSActivity.this);
        LinearLayout _ll = new LinearLayout(SupervisorDePSActivity.this);

        Spinner drpMaquinas = new Spinner(SupervisorDePSActivity.this);
        drpMaquinas.setMinimumWidth(140);
        drpMaquinas.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _maquinas = new ArrayList<String>();
        for (int _maquina = 0; _maquina < ((Spinner) findViewById(R.id.drpMaquinasDeSupervisorDePS)).getCount(); _maquina++) {
            _maquinas.add(((Spinner) findViewById(R.id.drpMaquinasDeSupervisorDePS)).getItemAtPosition(_maquina).toString());
        }
        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(SupervisorDePSActivity.this,
                android.R.layout.simple_spinner_item, _maquinas);
        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpMaquinas.setAdapter(dataAdapter);
        int _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpMaquinas.getCount(); _item++) {
            if ( drpMaquinas.getItemAtPosition(_item).toString().compareTo(pCodigoDeMaquina) == 0){
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpMaquinas.setSelection(_indiceParaSeleccionar);
        Spinner drpProductos = new Spinner(SupervisorDePSActivity.this);
        drpProductos.setMinimumWidth(180);
        drpProductos.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _productos = new ArrayList<String>();
        for (int _producto = 0; _producto < ((Spinner) findViewById(R.id.drpProductosDeSupervisorDePS)).getCount(); _producto++) {
            _productos.add(((Spinner) findViewById(R.id.drpProductosDeSupervisorDePS)).getItemAtPosition(_producto).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<String>(SupervisorDePSActivity.this,
                android.R.layout.simple_spinner_item, _productos);
        dataAdapter2.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpProductos.setAdapter(dataAdapter2);
        _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpProductos.getCount(); _item++) {
            if ( drpProductos.getItemAtPosition(_item).toString().compareTo(pCodigoDeProducto) == 0){
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpProductos.setSelection(_indiceParaSeleccionar);
        EditText txtPeso1 = new EditText(SupervisorDePSActivity.this);
        txtPeso1.setWidth(63);
        txtPeso1.setBackgroundResource(R.drawable.cell_shape);
        txtPeso1.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso1.setText(pPeso1);
        txtPeso1.setTextSize(20);
        EditText txtPeso2 = new EditText(SupervisorDePSActivity.this);
        txtPeso2.setWidth(63);
        txtPeso2.setBackgroundResource(R.drawable.cell_shape);
        txtPeso2.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso2.setText(pPeso2);
        txtPeso2.setTextSize(20);
        EditText txtPeso3 = new EditText(SupervisorDePSActivity.this);
        txtPeso3.setWidth(63);
        txtPeso3.setBackgroundResource(R.drawable.cell_shape);
        txtPeso3.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso3.setText(pPeso3);
        txtPeso3.setTextSize(20);
        EditText txtPeso4 = new EditText(SupervisorDePSActivity.this);
        txtPeso4.setWidth(63);
        txtPeso4.setBackgroundResource(R.drawable.cell_shape);
        txtPeso4.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso4.setText(pPeso4);
        txtPeso4.setTextSize(20);
        EditText txtPeso5 = new EditText(SupervisorDePSActivity.this);
        txtPeso5.setWidth(63);
        txtPeso5.setBackgroundResource(R.drawable.cell_shape);
        txtPeso5.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso5.setText(pPeso5);
        txtPeso5.setTextSize(20);
        EditText txtPeso6 = new EditText(SupervisorDePSActivity.this);
        txtPeso6.setWidth(63);
        txtPeso6.setBackgroundResource(R.drawable.cell_shape);
        txtPeso6.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso6.setText(pPeso6);
        txtPeso6.setTextSize(20);
        EditText txtPeso7 = new EditText(SupervisorDePSActivity.this);
        txtPeso7.setWidth(63);
        txtPeso7.setBackgroundResource(R.drawable.cell_shape);
        txtPeso7.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso7.setText(pPeso7);
        txtPeso7.setTextSize(20);
        EditText txtPeso8 = new EditText(SupervisorDePSActivity.this);
        txtPeso8.setWidth(63);
        txtPeso8.setBackgroundResource(R.drawable.cell_shape);
        txtPeso8.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso8.setText(pPeso8);
        txtPeso8.setTextSize(20);
        EditText txtPeso9 = new EditText(SupervisorDePSActivity.this);
        txtPeso9.setWidth(63);
        txtPeso9.setBackgroundResource(R.drawable.cell_shape);
        txtPeso9.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso9.setText(pPeso9);
        txtPeso9.setTextSize(20);
        EditText txtPeso10 = new EditText(SupervisorDePSActivity.this);
        txtPeso10.setWidth(75);
        txtPeso10.setBackgroundResource(R.drawable.cell_shape);
        txtPeso10.setKeyListener(new DigitsKeyListener(false, true));
        txtPeso10.setText(pPeso10);
        txtPeso10.setTextSize(20);
        EditText txtTotalCajas = new EditText(SupervisorDePSActivity.this);
        txtTotalCajas.setWidth(100);
        txtTotalCajas.setBackgroundResource(R.drawable.cell_shape_gray);
        txtTotalCajas.setKeyListener(new DigitsKeyListener(false, true));
        txtTotalCajas.setText(pTotalDeCajas);
        txtTotalCajas.setTextSize(20);

        /*txtPeso1.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConCajasSelladasDeSupervisorDePS(_tr);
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
                    ActualizarBaseDeDatosConCajasSelladasDeSupervisorDePS(_tr);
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
                    ActualizarBaseDeDatosConCajasSelladasDeSupervisorDePS(_tr);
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
                    ActualizarBaseDeDatosConCajasSelladasDeSupervisorDePS(_tr);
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
                    ActualizarBaseDeDatosConCajasSelladasDeSupervisorDePS(_tr);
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
                    ActualizarBaseDeDatosConCajasSelladasDeSupervisorDePS(_tr);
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
                    ActualizarBaseDeDatosConCajasSelladasDeSupervisorDePS(_tr);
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
                    ActualizarBaseDeDatosConCajasSelladasDeSupervisorDePS(_tr);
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
                    ActualizarBaseDeDatosConCajasSelladasDeSupervisorDePS(_tr);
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
                    ActualizarBaseDeDatosConCajasSelladasDeSupervisorDePS(_tr);
                    return true;
                }
                return false;
            }
        });*/
        txtTotalCajas.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() == KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConTotalDeCajasSupervisorDePS(_tr);

                    int _sumaTotalCajas = 0;
                    for (int _fila = 1; _fila < ((TableLayout) findViewById(R.id.tblSupervisorCajasProducidasDePS)).getChildCount(); _fila++) {
                        if(((EditText) ((LinearLayout) ((LinearLayout) ((TableLayout) findViewById(R.id.tblSupervisorCajasProducidasDePS)).getChildAt(_fila)).getChildAt(0)).getChildAt(2)).getText().toString().compareTo("") != 0)
                        _sumaTotalCajas += Integer.parseInt(((EditText) ((LinearLayout) ((LinearLayout) ((TableLayout) findViewById(R.id.tblSupervisorCajasProducidasDePS)).getChildAt(_fila)).getChildAt(0)).getChildAt(2)).getText().toString());
                    }
                    ((EditText) findViewById(R.id.txtSumaTotalCajasPS)).setText(String.valueOf(_sumaTotalCajas));
                    return true;
                }
                return false;
            }
        });

        _ll.addView(drpMaquinas);
        _ll.addView(drpProductos);
        _ll.addView(txtTotalCajas);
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

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblSupervisorCajasProducidasDePS)).addView(
                _tr);
    }

    private void AgregarLineaDeCajasPorEmpacador(
            String pCodigoDeMaquina, String pCodigoDeProducto, String pTotalDeCajas
    ) {
        TableRow _tr = new TableRow(SupervisorDePSActivity.this);
        final LinearLayout _ll = new LinearLayout(SupervisorDePSActivity.this);

        Button btn = new Button(SupervisorDePSActivity.this);
        btn.setBackgroundResource(R.drawable.boton_selecionador_en_tabla);
        btn.setText("->");
        btn.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");

                for (int _linea = ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePSEmpacador)).getChildCount() - 1;
                     _linea > 0;
                     _linea--)
                    ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePSEmpacador)).removeViewAt(_linea);

                TableLayout _tbl = (TableLayout) v.getParent().getParent().getParent();
                for (int _linea = 1; _linea < _tbl.getChildCount(); _linea++) {
                    if (((Button) ((LinearLayout) ((TableRow) _tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0))
                            == ((Button) v)) {
                        ((Button) ((LinearLayout) ((TableRow) _tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0))
                                .setBackgroundResource(R.drawable.boton_selecionado_en_tabla);
                        ((Button) ((LinearLayout) ((TableRow) _tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0))
                                .setText("*");

                        int _sumaTotalCajas = 0;
                        for (int _empacador = 0; _empacador < _cajasPorEmpacadores.size(); _empacador++) {
                            if (_cajasPorEmpacadores.get(_empacador).CodigoDeMaquina.compareTo(
                                    ((TextView) ((LinearLayout) ((TableRow) _tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(1)).getText().toString()) == 0
                                    &&
                                    _cajasPorEmpacadores.get(_empacador).CodigoDeProducto.compareTo(
                                            ((TextView) ((LinearLayout) ((TableRow) _tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(2)).getText().toString()) == 0
                                    ) {
                                TableRow _trCajasPorEmpacador = new TableRow(SupervisorDePSActivity.this);
                                LinearLayout _llCajasPorEmpacador = new LinearLayout(SupervisorDePSActivity.this);

                                EditText txtEmpacador = new EditText(SupervisorDePSActivity.this);
                                txtEmpacador.setWidth(250);
                                txtEmpacador.setBackgroundResource(R.drawable.cell_shape_gray);
                                txtEmpacador.setText(_cajasPorEmpacadores.get(_empacador).NombreDeEmpacador);
                                txtEmpacador.setFocusable(false);
                                EditText txtCajas = new EditText(SupervisorDePSActivity.this);
                                txtCajas.setWidth(100);
                                txtCajas.setBackgroundResource(R.drawable.cell_shape);
                                txtCajas.setText(_cajasPorEmpacadores.get(_empacador).CajasPorEmpacador);

                                _llCajasPorEmpacador.addView(txtEmpacador);
                                _llCajasPorEmpacador.addView(txtCajas);

                                _trCajasPorEmpacador.addView(_llCajasPorEmpacador);
                                ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePSEmpacador)).addView(_trCajasPorEmpacador);

                                if (_cajasPorEmpacadores.get(_empacador).CajasPorEmpacador.compareTo("") != 0)
                                    _sumaTotalCajas += Integer.parseInt(_cajasPorEmpacadores.get(_empacador).CajasPorEmpacador);
                            }
                        }

                        ((EditText) ((LinearLayout) findViewById(R.id.tblSumaTotalCajasEmpacadoresSupervisorDePS)).getChildAt(1)).setText(String.valueOf(_sumaTotalCajas));

                    } else {
                        ((Button) ((LinearLayout) ((TableRow) _tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0))
                                .setBackgroundResource(R.drawable.boton_selecionador_en_tabla);
                        ((Button) ((LinearLayout) ((TableRow) _tbl.getChildAt(_linea)).getChildAt(0)).getChildAt(0))
                                .setText("->");
                    }

                    _lblInfo.setText("Listo");
                    _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));
                }
            }
        });
        EditText txtMaquina = new EditText(SupervisorDePSActivity.this);
        txtMaquina.setWidth(160);
        txtMaquina.setBackgroundResource(R.drawable.cell_shape_gray);
        txtMaquina.setText(pCodigoDeMaquina);
        txtMaquina.setFocusable(false);
        EditText txtProducto = new EditText(SupervisorDePSActivity.this);
        txtProducto.setWidth(200);
        txtProducto.setBackgroundResource(R.drawable.cell_shape_gray);
        txtProducto.setText(pCodigoDeProducto);
        txtProducto.setFocusable(false);
        EditText txtTotalCajas = new EditText(SupervisorDePSActivity.this);
        txtTotalCajas.setWidth(100);
        txtTotalCajas.setBackgroundResource(R.drawable.cell_shape_gray);
        txtTotalCajas.setText(pTotalDeCajas);
        txtTotalCajas.setEnabled(false);

        _ll.addView(btn);
        _ll.addView(txtMaquina);
        _ll.addView(txtProducto);
        _ll.addView(txtTotalCajas);

        _tr.addView(_ll);
        ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).addView(
                _tr);
    }

    private void AgregarLineaDeParada(
            String pCodigoDeMaquina, String pCausa, String pHoraDeParada, String pTiempoDeParada, String pObservacion
    ) {
        TableRow _trParadas = new TableRow(SupervisorDePSActivity.this);
        LinearLayout _llParadas = new LinearLayout(SupervisorDePSActivity.this);

        EditText txtMaquinaParada = new EditText(SupervisorDePSActivity.this);
        txtMaquinaParada.setWidth(110);
        txtMaquinaParada.setTextSize(20);
        txtMaquinaParada.setBackgroundResource(R.drawable.cell_shape_gray);
        txtMaquinaParada.setFocusable(false);
        txtMaquinaParada.setText(pCodigoDeMaquina);
        EditText txtCausaParada = new EditText(SupervisorDePSActivity.this);
        txtCausaParada.setWidth(400);
        txtCausaParada.setTextSize(20);
        txtCausaParada.setBackgroundResource(R.drawable.cell_shape_gray);
        txtCausaParada.setFocusable(false);
        txtCausaParada.setText(pCausa);
        final EditText txtHoraDeParada = new EditText(SupervisorDePSActivity.this);
        txtHoraDeParada.setWidth(80);
        txtHoraDeParada.setTextSize(20);
        txtHoraDeParada.setBackgroundResource(R.drawable.cell_shape_gray);
        txtHoraDeParada.setText(pHoraDeParada);
        txtHoraDeParada.setFocusable(false);
        txtHoraDeParada.setText(pHoraDeParada.substring(0, 5));
        /*txtHoraDeParada.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txtHoraDeParada = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int hour = mcurrentTime.get(Calendar.HOUR_OF_DAY);
                int minute = mcurrentTime.get(Calendar.MINUTE);
                _seleccionadorDeHora = new TimePickerDialog(SupervisorDePSActivity.this, new TimePickerDialog.OnTimeSetListener() {
                    @Override
                    public void onTimeSet(TimePicker timePicker, int selectedHour, int selectedMinute) {
                        timePicker.setIs24HourView(false);
                        _txtHoraDeParada.setText(
                                (selectedHour > 9 ? selectedHour : "0" + selectedHour)
                                        + ":" +
                                        (selectedMinute > 9 ? selectedMinute : "0" + selectedMinute));
                        //TableRow _tr = (TableRow) _txtHoraDeParada.getParent().getParent();
                        //ActualizarBaseDeDatosConParadasDeMaquinaDePS(_tr);
                    }
                }, hour, minute, false);//Yes 24 hour time
                _seleccionadorDeHora.setTitle("Seleccione la hora de parada");
                _seleccionadorDeHora.show();
            }
        });*/
        EditText txtTiempoDeParada = new EditText(SupervisorDePSActivity.this);
        txtTiempoDeParada.setWidth(80);
        txtTiempoDeParada.setTextSize(20);
        txtTiempoDeParada.setBackgroundResource(R.drawable.cell_shape);
        txtTiempoDeParada.setText(pTiempoDeParada);
        EditText txtObservacion = new EditText(SupervisorDePSActivity.this);
        txtObservacion.setWidth(300);
        txtObservacion.setTextSize(20);
        txtObservacion.setBackgroundResource(R.drawable.cell_shape);
        txtObservacion.setText(pObservacion);

        _llParadas.addView(txtMaquinaParada);
        _llParadas.addView(txtCausaParada);
        _llParadas.addView(txtHoraDeParada);
        _llParadas.addView(txtTiempoDeParada);
        _llParadas.addView(txtObservacion);

        _trParadas.addView(_llParadas);
        ((TableLayout) findViewById(R.id.tblSupervisorParadasDePS)).addView(
                _trParadas);
    }

    private void AgregarLineaDeAusencia (
            final String pId, String pNombreDeEmpleado, String pTipoDeAusencia
    ) {
        TableRow _trAusencias = new TableRow(SupervisorDePSActivity.this);
        LinearLayout _llAusencias = new LinearLayout(SupervisorDePSActivity.this);

        Spinner drpEmpleadoAusencia = new Spinner(SupervisorDePSActivity.this);
        drpEmpleadoAusencia.setMinimumWidth(220);
        drpEmpleadoAusencia.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _empleados = new ArrayList<String>();
        for (int _empleado = 0; _empleado < ((Spinner) findViewById(R.id.drpEmpleadosDeSupervisorDePS)).getCount(); _empleado++) {
            _empleados.add(((Spinner) findViewById(R.id.drpEmpleadosDeSupervisorDePS)).getItemAtPosition(_empleado).toString());
        }
        ArrayAdapter<String> dataAdapter1 = new ArrayAdapter<String>(SupervisorDePSActivity.this,
                android.R.layout.simple_spinner_item, _empleados);
        dataAdapter1.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpEmpleadoAusencia.setAdapter(dataAdapter1);
        int _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpEmpleadoAusencia.getCount(); _item++) {
            if ( drpEmpleadoAusencia.getItemAtPosition(_item).toString().compareTo(pNombreDeEmpleado) == 0){
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpEmpleadoAusencia.setSelection(_indiceParaSeleccionar);
        Spinner drpTipoDeAusencia = new Spinner(SupervisorDePSActivity.this);
        drpTipoDeAusencia.setMinimumWidth(300);
        drpTipoDeAusencia.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _tiposDeAusencia = new ArrayList<String>();
        for (int _tipoDeAusencia = 0; _tipoDeAusencia < ((Spinner) findViewById(R.id.drpTiposDeAusenciaDeSupervisorDePS)).getCount(); _tipoDeAusencia++) {
            _tiposDeAusencia.add(((Spinner) findViewById(R.id.drpTiposDeAusenciaDeSupervisorDePS)).getItemAtPosition(_tipoDeAusencia).toString());
        }
        ArrayAdapter<String> dataAdapter2 = new ArrayAdapter<String>(SupervisorDePSActivity.this,
                android.R.layout.simple_spinner_item, _tiposDeAusencia);
        dataAdapter2.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpTipoDeAusencia.setAdapter(dataAdapter2);
        _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpTipoDeAusencia.getCount(); _item++) {
            if ( drpTipoDeAusencia.getItemAtPosition(_item).toString().compareTo(pTipoDeAusencia) == 0){
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpTipoDeAusencia.setSelection(_indiceParaSeleccionar);
        ImageButton btnEliminarAusencia = new ImageButton(SupervisorDePSActivity.this);
        btnEliminarAusencia.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarAusencia.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarAusencia.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeAusenciaDeSupervisorDePS(
                        pId
                );
            }
        });
        EditText txtId = new EditText(SupervisorDePSActivity.this);
        txtId.setWidth(120);
        txtId.setBackgroundResource(R.drawable.cell_shape);
        txtId.setText(pId);
        txtId.setVisibility(View.INVISIBLE);

        drpEmpleadoAusencia.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                if(!_empleadoEnAusenciallenadaPorBotonConsultar && !_tipoDeAusenciaEnAusenciallenadaPorBotonConsultar) {
                    TableRow _tr = (TableRow) parent.getParent().getParent();
                    ActualizarBaseDeDatosConAusenciaDeSupervisorDePS(_tr);
                } else
                    _empleadoEnAusenciallenadaPorBotonConsultar = false;
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });
        drpTipoDeAusencia.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                if(!_empleadoEnAusenciallenadaPorBotonConsultar && !_tipoDeAusenciaEnAusenciallenadaPorBotonConsultar) {
                    TableRow _tr = (TableRow) parent.getParent().getParent();
                    ActualizarBaseDeDatosConAusenciaDeSupervisorDePS(_tr);
                } else
                    _tipoDeAusenciaEnAusenciallenadaPorBotonConsultar = false;
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });

        _llAusencias.addView(drpEmpleadoAusencia);
        _llAusencias.addView(drpTipoDeAusencia);
        _llAusencias.addView(btnEliminarAusencia);
        _llAusencias.addView(txtId);

        _trAusencias.addView(_llAusencias);

        ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).addView(
                _trAusencias,
               ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).getChildCount() - 1);
    }

    private void ValidarDatos() {
        //// envia la orden para validar datos del turno
        ActualizarBaseDeDatosConValidarDatosDeSupervisorDePS();
    }

    private void OcultarKeyboard(View pView) {
        InputMethodManager imm = (InputMethodManager) getSystemService(Context.INPUT_METHOD_SERVICE);
        imm.hideSoftInputFromWindow(((EditText) pView).getWindowToken(), 0);
    }

    private void MostrarMensajeDeErrorPorPantalla(String pExcepcion){
        Toast.makeText(SupervisorDePSActivity.this, pExcepcion.toString(), Toast.LENGTH_LONG).show();
    }

    private void MostrarMensajeDeError(String pExcepcion, boolean pInforError) {
        _lblInfo.setText(pExcepcion);
        if (pInforError) {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
        } else {
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaError));

        }
    }

    private void ActualizarBaseDeDatosConTotalDeCajasSupervisorDePS(TableRow pTr) {
        ActualizarTotalDeCajasSupervisorDePS _totalDeCajas = new ActualizarTotalDeCajasSupervisorDePS();
        String _exp = "";
        try {
            _totalDeCajas.execute(new String[]{
                    ((EditText) findViewById(R.id.txtFechaSupervisorDePS)).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpTurnosSupervisorDePS)).getSelectedView()).getText().toString(),
                    ((TextView) ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedView()).getText().toString(),
                    ((TextView) ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedView()).getText().toString(),
                    ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getText().toString(),
                    ""
            });
        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), true);
        }
    }

    private void ActualizarBaseDeDatosConAusenciaDeSupervisorDePS(TableRow pTr) {
        if (((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItemPosition() > 0 &&
            ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItemPosition() > 0
                ) {
            String _exp = "";
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarAusenciaDeSupervisorDePS _ausencia = new ActualizarAusenciaDeSupervisorDePS();
            try {
                _ausencia.execute(new String[]{
                        ((EditText) findViewById(R.id.txtFechaSupervisorDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosSupervisorDePS)).getSelectedView()).getText().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getSelectedItem().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getSelectedItem().toString(),
                        ((TextView) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getText().toString(),
                        ""
                });
            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    private void ActualizarBaseDeDatosConValidarDatosDeSupervisorDePS() {
        String _exp = "";
        _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
        _lblInfo.setText("Actualizando...");
        ValidarDatosDeSupervisorDePS _ausencia = new ValidarDatosDeSupervisorDePS();
        try {
            _ausencia.execute(new String[]{
                    ((EditText) findViewById(R.id.txtFechaSupervisorDePS)).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpTurnosSupervisorDePS)).getSelectedView()).getText().toString(),
                    "supervisorPS"
            });
        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), true);
        }
    }

    private void BorrarRegistroDeAusenciaDeSupervisorDePS(String pId) {
        if (pId != ""
                ) {
            String _exp = "";
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarAusenciaDeSupervisorDePS _ausencia = new BorrarAusenciaDeSupervisorDePS();
            try {
                _ausencia.execute(new String[]{
                        pId
                });

            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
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
            if (Excepcion != "") {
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(SupervisorDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpTurnos = (Spinner) findViewById(R.id.drpTurnosSupervisorDePS);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpTurnos.setAdapter(dataAdapter);

                        Calendar _cal = Calendar.getInstance();
                        int _turno = _cal.get(Calendar.HOUR_OF_DAY) >= 6 && _cal.get(Calendar.HOUR_OF_DAY) <= 14 ? 1 :
                                (_cal.get(Calendar.HOUR_OF_DAY) >= 15 && _cal.get(Calendar.HOUR_OF_DAY) <= 22 ? 2 : 3);
                        ((Spinner) findViewById(R.id.drpTurnosSupervisorDePS)).setSelection(_turno);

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
            if (Excepcion != "") {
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(SupervisorDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpMaquinas = (Spinner) findViewById(R.id.drpMaquinasDeSupervisorDePS);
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
            if (Excepcion != "") {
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(SupervisorDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpProductos = (Spinner) findViewById(R.id.drpProductosDeSupervisorDePS);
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
            SOAP_ACTION = "http://tempuri.org/Trabajador/ObtenerEmpleadosPorPlanta";
            OPERATION_NAME = "ObtenerEmpleadosPorPlanta";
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
            if (Excepcion != "") {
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(SupervisorDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpEmpacadores = (Spinner) findViewById(R.id.drpEmpleadosDeSupervisorDePS);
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
            if (Excepcion != "") {
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<String>();
                        _lista.add("...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("CodigoTipoDeAusencia=") + 21);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(SupervisorDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpTiposDeAusencias = (Spinner) findViewById(R.id.drpTiposDeAusenciaDeSupervisorDePS);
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

    class ObtenerDatosParaSupervisorDePS extends AsyncTask<String, Void, String[]> {
        String WSDL_TARGET_NAMESPACE = "http://tempuri.org/";
        private int _cantidadDeRegistrosDevueltosEnBobinas = 0;
        private int _cantidadDeRegistrosDevueltosEnCajasSelladas = 0;
        private int _cantidadDeRegistrosDevueltosEnCajasPorEmpacador = 0;
        private int _cantidadDeRegistrosDevueltosEnParadas = 0;
        private int _cantidadDeRegistrosDevueltosEnAusencias= 0;
        public String Excepcion = "";

        String[] responseDeBobinas = new String[50];
        String[] responseDeCajasSelladas = new String[50];
        String[] responseDeCajasPorEmpacador = new String[50];
        String[] responseDeParadas = new String[50];
        String[] responseDeAusencias = new String[50];

        @Override
        protected void onPreExecute() {
            MostrarVentanaDeProgreso();
            _llamadasAServiciosWEB += 1;
        }

        @Override
        protected String[] doInBackground(String... params) {
            ObtenerBobinasDeSupervisorDePS(params);
            ObtenerCajasSelladasDeSupervisorDePS(params);
            ObtenerCajasPorEmpacadoreSupervisorDePS(params);
            ObtenerParadasDeMaquinaDeSupervisorDePS(params);
            ObtenerAusenciasDeSupervisorDePS(params);

            return new String[] { };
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
                        if(super.toString().contains("TiposDeAusencia"))
                            return;

                        ActualizarTblBobinasDeSupervisorDePS(responseDeBobinas);
                        ActualizarTblSupervisorCajasProducidasDePS(responseDeCajasSelladas);
                        ActualizarCajasPorEmpacadorSupervisorDePS(responseDeCajasPorEmpacador);
                        ActualizarTblSupervisorParadasDePS(responseDeParadas);
                        ActualizarTblSupervisorAusenciasDePS(responseDeAusencias);

                        _lblInfo.setText("Listo");
                        _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));
                    }
                });
            }
        }

        private void ObtenerBobinasDeSupervisorDePS(String... params) {
            String SOAP_ACTION = "http://tempuri.org/Laminacion/ObtenerBobinasDeSupervisorDePS";
            String OPERATION_NAME = "ObtenerBobinasDeSupervisorDePS";
            String SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Laminacion.svc";
            SoapObject request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            HttpTransportSE httpTransport = new HttpTransportSE(SOAP_ADDRESS);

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
                _cantidadDeRegistrosDevueltosEnBobinas = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltosEnBobinas; i++) {
                    responseDeBobinas[i] = x.getProperty(i).toString();
                }
            }
            catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
        }

        private void ActualizarTblBobinasDeSupervisorDePS(String[] pResult) {
            TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasDeSupervisorDePS)).getChildAt(0);
                        /*TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasDeSupervisorDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblBobinasDeSupervisorDePS)).getChildCount() - 1
                        );*/
            ((TableLayout) findViewById(R.id.tblBobinasDeSupervisorDePS)).removeAllViews();
            ((TableLayout) findViewById(R.id.tblBobinasDeSupervisorDePS)).addView(_trHeader);
                        /*((TableLayout) findViewById(R.id.tblBobinasDeSupervisorDePS)).addView(_trFooter);*/

            for (int i = 0; i < _cantidadDeRegistrosDevueltosEnBobinas; i++) {
                String _numeroDeBobina =  pResult[i].substring(pResult[i].indexOf("NumeroDeBobina=") + 15)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("NumeroDeBobina=") + 15).indexOf(";"));
                String _codigoDeProducto =  pResult[i].substring(pResult[i].indexOf("CodigoDeProducto=") + 17)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                String _horaInicio =  pResult[i].substring(pResult[i].indexOf("HoraInicio=") + 11)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("HoraInicio=") + 11).indexOf(";"));
                String _horaFin =  pResult[i].substring(pResult[i].indexOf("HoraFin=") + 8)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("HoraFin=") + 8).indexOf(";"));
                String _anchoDeLamina =  pResult[i].substring(pResult[i].indexOf("AnchoDeLamina=") + 14)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("AnchoDeLamina=") + 14).indexOf(";"));
                String _pesoDeBobina =  !pResult[i].substring(pResult[i].indexOf("PesoDeBobina=") + 13).startsWith("null")?
                        pResult[i].substring(pResult[i].indexOf("PesoDeBobina=") + 13)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("PesoDeBobina=") + 13).indexOf(";")) : "";
                String _codigoBobina =  !pResult[i].substring(pResult[i].indexOf("CodigoDeBobina=") + 15).startsWith("null")?
                        pResult[i].substring(pResult[i].indexOf("CodigoDeBobina=") + 15)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("CodigoDeBobina=") + 15).indexOf(";")) : "";
                String _muestra1EspesorDeLaminaExtremoIzq =  !pResult[i].substring(pResult[i].indexOf("Muestra1EspesorDeLaminaExtremoIzq=") + 34).startsWith("null")?
                        pResult[i].substring(pResult[i].indexOf("Muestra1EspesorDeLaminaExtremoIzq=") + 34)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Muestra1EspesorDeLaminaExtremoIzq=") + 34).indexOf(";")) : "";
                String _muestra1EspesorDeLaminaCentro =  !pResult[i].substring(pResult[i].indexOf("Muestra1EspesorDeLaminaCentro=") + 30).startsWith("null")?
                        pResult[i].substring(pResult[i].indexOf("Muestra1EspesorDeLaminaCentro=") + 30)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Muestra1EspesorDeLaminaCentro=") + 30).indexOf(";")) : "";
                String _muestra1EspesorDeLaminaExtremoDer =  !pResult[i].substring(pResult[i].indexOf("Muestra1EspesorDeLaminaExtremoDer=") + 34).startsWith("null")?
                        pResult[i].substring(pResult[i].indexOf("Muestra1EspesorDeLaminaExtremoDer=") + 34)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Muestra1EspesorDeLaminaExtremoDer=") + 34).indexOf(";")) : "";
                String _muestra2EspesorDeLaminaExtremoIzq =  !pResult[i].substring(pResult[i].indexOf("Muestra2EspesorDeLaminaExtremoIzq=") + 34).startsWith("null")?
                        pResult[i].substring(pResult[i].indexOf("Muestra2EspesorDeLaminaExtremoIzq=") + 34)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Muestra2EspesorDeLaminaExtremoIzq=") + 34).indexOf(";")) : "";
                String _muestra2EspesorDeLaminaCentro =  !pResult[i].substring(pResult[i].indexOf("Muestra2EspesorDeLaminaCentro=") + 30).startsWith("null")?
                        pResult[i].substring(pResult[i].indexOf("Muestra2EspesorDeLaminaCentro=") + 30)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Muestra2EspesorDeLaminaCentro=") + 30).indexOf(";")) : "";
                String _muestra2EspesorDeLaminaExtremoDer =  !pResult[i].substring(pResult[i].indexOf("Muestra2EspesorDeLaminaExtremoDer=") + 34).startsWith("null")?
                        pResult[i].substring(pResult[i].indexOf("Muestra2EspesorDeLaminaExtremoDer=") + 34)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Muestra2EspesorDeLaminaExtremoDer=") + 34).indexOf(";")) : "";
                String _muestra3EspesorDeLaminaExtremoIzq =  !pResult[i].substring(pResult[i].indexOf("Muestra3EspesorDeLaminaExtremoIzq=") + 34).startsWith("null")?
                        pResult[i].substring(pResult[i].indexOf("Muestra3EspesorDeLaminaExtremoIzq=") + 34)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Muestra3EspesorDeLaminaExtremoIzq=") + 34).indexOf(";")) : "";
                String _muestra3EspesorDeLaminaCentro =  !pResult[i].substring(pResult[i].indexOf("Muestra3EspesorDeLaminaCentro=") + 30).startsWith("null")?
                        pResult[i].substring(pResult[i].indexOf("Muestra3EspesorDeLaminaCentro=") + 30)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Muestra3EspesorDeLaminaCentro=") + 30).indexOf(";")) : "";
                String _muestra3EspesorDeLaminaExtremoDer =  !pResult[i].substring(pResult[i].indexOf("Muestra3EspesorDeLaminaExtremoDer=") + 34).startsWith("null")?
                        pResult[i].substring(pResult[i].indexOf("Muestra3EspesorDeLaminaExtremoDer=") + 34)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Muestra3EspesorDeLaminaExtremoDer=") + 34).indexOf(";")) : "";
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

        private void ObtenerCajasSelladasDeSupervisorDePS(String... params) {
            String SOAP_ACTION = "http://tempuri.org/Empacado/ObtenerCajasSelladasDeSupervisorDePS";
            String OPERATION_NAME = "ObtenerCajasSelladasDeSupervisorDePS";
            String SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Empacado.svc";
            SoapObject request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            HttpTransportSE httpTransport = new HttpTransportSE(SOAP_ADDRESS);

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
                _cantidadDeRegistrosDevueltosEnCajasSelladas = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltosEnCajasSelladas; i++) {
                    responseDeCajasSelladas[i] = x.getProperty(i).toString();
                }
            } catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
        }

        private void ActualizarTblSupervisorCajasProducidasDePS(String[] pResult) {
            TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorCajasProducidasDePS)).getChildAt(0);
            ((TableLayout) findViewById(R.id.tblSupervisorCajasProducidasDePS)).removeAllViews();
            ((TableLayout) findViewById(R.id.tblSupervisorCajasProducidasDePS)).addView(_trHeader);

            TableRow _trHeaderEmpacador = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).getChildAt(0);
                        /*TableRow _trFooterEmpacador = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).getChildCount() - 1
                        );*/
            ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).removeAllViews();
            ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).addView(_trHeaderEmpacador);
            //((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).addView(_trFooterEmpacador);

            int _sumaTotalCajas = 0;
            for (int i = 0; i < _cantidadDeRegistrosDevueltosEnCajasSelladas; i++) {
                String _codigoDeMaquina = pResult[i].substring(pResult[i].indexOf("CodigoDeMaquina=") + 16)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("CodigoDeMaquina=") + 16).indexOf(";"));
                String _codigoDeProducto = pResult[i].substring(pResult[i].indexOf("CodigoDeProducto=") + 17)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                String _peso1 = !pResult[i].substring(pResult[i].indexOf("Peso1=") + 6).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("Peso1=") + 6)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Peso1=") + 6).indexOf(";")) : "";
                String _peso2 = !pResult[i].substring(pResult[i].indexOf("Peso2=") + 6).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("Peso2=") + 6)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Peso2=") + 6).indexOf(";")) : "";
                String _peso3 = !pResult[i].substring(pResult[i].indexOf("Peso3=") + 6).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("Peso3=") + 6)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Peso3=") + 6).indexOf(";")) : "";
                String _peso4 = !pResult[i].substring(pResult[i].indexOf("Peso4=") + 6).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("Peso4=") + 6)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Peso4=") + 6).indexOf(";")) : "";
                String _peso5 = !pResult[i].substring(pResult[i].indexOf("Peso5=") + 6).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("Peso5=") + 6)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Peso5=") + 6).indexOf(";")) : "";
                String _peso6 = !pResult[i].substring(pResult[i].indexOf("Peso6=") + 6).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("Peso6=") + 6)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Peso6=") + 6).indexOf(";")) : "";
                String _peso7 = !pResult[i].substring(pResult[i].indexOf("Peso7=") + 6).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("Peso7=") + 6)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Peso7=") + 6).indexOf(";")) : "";
                String _peso8 = !pResult[i].substring(pResult[i].indexOf("Peso8=") + 6).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("Peso8=") + 6)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Peso8=") + 6).indexOf(";")) : "";
                String _peso9 = !pResult[i].substring(pResult[i].indexOf("Peso9=") + 6).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("Peso9=") + 6)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Peso9=") + 6).indexOf(";")) : "";
                String _peso10 = !pResult[i].substring(pResult[i].indexOf("Peso10=") + 7).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("Peso10=") + 7)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Peso10=") + 7).indexOf(";")) : "";
                String _totalCajas = !pResult[i].substring(pResult[i].indexOf("TotalCajas=") + 11).startsWith("null") ?
                        pResult[i]
                                .substring(pResult[i].indexOf("TotalCajas=") + 11)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("TotalCajas=") + 11).indexOf(";")) : "";

                AgregarLineaDePesoPromedio(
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
                        _totalCajas
                );

                if(_totalCajas.compareTo("") != 0)
                    _sumaTotalCajas += Integer.parseInt(_totalCajas);

                AgregarLineaDeCajasPorEmpacador(
                        _codigoDeMaquina,
                        _codigoDeProducto,
                        _totalCajas
                );
            }

            ((EditText) findViewById(R.id.txtSumaTotalCajasPS)).setText(String.valueOf(_sumaTotalCajas));

            _llamadasAServiciosWEB -= 1;
            if(_llamadasAServiciosWEB <= 0)
                CerrarVentanaDeProgreso("");
        }

        private void ObtenerCajasPorEmpacadoreSupervisorDePS(String... params) {
            String SOAP_ACTION = "http://tempuri.org/Empacado/ObtenerCajasPorEmpacadoreSupervisorDePS";
            String OPERATION_NAME = "ObtenerCajasPorEmpacadoreSupervisorDePS";
            String SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Empacado.svc";
            SoapObject request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            HttpTransportSE httpTransport = new HttpTransportSE(SOAP_ADDRESS);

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
                _cantidadDeRegistrosDevueltosEnCajasPorEmpacador = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltosEnCajasPorEmpacador; i++) {
                    responseDeCajasPorEmpacador[i] = x.getProperty(i).toString();
                }
            } catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
        }

        private void ActualizarCajasPorEmpacadorSupervisorDePS(String[] pResult) {
            _cajasPorEmpacadores.clear();

            for (int i = 0; i < _cantidadDeRegistrosDevueltosEnCajasPorEmpacador; i++) {
                String _codigoDeMaquina = pResult[i].substring(pResult[i].indexOf("CodigoDeMaquina=") + 16)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("CodigoDeMaquina=") + 16).indexOf(";"));
                String _codigoDeProducto = pResult[i].substring(pResult[i].indexOf("CodigoDeProducto=") + 17)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                String _nombreDeEmpacador = !pResult[i].substring(pResult[i].indexOf("NombreDeEmpacador=") + 18).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("NombreDeEmpacador=") + 18)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("NombreDeEmpacador=") + 18).indexOf(";")) : "";
                String _cajasPorEmpacador = !pResult[i].substring(pResult[i].indexOf("CajasProducidas=") + 16).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("CajasProducidas=") + 16)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("CajasProducidas=") + 16).indexOf(";")) : "";

                DTOCajasporEmpacador _dtoCajasPorEmpacador = new DTOCajasporEmpacador();
                _dtoCajasPorEmpacador.CodigoDeMaquina = _codigoDeMaquina;
                _dtoCajasPorEmpacador.CodigoDeProducto = _codigoDeProducto;
                _dtoCajasPorEmpacador.NombreDeEmpacador = _nombreDeEmpacador;
                _dtoCajasPorEmpacador.CajasPorEmpacador = _cajasPorEmpacador;

                _cajasPorEmpacadores.add(_dtoCajasPorEmpacador);
            }

            _llamadasAServiciosWEB -= 1;
            if(_llamadasAServiciosWEB <= 0)
                CerrarVentanaDeProgreso("");
        }

        private void ObtenerParadasDeMaquinaDeSupervisorDePS(String... params) {
            String SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerParadasDeMaquinaDeSupervisorDePS";
            String OPERATION_NAME = "ObtenerParadasDeMaquinaDeSupervisorDePS";
            String SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Termoformado.svc";
            SoapObject request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            HttpTransportSE httpTransport = new HttpTransportSE(SOAP_ADDRESS);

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
                _cantidadDeRegistrosDevueltosEnParadas = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltosEnParadas; i++) {
                    responseDeParadas[i] = x.getProperty(i).toString();
                }
            } catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
        }

        private void ActualizarTblSupervisorParadasDePS(String[] pResult) {
            TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorParadasDePS)).getChildAt(0);
            ((TableLayout) findViewById(R.id.tblSupervisorParadasDePS)).removeAllViews();
            ((TableLayout) findViewById(R.id.tblSupervisorParadasDePS)).addView(_trHeader);

            for (int i = 0; i < _cantidadDeRegistrosDevueltosEnParadas; i++) {
                String _codigoDeMaquina = pResult[i].substring(pResult[i].indexOf("CodigoDeMaquina=") + 16)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("CodigoDeMaquina=") + 16).indexOf(";"));
                String _horaDeParada = pResult[i].substring(pResult[i].indexOf("HoraDeParada=") + 13)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("HoraDeParada=") + 13).indexOf(";"));
                String _tiempoDeParada = pResult[i].substring(pResult[i].indexOf("TiempoDeParada=") + 15)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("TiempoDeParada=") + 15).indexOf(";"));
                String _causa = pResult[i].substring(pResult[i].indexOf("CausasDeParada=") + 15)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("CausasDeParada=") + 15).indexOf(";"));
                String _observacion = !pResult[i].substring(pResult[i].indexOf("Observacion=") + 12).startsWith("null") ?
                        pResult[i].substring(pResult[i].indexOf("Observacion=") + 12)
                                .substring(0, pResult[i].substring(pResult[i].indexOf("Observacion=") + 12).indexOf(";")) : "";

                AgregarLineaDeParada(
                        _codigoDeMaquina,
                        _causa,
                        _horaDeParada,
                        _tiempoDeParada,
                        _observacion
                );
            }

            _llamadasAServiciosWEB -= 1;
            if(_llamadasAServiciosWEB <= 0)
                CerrarVentanaDeProgreso("");
        }

        private void ObtenerAusenciasDeSupervisorDePS(String... params) {
            String SOAP_ACTION = "http://tempuri.org/Produccion/ObtenerAusenciasDeSupervisorDePS";
            String OPERATION_NAME = "ObtenerAusenciasDeSupervisorDePS";
            String SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Produccion.svc";
            SoapObject request = new SoapObject(WSDL_TARGET_NAMESPACE, OPERATION_NAME);

            SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.setOutputSoapObject(request);
            HttpTransportSE httpTransport = new HttpTransportSE(SOAP_ADDRESS);

            PropertyInfo _parametroFecha = new PropertyInfo();
            _parametroFecha.setName("pFecha");
            _parametroFecha.setValue(params[0]);
            PropertyInfo _parametroIdPlanta = new PropertyInfo();
            _parametroIdPlanta.setName("pIdPlanta");
            _parametroIdPlanta.setValue("1");
            PropertyInfo _parametroCodigoDeTurno = new PropertyInfo();
            _parametroCodigoDeTurno.setName("pCodigoDeTurno");
            _parametroCodigoDeTurno.setValue(params[1]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroIdPlanta);
            request.addProperty(_parametroCodigoDeTurno);

            try {

                httpTransport.call(SOAP_ACTION, envelope);
                SoapObject x = (SoapObject) envelope.getResponse();
                _cantidadDeRegistrosDevueltosEnAusencias = x.getPropertyCount();
                for (int i = 0; i < _cantidadDeRegistrosDevueltosEnAusencias; i++) {
                    responseDeAusencias[i] = x.getProperty(i).toString();
                }
            } catch (Exception exp) {
                Excepcion = exp.getMessage();
            }
        }

        private void ActualizarTblSupervisorAusenciasDePS(String[] pResult) {
            TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).getChildAt(0);
            TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).getChildAt(((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).getChildCount() - 1);
            ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).removeAllViews();
            ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).addView(_trHeader);
            ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).addView(_trFooter);

            for (int i = 0; i < _cantidadDeRegistrosDevueltosEnAusencias; i++) {
                String _id = pResult[i].substring(pResult[i].indexOf("Id=") + 3)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("Id=") + 3).indexOf(";"));
                String _nombreDeEmpleado = pResult[i].substring(pResult[i].indexOf("NombreDeEmpleado=") + 17)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("NombreDeEmpleado=") + 17).indexOf(";"));
                String _tipoDeAusencia = pResult[i].substring(pResult[i].indexOf("TipoDeAusencia=") + 15)
                        .substring(0, pResult[i].substring(pResult[i].indexOf("TipoDeAusencia=") + 15).indexOf(";"));

                AgregarLineaDeAusencia(_id, _nombreDeEmpleado, _tipoDeAusencia);
            }

            _llamadasAServiciosWEB -= 1;
            if(_llamadasAServiciosWEB <= 0)
                CerrarVentanaDeProgreso("");
        }
    }
    
    class ObtenerInventarioDeBobinasDeSupervisorDePS extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Bobinas/ObtenerInventarioDeBobinasDeSupervisorDePS";
            OPERATION_NAME = "ObtenerInventarioDeBobinasDeSupervisorDePS";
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
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorInventarioDeBobinasDePS)).getChildAt(0);
                        ((TableLayout) findViewById(R.id.tblSupervisorInventarioDeBobinasDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblSupervisorInventarioDeBobinasDePS)).addView(_trHeader);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _codigoDeProducto =  result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("CodigoDeProducto=") + 17).indexOf(";"));
                            String _cantidad =  result[i].substring(result[i].indexOf("Cantidad=") + 9)
                                    .substring(0, result[i].substring(result[i].indexOf("Cantidad=") + 9).indexOf(";"));
                            String _pesoTotal =  result[i].substring(result[i].indexOf("PesoTotal=") + 10)
                                    .substring(0, result[i].substring(result[i].indexOf("PesoTotal=") + 10).indexOf(";"));

                            AgregarLineaDeInventarioDeBobinaDePS(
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

    class ObtenerInventarioDeBobinasPorProductoDeSupervisorDePS extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Bobinas/ObtenerInventarioDeBobinasPorProductoDeSupervisorDePS";
            OPERATION_NAME = "ObtenerInventarioDeBobinasPorProductoDeSupervisorDePS";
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
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorDetalleDeInventarioDeBobinasDePS)).getChildAt(0);
                        ((TableLayout) findViewById(R.id.tblSupervisorDetalleDeInventarioDeBobinasDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblSupervisorDetalleDeInventarioDeBobinasDePS)).addView(_trHeader);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _fechaDeBobina =  result[i].substring(result[i].indexOf("FechaDeBobina=") + 14)
                                    .substring(0, result[i].substring(result[i].indexOf("FechaDeBobina=") + 14).indexOf(";"));
                            String _numeroDeBobina =  result[i].substring(result[i].indexOf("NumeroDeBobina=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("NumeroDeBobina=") + 15).indexOf(";"));
                            String _peso =  result[i].substring(result[i].indexOf("Peso=") + 5)
                                    .substring(0, result[i].substring(result[i].indexOf("Peso=") + 5).indexOf(";"));

                            AgregarLineaDeInventarioDeBobinaPorProductoDePS(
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

    class ObtenerCajasSelladasDeSupervisorDePS extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/ObtenerCajasSelladasDeSupervisorDePS";
            OPERATION_NAME = "ObtenerCajasSelladasDeSupervisorDePS";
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
            if (Excepcion != "") {
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorCajasProducidasDePS)).getChildAt(0);
                        ((TableLayout) findViewById(R.id.tblSupervisorCajasProducidasDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblSupervisorCajasProducidasDePS)).addView(_trHeader);

                        TableRow _trHeaderEmpacador = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).getChildAt(0);
                        /*TableRow _trFooterEmpacador = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).getChildCount() - 1
                        );*/
                        ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).addView(_trHeaderEmpacador);
                        //((TableLayout) findViewById(R.id.tblSupervisorCajasPorEmpacadorDePS)).addView(_trFooterEmpacador);

                        int _sumaTotalCajas = 0;
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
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
                                    result[i]
                                            .substring(result[i].indexOf("TotalCajas=") + 11)
                                            .substring(0, result[i].substring(result[i].indexOf("TotalCajas=") + 11).indexOf(";")) : "";

                            AgregarLineaDePesoPromedio(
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
                                    _totalCajas
                            );

                            if(_totalCajas.compareTo("") != 0)
                                _sumaTotalCajas += Integer.parseInt(_totalCajas);

                            AgregarLineaDeCajasPorEmpacador(
                                    _codigoDeMaquina,
                                    _codigoDeProducto,
                                    _totalCajas
                            );
                        }

                        ((EditText) findViewById(R.id.txtSumaTotalCajasPS)).setText(String.valueOf(_sumaTotalCajas));

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerCajasPorEmpacadoreSupervisorDePS extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Empacado/ObtenerCajasPorEmpacadoreSupervisorDePS";
            OPERATION_NAME = "ObtenerCajasPorEmpacadoreSupervisorDePS";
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
            if (Excepcion != "") {
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        _cajasPorEmpacadores.clear();

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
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
                            /*String _cajasPorEmpacador = !result[i].substring(result[i].indexOf("TotalCajas=") + 11).startsWith("null") ?
                                    result[i].substring(result[i].indexOf("TotalCajas=") + 11)
                                            .substring(0, result[i].substring(result[i].indexOf("TotalCajas=") + 11).indexOf(";")) : "";*/

                            DTOCajasporEmpacador _dtoCajasPorEmpacador = new DTOCajasporEmpacador();
                            _dtoCajasPorEmpacador.CodigoDeMaquina = _codigoDeMaquina;
                            _dtoCajasPorEmpacador.CodigoDeProducto = _codigoDeProducto;
                            _dtoCajasPorEmpacador.NombreDeEmpacador = _nombreDeEmpacador;
                            _dtoCajasPorEmpacador.CajasPorEmpacador = _cajasPorEmpacador;

                            _cajasPorEmpacadores.add(_dtoCajasPorEmpacador);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerParadasDeMaquinaDeSupervisorDePS extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerParadasDeMaquinaDeSupervisorDePS";
            OPERATION_NAME = "ObtenerParadasDeMaquinaDeSupervisorDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Termoformado.svc";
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
            if (Excepcion != "") {
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorParadasDePS)).getChildAt(0);
                        ((TableLayout) findViewById(R.id.tblSupervisorParadasDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblSupervisorParadasDePS)).addView(_trHeader);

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
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ObtenerAusenciasDeSupervisorDePS extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Produccion/ObtenerAusenciasDeSupervisorDePS";
            OPERATION_NAME = "ObtenerAusenciasDeSupervisorDePS";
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
            _parametroIdPlanta.setValue("1");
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
            if (Excepcion != "") {
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).getChildAt(((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).getChildCount() - 1);
                        ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblSupervisorAusenciasDePS)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));
                            String _nombreDeEmpleado = result[i].substring(result[i].indexOf("NombreDeEmpleado=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("NombreDeEmpleado=") + 17).indexOf(";"));
                            String _tipoDeAusencia = result[i].substring(result[i].indexOf("TipoDeAusencia=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("TipoDeAusencia=") + 15).indexOf(";"));

                            AgregarLineaDeAusencia(_id, _nombreDeEmpleado, _tipoDeAusencia);
                        }

                        _llamadasAServiciosWEB -= 1;
                        if(_llamadasAServiciosWEB <= 0)
                            CerrarVentanaDeProgreso("");
                    }
                });
            }
        }
    }

    class ActualizarAusenciaDeSupervisorDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Produccion/ActualizarAusenciaDeSupervisorDePS";
            OPERATION_NAME = "ActualizarAusenciaDeSupervisorDePS";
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
            PropertyInfo _parametroId = new PropertyInfo();
            _parametroId.setName("pId");
            _parametroId.setValue(params[4]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[5]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroNombreDeEmpleado);
            request.addProperty(_parametroTipoDeAusencia);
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

    class ActualizarTotalDeCajasSupervisorDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarTotalDeCajasSupervisorDePS";
            OPERATION_NAME = "ActualizarTotalDeCajasSupervisorDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Termoformado.svc";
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
            PropertyInfo _parametroTotalCajas = new PropertyInfo();
            _parametroTotalCajas.setName("pTotalCajas");
            _parametroTotalCajas.setValue(params[4]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[5]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroCodigoDeProducto);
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

    class BorrarAusenciaDeSupervisorDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Produccion/BorrarAusenciaDeSupervisorDePS";
            OPERATION_NAME = "BorrarAusenciaDeSupervisorDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Produccion.svc";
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

    class ValidarDatosDeSupervisorDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Produccion/ValidarDatosDeSupervisorDePS";
            OPERATION_NAME = "ValidarDatosDeSupervisorDePS";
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

    class DTOCajasporEmpacador {
        public String CodigoDeMaquina;
        public String CodigoDeProducto;
        public String NombreDeEmpacador;
        public String CajasPorEmpacador;
    }

    private void MostrarVentanaDeProgreso() {
        if(!_ventanaDeProgreso.isShowing()) {
            _ventanaDeProgreso.setMessage("Actualizando...");
            _ventanaDeProgreso.setCancelable(false);
            _ventanaDeProgreso.show();
        }
    }

    private void CerrarVentanaDeProgreso(String pExcepcion) {
        /*_lblInfo.setText(pExcepcion.compareTo("") != 0 ? pExcepcion : "Listo");
        _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaStandBy));*/

        _ventanaDeProgreso.cancel();
    }
}