function BuscarSolicitudes() {
    MostrarBarraDeProgreso();
    LimpiarFormulario(true);

    document.getElementById('lblInfo').innerText = "";

    var idTrabajador = 0;
    if (drpTrabajador.selectedIndex) {
        idTrabajador = drpTrabajador.options[drpTrabajador.selectedIndex].value;
    }
    var origen = window.origin;
    //var url = "/Sistemas/Formularios/SolicitudDeDesarrollo/ListaDeSolicitudes" + "/" + document.getElementById('chkNoCompletadas').checked + "/" + idTrabajador;
    //if (origen.startsWith("http://localhost")) {
    //    url = origen + "/IntranetMVC" + url;
    //}
    var url = origen + "/IntranetMVC/Sistemas/Formularios/SolicitudDeDesarrollo/ListaDeSolicitudes" + "/" + document.getElementById('chkNoCompletadas').checked + "/" + idTrabajador;

    $.get(
        url,
        function (data, status) {
            var divListaDeSolicitudes = document.getElementById('divListaDeSolicitudes');
            divListaDeSolicitudes.innerHTML = data;
            OcultarBarraDeProgreso();
        })

    $("#IdTrabajador").val(drpTrabajador.options[drpTrabajador.selectedIndex].value);
    $("#Solicitante").val(drpTrabajador.options[drpTrabajador.selectedIndex].innerText);
}

function BuscarSolicitudesOrdenadasPorFechaDeInicio() {
    MostrarBarraDeProgreso();
    LimpiarFormulario(true);

    document.getElementById('lblInfo').innerText = "";

    //var origen = window.origin;
    //var url = "/IntranetMVC/Sistemas/Formularios/SolicitudDeDesarrollo/ListaDeSolicitudesOrdenadasPorFechaDeInicio";
    //if (origen.startsWith("http://localhost")) {
    //    url = origen + "/IntranetMVC" + url;
    //}

    var idTrabajador = 0;
    if (drpTrabajador.selectedIndex) {
        idTrabajador = drpTrabajador.options[drpTrabajador.selectedIndex].value;
    }
    var origen = window.origin;
    var url = origen + "/IntranetMVC/Sistemas/Formularios/SolicitudDeDesarrollo/ListaDeSolicitudesOrdenadasPorFechaDeInicio" + "/" + document.getElementById('chkNoCompletadas').checked + "/" + idTrabajador;
    //if (origen.startsWith("http://localhost")) {
    //    url = origen + "/IntranetMVC" + url;
    //}

    $.get(
        url,
        function (data, status) {
            var divListaDeSolicitudes = document.getElementById('divListaDeSolicitudes');
            divListaDeSolicitudes.innerHTML = data;
            OcultarBarraDeProgreso();
        })

    $("#IdTrabajador").val(drpTrabajador.options[drpTrabajador.selectedIndex].value);
    $("#Solicitante").val(drpTrabajador.options[drpTrabajador.selectedIndex].innerText);
}

function BuscarDetalleDeSolicitudPorId(id) {
    MostrarBarraDeProgreso();
    document.getElementById('lblInfo').innerText = "";

    var origen = window.origin;
    var url = origen + "/IntranetMVC/Sistemas/Formularios/SolicitudDeDesarrollo/BuscarDetalleDeSolicitud/";
    //if (origen.startsWith("http:")) {
    //    url = origen + "/IntranetMVC" + url;
    //}

    $.ajax({
        url: url + id,
        async: true,
        type: "GET",
        contentType: 'application/json; charset=utf-8',
        dataType: "text json",
        success: function (data, textStatus, xhr) {
            var sombrearLinea = false;
            var tblSolicitudes = document.getElementById('tblSolicitudes');
            for (var i = 1; i < tblSolicitudes.rows.length; i++) {
                var linea = tblSolicitudes.rows[i];

                if (linea.id == id) {
                    linea.style.backgroundColor = 'green';
                }
                else if (sombrearLinea) {
                    linea.style.backgroundColor = 'gray';
                }
                else {
                    linea.style.backgroundColor = 'transparent';
                }

                sombrearLinea = !sombrearLinea;
            }

            $("#Id").val(data.id);
            $("#IdTrabajador").val(data.idTrabajador);
            $("#Solicitante").val(data.solicitante);
            $("#FechaDeSolicitud").val(data.fechaDeSolicitud);
            $("#Referencia").val(data.referencia);
            $("#Descripcion").val(data.descripcion);
            $("#Observacion").val(data.observacion);
            if (data.fechaInicio != null)
                $("#FechaInicio").val(data.fechaInicio.substring(0, 10));
            if (data.fechaFin != null)
                $("#FechaFin").val(data.fechaFin.substring(0, 10));
            if (data.estado != '') {
                document.getElementById('Estado' + data.estado).checked = true;
            }
            document.getElementById("lblInfo").innerHTML = '';

            OcultarBarraDeProgreso();
        },
        error: function(data, textStatus, xhr) {
            OcultarBarraDeProgreso();
        }
    });
}

function LimpiarFormulario(sinSolicitante) {
    if (sinSolicitante) {
        $("#IdTrabajador").val('0');
        $("#Solicitante").val('');
        $("#FechaDeSolicitud").val('');
    }

    $("#Id").val('0');
    $("#Referencia").val('');
    $("#Descripcion").val('');
    $("#Observacion").val('');
    $("#FechaInicio").val('');
    $("#FechaFin").val('');

    document.getElementById('EstadoAceptada').checked = false;
    document.getElementById('EstadoDiferida').checked = false;
    document.getElementById('EstadoCompletada').checked = false;

    var sombrearLinea = false;
    var tblSolicitudes = document.getElementById('tblSolicitudes');
    for (var i = 1; i < tblSolicitudes.rows.length; i++) {
        var linea = tblSolicitudes.rows[i];

        if (sombrearLinea) {
            linea.style.backgroundColor = 'gray';
        }
        else {
            linea.style.backgroundColor = 'transparent';
        }

        sombrearLinea = !sombrearLinea;
    }
}

function ValidarFormulario() {
    if ($("#IdTrabajador").val() == '0' ||
        $("#Solicitante").val() == '' ||
        $("#Referencia").val() == '') {
        document.getElementById("lblInfo").innerHTML = 'Esto es validación.';
        document.getElementById("lblInfo").style.color = 'red';
        return false;
    }

    document.getElementById("lblInfo").innerHTML = '';

    return true;
}