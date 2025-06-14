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
import android.text.Editable;
import android.text.TextWatcher;
import android.text.method.DigitsKeyListener;
import android.view.KeyEvent;
import android.view.MotionEvent;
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

import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.Date;
import java.util.List;
import java.util.Locale;


public class MaquinaDePSActivity extends Activity {
    List<String> _listaCausasDeParadaPorGrupo = new ArrayList<String>();
    private TimePickerDialog _seleccionadorDeHora;
    private DatePickerDialog _seleccionadorDeFecha;
    private SimpleDateFormat dateFormatter;
    private Handler mHandler = new Handler();
    private final String[] opciones = {
            "Arranque de máquina",
            "Parada de máquina",
            "Bobinas utilizadas",
            "Bobinas no conforme",
            "Parámetros de máquina",
            "Control de J600"
    };
    TextView _lblInfo;
    ProgressDialog _ventanaDeProgreso;
    int _llamadasAServiciosWEB = 0;
    int _llamada = 0;
    List<DTOCausasDeParada> _causasDeParada;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_maquina_de_ps);
        _lblInfo = (TextView) findViewById(R.id.lblInfo);
        _ventanaDeProgreso = new ProgressDialog(this, R.style.TemaVentanaDeProgreso);
        dateFormatter = new SimpleDateFormat("dd/MM/yyyy", Locale.US);
        _causasDeParada = new ArrayList<DTOCausasDeParada>();

        EstablecerFechaPorDefecto();
        HacerInvisibleLosFrames();
        CargarLaListaDeOpcionesYSusAcciones();
        ObtenerListasDeTurnosMaquinasOperadoresProductosGruposYCausasDeParada();

        //// agrega el listener para que se muestre el datePicker
        ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).setOnClickListener(new View.OnClickListener() {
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
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).setText(dateFormatter.format(newDate.getTime()));

                        ObtenerOperadores _operadores = new ObtenerOperadores();
                        try {
                            _operadores.execute(new String[]{ "1" });
                            if(_operadores.Excepcion != "") {
                                MostrarMensajeDeErrorPorPantalla(_operadores.Excepcion);
                            }
                        } catch (Exception ex) {
                            //MostrarMensajeDeError(_productos.Excepcion, true);
                        }
                    }
                },
                newCalendar.get(Calendar.YEAR),
                newCalendar.get(Calendar.MONTH),
                newCalendar.get(Calendar.DAY_OF_MONTH));

        AgregarListenerEnBotonSalir();
        AgregarListenerEnBotonConsultar();
        AgregarListenerEnBotonHoraDeArranque();
        AgregarListenerEnBotonAgregarParada();
        AgregarListenerEnBotonAgregarBobinaUtilizada();
        AgregarListenerEnBotonAgregarBobinaNoConforme();
        AgregarListenerEnBotonesDeParametrosYSacosDeJ600();
        AgregarListenerEnBotonAgregarLoteJ600();
        AgregarListenerEnBotonAgregarPesoEnPitillo();
    }

    private void EstablecerFechaPorDefecto() {
        Calendar _cal = Calendar.getInstance();
        if(_cal.get(Calendar.HOUR_OF_DAY) <= 6) {
            ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH) - 1)) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        }
        else {
            ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).setText(
                    (_cal.get(Calendar.DAY_OF_MONTH) < 10 ? "0" + String.valueOf(_cal.get(Calendar.DAY_OF_MONTH)) : String.valueOf(_cal.get(Calendar.DAY_OF_MONTH))) +
                            "/" +
                            (_cal.get(Calendar.MONTH) < 9 ? "0" + String.valueOf(_cal.get(Calendar.MONTH) + 1) : String.valueOf(_cal.get(Calendar.MONTH) + 1)) +
                            "/" +
                            (_cal.get(Calendar.YEAR))
            );
        }
    }

    private void HacerInvisibleLosFrames() {
        ((FrameLayout) findViewById(R.id.fraHoraDeArranqueMaquinaDePS)).setVisibility(View.INVISIBLE);
        ((FrameLayout) findViewById(R.id.fraParadaDeMaquinaDePS)).setVisibility(View.INVISIBLE);
        ((FrameLayout) findViewById(R.id.fraBobinaUtilizadaMaquinaDePS)).setVisibility(View.INVISIBLE);
        ((FrameLayout) findViewById(R.id.fraBobinaNoConformeMaquinaDePS)).setVisibility(View.INVISIBLE);
        ((FrameLayout) findViewById(R.id.fraParametrosMaquinaDePS)).setVisibility(View.INVISIBLE);
        ((FrameLayout) findViewById(R.id.fraControlJ600MaquinaDePS)).setVisibility(View.INVISIBLE);
    }

    private void CargarLaListaDeOpcionesYSusAcciones() {
        final ListView lstOpciones = (ListView) findViewById(R.id.lstOpcionesMaquinaDePS);

        lstOpciones.setAdapter(new ArrayAdapter<String>(this, R.layout.item_de_lista_de_opciones, android.R.id.text1, opciones));
        lstOpciones.setOnItemClickListener(new AdapterView.OnItemClickListener() {
            @Override
            public void onItemClick(AdapterView<?> arg0, View arg1, int arg2, long arg3) {
                Enums.OpcionesDeCuerpo _opc = Enums.OpcionesDeCuerpo.valueOf(opciones[arg2].replace(" ", "_"));
                switch (_opc) {
                    case Arranque_de_máquina:
                        HacerVisibleFrameSeleccionado(R.id.fraHoraDeArranqueMaquinaDePS);
                        break;
                    case Parada_de_máquina:
                        HacerVisibleFrameSeleccionado(R.id.fraParadaDeMaquinaDePS);
                        break;
                    case Bobinas_utilizadas:
                        HacerVisibleFrameSeleccionado(R.id.fraBobinaUtilizadaMaquinaDePS);
                        break;
                    case Bobinas_no_conforme:
                        HacerVisibleFrameSeleccionado(R.id.fraBobinaNoConformeMaquinaDePS);
                        break;
                    case Parámetros_de_máquina:
                        HacerVisibleFrameSeleccionado(R.id.fraParametrosMaquinaDePS);
                        break;
                    case Control_de_J600:
                        HacerVisibleFrameSeleccionado(R.id.fraControlJ600MaquinaDePS);
                        break;
                }
            }
        });
    }

    private void ObtenerListasDeTurnosMaquinasOperadoresProductosGruposYCausasDeParada() {
        String _exp = "";
        ObtenerTurnos _turnos = new ObtenerTurnos();
        ObtenerMaquinas _maquinas = new ObtenerMaquinas();
        ObtenerProductos _productos = new ObtenerProductos();
        ObtenerOperadores _operadores = new ObtenerOperadores();
        ObtenerGruposDeCausaDeParada _gruposDeCausaDeParada = new ObtenerGruposDeCausaDeParada();
        ObtenerCausasDeParada _causasDeParada = new ObtenerCausasDeParada();

        try {
            _turnos.execute(new String[]{"null"});
            _maquinas.execute(new String[]{"1"});
            _productos.execute(new String[]{"1"});
            _operadores.execute(new String[]{"1"});
            _gruposDeCausaDeParada.execute(new String[]{"1"});
            _causasDeParada.execute(new String[]{"1"});
            if (_turnos.Excepcion != "" ||
                    _maquinas.Excepcion != "" ||
                    _productos.Excepcion != "" ||
                    _operadores.Excepcion != "" ||
                    _gruposDeCausaDeParada.Excepcion != "" ||
                    _causasDeParada.Excepcion != "") {
                _exp = _maquinas.Excepcion + "||" +
                        _productos.Excepcion + "||" +
                        _operadores.Excepcion + "||" +
                        _gruposDeCausaDeParada.Excepcion + "||" +
                        _causasDeParada.Excepcion + "||";
                MostrarMensajeDeErrorPorPantalla(_exp);
            }
        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), true);
        }
    }

    private void MostrarMensajeDeErrorPorPantalla(String pExcepcion) {
        Toast.makeText(MaquinaDePSActivity.this, pExcepcion.toString(), Toast.LENGTH_LONG).show();
    }

    private void HacerVisibleFrameSeleccionado(int pView) {
        ((FrameLayout) findViewById(R.id.fraHoraDeArranqueMaquinaDePS)).setVisibility(R.id.fraHoraDeArranqueMaquinaDePS == pView ? View.VISIBLE : View.GONE);
        ((FrameLayout) findViewById(R.id.fraParadaDeMaquinaDePS)).setVisibility(R.id.fraParadaDeMaquinaDePS == pView ? View.VISIBLE : View.GONE);
        ((FrameLayout) findViewById(R.id.fraBobinaUtilizadaMaquinaDePS)).setVisibility(R.id.fraBobinaUtilizadaMaquinaDePS == pView ? View.VISIBLE : View.GONE);
        ((FrameLayout) findViewById(R.id.fraBobinaNoConformeMaquinaDePS)).setVisibility(R.id.fraBobinaNoConformeMaquinaDePS == pView ? View.VISIBLE : View.GONE);
        ((FrameLayout) findViewById(R.id.fraParametrosMaquinaDePS)).setVisibility(R.id.fraParametrosMaquinaDePS == pView ? View.VISIBLE : View.GONE);
        ((FrameLayout) findViewById(R.id.fraControlJ600MaquinaDePS)).setVisibility(R.id.fraControlJ600MaquinaDePS == pView ? View.VISIBLE : View.GONE);
    }

    private void AgregarListenerEnBotonSalir() {
        ((Button) findViewById(R.id.btnSalirDeMaquinaDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                finish();
            }
        });
    }

    private void AgregarListenerEnBotonConsultar() {
        ((Button) findViewById(R.id.btnConsultarMaquinaDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                if (((EditText) findViewById(R.id.txtFechaMaquinaDePS)).getText().toString().compareTo("") == 0 ||
                        ((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).getSelectedItemPosition() <= 0 ||
                        ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePS)).getSelectedItemPosition() <= 0 ||
                        ((Spinner) findViewById(R.id.drpOperadoresMaquinaDePS)).getSelectedItemPosition() <= 0) {
                    return;
                }

                LimpiarControles();
                String _exp = "";

                String _fecha = ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).getText().toString();
                String _turno = ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).getSelectedView()).getText().toString();
                String _maquina = ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePS)).getSelectedView()).getText().toString();
                String _operador = ((TextView) ((Spinner) findViewById(R.id.drpOperadoresMaquinaDePS)).getSelectedView()).getText().toString();

                _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                //// obtener datos del día, turno y laminadora especificado
                ObtenerHoraDeArranqueSacosDeJ600YParametrosDeMaquinaDePS _horaDeArranque = new ObtenerHoraDeArranqueSacosDeJ600YParametrosDeMaquinaDePS();
                ObtenerParadasDeMaquinaDePS _paradas = new ObtenerParadasDeMaquinaDePS();
                ObtenerBobinasUtilizadasDeMaquinaDePS _bobinasUtilizadas = new ObtenerBobinasUtilizadasDeMaquinaDePS();
                ObtenerBobinasNoConformeDeMaquinaDePS _bobinasNoConformes = new ObtenerBobinasNoConformeDeMaquinaDePS();
                ObtenerControlDeJ600DeMaquinaDePS _controlDeJ600 = new ObtenerControlDeJ600DeMaquinaDePS();
                ObtenerControlDePesoDePitilloDeMaquinaDePS _controlDePesoPitillo = new ObtenerControlDePesoDePitilloDeMaquinaDePS();
                try {
                    _horaDeArranque.execute(new String[]{
                            _fecha,
                            _turno,
                            _maquina,
                            _operador
                    });
                    _paradas.execute(new String[]{
                            _fecha,
                            _turno,
                            _maquina,
                            _operador
                    });
                    _bobinasUtilizadas.execute(new String[]{
                            _fecha,
                            _turno,
                            _maquina,
                            _operador
                    });
                    _bobinasNoConformes.execute(new String[]{
                            _fecha,
                            _turno,
                            _maquina,
                            _operador
                    });
                    _controlDeJ600.execute(new String[]{
                            _fecha,
                            _turno,
                            _maquina,
                            _operador
                    });
                    _controlDePesoPitillo.execute(new String[]{
                            _fecha,
                            _turno,
                            _maquina,
                            _operador
                    });
                }
                catch (Exception ex) {
                    MostrarMensajeDeError(ex.getMessage(), true);
                }
            }
        });
    }

    private void LimpiarControles() {
        ((EditText) findViewById(R.id.txtHoraDeArranqueDePS)).setText("");
        ((EditText) findViewById(R.id.txtPresionPreformadoMaquinaDePS)).setText("");
        ((EditText) findViewById(R.id.txtPresionFormacionMaquinaDePS)).setText("");
        ((EditText) findViewById(R.id.txtPresionSopladoMaquinaDePS)).setText("");
        ((EditText) findViewById(R.id.txtVelocidadCiclosMinutosMaquinaDePS)).setText("");
        ((EditText) findViewById(R.id.txtPresionDeVacioMaquinaDePS)).setText("");
        ((EditText) findViewById(R.id.txtPotenciaDelTornilloMaquinaDePS)).setText("");
        ((EditText) findViewById(R.id.txtVelocidadArrastreMaquinaDePS)).setText("");
        ((EditText) findViewById(R.id.txtVelocidadCorteMaquinaDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona1PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona2PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona3PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona4PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona5PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona6PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona7PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona8PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona9PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona10PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona11PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona12PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtZona13PlanchaTornilloDePS)).setText("");
        ((EditText) findViewById(R.id.txtSacosJ600UtilizadosMaquinaDePS)).setText("");
    }

    private void AgregarListenerEnBotonHoraDeArranque() {
        final EditText txtHoraDeParada = (EditText) findViewById(R.id.txtHoraDeArranqueDePS);
        txtHoraDeParada.setWidth(50);
        txtHoraDeParada.setBackgroundResource(R.drawable.cell_shape);
        txtHoraDeParada.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txtHoraDeParada = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int hour = mcurrentTime.get(Calendar.HOUR_OF_DAY);
                int minute = mcurrentTime.get(Calendar.MINUTE);

                _seleccionadorDeHora = new TimePickerDialog(MaquinaDePSActivity.this, new TimePickerDialog.OnTimeSetListener() {
                    @Override
                    public void onTimeSet(TimePicker timePicker, int selectedHour, int selectedMinute) {
                        timePicker.setIs24HourView(false);
                        _txtHoraDeParada.setText(
                                (selectedHour > 9 ? selectedHour : "0" + selectedHour)
                                        + ":" +
                                        (selectedMinute > 9 ? selectedMinute : "0" + selectedMinute));
                        if (_txtHoraDeParada.getText().toString().compareTo("") != 0 && timePicker.isShown()) {
                            ActualizarBaseDeDatosConHoraDeArranqueMaquinaDePS(_txtHoraDeParada.getText().toString());
                            _llamada += 1;
                        }
                    }
                }, hour, minute, false);//Yes 24 hour time
                _seleccionadorDeHora.setTitle("Seleccione la hora de parada");
                _seleccionadorDeHora.show();
            }
        });
    }

    private void AgregarListenerEnBotonAgregarParada() {
        //// agrega el listener para agregar parada de máquina
        ((Button) findViewById(R.id.btnAgregarParadaMaquinaDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeParada("", "", "", "", "");
            }
        });
    }

    private void AgregarLineaDeParada(
            final String pId, String pHoraDeParada, String pTiempoDeParada, String pGrupoDeCausa, String pCausa
    ) {
        TableRow _tr = new TableRow(MaquinaDePSActivity.this);
        LinearLayout _ll = new LinearLayout(MaquinaDePSActivity.this);

        final EditText txtHoraDeParada = new EditText(MaquinaDePSActivity.this);
        txtHoraDeParada.setBackgroundResource(R.drawable.cell_shape);
        txtHoraDeParada.setWidth(95);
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
                _seleccionadorDeHora = new TimePickerDialog(MaquinaDePSActivity.this, new TimePickerDialog.OnTimeSetListener() {
                    @Override
                    public void onTimeSet(TimePicker timePicker, int selectedHour, int selectedMinute) {
                        timePicker.setIs24HourView(false);
                        _txtHoraDeParada.setText(
                                (selectedHour > 9 ? selectedHour : "0" + selectedHour)
                                        + ":" +
                                        (selectedMinute > 9 ? selectedMinute : "0" + selectedMinute));
                        TableRow _tr = (TableRow) _txtHoraDeParada.getParent().getParent();
                        ActualizarBaseDeDatosConParadasDeMaquinaDePS(_tr);
                    }
                }, hour, minute, false);//Yes 24 hour time
                _seleccionadorDeHora.setTitle("Seleccione la hora de parada");
                _seleccionadorDeHora.show();
            }
        });
        EditText txtTiempoDeParada = new EditText(MaquinaDePSActivity.this);
        txtTiempoDeParada.setBackgroundResource(R.drawable.cell_shape);
        txtTiempoDeParada.setWidth(95);
        txtTiempoDeParada.setTextSize(20);
        txtTiempoDeParada.setText(pTiempoDeParada);
        txtTiempoDeParada.setKeyListener(new DigitsKeyListener(false, true));
        final Spinner drpGruposDeCausaDeParada = new Spinner(MaquinaDePSActivity.this);
        drpGruposDeCausaDeParada.setBackgroundResource(R.drawable.drp_cell_shape);
        drpGruposDeCausaDeParada.setMinimumWidth(350);
        List<String> _grupos = new ArrayList<String>();
        for (int _grupo = 0; _grupo < ((Spinner) findViewById(R.id.drpGruposDeCausasDeParadaMaquinaDePS)).getCount(); _grupo++) {
            _grupos.add(((Spinner) findViewById(R.id.drpGruposDeCausasDeParadaMaquinaDePS)).getItemAtPosition(_grupo).toString());
        }
        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(MaquinaDePSActivity.this,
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
        final Spinner drpCausasDeParada = new Spinner(MaquinaDePSActivity.this);
        drpCausasDeParada.setBackgroundResource(R.drawable.drp_cell_shape);
        drpCausasDeParada.setMinimumWidth(350);
        TextView txtCausaDeParada = new TextView(this);
        txtCausaDeParada.setVisibility(View.INVISIBLE);
        txtCausaDeParada.setText(pCausa);
        ImageButton btnEliminarCausaDeParada = new ImageButton(MaquinaDePSActivity.this);
        btnEliminarCausaDeParada.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarCausaDeParada.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarCausaDeParada.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeParadaDeMaquinaDePS(
                        pId
                );
            }
        });
        EditText txtId = new EditText(MaquinaDePSActivity.this);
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
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) ((LinearLayout) v.getParent()).getParent();
                    ActualizarBaseDeDatosConParadasDeMaquinaDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        drpGruposDeCausaDeParada.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                if(position > 0) {
                    List<String> _causas = new ArrayList<String>();
                    _causas.add("...");
                    for (int _causa = 0; _causa < _causasDeParada.size(); _causa++) {
                        if (((TextView) view).getText().toString().compareTo(_causasDeParada.get(_causa).GrupoDeCausa) == 0) {
                            _causas.add(_causasDeParada.get(_causa).CausaDeParada);
                        }
                    }

                    ArrayAdapter<String> dataAdapterCausas = new ArrayAdapter<String>(MaquinaDePSActivity.this,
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
                if(((TextView) view).getText().toString().compareTo("") != 0 &&
                        position > 0) {
                    ActualizarBaseDeDatosConParadasDeMaquinaDePS(_tr);
                }
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });

        _tr.addView(_ll);

        ((TableLayout) findViewById(R.id.tblParadasMaquinaDePS)).addView(_tr,
                ((TableLayout) findViewById(R.id.tblParadasMaquinaDePS)).getChildCount() - 1);
    }

    private void AgregarListenerEnBotonAgregarBobinaUtilizada() {
        ((Button) findViewById(R.id.btnAgregarBobinaUtilizadaMaquinaDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeBobinaUtilizada("", "", "", "", "", "");
            }
        });
    }

    private void AgregarLineaDeBobinaUtilizada(
            final String pId, String pBobinaUtilizada, String pFecha, String pTurno, String pOperador, String pPesoDeCaja
    ) {
        TableRow _tr = new TableRow(MaquinaDePSActivity.this);
        LinearLayout _ll = new LinearLayout(MaquinaDePSActivity.this);

        EditText txtBobinaUtilizada = new EditText(MaquinaDePSActivity.this);
        txtBobinaUtilizada.setWidth(110);
        txtBobinaUtilizada.setBackgroundResource(R.drawable.cell_shape);
        txtBobinaUtilizada.setText(pBobinaUtilizada);
        txtBobinaUtilizada.setKeyListener(new DigitsKeyListener(false, true));
        txtBobinaUtilizada.setTextSize(20);
        txtBobinaUtilizada.addTextChangedListener(new TextWatcher() {
            @Override
            public void beforeTextChanged(CharSequence s, int start, int count, int after) {

            }

            @Override
            public void onTextChanged(CharSequence s, int start, int before, int count) {

            }

            @Override
            public void afterTextChanged(Editable s) {
                try {
                    if(Integer.parseInt(s.toString()) > 0) {
                        _lblInfo.setText("Verifique el dato de entrada en Número de Bobina");
                        _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                    }
                    else {
                        _lblInfo.setText("");
                    }
                } catch (Exception ex) {
                    _lblInfo.setText("Verifique] el dato de entrada en Número de Bobina");
                    _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
                }
            }
        });
        final EditText txtFecha = new EditText(MaquinaDePSActivity.this);
        txtFecha.setWidth(150);
        txtFecha.setBackgroundResource(R.drawable.cell_shape);
        txtFecha.setText(pFecha);
        txtFecha.setFocusable(false);
        txtFecha.setTextSize(20);
        txtFecha.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                final EditText _txtFecha = (EditText) v;
                Calendar mcurrentTime = Calendar.getInstance();
                int dia = mcurrentTime.get(Calendar.DAY_OF_MONTH);
                int mes = mcurrentTime.get(Calendar.MONTH);
                int ano = mcurrentTime.get(Calendar.YEAR);
                _seleccionadorDeFecha = new DatePickerDialog(
                        MaquinaDePSActivity.this,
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
                                ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePS(_tr);
                            }
                        }, ano, mes, dia);
                _seleccionadorDeFecha.setTitle("Seleccione la fecha");
                _seleccionadorDeFecha.show();
            }
        });
        final Spinner drpTurno = new Spinner(MaquinaDePSActivity.this);
        drpTurno.setMinimumWidth(150);
        drpTurno.setBackgroundResource(R.drawable.drp_cell_shape);
        List<String> _turnos = new ArrayList<String>();
        for (int _turno = 0; _turno < ((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).getCount(); _turno++) {
            _turnos.add(((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).getItemAtPosition(_turno).toString());
        }
        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(MaquinaDePSActivity.this,
                android.R.layout.simple_spinner_item, _turnos);
        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpTurno.setAdapter(dataAdapter);
        int _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpTurno.getCount(); _item++) {
            if (drpTurno.getItemAtPosition(_item).toString().compareTo(pTurno) == 0) {
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpTurno.setSelection(_indiceParaSeleccionar);
        Spinner drpOperador = new Spinner(this);
        drpOperador.setBackgroundResource(R.drawable.drp_cell_shape);
        drpOperador.setMinimumWidth(260);
        List<String> _operadores = new ArrayList<String>();
        for (int _operador = 0; _operador < ((Spinner) findViewById(R.id.drpOperadoresMaquinaDePS)).getCount(); _operador++) {
            _operadores.add(((Spinner) findViewById(R.id.drpOperadoresMaquinaDePS)).getItemAtPosition(_operador).toString());
        }
        ArrayAdapter<String> dataAdapterOperadores = new ArrayAdapter<String>(MaquinaDePSActivity.this,
                android.R.layout.simple_spinner_item, _operadores);
        dataAdapterOperadores.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        drpOperador.setAdapter(dataAdapterOperadores);
        _indiceParaSeleccionar = 0;
        for (int _item = 1; _item < drpOperador.getCount(); _item++) {
            if (drpOperador.getItemAtPosition(_item).toString().compareTo(pOperador) == 0) {
                _indiceParaSeleccionar = _item;
                break;
            }
        }
        drpOperador.setSelection(_indiceParaSeleccionar);
        EditText txtPesoCajaBulto = new EditText(this);
        txtPesoCajaBulto.setWidth(110);
        txtPesoCajaBulto.setBackgroundResource(R.drawable.cell_shape);
        txtPesoCajaBulto.setText(pPesoDeCaja);
        txtPesoCajaBulto.setKeyListener(new DigitsKeyListener(false, true));
        txtPesoCajaBulto.setTextSize(20);
        TextView txtTurno = new TextView(this);
        txtTurno.setVisibility(View.INVISIBLE);
        txtTurno.setText(pTurno);
        txtTurno.setTextSize(20);
        TextView txtOperador = new TextView(this);
        txtOperador.setVisibility(View.INVISIBLE);
        txtOperador.setText(pOperador);
        txtOperador.setTextSize(20);
        ImageButton btnEliminarBobinaUtilizada = new ImageButton(MaquinaDePSActivity.this);
        btnEliminarBobinaUtilizada.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarBobinaUtilizada.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarBobinaUtilizada.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeBobinaUtilizadaDeMaquinaDePS(
                        pId
                );
            }
        });
        EditText txtId = new EditText(MaquinaDePSActivity.this);
        //txtId.setWidth(120);
        txtId.setBackgroundResource(R.drawable.cell_shape);
        txtId.setText(pId);
        txtId.setVisibility(View.INVISIBLE);

        //// agrega los manejadores para actualizar la base de datos
        txtBobinaUtilizada.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        drpTurno.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                TableRow _tr = (TableRow) parent.getParent().getParent();
                if (((TextView) ((LinearLayout) _tr.getChildAt(0)).getChildAt(7)).getText().toString().compareTo("") == 0 &&
                        position > 0) {
                    ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePS(_tr);
                }
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });
        drpOperador.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                TableRow _tr = (TableRow) parent.getParent().getParent();
                if (((TextView) ((LinearLayout) _tr.getChildAt(0)).getChildAt(8)).getText().toString().compareTo("") == 0 &&
                        position > 0) {
                    ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePS(_tr);
                }
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });
        txtPesoCajaBulto.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePS(_tr);
                    return true;
                }
                return false;
            }
        });

        _ll.addView(txtBobinaUtilizada);
        _ll.addView(txtFecha);
        _ll.addView(drpTurno);
        _ll.addView(drpOperador);
        _ll.addView(txtPesoCajaBulto);
        _ll.addView(btnEliminarBobinaUtilizada);
        _ll.addView(txtId);
        _ll.addView(txtTurno);
        _ll.addView(txtOperador);

        _tr.addView(_ll);

        ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePS)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePS)).getChildCount() - 1);
    }

    private void AgregarListenerEnBotonAgregarBobinaNoConforme() {
        ((Button) findViewById(R.id.btnAgregarBobinaNoConformeMaquinaDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeBobinaNoConforme("", "");
            }
        });
    }

    private void AgregarLineaDeBobinaNoConforme(
            String pBobina, String pCaracteristica
    ) {
        TableRow _tr = new TableRow(MaquinaDePSActivity.this);
        LinearLayout _ll = new LinearLayout(MaquinaDePSActivity.this);

        EditText txtBobina = new EditText(MaquinaDePSActivity.this);
        txtBobina.setWidth(60);
        txtBobina.setBackgroundResource(R.drawable.cell_shape);
        txtBobina.setText(pBobina);
        txtBobina.setKeyListener(new DigitsKeyListener(false, true));
        EditText txtCaracteristica = new EditText(MaquinaDePSActivity.this);
        txtCaracteristica.setWidth(600);
        txtCaracteristica.setBackgroundResource(R.drawable.cell_shape);
        txtCaracteristica.setText(pCaracteristica);
        txtCaracteristica.setPadding(10, 0, 0, 0);

        //// agrega los manejadores para actualizar la base de datos
        txtBobina.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinasNoConformeDeMaquinaDePS(_tr);
                    return true;
                }
                return false;
            }
        });
        txtCaracteristica.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent().getParent();
                    ActualizarBaseDeDatosConBobinasNoConformeDeMaquinaDePS(_tr);
                    return true;
                }
                return false;
            }
        });

        _ll.addView(txtBobina);
        _ll.addView(txtCaracteristica);

        _tr.addView(_ll);

        ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePS)).addView(
                _tr,
                ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePS)).getChildCount() - 1);
    }

    private void AgregarListenerEnBotonesDeParametrosYSacosDeJ600() {
        ((EditText) findViewById(R.id.txtPresionPreformadoMaquinaDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtPresionFormacionMaquinaDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtPresionSopladoMaquinaDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtVelocidadCiclosMinutosMaquinaDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtPresionDeVacioMaquinaDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtPotenciaDelTornilloMaquinaDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtVelocidadArrastreMaquinaDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtVelocidadCorteMaquinaDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona1PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona2PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona3PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona4PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona5PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona6PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona6PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona7PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona8PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona9PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona10PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona11PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona12PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtZona13PlanchaTornilloDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConParametrosDeMaquinaDePS();
                    return true;
                }
                return false;
            }
        });
        ((EditText) findViewById(R.id.txtSacosJ600UtilizadosMaquinaDePS)).setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN) return true;
                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    ActualizarBaseDeDatosConSacosDeJ600DeMaquinaDePS(((EditText) v).getText().toString());
                    return true;
                }
                return false;
            }
        });
    }

    private void AgregarListenerEnBotonAgregarLoteJ600() {
        ((Button) findViewById(R.id.btnAgregarLoteDeJ600MaquinaDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDeJ600("", "", "");
            }
        });
    }

    private void AgregarLineaDeJ600(
            final String pId, String pEstibasDeJ600, String pLoteDeJ600
    ) {
        TableRow tr = new TableRow(MaquinaDePSActivity.this);

        EditText txtEstibasUtilizadas = new EditText(MaquinaDePSActivity.this);
        txtEstibasUtilizadas.setBackgroundResource(R.drawable.cell_shape);
        txtEstibasUtilizadas.setText(pEstibasDeJ600);
        txtEstibasUtilizadas.setKeyListener(new DigitsKeyListener(false, true));
        EditText txtLoteDeJ600 = new EditText(MaquinaDePSActivity.this);
        txtLoteDeJ600.setBackgroundResource(R.drawable.cell_shape);
        txtLoteDeJ600.setText(pLoteDeJ600);
        ImageButton btnEliminarControlDeJ600 = new ImageButton(MaquinaDePSActivity.this);
        btnEliminarControlDeJ600.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnEliminarControlDeJ600.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnEliminarControlDeJ600.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeControlDeJ600DeMaquinaDePS(
                        pId
                );
            }
        });
        EditText txtId = new EditText(MaquinaDePSActivity.this);
        txtId.setWidth(120);
        txtId.setBackgroundResource(R.drawable.cell_shape);
        txtId.setText(pId);
        txtId.setVisibility(View.INVISIBLE);

        txtEstibasUtilizadas.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent();
                    ActualizarBaseDeDatosConEstibasDeJ600YNumeroDeLoteDeMaquinaDePS(
                            ((EditText) _tr.getChildAt(0)).getText().toString(),
                            ((EditText) _tr.getChildAt(1)).getText().toString()
                    );
                    return true;
                }
                return false;
            }
        });
        txtLoteDeJ600.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (event.getAction() != KeyEvent.ACTION_DOWN)
                    return true;

                if (keyCode == 66) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent();
                    ActualizarBaseDeDatosConEstibasDeJ600YNumeroDeLoteDeMaquinaDePS(
                            ((EditText) _tr.getChildAt(0)).getText().toString(),
                            ((EditText) _tr.getChildAt(1)).getText().toString()
                    );
                    return true;
                }
                return false;
            }
        });

        tr.addView(txtEstibasUtilizadas);
        tr.addView(txtLoteDeJ600);
        tr.addView(btnEliminarControlDeJ600);
        tr.addView(txtId);

        ((TableLayout) findViewById(R.id.tblLoteJ600MaquinaDePS)).addView(
                tr,
                ((TableLayout) findViewById(R.id.tblLoteJ600MaquinaDePS)).getChildCount() - 1);
    }

    private void AgregarListenerEnBotonAgregarPesoEnPitillo() {
        ((Button) findViewById(R.id.btnControlDePesoDePitilloDePS)).setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                AgregarLineaDePesoEnPitillo("", "");
            }
        });
    }

    private void AgregarLineaDePesoEnPitillo(
            final String pId, String pPesoEnPtillo
    ) {
        TableRow tr = new TableRow(MaquinaDePSActivity.this);

        EditText txtPesoEnPitilloDeMaquinaDePS = new EditText(MaquinaDePSActivity.this);
        txtPesoEnPitilloDeMaquinaDePS.setBackgroundResource(R.drawable.cell_shape);
        txtPesoEnPitilloDeMaquinaDePS.setText(pPesoEnPtillo);
        txtPesoEnPitilloDeMaquinaDePS.setWidth(100);
        txtPesoEnPitilloDeMaquinaDePS.setKeyListener(new DigitsKeyListener(false, true));
        ImageButton btnPesoEnPitilloDeMaquinaDePS = new ImageButton(MaquinaDePSActivity.this);
        btnPesoEnPitilloDeMaquinaDePS.setBackgroundResource(R.drawable.boton_eliminar_en_tabla);
        btnPesoEnPitilloDeMaquinaDePS.setImageResource(R.drawable.boton_eliminar_pequenio);
        btnPesoEnPitilloDeMaquinaDePS.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                BorrarRegistroDeControlDePesoEnPitilloDeMaquinaDePS(
                        pId
                );
            }
        });
        btnPesoEnPitilloDeMaquinaDePS.setContentDescription(pId);
        EditText txtId = new EditText(MaquinaDePSActivity.this);
        txtId.setWidth(120);
        txtId.setBackgroundResource(R.drawable.cell_shape);
        txtId.setText(pId);
        txtId.setVisibility(View.INVISIBLE);

        txtPesoEnPitilloDeMaquinaDePS.setOnKeyListener(new View.OnKeyListener() {
            @Override
            public boolean onKey(View v, int keyCode, KeyEvent event) {
                if (keyCode == 66 && event.getAction() != KeyEvent.ACTION_UP) {
                    OcultarKeyboard(v);

                    TableRow _tr = (TableRow) v.getParent();
                    ActualizarBaseDeDatosConControlDePesoEnPitilloDeMaquinaDePS(_tr);
                    return true;
                }
                return false;
            }
        });

        tr.addView(txtPesoEnPitilloDeMaquinaDePS);
        tr.addView(btnPesoEnPitilloDeMaquinaDePS);
        tr.addView(txtId);

        ((TableLayout) findViewById(R.id.tblControlDePesoDePitilloDePS)).addView(
                tr,
                ((TableLayout) findViewById(R.id.tblControlDePesoDePitilloDePS)).getChildCount());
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(MaquinaDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpTurnos = (Spinner) findViewById(R.id.drpTurnosMaquinaDePS);
                        dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        drpTurnos.setAdapter(dataAdapter);

                        Calendar _cal = Calendar.getInstance();
                        int _turno = _cal.get(Calendar.HOUR_OF_DAY) <= 14 ? 1 :
                                (_cal.get(Calendar.HOUR_OF_DAY) >= 15 && _cal.get(Calendar.HOUR_OF_DAY) <= 22 ? 2 : 3);
                        ((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).setSelection(_turno);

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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(MaquinaDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpMaquinas = (Spinner) findViewById(R.id.drpMaquinasMaquinaDePS);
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

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(MaquinaDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpProductos = (Spinner) findViewById(R.id.drpProductosMaquinaDePS);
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
            /*SOAP_ACTION = "http://tempuri.org/Trabajador/ObtenerOperadoresPorPlanta";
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
                        List<String> _lista = new ArrayList<String>();
                        _lista.add("...");
                        SimpleDateFormat _sdfHoy = new SimpleDateFormat("dd/MM/yyyy");
                        SimpleDateFormat _sdf = new SimpleDateFormat("yyyy-MM-dd");
                        Date _hoy;
                        try {
                            _hoy = _sdfHoy.parse(((EditText) findViewById(R.id.txtFechaMaquinaDePS)).getText().toString());
                            for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                                String _temp1 = result[i].substring(result[i].indexOf("FechaDesactivacion=") + 19);
                                Date _fechaDeDesactivacion = _temp1.startsWith("null") ? _hoy : _sdf.parse(_temp1.substring(0, 10));

                                if (_hoy.compareTo(_fechaDeDesactivacion) <= 0) {
                                    String _temp = result[i].substring(result[i].indexOf("Nombre=") + 7);
                                    _lista.add(_temp.substring(0, _temp.indexOf(";")));
                                }
                            }

                            ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(MaquinaDePSActivity.this,
                                    android.R.layout.simple_spinner_item, _lista);
                            Spinner drpOperadores = (Spinner) findViewById(R.id.drpOperadoresMaquinaDePS);
                            dataAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                            drpOperadores.setAdapter(dataAdapter);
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
            if (Excepcion != "") {
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        List<String> _lista = new ArrayList<String>();
                        _lista.add("Seleccione...");
                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _temp = result[i].substring(result[i].indexOf("CodigoGrupoCausaParada=") + 23);
                            _lista.add(_temp.substring(0, _temp.indexOf(";")));
                        }

                        ArrayAdapter<String> dataAdapter = new ArrayAdapter<String>(MaquinaDePSActivity.this,
                                android.R.layout.simple_spinner_item, _lista);
                        Spinner drpGruposDeCausaDeParada = (Spinner) findViewById(R.id.drpGruposDeCausasDeParadaMaquinaDePS);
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
            if (Excepcion != "") {
                CerrarVentanaDeProgreso(Excepcion);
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

    private void BorrarRegistroDeParadaDeMaquinaDePS(String pId) {
        if (pId != ""
                ) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarParadaDeMaquinaDePS _parada = new BorrarParadaDeMaquinaDePS();
            try {
                _parada.execute(new String[]{
                        pId
                });
                if (_parada.Excepcion != "") {
                    _exp = _parada.Excepcion;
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

    private void BorrarRegistroDeBobinaUtilizadaDeMaquinaDePS(String pId) {
        if (pId != ""
                ) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarBobinaUtilizadaDeMaquinaDePS _bobinaUtilizada = new BorrarBobinaUtilizadaDeMaquinaDePS();
            try {
                _bobinaUtilizada.execute(new String[]{
                        pId
                });
                if (_bobinaUtilizada.Excepcion != "") {
                    _exp = _bobinaUtilizada.Excepcion;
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

    private void BorrarRegistroDeControlDeJ600DeMaquinaDePS(String pId) {
        if (pId != ""
                ) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarControlDeJ600DeMaquinaDePS _controlDeJ600 = new BorrarControlDeJ600DeMaquinaDePS();
            try {
                _controlDeJ600.execute(new String[]{
                        pId
                });
                if (_controlDeJ600.Excepcion != "") {
                    _exp = _controlDeJ600.Excepcion;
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

    private void BorrarRegistroDeControlDePesoEnPitilloDeMaquinaDePS(String pId) {
        if (pId != ""
                ) {
            String _exp = "";
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            BorrarControlDePesoEnPitilloDeMaquinaDePS _pesoPitillo = new BorrarControlDePesoEnPitilloDeMaquinaDePS();
            try {
                _pesoPitillo.execute(new String[]{
                        pId
                });
                if (_pesoPitillo.Excepcion != "") {
                    _exp = _pesoPitillo.Excepcion;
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

    private void ActualizarBaseDeDatosConHoraDeArranqueMaquinaDePS(String pHoraDeArranque) {
        ActualizarHoraDeArranqueMaquinaDePS _horaDeArranque = new ActualizarHoraDeArranqueMaquinaDePS();
        try {
            _horaDeArranque.execute(new String[]{
                    ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).getSelectedView()).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePS)).getSelectedView()).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpOperadoresMaquinaDePS)).getSelectedView()).getText().toString(),
                    pHoraDeArranque,
                    ""
            });

        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), true);
        }
    }

    private void ActualizarBaseDeDatosConParadasDeMaquinaDePS(TableRow pTr) {
        if (((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString() != "" &&
                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString() != "" &&
                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getSelectedItemPosition() > 0 &&
                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getSelectedItemPosition() > 0
                ) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarParadasDeMaquinaDePS _paradas = new ActualizarParadasDeMaquinaDePS();
            try {
                _paradas.execute(new String[]{
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadoresMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getSelectedItem().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getSelectedItem().toString(),
                        ""
                });

            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    private void ActualizarBaseDeDatosConBobinasUtilizadasDeMaquinaDePS(TableRow pTr) {
        if (((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString().compareTo("") != 0 &&
                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString().compareTo("") != 0 &&
                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getSelectedItemPosition() > 0 &&
                ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getSelectedItemPosition() > 0 &&
                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString().compareTo("") != 0
                ) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarBobinasUtilizadasDeMaquinaDePS _bobinasUtilizadas = new ActualizarBobinasUtilizadasDeMaquinaDePS();
            try {
                _bobinasUtilizadas.execute(new String[]{
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadoresMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(2)).getSelectedItem().toString(),
                        ((Spinner) ((LinearLayout) pTr.getChildAt(0)).getChildAt(3)).getSelectedItem().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(4)).getText().toString(),
                        ""
                });

            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }


        }
    }

    private void ActualizarBaseDeDatosConBobinasNoConformeDeMaquinaDePS(TableRow pTr) {
        if (((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString() != "" &&
                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString() != ""
                ) {
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarBobinasNoConformeDeMaquinaDePS _bobinasNoConforme = new ActualizarBobinasNoConformeDeMaquinaDePS();
            try {
                _bobinasNoConforme.execute(new String[]{
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadoresMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString(),
                        ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString(),
                        ""
                });

            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        }
    }

    private void ActualizarBaseDeDatosConParametrosDeMaquinaDePS() {
        /*if (((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(0)).getText().toString() != "" &&
                ((EditText) ((LinearLayout) pTr.getChildAt(0)).getChildAt(1)).getText().toString() != ""
                ) {*/
            String _exp = "";
            _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarParametrosDeMaquinaDePS _parametros = new ActualizarParametrosDeMaquinaDePS();
            try {
                TableRow _trTermoformado = (TableRow) ((TableLayout) findViewById(R.id.tblParametrosTermoformadoraMaquinaDePS)).getChildAt(1);
                TableRow _trPitillera = (TableRow) ((TableLayout) findViewById(R.id.tblParametrosPitilleraMaquinaDePS)).getChildAt(1);
                TableRow _trTemperaturasZonas1a7 = (TableRow) ((TableLayout) findViewById(R.id.tblTemperaturasMaquinaDePS)).getChildAt(1);
                TableRow _trTemperaturasZonas8a13 = (TableRow) ((TableLayout) findViewById(R.id.tblTemperaturasMaquinaDePS)).getChildAt(3);
                _parametros.execute(new String[]{
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadoresMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((EditText) _trTermoformado.getChildAt(0)).getText().toString(),
                        ((EditText) _trTermoformado.getChildAt(1)).getText().toString(),
                        ((EditText) _trTermoformado.getChildAt(2)).getText().toString(),
                        ((EditText) _trTermoformado.getChildAt(3)).getText().toString(),
                        ((EditText) _trPitillera.getChildAt(0)).getText().toString(),
                        ((EditText) _trPitillera.getChildAt(1)).getText().toString(),
                        ((EditText) _trPitillera.getChildAt(2)).getText().toString(),
                        ((EditText) _trPitillera.getChildAt(3)).getText().toString(),
                        ((EditText) _trTemperaturasZonas1a7.getChildAt(0)).getText().toString(),
                        ((EditText) _trTemperaturasZonas1a7.getChildAt(1)).getText().toString(),
                        ((EditText) _trTemperaturasZonas1a7.getChildAt(2)).getText().toString(),
                        ((EditText) _trTemperaturasZonas1a7.getChildAt(3)).getText().toString(),
                        ((EditText) _trTemperaturasZonas1a7.getChildAt(4)).getText().toString(),
                        ((EditText) _trTemperaturasZonas1a7.getChildAt(5)).getText().toString(),
                        ((EditText) _trTemperaturasZonas1a7.getChildAt(6)).getText().toString(),
                        ((EditText) _trTemperaturasZonas8a13.getChildAt(0)).getText().toString(),
                        ((EditText) _trTemperaturasZonas8a13.getChildAt(1)).getText().toString(),
                        ((EditText) _trTemperaturasZonas8a13.getChildAt(2)).getText().toString(),
                        ((EditText) _trTemperaturasZonas8a13.getChildAt(3)).getText().toString(),
                        ((EditText) _trTemperaturasZonas8a13.getChildAt(4)).getText().toString(),
                        ((EditText) _trTemperaturasZonas8a13.getChildAt(5)).getText().toString(),
                        ""
                });

            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }
        //}
    }

    private boolean ActualizarBaseDeDatosConEstibasDeJ600YNumeroDeLoteDeMaquinaDePS(String pEstibsaDeJ600,
                                                                                    String pNumeroDeLote) {
        if (pEstibsaDeJ600.compareTo("") != 0 &&
                pNumeroDeLote.compareTo("") != 0) {
            ActualizarEstibasDeJ600YNumeroDeLoteDeMaquinaDePS _actualizar = new ActualizarEstibasDeJ600YNumeroDeLoteDeMaquinaDePS();
            try {
                _lblInfo.setTextColor(ColorStateList.valueOf(R.color.colorDeTextoParaInformacion));
                _lblInfo.setText("Actualizando...");
                _actualizar.execute(new String[]{
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePS)).getSelectedView()).getText().toString(),
                        pEstibsaDeJ600,
                        pNumeroDeLote,
                        ""
                });

            } catch (Exception ex) {
                MostrarMensajeDeError(_actualizar.Excepcion, true);
            }
            return true;
        } else {
            return false;
        }
    }

    private void ActualizarBaseDeDatosConSacosDeJ600DeMaquinaDePS(String pSacosDeJ600) {
        ActualizarSacosDeJ600DeMaquinaDePS _sacosDeJ600 = new ActualizarSacosDeJ600DeMaquinaDePS();
        try {
            _sacosDeJ600.execute(new String[]{
                    ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).getSelectedView()).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePS)).getSelectedView()).getText().toString(),
                    ((TextView) ((Spinner) findViewById(R.id.drpOperadoresMaquinaDePS)).getSelectedView()).getText().toString(),
                    pSacosDeJ600,
                    ""
            });

        } catch (Exception ex) {
            MostrarMensajeDeError(ex.getMessage(), true);
        }
    }

    private void ActualizarBaseDeDatosConControlDePesoEnPitilloDeMaquinaDePS(TableRow pTr) {
        if (((EditText) pTr.getChildAt(0)).getText().toString().compareTo("") != 0) {
            String _exp = "";
            _lblInfo.setTextColor(getResources().getColor(R.color.colorDeTextoParaInformacion));
            _lblInfo.setText("Actualizando...");
            ActualizarControlDePesoEnPitilloDeMaquinaDePS _pesoPitillo = new ActualizarControlDePesoEnPitilloDeMaquinaDePS();
            try {
                _pesoPitillo.execute(new String[]{
                        ((EditText) findViewById(R.id.txtFechaMaquinaDePS)).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpTurnosMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpMaquinasMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((TextView) ((Spinner) findViewById(R.id.drpOperadoresMaquinaDePS)).getSelectedView()).getText().toString(),
                        ((EditText) pTr.getChildAt(0)).getText().toString(),
                        ((ImageButton) pTr.getChildAt(1)).getContentDescription().toString(),
                        ""
                });

            } catch (Exception ex) {
                MostrarMensajeDeError(ex.getMessage(), true);
            }


        }
    }

    class ActualizarHoraDeArranqueMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarHoraDeArranqueMaquinaDePS";
            OPERATION_NAME = "ActualizarHoraDeArranqueMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroHoraDeArranque = new PropertyInfo();
            _parametroHoraDeArranque.setName("pHoraDeArranque");
            _parametroHoraDeArranque.setValue(params[4]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[5]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroHoraDeArranque);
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

    class ActualizarParadasDeMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarParadasDeMaquinaDePS";
            OPERATION_NAME = "ActualizarParadasDeMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroHoraDeParada = new PropertyInfo();
            _parametroHoraDeParada.setName("pHoraDeParada");
            _parametroHoraDeParada.setValue(params[4]);
            PropertyInfo _parametroTiempoDeParada = new PropertyInfo();
            _parametroTiempoDeParada.setName("pTiempoDeParada");
            _parametroTiempoDeParada.setValue(params[5]);
            PropertyInfo _parametroGrupoDeCausa = new PropertyInfo();
            _parametroGrupoDeCausa.setName("pGrupoDeCausa");
            _parametroGrupoDeCausa.setValue(params[6]);
            PropertyInfo _parametroCausa = new PropertyInfo();
            _parametroCausa.setName("pCausa");
            _parametroCausa.setValue(params[7]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[8]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroHoraDeParada);
            request.addProperty(_parametroTiempoDeParada);
            request.addProperty(_parametroGrupoDeCausa);
            request.addProperty(_parametroCausa);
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

    class ActualizarBobinasUtilizadasDeMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarBobinasUtilizadasDeMaquinaDePS";
            OPERATION_NAME = "ActualizarBobinasUtilizadasDeMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroBobinaUtilizada = new PropertyInfo();
            _parametroBobinaUtilizada.setName("pBobinaUtilizada");
            _parametroBobinaUtilizada.setValue(params[4]);
            PropertyInfo _parametroFechaDeBobina = new PropertyInfo();
            _parametroFechaDeBobina.setName("pFechaDeBobina");
            _parametroFechaDeBobina.setValue(params[5]);
            PropertyInfo _parametroTurnoDeBobina = new PropertyInfo();
            _parametroTurnoDeBobina.setName("pTurnoDeBobina");
            _parametroTurnoDeBobina.setValue(params[6]);
            PropertyInfo _parametroOperadorDeBobina = new PropertyInfo();
            _parametroOperadorDeBobina.setName("pOperadorDeBobina");
            _parametroOperadorDeBobina.setValue(params[7]);
            PropertyInfo _parametroPeso = new PropertyInfo();
            _parametroPeso.setName("pPeso");
            _parametroPeso.setValue(params[8]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[9]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroBobinaUtilizada);
            request.addProperty(_parametroFechaDeBobina);
            request.addProperty(_parametroTurnoDeBobina);
            request.addProperty(_parametroOperadorDeBobina);
            request.addProperty(_parametroPeso);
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

    class ActualizarBobinasNoConformeDeMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarBobinasNoConformeDeMaquinaDePS";
            OPERATION_NAME = "ActualizarBobinasNoConformeDeMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroBobina = new PropertyInfo();
            _parametroBobina.setName("pBobina");
            _parametroBobina.setValue(params[4]);
            PropertyInfo _parametroCaracteristica = new PropertyInfo();
            _parametroCaracteristica.setName("pCaracteristica");
            _parametroCaracteristica.setValue(params[5]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[6]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroBobina);
            request.addProperty(_parametroCaracteristica);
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

    class ActualizarParametrosDeMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarParametrosDeMaquinaDePS";
            OPERATION_NAME = "ActualizarParametrosDeMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroPresionDePreformado = new PropertyInfo();
            _parametroPresionDePreformado.setName("pPresionDePreformado");
            _parametroPresionDePreformado.setValue(params[4]);
            PropertyInfo _parametroPresionDeFormacion = new PropertyInfo();
            _parametroPresionDeFormacion.setName("pPresionDeFormacion");
            _parametroPresionDeFormacion.setValue(params[5]);
            PropertyInfo _parametroPresionDeSoplado = new PropertyInfo();
            _parametroPresionDeSoplado.setName("pPresionDeSoplado");
            _parametroPresionDeSoplado.setValue(params[6]);
            PropertyInfo _parametroVelocidad = new PropertyInfo();
            _parametroVelocidad.setName("pVelocidad");
            _parametroVelocidad.setValue(params[7]);
            PropertyInfo _parametroPresionDeVacio = new PropertyInfo();
            _parametroPresionDeVacio.setName("pPresionDeVacio");
            _parametroPresionDeVacio.setValue(params[8]);
            PropertyInfo _parametroPotenciaDeTornillo = new PropertyInfo();
            _parametroPotenciaDeTornillo.setName("pPotenciaDeTornillo");
            _parametroPotenciaDeTornillo.setValue(params[9]);
            PropertyInfo _parametroVelocidadDeArrastre = new PropertyInfo();
            _parametroVelocidadDeArrastre.setName("pVelocidadDeArrastre");
            _parametroVelocidadDeArrastre.setValue(params[10]);
            PropertyInfo _parametroVelocidadDeCorte = new PropertyInfo();
            _parametroVelocidadDeCorte.setName("pVelocidadDeCorte");
            _parametroVelocidadDeCorte.setValue(params[11]);
            PropertyInfo _parametroZona1 = new PropertyInfo();
            _parametroZona1.setName("pZona1");
            _parametroZona1.setValue(params[12]);
            PropertyInfo _parametroZona2 = new PropertyInfo();
            _parametroZona2.setName("pZona2");
            _parametroZona2.setValue(params[13]);
            PropertyInfo _parametroZona3 = new PropertyInfo();
            _parametroZona3.setName("pZona3");
            _parametroZona3.setValue(params[14]);
            PropertyInfo _parametroZona4 = new PropertyInfo();
            _parametroZona4.setName("pZona4");
            _parametroZona4.setValue(params[15]);
            PropertyInfo _parametroZona5 = new PropertyInfo();
            _parametroZona5.setName("pZona5");
            _parametroZona5.setValue(params[16]);
            PropertyInfo _parametroZona6 = new PropertyInfo();
            _parametroZona6.setName("pZona6");
            _parametroZona6.setValue(params[17]);
            PropertyInfo _parametroZona7 = new PropertyInfo();
            _parametroZona7.setName("pZona7");
            _parametroZona7.setValue(params[18]);
            PropertyInfo _parametroZona8 = new PropertyInfo();
            _parametroZona8.setName("pZona8");
            _parametroZona8.setValue(params[19]);
            PropertyInfo _parametroZona9 = new PropertyInfo();
            _parametroZona9.setName("pZona9");
            _parametroZona9.setValue(params[20]);
            PropertyInfo _parametroZona10 = new PropertyInfo();
            _parametroZona10.setName("pZona10");
            _parametroZona10.setValue(params[21]);
            PropertyInfo _parametroZona11 = new PropertyInfo();
            _parametroZona11.setName("pZona11");
            _parametroZona11.setValue(params[22]);
            PropertyInfo _parametroZona12 = new PropertyInfo();
            _parametroZona12.setName("pZona12");
            _parametroZona12.setValue(params[23]);
            PropertyInfo _parametroZona13 = new PropertyInfo();
            _parametroZona13.setName("pZona13");
            _parametroZona13.setValue(params[24]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[25]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroPresionDePreformado);
            request.addProperty(_parametroPresionDeFormacion);
            request.addProperty(_parametroPresionDeSoplado);
            request.addProperty(_parametroVelocidad);
            request.addProperty(_parametroPresionDeVacio);
            request.addProperty(_parametroPotenciaDeTornillo);
            request.addProperty(_parametroVelocidadDeArrastre);
            request.addProperty(_parametroVelocidadDeCorte);
            request.addProperty(_parametroZona1);
            request.addProperty(_parametroZona2);
            request.addProperty(_parametroZona3);
            request.addProperty(_parametroZona4);
            request.addProperty(_parametroZona5);
            request.addProperty(_parametroZona6);
            request.addProperty(_parametroZona7);
            request.addProperty(_parametroZona8);
            request.addProperty(_parametroZona9);
            request.addProperty(_parametroZona10);
            request.addProperty(_parametroZona11);
            request.addProperty(_parametroZona12);
            request.addProperty(_parametroZona13);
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

    class ActualizarEstibasDeJ600YNumeroDeLoteDeMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarEstibasDeJ600YNumeroDeLoteDeMaquinaDePS";
            OPERATION_NAME = "ActualizarEstibasDeJ600YNumeroDeLoteDeMaquinaDePS";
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
            PropertyInfo _parametroEstibasDeJ600 = new PropertyInfo();
            _parametroEstibasDeJ600.setName("pNumeroDeEstibas");
            _parametroEstibasDeJ600.setValue(params[3]);
            PropertyInfo _parametroLoteDeJ600 = new PropertyInfo();
            _parametroLoteDeJ600.setName("pLoteDeJ600");
            _parametroLoteDeJ600.setValue(params[4]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[5]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroEstibasDeJ600);
            request.addProperty(_parametroLoteDeJ600);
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

    class ActualizarSacosDeJ600DeMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarSacosDeJ600DeMaquinaDePS";
            OPERATION_NAME = "ActualizarSacosDeJ600DeMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroSacosDeJ600 = new PropertyInfo();
            _parametroSacosDeJ600.setName("pSacosDeJ600");
            _parametroSacosDeJ600.setValue(params[4]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[5]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroSacosDeJ600);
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

    class ActualizarControlDePesoEnPitilloDeMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ActualizarControlDePesoEnPitilloDeMaquinaDePS";
            OPERATION_NAME = "ActualizarControlDePesoEnPitilloDeMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);
            PropertyInfo _parametroPeso = new PropertyInfo();
            _parametroPeso.setName("pPesoDeBulto");
            _parametroPeso.setValue(params[4]);
            PropertyInfo _parametroId = new PropertyInfo();
            _parametroId.setName("pId");
            _parametroId.setValue(params[5]);
            PropertyInfo _parametroUsuario = new PropertyInfo();
            _parametroUsuario.setName("pUsuario");
            _parametroUsuario.setValue(params[6]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);
            request.addProperty(_parametroPeso);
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

    class BorrarBobinaUtilizadaDeMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/BorrarBobinaUtilizadaDeMaquinaDePS";
            OPERATION_NAME = "BorrarBobinaUtilizadaDeMaquinaDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Termoformado.svc";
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

    class BorrarControlDeJ600DeMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/BorrarControlDeJ600DeMaquinaDePS";
            OPERATION_NAME = "BorrarControlDeJ600DeMaquinaDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Termoformado.svc";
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

    class BorrarControlDePesoEnPitilloDeMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/BorrarControlDePesoEnPitilloDeMaquinaDePS";
            OPERATION_NAME = "BorrarControlDePesoEnPitilloDeMaquinaDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Termoformado.svc";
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

    class BorrarParadaDeMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/BorrarParadaDeMaquinaDePS";
            OPERATION_NAME = "BorrarParadaDeMaquinaDePS";
            SOAP_ADDRESS = "http://172.16.5.135/Intranet/Servicios/Operaciones/Poliestireno/Termoformado.svc";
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

    class ObtenerHoraDeArranqueSacosDeJ600YParametrosDeMaquinaDePS extends AsyncTask<String, Void, String> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerHoraDeArranqueSacosDeJ600YParametrosDeMaquinaDePS";
            OPERATION_NAME = "ObtenerHoraDeArranqueSacosDeJ600YParametrosDeMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
            request.addProperty(_parametroNombreDeOperador);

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
            if (Excepcion != "") {
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        if(response != null) {
                            ((EditText) findViewById(R.id.txtHoraDeArranqueDePS)).setText(
                                    !response.substring(response.indexOf("HoraDeArranque=") + 15).startsWith("anyType") ?
                                            response.substring(response.indexOf("HoraDeArranque=") + 15)
                                                    .substring(0, response.substring(response.indexOf("HoraDeArranque=") + 15).indexOf(";")).substring(0, 5) : ""
                            );
                            ((EditText) findViewById(R.id.txtPresionPreformadoMaquinaDePS)).setText(
                                    !response.substring(response.indexOf("PresionDePreformado=") + 20).startsWith("anyType") ?
                                            response.substring(response.indexOf("PresionDePreformado=") + 20)
                                                    .substring(0, response.substring(response.indexOf("PresionDePreformado=") + 20).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtPresionFormacionMaquinaDePS)).setText(
                                    !response.substring(response.indexOf("PresionDeFormacion=") + 19).startsWith("anyType") ?
                                            response.substring(response.indexOf("PresionDeFormacion=") + 19)
                                                    .substring(0, response.substring(response.indexOf("PresionDeFormacion=") + 19).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtPresionSopladoMaquinaDePS)).setText(
                                    !response.substring(response.indexOf("PresionDeSoplado=") + 17).startsWith("anyType") ?
                                            response.substring(response.indexOf("PresionDeSoplado=") + 17)
                                                    .substring(0, response.substring(response.indexOf("PresionDeSoplado=") + 17).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtVelocidadCiclosMinutosMaquinaDePS)).setText(
                                    !response.substring(response.indexOf("Velocidad=") + 10).startsWith("anyType") ?
                                            response.substring(response.indexOf("Velocidad=") + 10)
                                                    .substring(0, response.substring(response.indexOf("Velocidad=") + 10).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtPresionDeVacioMaquinaDePS)).setText(
                                    !response.substring(response.indexOf("PresionDeVacio=") + 15).startsWith("anyType") ?
                                            response.substring(response.indexOf("PresionDeVacio=") + 15)
                                                    .substring(0, response.substring(response.indexOf("PresionDeVacio=") + 15).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtPotenciaDelTornilloMaquinaDePS)).setText(
                                    !response.substring(response.indexOf("PotenciaDeTornillo=") + 19).startsWith("anyType") ?
                                            response.substring(response.indexOf("PotenciaDeTornillo=") + 19)
                                                    .substring(0, response.substring(response.indexOf("PotenciaDeTornillo=") + 19).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtVelocidadArrastreMaquinaDePS)).setText(
                                    !response.substring(response.indexOf("VelocidadDeArrastre=") + 20).startsWith("anyType") ?
                                            response.substring(response.indexOf("VelocidadDeArrastre=") + 20)
                                                    .substring(0, response.substring(response.indexOf("VelocidadDeArrastre=") + 20).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtVelocidadCorteMaquinaDePS)).setText(
                                    !response.substring(response.indexOf("VelocidadDeCorte=") + 17).startsWith("anyType") ?
                                            response.substring(response.indexOf("VelocidadDeCorte=") + 17)
                                                    .substring(0, response.substring(response.indexOf("VelocidadDeCorte=") + 17).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona1PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona1PlanchaTornillo=") + 21).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona1PlanchaTornillo=") + 21)
                                                    .substring(0, response.substring(response.indexOf("Zona1PlanchaTornillo=") + 21).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona2PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona2PlanchaTornillo=") + 21).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona2PlanchaTornillo=") + 21)
                                                    .substring(0, response.substring(response.indexOf("Zona2PlanchaTornillo=") + 21).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona3PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona3PlanchaTornillo=") + 21).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona3PlanchaTornillo=") + 21)
                                                    .substring(0, response.substring(response.indexOf("Zona3PlanchaTornillo=") + 21).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona4PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona4PlanchaTornillo=") + 21).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona4PlanchaTornillo=") + 21)
                                                    .substring(0, response.substring(response.indexOf("Zona4PlanchaTornillo=") + 21).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona5PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona5PlanchaTornillo=") + 21).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona5PlanchaTornillo=") + 21)
                                                    .substring(0, response.substring(response.indexOf("Zona5PlanchaTornillo=") + 21).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona6PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona6PlanchaTornillo=") + 21).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona6PlanchaTornillo=") + 21)
                                                    .substring(0, response.substring(response.indexOf("Zona6PlanchaTornillo=") + 21).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona7PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona7PlanchaTornillo=") + 21).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona7PlanchaTornillo=") + 21)
                                                    .substring(0, response.substring(response.indexOf("Zona7PlanchaTornillo=") + 21).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona8PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona8PlanchaTornillo=") + 21).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona8PlanchaTornillo=") + 21)
                                                    .substring(0, response.substring(response.indexOf("Zona8PlanchaTornillo=") + 21).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona9PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona9PlanchaTornillo=") + 21).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona9PlanchaTornillo=") + 21)
                                                    .substring(0, response.substring(response.indexOf("Zona9PlanchaTornillo=") + 21).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona10PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona10PlanchaTornillo=") + 22).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona10PlanchaTornillo=") + 22)
                                                    .substring(0, response.substring(response.indexOf("Zona10PlanchaTornillo=") + 22).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona11PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona11PlanchaTornillo=") + 22).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona11PlanchaTornillo=") + 22)
                                                    .substring(0, response.substring(response.indexOf("Zona11PlanchaTornillo=") + 22).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona12PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona12PlanchaTornillo=") + 22).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona12PlanchaTornillo=") + 22)
                                                    .substring(0, response.substring(response.indexOf("Zona12PlanchaTornillo=") + 22).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtZona13PlanchaTornilloDePS)).setText(
                                    !response.substring(response.indexOf("Zona13PlanchaTornillo=") + 22).startsWith("anyType") ?
                                            response.substring(response.indexOf("Zona13PlanchaTornillo=") + 22)
                                                    .substring(0, response.substring(response.indexOf("Zona13PlanchaTornillo=") + 22).indexOf(";")) : ""
                            );
                            ((EditText) findViewById(R.id.txtSacosJ600UtilizadosMaquinaDePS)).setText(
                                    !response.substring(response.indexOf("SacosDeJ600=") + 12).startsWith("anyType") ?
                                            response.substring(response.indexOf("SacosDeJ600=") + 12)
                                                    .substring(0, response.substring(response.indexOf("SacosDeJ600=") + 12).indexOf(";")) : ""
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

    class ObtenerParadasDeMaquinaDePS extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerParadasDeMaquinaDePS";
            OPERATION_NAME = "ObtenerParadasDeMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblParadasMaquinaDePS)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblParadasMaquinaDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblParadasMaquinaDePS)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblParadasMaquinaDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblParadasMaquinaDePS)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblParadasMaquinaDePS)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));
                            String _horaDePArada = result[i].substring(result[i].indexOf("HoraDeParada=") + 13)
                                    .substring(0, 5);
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

    class ObtenerBobinasUtilizadasDeMaquinaDePS extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerBobinasUtilizadasDeMaquinaDePS";
            OPERATION_NAME = "ObtenerBobinasUtilizadasDeMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePS)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePS)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePS)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblBobinasUtilizadasMaquinaDePS)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));
                            String _bobinaUtilizada = result[i].substring(result[i].indexOf("BobinaUtilizda=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("BobinaUtilizda=") + 15).indexOf(";"));
                            String _fechaDeBobina = result[i].substring(result[i].indexOf("FechaDeBobina=") + 14)
                                    .substring(0, result[i].substring(result[i].indexOf("FechaDeBobina=") + 14).indexOf(";"));
                            String _turnoDeBobina = result[i].substring(result[i].indexOf("TurnoDeBobina=") + 14)
                                    .substring(0, result[i].substring(result[i].indexOf("TurnoDeBobina=") + 14).indexOf(";"));
                            String _operadorDeBobina = result[i].substring(result[i].indexOf("OperadorDeBobina=") + 17)
                                    .substring(0, result[i].substring(result[i].indexOf("OperadorDeBobina=") + 17).indexOf(";"));
                            String _peso = result[i].substring(result[i].indexOf("Peso=") + 5)
                                    .substring(0, result[i].substring(result[i].indexOf("Peso=") + 5).indexOf(";"));

                            AgregarLineaDeBobinaUtilizada(
                                    _id,
                                    _bobinaUtilizada,
                                    _fechaDeBobina,
                                    _turnoDeBobina,
                                    _operadorDeBobina,
                                    _peso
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

    class ObtenerBobinasNoConformeDeMaquinaDePS extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerBobinasNoConformeDeMaquinaDePS";
            OPERATION_NAME = "ObtenerBobinasNoConformeDeMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePS)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePS)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePS)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblBobinasNoConformeMaquinaDePS)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _bobina = result[i].substring(result[i].indexOf("Bobina=") + 7)
                                    .substring(0, result[i].substring(result[i].indexOf("Bobina=") + 7).indexOf(";"));
                            String _caracteristica = result[i].substring(result[i].indexOf("Caracteristica=") + 15)
                                    .substring(0, result[i].substring(result[i].indexOf("Caracteristica=") + 15).indexOf(";"));

                            AgregarLineaDeBobinaNoConforme(
                                    _bobina,
                                    _caracteristica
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

    class ObtenerControlDeJ600DeMaquinaDePS extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerControlDeJ600DeMaquinaDePS";
            OPERATION_NAME = "ObtenerControlDeJ600DeMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblLoteJ600MaquinaDePS)).getChildAt(0);
                        TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblLoteJ600MaquinaDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblLoteJ600MaquinaDePS)).getChildCount() - 1
                        );
                        ((TableLayout) findViewById(R.id.tblLoteJ600MaquinaDePS)).removeAllViews();
                        ((TableLayout) findViewById(R.id.tblLoteJ600MaquinaDePS)).addView(_trHeader);
                        ((TableLayout) findViewById(R.id.tblLoteJ600MaquinaDePS)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));
                            String _estibas = result[i].substring(result[i].indexOf("EstibasDeJ600=") + 14)
                                    .substring(0, result[i].substring(result[i].indexOf("EstibasDeJ600=") + 14).indexOf(";"));
                            String _lote = result[i].substring(result[i].indexOf("LoteDeJ600=") + 11)
                                    .substring(0, result[i].substring(result[i].indexOf("LoteDeJ600=") + 11).indexOf(";"));

                           AgregarLineaDeJ600(
                                   _id,
                                   _estibas,
                                   _lote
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

    class ObtenerControlDePesoDePitilloDeMaquinaDePS extends AsyncTask<String, Void, String[]> {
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
            SOAP_ACTION = "http://tempuri.org/Termoformado/ObtenerControlDePesoDePitilloDeMaquinaDePS";
            OPERATION_NAME = "ObtenerControlDePesoDePitilloDeMaquinaDePS";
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
            PropertyInfo _parametroNombreDeOperador = new PropertyInfo();
            _parametroNombreDeOperador.setName("pNombreDeOperador");
            _parametroNombreDeOperador.setValue(params[3]);

            request.addProperty(_parametroFecha);
            request.addProperty(_parametroCodigoDeTurno);
            request.addProperty(_parametroCodigoDeMaquina);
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
                CerrarVentanaDeProgreso(Excepcion);
            } else {
                super.onPostExecute(result);
                mHandler.post(new Runnable() {
                    @Override
                    public void run() {
                        //TableRow _trHeader = (TableRow) ((TableLayout) findViewById(R.id.tblControlDePesoDePitilloDePS)).getChildAt(0);
                        /*TableRow _trFooter = (TableRow) ((TableLayout) findViewById(R.id.tblControlDePesoDePitilloDePS)).getChildAt(
                                ((TableLayout) findViewById(R.id.tblControlDePesoDePitilloDePS)).getChildCount() - 1
                        );*/
                        ((TableLayout) findViewById(R.id.tblControlDePesoDePitilloDePS)).removeAllViews();
                        //((TableLayout) findViewById(R.id.tblControlDePesoDePitilloDePS)).addView(_trHeader);
                        //((TableLayout) findViewById(R.id.tblControlDePesoDePitilloDePS)).addView(_trFooter);

                        for (int i = 0; i < _cantidadDeRegistrosDevueltos; i++) {
                            String _id = result[i].substring(result[i].indexOf("Id=") + 3)
                                    .substring(0, result[i].substring(result[i].indexOf("Id=") + 3).indexOf(";"));
                            String _pesoDeBulto = result[i].substring(result[i].indexOf("Peso=") + 5)
                                    .substring(0, result[i].substring(result[i ].indexOf("Peso=") + 5).indexOf(";"));

                            AgregarLineaDePesoEnPitillo(
                                    _id,
                                    _pesoDeBulto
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

    class DTOCausasDeParada {
        public String GrupoDeCausa;
        public String CausaDeParada;
    }
}

