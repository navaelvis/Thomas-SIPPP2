<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="MatrizIdeal.aspx.cs" Inherits="RRHH_Evaluacion_MatrizIdeal" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
        .verticaltext
        {
            writing-mode: vertical-rl;
            filter: flipH() flipV();
            -moz-transform:rotate(270deg);
            -webkit-transform:rotate(270deg);
        }
        .textoVertical
        {
            transform: rotate(270deg);
        }
    </style>

    <script type="text/javascript" >
        function confirmarGuardar() {
            var txtFecha = document.getElementById("ctl00_ContentPlaceHolder1_txtFechaDeVigencia");
            if (txtFecha.value == "") {
                var r = confirm("Confirme que desea modificar la Matriz Ideal de la fecha seleccionada:");
                if (r == true) {
                    
                } else {
                    return false;
                }
            }
        }

        function cambiarColorDeFondo() {
            var x = document.getElementById("ctl00_ContentPlaceHolder1_txtFechaDeVigencia");
            
            if (x.value != '') {
                x.style.backgroundColor = "white";
                document.getElementById("ctl00_ContentPlaceHolder1_btnGuardarNuevaMatriz").disabled = false;
            }
            else {
                x.style.backgroundColor = "orange";
                document.getElementById("ctl00_ContentPlaceHolder1_btnGuardarNuevaMatriz").disabled = true;
            }
        }

        function calcularTotalPorLinea(sender) {
            var _linea = sender.id.substring(sender.id.indexOf("Factor_") + 7, sender.id.indexOf("Factor_") + 9);
            if (isNaN(sender.value)) {
                alert('Ingrese un valor numérico.');
                document.getElementById(sender.id).focus();
            }
            else if (parseInt(sender.value) < 1 || parseInt(sender.value) > 15) {
                alert('Ingrese un valor dentro del rango 1-15.');
                document.getElementById(sender.id).focus();
            }
            else {
                var _totalPorLinea = 0;
                var _cantidadDeRegistros = 0;
                for (var _columna = 0; _columna < 23; _columna++) {
                    var _txt = document.getElementById("ctl00_ContentPlaceHolder1_txtCargoFactor_" + _linea + "_" + (_columna < 10 ? "0" + _columna : _columna));
                    if (_txt != null && _txt.value != "") {
                        _totalPorLinea += parseInt(_txt.value);
                        _cantidadDeRegistros += 1;
                    }

                }

                var _txtPromedioDelCargo = document.getElementById("ctl00_ContentPlaceHolder1__txtPromedioCargo_" + _linea);
                _txtPromedioDelCargo.value = (_totalPorLinea / _cantidadDeRegistros).toFixed(2);
            }
        }
    </script>
    
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <div id="divMatrizIdeal" runat="server" style="position:absolute; height: 500px;" >
        
        
    </div>
    <asp:Table ID="tblMatrizIdeal" runat="server"
        HorizontalAlign="Left" CellPadding="0" CellSpacing="0" BorderWidth="0"
        style="border-collapse:collapse; " >
        <asp:TableRow >
            <asp:TableCell Height="341px" >
                <table style="font-size: 12px;">
                    <tr>
                        <td style="height: 100px;">
                            Versiones:
                            <asp:DropDownList ID="drpVersionesDeMatrizIdeal" runat="server" OnSelectedIndexChanged="drpVersionesDeMatrizIdeal_SelectedIndexChanged" AutoPostBack="true" >
                            </asp:DropDownList>
                            &nbsp;
                            <asp:Button ID="btnModificarMatriz" runat="server" Text="Modificar" OnClick="btnGuardar_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;">
                            Datos para registrar nueva versión:
                            <hr />
                            Fecha:
                            <%--<input id="txtFechaDeVigencia" name="txtFechaDeVigencia" runat="server" style="text-align: center; background-color: orange; width: 100px;" onchange="cambiarColorDeFondo()" />--%>
                            <asp:TextBox ID="txtFechaDeVigencia" runat="server" style="text-align: center; background-color: orange; width: 100px;" onchange="cambiarColorDeFondo()" ></asp:TextBox>
                            <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaDeVigencia" ></ajax:MaskedEditExtender>
                            <ajax:CalendarExtender ID="calFechaDeVigencia" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaDeVigencia" DefaultView="Months" ></ajax:CalendarExtender>
                            &nbsp;
                            <asp:Button ID="btnGuardarNuevaMatriz" runat="server" Text="Guardar" OnClick="btnGuardar_Click" Enabled="false" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                        </td>
                    </tr>
                </table>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>