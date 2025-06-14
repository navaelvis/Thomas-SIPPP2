<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="LaminacionPP.aspx.cs" Inherits="Operaciones_Polipropileno_Registros_LaminacionPP" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style type="text/css">
        .accordionHeader {  
            border: 1px solid #2F4F4F;
            color: white;
            background-color: #5078B3;
            font-family: Arial, Sans-Serif;
            font-size: 12px;
            font-weight: bold;
            padding: 5px;
            cursor: pointer;
        }
        .accordionHeaderSelected {  
            border: 1px solid #2F4F4F;
            color: white;
            background-color: #8db4e3;
            font-family: Arial, Sans-Serif;
            font-size: 12px;
            font-weight: bold;
            padding: 5px;
            cursor: pointer;
        }
    </style>
    <script type="text/javascript" >
        function txtT1_KeyPress(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
                return;
            }
        }
        function txtT2_KeyPress(sender) {
            ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
                return;
            }
        }
        function txtT3_KeyPress(sender) {
            ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
                return;
            }
        }

        function txtT1_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
            if (ctrl.id.indexOf('Medicion1T') > 0) {
                IgualarMediciones(ctrl);
            }
            var ctrl1 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_txtMedicion1T1" + sender.substr(sender.indexOf('T1') + 2));
            var ctrl2 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_txtMedicion2T1" + sender.substr(sender.indexOf('T1') + 2));
            var ctrl3 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_txtMedicion3T1" + sender.substr(sender.indexOf('T1') + 2));
            var ctrl4 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_txtMedicion4T1" + sender.substr(sender.indexOf('T1') + 2));
            CalcularEspesorPromedioT1(ctrl1, ctrl2, ctrl3, ctrl4, sender.substr(sender.indexOf('T1'), 2) + sender.substr(sender.indexOf('T1') + 2));
            if (ctrl.id.indexOf('Medicion1T') > 0) {
                IgualarMediciones(ctrl);
            }
        }
        function txtT2_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
            if (ctrl.id.indexOf('Medicion1T') > 0) {
                IgualarMediciones(ctrl);
            }
            var ctrl1 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_txtMedicion1T2" + sender.substr(sender.indexOf('T2') + 2));
            var ctrl2 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_txtMedicion2T2" + sender.substr(sender.indexOf('T2') + 2));
            var ctrl3 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_txtMedicion3T2" + sender.substr(sender.indexOf('T2') + 2));
            var ctrl4 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_txtMedicion4T2" + sender.substr(sender.indexOf('T2') + 2));
            CalcularEspesorPromedioT2(ctrl1, ctrl2, ctrl3, ctrl4, sender.substr(sender.indexOf('T2'), 2) + sender.substr(sender.indexOf('T2') + 2));
        }
        function txtT3_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
            if (ctrl.id.indexOf('Medicion1T') > 0) {
                IgualarMediciones(ctrl);
            }
            var ctrl1 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_txtMedicion1T3" + sender.substr(sender.indexOf('T3') + 2));
            var ctrl2 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_txtMedicion2T3" + sender.substr(sender.indexOf('T3') + 2));
            var ctrl3 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_txtMedicion3T3" + sender.substr(sender.indexOf('T3') + 2));
            var ctrl4 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_txtMedicion4T3" + sender.substr(sender.indexOf('T3') + 2));
            CalcularEspesorPromedioT3(ctrl1, ctrl2, ctrl3, ctrl4, sender.substr(sender.indexOf('T3'), 2) + sender.substr(sender.indexOf('T3') + 2));
        }

        function txtAnchoT1_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }
        function txtAnchoT2_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }
        function txtAnchoT3_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }

        function txtDiametroT1_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }
        function txtDiametroT2_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }
        function txtDiametroT3_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }

        function txtTiempoDeFabricacionT1_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }
        function txtTiempoDeFabricacionT2_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }
        function txtTiempoDeFabricacionT3_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }

        function txtVelocidadPromedioT1_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }
        function txtVelocidadPromedioT2_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }
        function txtVelocidadPromedioT3_Blur(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }

        function CambiarPuntoPorComa(pObjeto) {
            for (var i = 0; i < pObjeto.value.length; i++) {
                if (pObjeto.value.charCodeAt(i) == 46) {
                    pObjeto.value = pObjeto.value.replace('.', ',');
                }
            }
        }

        function CalcularEspesorPromedioT1(pObjeto1, pObjeto2, pObjeto3, pObjeto4, pTurnoLinea) {
            var _cantidadEspesores = 0;
            var valor1 = parseFloat(pObjeto1.value.replace(',', '.'));
            var valor2 = parseFloat(pObjeto2.value.replace(',', '.'));
            var valor3 = parseFloat(pObjeto3.value.replace(',', '.'));
            var valor4 = parseFloat(pObjeto4.value.replace(',', '.'));
            var _total = 0;

            if (valor1 > 0) {
                _total += valor1;
                _cantidadEspesores += 1;
            }
            if (valor2 > 0) {
                _total += valor2;
                _cantidadEspesores += 1;
            }
            if (valor3 > 0) {
                _total += valor3;
                _cantidadEspesores += 1;
            }
            if (valor4 > 0) {
                _total += valor4;
                _cantidadEspesores += 1;
            }

            var ctrl5 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_txtEspesorPromedio" + pTurnoLinea);
            if (_total > 0) {
                ctrl5.value = (_total / _cantidadEspesores).toFixed(2);
                CambiarPuntoPorComa(ctrl5);
            }
            else
                ctrl5.value = "";
        }
        function CalcularEspesorPromedioT2(pObjeto1, pObjeto2, pObjeto3, pObjeto4, pTurnoLinea) {
            var _cantidadEspesores = 0;
            var valor1 = parseFloat(pObjeto1.value.replace(',', '.'));
            var valor2 = parseFloat(pObjeto2.value.replace(',', '.'));
            var valor3 = parseFloat(pObjeto3.value.replace(',', '.'));
            var valor4 = parseFloat(pObjeto4.value.replace(',', '.'));
            var _total = 0;

            if (valor1 > 0) {
                _total += valor1;
                _cantidadEspesores += 1;
            }
            if (valor2 > 0) {
                _total += valor2;
                _cantidadEspesores += 1;
            }
            if (valor3 > 0) {
                _total += valor3;
                _cantidadEspesores += 1;
            }
            if (valor4 > 0) {
                _total += valor4;
                _cantidadEspesores += 1;
            }

            var ctrl5 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_txtEspesorPromedio" + pTurnoLinea);
            if (_total > 0) {
                ctrl5.value = (_total / _cantidadEspesores).toFixed(2);
                CambiarPuntoPorComa(ctrl5);
            }
            else
                ctrl5.value = "";
        }
        function CalcularEspesorPromedioT3(pObjeto1, pObjeto2, pObjeto3, pObjeto4, pTurnoLinea) {
            var _cantidadEspesores = 0;
            var valor1 = parseFloat(pObjeto1.value.replace(',', '.'));
            var valor2 = parseFloat(pObjeto2.value.replace(',', '.'));
            var valor3 = parseFloat(pObjeto3.value.replace(',', '.'));
            var valor4 = parseFloat(pObjeto4.value.replace(',', '.'));
            var _total = 0;

            if (valor1 > 0) {
                _total += valor1;
                _cantidadEspesores += 1;
            }
            if (valor2 > 0) {
                _total += valor2;
                _cantidadEspesores += 1;
            }
            if (valor3 > 0) {
                _total += valor3;
                _cantidadEspesores += 1;
            }
            if (valor4 > 0) {
                _total += valor4;
                _cantidadEspesores += 1;
            }

            var ctrl5 = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_txtEspesorPromedio" + pTurnoLinea);
            if (_total > 0) {
                ctrl5.value = (_total / _cantidadEspesores).toFixed(2);
                CambiarPuntoPorComa(ctrl5);
            }
            else
                ctrl5.value = "";
        }

        function IgualarMediciones(pObjeto) {
            var ctrl2 = document.getElementById(pObjeto.id.substr(0, pObjeto.id.indexOf('txtMedicion')) + "txtMedicion2" + pObjeto.id.substr(pObjeto.id.indexOf('txtMedicion') + 12));
            var ctrl3 = document.getElementById(pObjeto.id.substr(0, pObjeto.id.indexOf('txtMedicion')) + "txtMedicion3" + pObjeto.id.substr(pObjeto.id.indexOf('txtMedicion') + 12));
            var ctrl4 = document.getElementById(pObjeto.id.substr(0, pObjeto.id.indexOf('txtMedicion')) + "txtMedicion4" + pObjeto.id.substr(pObjeto.id.indexOf('txtMedicion') + 12));

            ctrl2.value = pObjeto.value;
            ctrl3.value = pObjeto.value;
            ctrl4.value = pObjeto.value;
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
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" >
        <asp:TableRow>
            <asp:TableCell>
                <asp:UpdatePanel ID="updFecha" runat="server" >
                    <ContentTemplate>
                        <asp:Label ID="lblFecha" runat="server" Font-Size="11px" Text="Fecha: " ></asp:Label>
                        <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" ></asp:TextBox>
                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                        <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                        &nbsp;&nbsp;
                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:TableCell>
            <asp:TableCell>
                Extrusora N°:
                <asp:DropDownList ID="drpLaminadoras" runat="server" OnSelectedIndexChanged="drpLaminadoras_SelectedIndexChanged" AutoPostBack="false" ></asp:DropDownList>
                &nbsp;&nbsp;
            </asp:TableCell>
            <asp:TableCell>
                <asp:Button ID="btnConsultar" runat="server" Text="Consultar" Font-Size="11px" OnClick="btnConsultar_Click" />
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:UpdatePanel ID="updLaminacion" runat="server" >
        <ContentTemplate>
            <ajax:TabContainer ID="tabRegistroDiarioLaminacion" runat="server" >
                <ajax:TabPanel ID="tabLaminacion" runat="server" HeaderText="Laminación" >
                    <ContentTemplate>
                        <ajax:Accordion ID="acoTurnos" runat="server" HeaderCssClass="accordionHeader" HeaderSelectedCssClass="accordionHeaderSelected" >
                            <Panes>
                                <ajax:AccordionPane ID="acoTurno1" runat="server" >
                                    <Header><div style="text-align:center;" >TURNO I</div></Header>
                                    <Content>
                                        <table>
                                            <tr>
                                                <td style="vertical-align: top;" >
                                                    <asp:Panel ID="pnlBobinasT1" runat="server" GroupingText="Bobinas:" >
                                                        <asp:Table ID="tblCabeceraT1" runat="server" HorizontalAlign="Center" >
                                                            <asp:TableRow>
                                                                <asp:TableCell>
                                                                    Operador:
                                                                    <asp:DropDownList ID="drpOperadorT1" runat="server" BackColor="LightSalmon" OnSelectedIndexChanged="drpOperadorT1_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                                </asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                        <asp:Table ID="tblLaminacionTurno1" runat="server" CellSpacing="0" Font-Size="8px" HorizontalAlign="Center" >
                                                            <asp:TableRow BackColor="#d8d8d8" >
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >N°</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >PRODUCTO</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">HORA<br />INICIO</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">HORA<br />FIN</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" ColumnSpan="4" >MEDICIONES DE ESPESOR</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESPESOR<br />PROMEDIO</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ANCHO<br />LÁMINA (cm)</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >VELOCIDAD<br />PROM. (m/min)</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >DIÁMETRO<br />(cm)</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >TIEMPO DE<br />FABRICACIÓN</asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                    </asp:Panel>
                                                </td>
                                                <td style="vertical-align: top;">
                                                    <asp:Panel ID="pnlMateriaPrimaT1" runat="server" GroupingText="Materia prima:" >
                                                        <asp:Table ID="tblMateriaPrimaT1" runat="server" Font-Size="8px" CellSpacing="0" HorizontalAlign="Center" >
                                                            <asp:TableRow Height="26px" >
                                                                <asp:TableCell ColumnSpan="2" HorizontalAlign="Center" >
                                                                    Proporción M/V:
                                                                    <asp:TextBox ID="txtMolidoT1" runat="server" Width="25px" ></asp:TextBox>
                                                                    /
                                                                    <asp:TextBox ID="txtVirgenT1" runat="server" Width="25px" ></asp:TextBox>
                                                                </asp:TableCell>
                                                            </asp:TableRow>
                                                            <asp:TableRow BackColor="#d8d8d8" >
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >MATERIA<br />PRIMA</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >N° LOTE</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >SACOS</asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                    </Content>
                                </ajax:AccordionPane>
                                <ajax:AccordionPane ID="acoTurno2" runat="server" >
                                    <Header><div style="text-align:center;" >TURNO II</div></Header>
                                    <Content>
                                        <table>
                                            <tr>
                                                <td style="vertical-align: top;" >
                                                    <asp:Panel ID="pnlBobinasT2" runat="server" GroupingText="Bobinas:" >
                                                        <asp:Table ID="tblCabeceraT2" runat="server" HorizontalAlign="Center" >
                                                            <asp:TableRow>
                                                                <asp:TableCell>
                                                                    Operador:
                                                                    <asp:DropDownList ID="drpOperadorT2" runat="server" BackColor="LightSalmon" OnSelectedIndexChanged="drpOperadorT1_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                                </asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                        <asp:Table ID="tblLaminacionTurno2" runat="server" CellSpacing="0" Font-Size="8px" >
                                                            <asp:TableRow>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >N°</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >PRODUCTO</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">HORA<br />INICIO</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">HORA<br />FIN</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" ColumnSpan="4" >MEDICIONES DE ESPESOR</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESPESOR<br />PROMEDIO</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ANCHO<br />LÁMINA (cm)</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >VELOCIDAD<br />PROM. (m/min)</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >DIÁMETRO<br />(cm)</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >TIEMPO DE<br />FABRICACIÓN</asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                    </asp:Panel>
                                                </td>
                                                <td style="vertical-align: top;">
                                                    <asp:Panel ID="pnlMateriaPrimaT2" runat="server" GroupingText="Materia prima:" >
                                                        <asp:Table ID="tblMateriaPrimaT2" runat="server" Font-Size="8px" CellSpacing="0" >
                                                            <asp:TableRow Height="26px" >
                                                                <asp:TableCell ColumnSpan="2" HorizontalAlign="Center" >
                                                                    Proporción M/V:
                                                                    <asp:TextBox ID="txtMolidoT2" runat="server" Width="25px" ></asp:TextBox>
                                                                    /
                                                                    <asp:TextBox ID="txtVirgenT2" runat="server" Width="25px" ></asp:TextBox>
                                                                </asp:TableCell>
                                                            </asp:TableRow>
                                                            <asp:TableRow BackColor="#d8d8d8" >
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >MATERIA<br />PRIMA</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >N° LOTE</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >SACOS</asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                    </Content>
                                </ajax:AccordionPane>
                                <ajax:AccordionPane ID="acoTurno3" runat="server" >
                                    <Header><div style="text-align:center;" >TURNO III</div></Header>
                                    <Content>
                                        <table>
                                            <tr>
                                                <td style="vertical-align: top;" >
                                                    <asp:Panel ID="pnlBobinasT3" runat="server" GroupingText="Bobinas:" >
                                                        <asp:Table ID="tblCabeceraT3" runat="server" HorizontalAlign="Center" >
                                                            <asp:TableRow>
                                                                <asp:TableCell>
                                                                    Operador:
                                                                    <asp:DropDownList ID="drpOperadorT3" runat="server" BackColor="LightSalmon" OnSelectedIndexChanged="drpOperadorT3_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                                </asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                        <asp:Table ID="tblLaminacionTurno3" runat="server" CellSpacing="0"  Font-Size="8px" >
                                                            <asp:TableRow>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >N°</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >PRODUCTO</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">HORA<br />INICIO</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">HORA<br />FIN</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" ColumnSpan="4" >MEDICIONES DE ESPESOR</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESPESOR<br />PROMEDIO</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ANCHO<br />LÁMINA (cm)</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >VELOCIDAD<br />PROM. (m/min)</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >DIÁMETRO<br />(cm)</asp:TableCell>
                                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >TIEMPO DE<br />FABRICACIÓN</asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                    </asp:Panel>
                                                </td>
                                                <td style="vertical-align: top;">
                                                    <asp:Panel ID="pnlMateriaPrimaT3" runat="server" GroupingText="Materia prima:" >
                                                        <asp:Table ID="tblMateriaPrimaT3" runat="server" Font-Size="8px" CellSpacing="0" >
                                                            <asp:TableRow Height="26px" >
                                                                <asp:TableCell ColumnSpan="2" HorizontalAlign="Center" >
                                                                    Proporción M/V:
                                                                    <asp:TextBox ID="txtMolidoT3" runat="server" Width="25px" ></asp:TextBox>
                                                                    /
                                                                    <asp:TextBox ID="txtVirgenT3" runat="server" Width="25px" ></asp:TextBox>
                                                                </asp:TableCell>
                                                            </asp:TableRow>
                                                            <asp:TableRow BackColor="#d8d8d8" >
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >MATERIA<br />PRIMA</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >N° LOTE</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >SACOS</asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                    </Content>
                                </ajax:AccordionPane>
                            </Panes>
                        </ajax:Accordion>
                    </ContentTemplate>
                </ajax:TabPanel>
            </ajax:TabContainer>
            <br />
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />&nbsp;<asp:Label ID="lblInfo" runat="server" ></asp:Label>
            <br />
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnConsultar" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>