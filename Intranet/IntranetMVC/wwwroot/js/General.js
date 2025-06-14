function OcultarMostrarTab(contenedor, objeto, header, divActivo) {
    var tblTabContent = document.getElementById(contenedor.id);

    var tabHeader = document.getElementById(header);
    for (var i = 0; i < tabHeader.children.length; i++) {
        if (tabHeader.children[i].id === divActivo) {
            tabHeader.children[i].style.borderBottomWidth = "";
            tabHeader.children[i].style.borderBottomStyle = "";
        }
        else {
            tabHeader.children[i].style.borderBottomWidth = "3px";
            tabHeader.children[i].style.borderBottomStyle = "groove";
        }
    }
    
    for (var row = 0; row < tblTabContent.rows.length; row++) {
        if (tblTabContent.rows[row].id === objeto.id) {
            tblTabContent.rows[row].style.display = '';
        }
        else {
            tblTabContent.rows[row].style.display = 'none';
        }
    }
}