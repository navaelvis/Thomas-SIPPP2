var articulosEnMemoria = null;
var proveedoresEnMemoria = null;

function BuscarDetalleDeOrdenDeCompra(id) {
    MostrarBarraDeProgreso();
    var origen = window.origin;
    var url = "";
    //if (origen.includes('localhost:') || origen.includes('intranet.zupla.com.ve:8043'))
    //    url = "/Compras/OrdenesDeCompra/OrdenDeCompra/BuscarDetalleDeOrdenDeCompra/";
    //else
    url = "/IntranetMVC/Compras/OrdenesDeCompra/OrdenDeCompra/BuscarDetalleDeOrdenDeCompra/";

    $.ajax({
        url: origen + url + id,
        async: true,
        type: "GET",
        contentType: 'application/json; charset=utf-8',
        dataType: "text json",
        success: function (data, textStatus, xhr) {
            var sombrearLinea = false;
            var tblOrdenesDeCompra = document.getElementById('tblOrdenesDeCompra');
            for (var i = 1; i < tblOrdenesDeCompra.rows.length; i++) {
                var linea = tblOrdenesDeCompra.rows[i];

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

            var tblArticulos = document.getElementById('tblArticulos');
            for (var i = tblArticulos.rows.length - 1; i > 0; i--) {
                tblArticulos.deleteRow(i);
            }

            $("#txtOC").val(data.numeroDeOC);
            $("#txtProveedor").val(data.proveedor);
            $("#txtRif").val(data.rif);

            var subTotal = 0;
            var IVA = 0;
            for (var i = 0; i < data.articulos.length; i++) {
                var linea = tblArticulos.insertRow(tblArticulos.rows.length);
                var celdaArticulo = linea.insertCell(0);
                celdaArticulo.innerHTML = data.articulos[i].articulo;

                var celdaCantidad = linea.insertCell(1);
                celdaCantidad.innerHTML = new Intl.NumberFormat().format(data.articulos[i].cantidad.toFixed(2));

                var celdaPrecio = linea.insertCell(2);
                celdaPrecio.innerHTML = new Intl.NumberFormat().format(data.articulos[i].precio.toFixed(2));
                celdaPrecio.style.textAlign = "right";

                var total = data.articulos[i].cantidad * data.articulos[i].precio
                var celdaTotal = linea.insertCell(3);
                celdaTotal.innerHTML = new Intl.NumberFormat().format(total.toFixed(2));
                celdaTotal.style.textAlign = "right";

                subTotal += data.articulos[i].cantidad * data.articulos[i].precio;
                if (!data.articulos[i].excento) {
                    IVA += (data.articulos[i].cantidad * data.articulos[i].precio * 0.16);
                }
            }

            $("#txtSubTotal").val(new Intl.NumberFormat().format(subTotal.toFixed(2)));
            $("#txtIVA").val(new Intl.NumberFormat().format(IVA.toFixed(2)));
            $("#txtTotal").val(new Intl.NumberFormat().format((subTotal + IVA).toFixed(2)));
            $("#txtObservacion").val(data.observacion);
            $("#txtSolicitante").val(data.solicitante);

            OcultarBarraDeProgreso();
        },
        error: function (data, textStatus, xhr) {
            console.log(data.responseText);
            OcultarBarraDeProgreso();
        }
    });
}

function BuscarDetalleDeOrdenDeCompraPorNumeroDeOrden() {
    if (event.keyCode != 13)
        return;

    MostrarBarraDeProgreso();
    var origen = window.origin;
    var url = "/IntranetMVC/Compras/OrdenesDeCompra/Modificar/BuscarDetalleDeOrdenDeCompraPorNumeroDeOrden/";
    //url = DeterminarURL(origen, "/Compras/OrdenesDeCompra/Modificar/BuscarDetalleDeOrdenDeCompraPorNumeroDeOrden/");

    var numeroDeOrden = $("#txtNumeroDeOrdenDeCompra").val();

    $.ajax({
        url: origen + url + numeroDeOrden,
        async: false,
        type: "GET",
        contentType: 'application/json; charset=utf-8',
        dataType: "text json",
        success: function (data, textStatus, xhr) {
            var tblArticulos = document.getElementById('tblArticulos');
            for (var i = tblArticulos.rows.length - 1; i > 0; i--) {
                tblArticulos.deleteRow(i);
            }

            $("#txtNumeroDeOrdenDeCompra").val("");
            $("#txtNumeroDeOrdenDeCompra").attr("title", "");
            $("#Proveedor").val("");
            $("#Proveedor").attr("title", "");
            $("#txtRif").val("");
            $("#txtDireccion").val("");
            $("#txtPersonaDeContacto").val("");
            $("#txtTelefonos").val("");
            $("#GruposDeProveedor").val("");
            $("#GruposDeProveedor").attr("title", "");
            $("#txtObservacion").val("");

            document.getElementById('Solicitantes').selectedIndex = 0;
            document.getElementById('radSi').checked = false;
            document.getElementById('radNo').checked = true;

            if (data == null)
                return;

            $("#txtNumeroDeOrdenDeCompra").val(data.numeroDeOrdenDeCompra);
            $("#txtNumeroDeOrdenDeCompra").attr("title", data.id);
            $("#txtCotizacion").val(data.numeroDeCotizacion);
            $("#Proveedor").val(data.proveedor);
            $("#Proveedor").attr("title", data.idProveedor);
            $("#txtRif").val(data.rif);
            $("#txtDireccion").val(data.direccion);
            $("#txtPersonaDeContacto").val(data.personaDeContacto);
            $("#txtTelefonos").val(data.telefono);
            $("#GruposDeProveedor").val(data.grupoDeProveedor);
            $("#GruposDeProveedor").attr("title", data.idGrupoDeProveedor);
            $("#txtTasaDeCambio").val(data.tasaDeCambio);

            //var subTotal = 0;
            //var IVA = 0;
            for (var i = 0; i < data.articulos.length; i++) {
                AgregarArticuloEnOrdenDeCompraConDatos(data.articulos[i]);
            }
            document.getElementById("btnAgregarArticulo").style.display = "inline";

            //$("#txtSubTotal").val(new Intl.NumberFormat().format(subTotal.toFixed(2)));
            //$("#txtIVA").val(new Intl.NumberFormat().format(IVA.toFixed(2)));
            //$("#txtTotal").val(new Intl.NumberFormat().format((subTotal + IVA).toFixed(2)));
            $("#txtObservacion").val(data.observacion);

            var drpSolicitantes = document.getElementById('Solicitantes');
            for (var solicitante = 1; solicitante < drpSolicitantes.length; solicitante++) {
                if (drpSolicitantes[solicitante].value == data.solicitante) {
                    drpSolicitantes.selectedIndex = solicitante;
                    break;
                }
            }

            if (data.completa)
                document.getElementById('radSi').checked = true;
            else
                document.getElementById('radNo').checked = true;

            TotalizarOrden();
        },
        error: function (data, textStatus, xhr) {
            console.log(data.responseText);
        },
    }).always(function () {
        OcultarBarraDeProgreso();
    });
}

function AprobarOrdenDeCompra(id, usuario) {
    MostrarBarraDeProgreso();
    var usuario = document.getElementById('lblUsuario').innerText.substring(6);
    var url = "/IntranetMVC/Compras/OrdenesDeCompra/OrdenDeCompra/AprobarOrdenDeCompra/" + id + "/" + usuario;

    $.ajax({
        url: url,
        async: true,
        type: "GET",
        success: function (data, textStatus, xhr) {
            if (data == 'false') {
                alert('No se pudo aprobar la orden. Asegurese de tener los permisos necesarios y vuelva a intentar.');
                OcultarBarraDeProgreso();
                return;
            }

            var sombrearLinea = false;
            var tblOrdenesDeCompra = document.getElementById('tblOrdenesDeCompra');
            var lineas = tblOrdenesDeCompra.rows.length;
            for (var i = 1; i < lineas; i++) {
                var linea = tblOrdenesDeCompra.rows[i];

                if (linea.id == id.toString()) {
                    tblOrdenesDeCompra.deleteRow(i);
                    i--;
                    lineas--;
                    continue;
                }
                else if (sombrearLinea) {
                    linea.style.backgroundColor = 'gray';
                }
                else {
                    linea.style.backgroundColor = 'transparent';
                }

                sombrearLinea = !sombrearLinea;
            }

            var tblArticulos = document.getElementById('tblArticulos');
            for (var i = tblArticulos.rows.length - 1; i > 0; i--) {
                tblArticulos.deleteRow(i);
            }

            $("#txtOC").val('');
            $("#txtProveedor").val('');
            $("#txtRif").val('');

            $("#txtSubTotal").val('');
            $("#txtIVA").val('');
            $("#txtTotal").val('');
            $("#txtObservacion").val('');
            $("#txtSolicitante").val('');

            OcultarBarraDeProgreso();
        },
        error: function (data, textStatus, xhr) {
            console.log(data.responseText);
            OcultarBarraDeProgreso();
        }
    });
}

function AgregarArticuloEnOrdenDeCompra() {
    var tblArticulos = document.getElementById('tblArticulos');
    var linArticulo = tblArticulos.insertRow(tblArticulos.rows.length);

    var celBtnEliminarArticulo = linArticulo.insertCell(0);
    var buttonEliminarArticulo = $("<label style=\"text-decoration: underline; color: red; \" >x</label>")
        .on('click', function () {
            document.getElementById('tblArticulos').deleteRow(this.parentElement.parentElement.rowIndex);
            TotalizarOrden();
        });
    $(celBtnEliminarArticulo).append(buttonEliminarArticulo);

    var celArticulo = linArticulo.insertCell(1);
    var inputArticulo = $("<input class=\"form-control\" type=\"text\" placeholder=\"Artículo\" style=\"text-align: left;\" >")
        .on('keyup', function (event) {
            if (this.value.length >= 3 && this.value.length <= 10)
                BuscarArticulosPorCoincidencia(this);
            else {
                document.getElementById('tblArticulos').rows[this.parentElement.parentElement.rowIndex]
                    .cells[2].children[0].setAttribute("readonly", "");
                document.getElementById('tblArticulos').rows[this.parentElement.parentElement.rowIndex]
                    .cells[3].children[0].setAttribute("readonly", "");
            }
        });
    $(celArticulo).append(inputArticulo);

    var inputExcentoDeIVA = $("<input type=\"hidden\" >");
    $(celArticulo).append(inputExcentoDeIVA);

    var celCantidad = linArticulo.insertCell(2);
    var inputCantidad = $("<input class=\"form-control\" type=\"text\" placeholder=\"Cantidad\" style=\"text-align: center;\" readonly>")
        .on('keyup', function () {
            TotalizarOrden();
        });
    $(celCantidad).append(inputCantidad);

    var celPrecio = linArticulo.insertCell(3);
    var inputPrecio = $("<input class=\"form-control\" type=\"text\" placeholder=\"Precio\" style=\"text-align: right;\" readonly>")
        .on('keyup', function () {
            TotalizarOrden();
        });
    $(celPrecio).append(inputPrecio);

    var celTotal = linArticulo.insertCell(4);
    var inputTotal = document.createElement("label");
    inputTotal.innerText = "0";
    inputTotal.style.textAlign = "right";
    celTotal.innerHTML = inputTotal.outerHTML;

    $(inputArticulo).focus();
}

function AgregarArticuloEnOrdenDeCompraConDatos(data) {
    var tblArticulos = document.getElementById('tblArticulos');
    var linArticulo = tblArticulos.insertRow(tblArticulos.rows.length);

    var celBtnEliminarArticulo = linArticulo.insertCell(0);
    var buttonEliminarArticulo = $("<label style=\"text-decoration: underline; color: red; \" >x</label>")
        .on('click', function () {
            document.getElementById('tblArticulos').deleteRow(this.parentElement.parentElement.rowIndex);
            TotalizarOrden();
        });
    $(celBtnEliminarArticulo).append(buttonEliminarArticulo);

    var celArticulo = linArticulo.insertCell(1);
    var inputArticulo = $("<input class=\"form-control\" type=\"text\" placeholder=\"Artículo\" style=\"text-align: left;\" title=\"" + data.idArticulo + "\" >")
        .on('keyup', function (event) {
            if (this.value.length >= 3 && this.value.length <= 10)
                BuscarArticulosPorCoincidencia(this);
            else {
                document.getElementById('tblArticulos').rows[this.parentElement.parentElement.rowIndex]
                    .cells[2].children[0].setAttribute("readonly", "");
                document.getElementById('tblArticulos').rows[this.parentElement.parentElement.rowIndex]
                    .cells[3].children[0].setAttribute("readonly", "");
            }
        })
        .val(data.codigoDeArticulo);
    $(celArticulo).append(inputArticulo);

    var inputExcentoDeIVA = $("<input type=\"hidden\" >").val(data.excento);
    $(celArticulo).append(inputExcentoDeIVA);

    var celCantidad = linArticulo.insertCell(2);
    var inputCantidad = $("<input class=\"form-control\" type=\"text\" placeholder=\"Cantidad\" style=\"text-align: center;\" >")
        .on('keyup', function () {
            TotalizarOrden();
        })
        .val(data.cantidad);
    $(celCantidad).append(inputCantidad);

    var celPrecio = linArticulo.insertCell(3);
    var inputPrecio = $("<input class=\"form-control\" type=\"text\" placeholder=\"Precio\" style=\"text-align: right;\" title=\"" + data.multiplicadorDePrecio + "\"  >")
        .on('keyup', function () {
            TotalizarOrden();
        })
        .val(data.precio);
    $(celPrecio).append(inputPrecio);

    var celTotal = linArticulo.insertCell(4);
    var inputTotal = document.createElement("label");
    inputTotal.innerText = "0";
    inputTotal.style.textAlign = "right";
    celTotal.innerHTML = inputTotal.outerHTML;

    $(inputArticulo).focus();
}

function BuscarArticulosPorCoincidencia(sender) {
    $("#popupSeleccionarArticulo").remove();

    var idGrupoDeProveedorSeleccionado = "";
    if ($("#txtNumeroDeOrdenDeCompra").attr("title") == null || $("#txtNumeroDeOrdenDeCompra").attr("title") == 0) {
        idGrupoDeProveedorSeleccionado = document.getElementById('GruposDeProveedor').value;
    }
    else {
        idGrupoDeProveedorSeleccionado = $("#GruposDeProveedor").attr("title");
    }

    var strHTML = "<select id=\"popupSeleccionarArticulo\" style=\"position: relative; top: 1px; left: 1px; \" " +
        " >";
    strHTML += "<option >Seleccione...</option>";
    for (var item = 0; item < articulosEnMemoria.length; item++) {
        if ((articulosEnMemoria[item].codigoDeArticulo.toString().toLowerCase().indexOf(sender.value.toString().toLowerCase()) > -1 ||
            articulosEnMemoria[item].descripcion.toString().toLowerCase().indexOf(sender.value.toString().toLowerCase()) > -1) &&
            articulosEnMemoria[item].idGrupoDeProveedor == idGrupoDeProveedorSeleccionado)
            strHTML += "<option value=\"" + articulosEnMemoria[item].idArticulo + "\">" + articulosEnMemoria[item].codigoDeArticulo + "&emsp;" + articulosEnMemoria[item].descripcion + "</option>";
    }
    strHTML += "</select>";

    var selectDeArticulos = $(strHTML)
        .on('change', function () {
            var idArticuloSeleccionado = document.getElementById('popupSeleccionarArticulo').value;
            var linea = document.getElementById('popupSeleccionarArticulo').parentElement.parentElement;

            for (var item = 0; item < articulosEnMemoria.length; item++) {
                var articuloActual = articulosEnMemoria[item];
                if (articuloActual.idArticulo == idArticuloSeleccionado) {
                    linea.cells[1].children[0].value = articuloActual.codigoDeArticulo + "-" + articuloActual.descripcion;
                    linea.cells[1].children[0].title = articuloActual.idArticulo;
                    linea.cells[1].children[1].value = articuloActual.excento;
                    linea.cells[3].children[0].value = articuloActual.precio;
                    linea.cells[3].children[0].title = articuloActual.multiplicadorDePrecio;
                    sender.parentElement.children[2].focus();
                    break;
                }
            }

            $("#popupSeleccionarArticulo").hide();
        });

    $(sender.parentElement).append(selectDeArticulos);

    document.getElementById('tblArticulos').rows[sender.parentElement.parentElement.rowIndex]
        .cells[2].children[0].removeAttribute("readonly");
    document.getElementById('tblArticulos').rows[sender.parentElement.parentElement.rowIndex]
        .cells[3].children[0].removeAttribute("readonly");

    sender.focus();
}

function TotalizarOrden() {
    var subTotalOrden = 0;
    var alicuotaDeIVA = document.getElementById("lblAlicuotaIVA").innerText;
    var totalIva = 0;
    var totalOrden = 0;

    for (var linea = 1; linea < tblArticulos.rows.length; linea++) {
        var excento = document.getElementById('tblArticulos').rows[linea].cells[1].children[1].value;
        var cantidad = document.getElementById('tblArticulos').rows[linea].cells[2].children[0].value;
        var precio = document.getElementById('tblArticulos').rows[linea].cells[3].children[0].value;
        var totalItem = cantidad * precio;
        document.getElementById('tblArticulos').rows[linea].cells[4].innerText = new Intl.NumberFormat().format(totalItem);
        if (excento == "false") {
            totalIva += (totalItem * alicuotaDeIVA / 100);
            var x = "";
        }

        subTotalOrden += totalItem;
    }

    document.getElementById("txtSubTotal").value = new Intl.NumberFormat().format(subTotalOrden);
    document.getElementById("txtIVA").value = new Intl.NumberFormat().format(totalIva);
    document.getElementById("txtTotal").value = new Intl.NumberFormat().format(subTotalOrden + totalIva);

    HabilitarBotonGuardar();
}

function BuscarProveedoresYArticulos() {
    //// Proveedores
    MostrarBarraDeProgreso();
    var origen = window.origin;
    var url = "";
    //if (origen.includes('localhost:') || origen.includes('intranet.zupla.com.ve:8043'))
    //    url = "/Compras/Proveedor/ObtenerTodos";
    //else
    url = "/IntranetMVC/Compras/Proveedor/ObtenerTodos";

    $.ajax({
        url: origen + url,
        async: true,
        type: "GET",
        contentType: 'application/json; charset=utf-8',
        dataType: "text json",
        success: function (data, textStatus, xhr) {
            proveedoresEnMemoria = data;
            var strHTML = "<option >Seleccione...</option>";
            for (var item = 0; item < data.length; item++) {
                strHTML += "<option value=\"" + data[item].idProveedor + "\">" + data[item].nombreDeProveedor + "&emsp;" + data[item].razonSocial + "</option>";
            }

            $("#popupSeleccionarProveedor").append(strHTML);
        },
        error: function (data, textStatus, xhr) {
            console.log(data.responseText);
        }
    }).always(function () {
        OcultarBarraDeProgreso();
    });

    //// Articulos
    MostrarBarraDeProgreso();
    //if (origen.includes('localhost:') || origen.includes('intranet.zupla.com.ve:8043'))
    //    url = "/Inventario/Articulo/ObtenerTodosParaOrdenDeCompra/";
    //else
    url = "/IntranetMVC/Inventario/Articulo/ObtenerTodosParaOrdenDeCompra/";

    $.ajax({
        url: origen + url,
        async: true,
        type: "GET",
        contentType: 'application/json; charset=utf-8',
        dataType: "text json",
        success: function (data, textStatus, xhr) {
            articulosEnMemoria = data;
        },
        error: function (data, textStatus, xhr) {
            console.log(data.responseText);
        }
    }).always(function () {
        OcultarBarraDeProgreso();
    });
}

function SeleccionarProveedor() {
    var idProveedorSeleccionado = document.getElementById('popupSeleccionarProveedor').value;

    for (var item = 0; item < proveedoresEnMemoria.length; item++) {
        var proveedorActual = proveedoresEnMemoria[item];
        if (proveedorActual.idProveedor == idProveedorSeleccionado) {
            $("#Proveedor").val(proveedorActual.razonSocial);
            document.getElementById("Proveedor").title = proveedorActual.idProveedor;
            $("#Rif").val(proveedorActual.rif);
            $("#Direccion").val(proveedorActual.direccion);
            $("#PersonaDeContacto").val(proveedorActual.personaDeContacto);
            $("#Telefonos").val(proveedorActual.telefonos);

            $("#GruposDeProveedor").empty();
            var strHTML = "<option value=\"0\" >Seleccione...</option>";
            for (var j = 0; j < proveedorActual.grupoDeProveedor.length; j++) {
                strHTML += "<option value=\"" + proveedorActual.grupoDeProveedor[j].item1 + "\">" + proveedorActual.grupoDeProveedor[j].item2 + "</option>";
            }
            $("#GruposDeProveedor").append(strHTML);

            break;
        }
    }

    $("#Proveedor").focus();
    document.getElementById("popupSeleccionarProveedor").hidden = true;
}

function BuscarProveedorPorCoincidencia(sender) {
    if (sender.value.length >= 3 && sender.value.length <= 10) {
        $("#popupSeleccionarProveedor").empty();

        var strHTML = "<option >Seleccione...</option>";
        for (var item = 0; item < proveedoresEnMemoria.length; item++) {
            var nombreDeProveedor = String(proveedoresEnMemoria[item].nombreDeProveedor);

            if (proveedoresEnMemoria[item].nombreDeProveedor.toString().toLowerCase().indexOf(sender.value.toString().toLowerCase()) > -1 || proveedoresEnMemoria[item].razonSocial.toString().toLowerCase().indexOf(sender.value.toString().toLowerCase()) > -1) {
                strHTML += "<option value=\"" + proveedoresEnMemoria[item].idProveedor + "\">" + proveedoresEnMemoria[item].nombreDeProveedor + "&emsp;" + proveedoresEnMemoria[item].razonSocial + "</option>";
            }
        }

        $("#popupSeleccionarProveedor").append(strHTML);
        document.getElementById('popupSeleccionarProveedor').removeAttribute("hidden");
    }
}

function GrupoDeProveedorSeleccionado() {
    var x = $("#GruposDeProveedor").val();
    if ($("#GruposDeProveedor").val() > 0)
        document.getElementById("btnAgregarArticulo").style.display = "inline";
    else
        document.getElementById("btnAgregarArticulo").style.display = "none";
}

function HabilitarBotonGuardar() {
    if (document.getElementById("txtSubTotal").value == 0 || document.getElementById("Solicitantes").value == 0)
        document.getElementById("btnGuardarOrdenDeCompra").style.display = "none";
    else
        document.getElementById("btnGuardarOrdenDeCompra").style.display = "inline";
}

function GuardarOrdenDeCompra() {
    MostrarBarraDeProgreso();

    document.getElementById("btnGuardarOrdenDeCompra").style.display = "none";

    var origen = window.origin;
    var url = "";
    //if (origen.includes('localhost:') || origen.includes('intranet.zupla.com.ve:8043'))
    //    url = "/Compras/OrdenesDeCompra/CrearOrdenDeCompra/Crear";
    //else
    url = "/IntranetMVC/Compras/OrdenesDeCompra/CrearOrdenDeCompra/Crear";

    var articulos = "[";
    var tblArticulos = document.getElementById('tblArticulos');
    for (var i = 1; i < tblArticulos.rows.length; i++) {
        if (i > 1)
            articulos += ",";
        articulos += "{idArticulo:" + tblArticulos.rows[i].cells[1].children[0].title + "," +
            "cantidad:" + tblArticulos.rows[i].cells[2].children[0].value + "," +
            "precio:" + tblArticulos.rows[i].cells[3].children[0].value + "," +
            "multiplicadorDePrecio:" + tblArticulos.rows[i].cells[3].children[0].title + "}";
    }
    articulos += "]"

    var tasaDeCambio = null;
    if ($("#txtTasaDeCambio").val() != "")
        tasaDeCambio = $("#txtTasaDeCambio").val();

    var idGrupoDeProveedor = "";
    if ($('#GruposDeProveedor').attr("title") != null)
        idGrupoDeProveedor = $('#GruposDeProveedor').attr("title");
    else
        idGrupoDeProveedor = document.getElementById("GruposDeProveedor").selectedIndex;

    var ordenDeCompra = "{" +
        "id:" + $("#txtNumeroDeOrdenDeCompra").attr("title") + ", " +
        "numeroDeOrdenDeCompra:\"" + $("#txtNumeroDeOrdenDeCompra").val() + "\", " +
        "numeroDeCotizacion:\"" + $("#txtCotizacion").val() + "\", " +
        "tasaDeCambio:" + tasaDeCambio + ", " +
        "idProveedor:" + document.getElementById("Proveedor").title + ", " +
        "idGrupoDeProveedor:" + idGrupoDeProveedor + ", " +
        "observacion:\"" + $("#txtObservacion").val() + "\", " +
        "solicitante:\"" + document.getElementById("Solicitantes").value + "\", " +
        "completa:" + document.getElementById("radSi").checked + ", " +
        "articulos:" + articulos +
        "}";

    var x1 = "";

    $.ajax({
        url: origen + url,
        async: true,
        type: "POST",
        contentType: 'application/json',
        dataType: "text",
        data: JSON.stringify(ordenDeCompra),
        success: function (data, textStatus, xhr) {
            OcultarBarraDeProgreso();
            if ($("#txtNumeroDeOrdenDeCompra").val() == 0)
                alert("Se ha creado la OC #: " + data);
            else
                alert("Se guardó correctmente.");

            $("#txtNumeroDeOrdenDeCompra").val(data);
        },
        error: function (data, textStatus, xhr) {
            console.log(data.responseText);
            document.getElementById("btnGuardarOrdenDeCompra").style.display = "inline";
        }
    }).always(function () {
        OcultarBarraDeProgreso();
    });
}

//function DeterminarURL(origen, url) {
//    if (origen.includes('localhost:') || origen.includes('intranet.zupla.com.ve:8043'))
//        return url;
//    else
//        return "/IntranetMVC/" + url;
//}

function BuscarOrdenesDeCompraPorCoincidencia() {
    MostrarBarraDeProgreso();

    var fecha;
    var numeroDeOrden = "0";
    var proveedor = "0";

    if ($("#txtFechaCriterio").val() == "")
        fecha = "0";
    else
        fecha = $("#txtFechaCriterio").val();

    if ($("#txtNumeroDeOrdenCriterio").val() != "")
        numeroDeOrden = $("#txtNumeroDeOrdenCriterio").val();

    if ($("#txtProveedorCriterio").val() != "")
        proveedor = $("#txtProveedorCriterio").val();

    var origen = window.origin;
    var url = "";
    //if (origen.includes('localhost:') || origen.includes('intranet.zupla.com.ve:8043'))
    //    url = "/Compras/OrdenesDeCompra/Consultar/BuscarOrdenesDeCompraPorCoincidencia";
    //else
    url = "/IntranetMVC/Compras/OrdenesDeCompra/Consultar/BuscarOrdenesDeCompraPorCoincidencia";

    $.ajax({
        url: origen + url + "/" + fecha + "/" + numeroDeOrden + "/" + proveedor,
        async: true,
        type: "GET",
        contentType: 'application/json; charset=utf-8',
        dataType: "text json",
        success: function (data, textStatus, xhr) {
            var tblOrdenesDeCompra = document.getElementById('tblOrdenesDeCompra');
            for (var i = tblOrdenesDeCompra.rows.length - 1; i > 0; i--) {
                tblOrdenesDeCompra.deleteRow(i);
            }

            var sombrearLinea = false;
            for (var orden = 0; orden < data.ordenesPorAprobar.length; orden++) {
                var color = "ligthgray";
                if (sombrearLinea) {
                    color = "gray";
                }
                sombrearLinea = !sombrearLinea;

                var lineaOrden = tblOrdenesDeCompra.insertRow(tblOrdenesDeCompra.rows.length);
                lineaOrden.style.backgroundColor = color;

                //var celNumeroDeOrden = lineaOrden.insertCell(0);
                var numeroDeOrden = $("<td style=\"text-align: center; \"><a href=\"#\" onclick=\"BuscarDetalleDeOrdenDeCompra(" + data.ordenesPorAprobar[orden].id + ")\" >" + data.ordenesPorAprobar[orden].numeroDeOC + "</a></td>")
                //.on('click', function () {
                //    BuscarDetalleDeOrdenDeCompra(data.ordenesPorAprobar[orden].id);
                //    //TotalizarOrden();
                //});
                //$(celNumeroDeOrden).append(numeroDeOrden);
                $(lineaOrden).append(numeroDeOrden);

                //var celFecha = lineaOrden.insertCell(1);
                var fecha = $("<td style=\"text-align: center; \">" + `${data.ordenesPorAprobar[orden].fecha.substring(8, 10)}/${data.ordenesPorAprobar[orden].fecha.substring(5, 7)}/${data.ordenesPorAprobar[orden].fecha.substring(0, 4)}` + "</td>");
                //$(celFecha).append(fecha);
                $(lineaOrden).append(fecha);

                //var celProveedor = lineaOrden.insertCell(2);
                var proveedor = $("<td style=\"text-align: center; \">" + data.ordenesPorAprobar[orden].proveedor + "</td>");
                //$(celProveedor).append(proveedor);
                $(lineaOrden).append(proveedor);

                //var celTotal = lineaOrden.insertCell(3);
                var total = $("<td style=\"text-align: center; \">" + data.ordenesPorAprobar[orden].total.toFixed(2) + "</td>");
                //$(celTotal).append(total);
                $(lineaOrden).append(total);

                //var celAprobada = lineaOrden.insertCell(4);
                var aprobada;
                if (data.ordenesPorAprobar[orden].aprobada)
                    aprobada = $("<td style=\"text-align: center; \"><input type=\"checkbox\" checked=\"checked\" disabled></td>");
                else
                    aprobada = $("<td style=\"text-align: center; \"><input type=\"checkbox\" disabled></td>");
                //$(celAprobada).append(aprobada);
                $(lineaOrden).append(aprobada);
            }
        },
        error: function (data, textStatus, xhr) {
            console.log(data.responseText);
        }
    }).always(function () {
        OcultarBarraDeProgreso();
    });
}