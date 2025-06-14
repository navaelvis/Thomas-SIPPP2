package zupla.sip.sippp;

import android.app.Activity;
import android.content.Intent;
import android.os.Bundle;
import android.view.View;

public class SIPPPActivity extends Activity implements View.OnClickListener {
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_sippp);

        findViewById(R.id.btnOperadorDeLaminacionDePP).setOnClickListener(this);
        findViewById(R.id.btnOperadorDeMaquinaDePP).setOnClickListener(this);
        findViewById(R.id.btnEmpacadorDePP).setOnClickListener(this);
        findViewById(R.id.btnSupervisorDePP).setOnClickListener(this);
    }

    public void onClick(View pView) {
        Intent _intent = new Intent();
        switch (pView.getId()) {
            case R.id.btnOperadorDeLaminacionDePP:
                _intent = null;
                _intent = new Intent(SIPPPActivity.this, LaminacionDePPActivity.class);
                break;
            case R.id.btnOperadorDeMaquinaDePP:
                _intent = null;
                _intent = new Intent(SIPPPActivity.this, MaquinaDePPActivity.class);
                break;
            case R.id.btnEmpacadorDePP:
                _intent = null;
                _intent = new Intent(SIPPPActivity.this, EmpacadorDePPActivity.class);
                break;
            case R.id.btnSupervisorDePP:
                _intent = null;
                _intent = new Intent(SIPPPActivity.this, SupervisorDePPActivity.class);
                break;
        }
        startActivity(_intent);
    }
}