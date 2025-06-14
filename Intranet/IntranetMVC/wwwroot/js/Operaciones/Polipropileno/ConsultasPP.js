function ObtenerIndicadoresDeGestionAlDia() {
    var date = new Date(document.getElementById("txtFechaProgramadas").value);

    if (date.getFullYear() > 2014) {
        MostrarBarraDeProgreso();
        document.forms[0].submit();
    }
}