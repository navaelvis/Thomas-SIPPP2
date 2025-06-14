package zupla.sipps;

import android.app.Activity;
import android.content.Intent;
import android.os.Bundle;
import android.view.View;
import android.widget.Button;


public class SIPPSActivity extends Activity implements View.OnClickListener {
    Button btnOperadorDeLaminacion, btnOperadorDeMaquina, btnOperadorDePitillo, btnEmpacador, btnSupervisor;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_sipps);

        ((Button) findViewById(R.id.btnOperadorDeLaminacionDePS)).setOnClickListener(this);
        ((Button) findViewById(R.id.btnOperadorDeMaquinaDePS)).setOnClickListener(this);
        ((Button) findViewById(R.id.btnEmpacadorDePS)).setOnClickListener(this);
        ((Button) findViewById(R.id.btnSelladorDeCajasPS)).setOnClickListener(this);
        ((Button) findViewById(R.id.btnSupervisorDePS)).setOnClickListener(this);
    }

    public void onClick(View pView) {
        Intent _intent = new Intent();
        switch (pView.getId()) {
            case R.id.btnOperadorDeLaminacionDePS:
                _intent = null;
                _intent = new Intent(SIPPSActivity.this, LaminacionDePSActivity.class);
                break;
            case R.id.btnOperadorDeMaquinaDePS:
                _intent = null;
                _intent = new Intent(SIPPSActivity.this, MaquinaDePSActivity.class);
                break;
            case R.id.btnEmpacadorDePS:
                _intent = null;
                _intent = new Intent(SIPPSActivity.this, EmpacadorDePSActivity.class);
                break;
            case R.id.btnSelladorDeCajasPS:
                _intent = null;
                _intent = new Intent(SIPPSActivity.this, SelladorDeCajasDePSActivity.class);
                break;
            case R.id.btnSupervisorDePS:
                _intent = null;
                _intent = new Intent(SIPPSActivity.this, SupervisorDePSActivity.class);
                break;
        }
        startActivity(_intent);
    }
}
