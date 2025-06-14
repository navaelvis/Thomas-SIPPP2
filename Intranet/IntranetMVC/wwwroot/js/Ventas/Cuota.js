function ObtenerCuotasPorCategoria() {
    if (document.getElementById("drpRuta").selectedIndex === 0) {
        return;
    }

    MostrarBarraDeProgreso();
    var ano = document.getElementById('drpAno').value;
    var mes = document.getElementById('drpMes').selectedIndex + 1;
    var ruta = document.getElementById('drpRuta').value;

    var origen = window.origin;
    var url = "";
    if (ruta === "Todas")
        url = "/IntranetMVC/Ventas/Cuotas/FacturasPorMes" + "/" + ano + "/" + mes;
    else
        url = "/IntranetMVC/Ventas/Cuotas/FacturasPorMesRuta" + "/" + ano + "/" + mes + "/" + ruta;

    //if (origen.startsWith("http://localhost")) {
    //    url = origen + "/IntranetMVC" + url;
    //}

    $.get(
        url,
        function (data, status) {
            var tblCategoriasVentas = document.getElementById('tblCategoriasVentas');
            var tblCategoriasActivacion = document.getElementById('tblCategoriasActivacion');
            var tblEstadosVentas = document.getElementById('tblEstadosVentas');

            for (var i = tblCategoriasVentas.rows.length - 2; i > 0; i--) {
                tblCategoriasVentas.deleteRow(i);
            }
            for (var i = tblCategoriasActivacion.rows.length - 2; i > 0; i--) {
                tblCategoriasActivacion.deleteRow(i);
            }
            for (var i = tblEstadosVentas.rows.length - 2; i > 0; i--) {
                tblEstadosVentas.deleteRow(i);
            }

            var totalDeCajasVendidas = 0;
            var totalClientesActivacion = 0;
            var totalActivacion = 0;

            for (var i = 0; i < data[0].categorias.length; i++) {
                var lineaCanalVentas = tblCategoriasVentas.insertRow(1);
                var celdaCanalVentas = lineaCanalVentas.insertCell(0);
                var celdaCajasVentas = lineaCanalVentas.insertCell(1);
                var celdaPorcentajeVentas = lineaCanalVentas.insertCell(2);
                celdaCanalVentas.style.borderWidth = "1px";
                celdaCanalVentas.style.borderStyle = "solid";
                celdaCajasVentas.style.borderWidth = "1px";
                celdaCajasVentas.style.borderStyle = "solid";
                celdaPorcentajeVentas.style.borderWidth = "1px";
                celdaPorcentajeVentas.style.borderStyle = "solid";
                $(celdaCanalVentas).append(data[0].categorias[i].canal);
                $(celdaCajasVentas).append(data[0].categorias[i].cajas);
                $(celdaPorcentajeVentas).append((data[0].categorias[i].porcentajeDeCajas * 100).toFixed(2) + ' %');

                var lineaCanalActivacion = tblCategoriasActivacion.insertRow(1);
                var celdaCanalActivacion = lineaCanalActivacion.insertCell(0);
                var celdaClientes = lineaCanalActivacion.insertCell(1);
                var celdaActivacion = lineaCanalActivacion.insertCell(2);
                var celdaPorcentajeActivacion = lineaCanalActivacion.insertCell(3);
                celdaCanalActivacion.style.borderWidth = "1px";
                celdaCanalActivacion.style.borderStyle = "solid";
                celdaClientes.style.borderWidth = "1px";
                celdaClientes.style.borderStyle = "solid";
                celdaActivacion.style.borderWidth = "1px";
                celdaActivacion.style.borderStyle = "solid";
                celdaPorcentajeActivacion.style.borderWidth = "1px";
                celdaPorcentajeActivacion.style.borderStyle = "solid";
                $(celdaCanalActivacion).append(data[0].categorias[i].canal);
                $(celdaClientes).append(data[0].categorias[i].clientes);
                $(celdaActivacion).append(data[0].categorias[i].activacion);
                $(celdaPorcentajeActivacion).append((data[0].categorias[i].porcentajeDeActivacion * 100).toFixed(2) + ' %');

                totalDeCajasVendidas += data[0].categorias[i].cajas;
                totalClientesActivacion += data[0].categorias[i].clientes;
                totalActivacion += data[0].categorias[i].activacion;
            }

            tblCategoriasVentas.rows[tblCategoriasVentas.rows.length - 1].cells[1].innerText = totalDeCajasVendidas;
            tblCategoriasActivacion.rows[tblCategoriasActivacion.rows.length - 1].cells[1].innerText = totalClientesActivacion;
            tblCategoriasActivacion.rows[tblCategoriasActivacion.rows.length - 1].cells[2].innerText = totalActivacion;
            tblCategoriasActivacion.rows[tblCategoriasActivacion.rows.length - 1].cells[3].innerText = totalActivacion > 0 ? ((totalActivacion / totalClientesActivacion) * 100).toFixed(2) + ' %' : 0;

            for (var i = 0; i < data[0].estados.length; i++) {
                var lineaCanalEstados = tblEstadosVentas.insertRow(1);
                var celdaCanalEstados = lineaCanalEstados.insertCell(0);
                var celdaCajasEstados = lineaCanalEstados.insertCell(1);
                var celdaPorcentajeEstados = lineaCanalEstados.insertCell(2);
                celdaCanalEstados.style.borderWidth = "1px";
                celdaCanalEstados.style.borderStyle = "solid";
                celdaCajasEstados.style.borderWidth = "1px";
                celdaCajasEstados.style.borderStyle = "solid";
                celdaPorcentajeEstados.style.borderWidth = "1px";
                celdaPorcentajeEstados.style.borderStyle = "solid";
                $(celdaCanalEstados).append(data[0].estados[i].canal);
                $(celdaCajasEstados).append(data[0].estados[i].cajas);
                $(celdaPorcentajeEstados).append((data[0].estados[i].porcentajeDeCajas * 100).toFixed(2) + ' %');
            }

            tblEstadosVentas.rows[tblEstadosVentas.rows.length - 1].cells[1].innerText = totalDeCajasVendidas;

            OcultarBarraDeProgreso();
        })
}

function ObtenerResultadosCuotasPorRuta() {
    if (document.getElementById("drpRuta").selectedIndex === 0) {
        return;
    }

    MostrarBarraDeProgreso();
    var ano = document.getElementById('drpAno').value;
    var mes = document.getElementById('drpMes').selectedIndex + 1;
    var ruta = document.getElementById('drpRuta').value;

    var origen = window.origin;
    var url = "";
    if (ruta === "Todas")
        url = "/IntranetMVC/Ventas/Cuotas/CuotasPorRutas" + "/" + ano + "/" + mes;
    else
        url = "/IntranetMVC/Ventas/Cuotas/CuotasPorRutas" + "/" + ano + "/" + mes + "/" + ruta;

    //if (origen.startsWith("http://localhost")) {
    //    url = origen + "/IntranetMVC" + url;
    //}

    $.get(
        url,
        function (data, status) {
            document.getElementById('chkCeros').checked = false;

            var tblVolumen = document.getElementById('tblVolumen');

            for (var i = tblVolumen.rows.length - 2; i > 1; i--) {
                tblVolumen.deleteRow(i);
            }

            var totalCuotaVolumen = 0;
            var totalResultadoVolumen = 0;
            var totalFaltanteVolumen = 0;

            for (var i = 0; i < data.length; i++) {
                var lineaProductoVolumen = tblVolumen.insertRow(tblVolumen.rows.length);
                var celdaProductoVolumen = lineaProductoVolumen.insertCell(0);
                var celdaCuotaVolumen = lineaProductoVolumen.insertCell(1);
                var celdaResultadoVolumen = lineaProductoVolumen.insertCell(2);
                var celdaFaltanteVolumen = lineaProductoVolumen.insertCell(3);
                var celdaCumplimientoVolumen = lineaProductoVolumen.insertCell(4);
                var celdaCuotaSugeridaVolumen = lineaProductoVolumen.insertCell(5);

                celdaProductoVolumen.style.borderWidth = "1px";
                celdaProductoVolumen.style.borderStyle = "groove";
                celdaProductoVolumen.style.textAlign = "center";
                celdaCuotaVolumen.style.borderWidth = "1px";
                celdaCuotaVolumen.style.borderStyle = "groove";
                celdaCuotaVolumen.style.textAlign = "center";
                celdaResultadoVolumen.style.borderWidth = "1px";
                celdaResultadoVolumen.style.borderStyle = "groove";
                celdaResultadoVolumen.style.textAlign = "center";
                celdaFaltanteVolumen.style.borderWidth = "1px";
                celdaFaltanteVolumen.style.borderStyle = "groove";
                celdaFaltanteVolumen.style.textAlign = "center";
                celdaCumplimientoVolumen.style.borderWidth = "1px";
                celdaCumplimientoVolumen.style.borderStyle = "groove";
                celdaCumplimientoVolumen.style.textAlign = "center";
                celdaCumplimientoVolumen.style.backgroundColor = data[i].cumplimientoVolumen >= 1 ? "#00B050" : (data[i].cumplimientoVolumen >= 0.7 ? "#FFFF00" : (data[i].cumplimientoVolumen === null ? "" : "#FF0000"));
                celdaCuotaSugeridaVolumen.style.borderWidth = "1px";
                celdaCuotaSugeridaVolumen.style.borderStyle = "groove";
                celdaCuotaSugeridaVolumen.style.textAlign = "center";

                $(celdaProductoVolumen).append(data[i].producto);
                $(celdaCuotaVolumen).append(data[i].cuotaVolumen);
                $(celdaResultadoVolumen).append(data[i].resultadoVolumen);
                $(celdaFaltanteVolumen).append(data[i].faltanteVolumen);
                $(celdaCumplimientoVolumen).append((data[i].cumplimientoVolumen === null ? "" : (data[i].cumplimientoVolumen * 100).toFixed(2) + '%'));
                $(celdaCuotaSugeridaVolumen).append(data[i].sugeridaVolumen);

                totalCuotaVolumen += data[i].cuotaVolumen;
                totalResultadoVolumen += data[i].resultadoVolumen;
                totalFaltanteVolumen += data[i].faltanteVolumen;
            }

            document.getElementById('tdSumaCuotaVolumen').innerText = totalCuotaVolumen;
            document.getElementById('tdSumaResultadoVolumen').innerText = totalResultadoVolumen
            document.getElementById('tdSumaFaltanteVolumen').innerText = totalFaltanteVolumen
            document.getElementById('tdCumplimientoVolumen').innerText = (totalResultadoVolumen / totalCuotaVolumen * 100).toFixed(2) + '%';

            OcultarBarraDeProgreso();
        })
}

function RemoverProductosConCeros() {
    var tblVolumen = document.getElementById('tblVolumen');

    for (var i = tblVolumen.rows.length - 2; i > 1; i--) {
        if (tblVolumen.rows[i].cells[1].innerText === '0') {
            if (document.getElementById('chkCeros').checked) {
                tblVolumen.rows[i].style.display = 'none';
            }
            else {
                tblVolumen.rows[i].style.display = '';
            }
        }
    }
}

function ObtenerResumenDeResultado() {
    MostrarBarraDeProgreso();
    var ano = document.getElementById('drpAno').value;
    var mes = document.getElementById('drpMes').selectedIndex + 1;

    var origen = window.origin;
    var url = "/IntranetMVC/Ventas/Cuotas/ResumenDeResultado" + "/" + ano + "/" + mes;
    //if (origen.startsWith("http://localhost")) {
    //    url = origen + "/IntranetMVC" + url;
    //}

    $.get(
        url,
        function (data, status) {
            var tblResumenDeResultado = document.getElementById('tblResumenDeResultado');

            for (var i = tblResumenDeResultado.rows.length - 2; i > 0; i--) {
                tblResumenDeResultado.deleteRow(i);
            }

            //var totalDeCajasVendidas = 0;
            //var totalClientesActivacion = 0;
            //var totalActivacion = 0;

            //for (var i = 0; i < data[0].categorias.length; i++) {
            //    var lineaCanalVentas = tblCategoriasVentas.insertRow(1);
            //    var celdaCanalVentas = lineaCanalVentas.insertCell(0);
            //    var celdaCajasVentas = lineaCanalVentas.insertCell(1);
            //    var celdaPorcentajeVentas = lineaCanalVentas.insertCell(2);
            //    celdaCanalVentas.style.borderWidth = "1px";
            //    celdaCanalVentas.style.borderStyle = "solid";
            //    celdaCajasVentas.style.borderWidth = "1px";
            //    celdaCajasVentas.style.borderStyle = "solid";
            //    celdaPorcentajeVentas.style.borderWidth = "1px";
            //    celdaPorcentajeVentas.style.borderStyle = "solid";
            //    $(celdaCanalVentas).append(data[0].categorias[i].canal);
            //    $(celdaCajasVentas).append(data[0].categorias[i].cajas);
            //    $(celdaPorcentajeVentas).append((data[0].categorias[i].porcentajeDeCajas * 100).toFixed(2) + ' %');

            //    var lineaCanalActivacion = tblCategoriasActivacion.insertRow(1);
            //    var celdaCanalActivacion = lineaCanalActivacion.insertCell(0);
            //    var celdaClientes = lineaCanalActivacion.insertCell(1);
            //    var celdaActivacion = lineaCanalActivacion.insertCell(2);
            //    var celdaPorcentajeActivacion = lineaCanalActivacion.insertCell(3);
            //    celdaCanalActivacion.style.borderWidth = "1px";
            //    celdaCanalActivacion.style.borderStyle = "solid";
            //    celdaClientes.style.borderWidth = "1px";
            //    celdaClientes.style.borderStyle = "solid";
            //    celdaActivacion.style.borderWidth = "1px";
            //    celdaActivacion.style.borderStyle = "solid";
            //    celdaPorcentajeActivacion.style.borderWidth = "1px";
            //    celdaPorcentajeActivacion.style.borderStyle = "solid";
            //    $(celdaCanalActivacion).append(data[0].categorias[i].canal);
            //    $(celdaClientes).append(data[0].categorias[i].clientes);
            //    $(celdaActivacion).append(data[0].categorias[i].activacion);
            //    $(celdaPorcentajeActivacion).append((data[0].categorias[i].porcentajeDeActivacion * 100).toFixed(2) + ' %');

            //    totalDeCajasVendidas += data[0].categorias[i].cajas;
            //    totalClientesActivacion += data[0].categorias[i].clientes;
            //    totalActivacion += data[0].categorias[i].activacion;
            //}

            //tblCategoriasVentas.rows[tblCategoriasVentas.rows.length - 1].cells[1].innerText = totalDeCajasVendidas;
            //tblCategoriasActivacion.rows[tblCategoriasActivacion.rows.length - 1].cells[1].innerText = totalClientesActivacion;
            //tblCategoriasActivacion.rows[tblCategoriasActivacion.rows.length - 1].cells[2].innerText = totalActivacion;
            //tblCategoriasActivacion.rows[tblCategoriasActivacion.rows.length - 1].cells[3].innerText = totalActivacion > 0 ? ((totalActivacion / totalClientesActivacion) * 100).toFixed(2) + ' %' : 0;

            //for (var i = 0; i < data[0].estados.length; i++) {
            //    var lineaCanalEstados = tblEstadosVentas.insertRow(1);
            //    var celdaCanalEstados = lineaCanalEstados.insertCell(0);
            //    var celdaCajasEstados = lineaCanalEstados.insertCell(1);
            //    var celdaPorcentajeEstados = lineaCanalEstados.insertCell(2);
            //    celdaCanalEstados.style.borderWidth = "1px";
            //    celdaCanalEstados.style.borderStyle = "solid";
            //    celdaCajasEstados.style.borderWidth = "1px";
            //    celdaCajasEstados.style.borderStyle = "solid";
            //    celdaPorcentajeEstados.style.borderWidth = "1px";
            //    celdaPorcentajeEstados.style.borderStyle = "solid";
            //    $(celdaCanalEstados).append(data[0].estados[i].canal);
            //    $(celdaCajasEstados).append(data[0].estados[i].cajas);
            //    $(celdaPorcentajeEstados).append((data[0].estados[i].porcentajeDeCajas * 100).toFixed(2) + ' %');
            //}

            //tblEstadosVentas.rows[tblEstadosVentas.rows.length - 1].cells[1].innerText = totalDeCajasVendidas;

            OcultarBarraDeProgreso();
        })
}

function SeleccionarPeriodo(object) {
    object.parentElement.children[1].value = object.value;
}