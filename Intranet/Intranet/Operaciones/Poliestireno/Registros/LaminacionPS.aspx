<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="LaminacionPS.aspx.cs" Inherits="Operaciones_Poliestireno_Registros_LaminacionPS" %>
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
        function txtAnchoTurno1_KeyPress(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
                return;
            }
        }
        function txtAnchoTurno2_KeyPress(sender) {
            ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
                return;
            }
        }
        function txtAnchoTurno3_KeyPress(sender) {
            ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
                return;
            }
        }

        function txtPesoBobinaTurno1_KeyPress(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno1_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
                return;
            }
        }
        function txtPesoBobinaTurno2_KeyPress(sender) {
            ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno2_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
                return;
            }
        }
        function txtPesoBobinaTurno3_KeyPress(sender) {
            ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioLaminacion_tabLaminacion_acoTurno3_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
                return;
            }
        }

        function CambiarPuntoPorComa(pObjeto) {
            for (var i = 0; i < pObjeto.value.length; i++) {
                if (pObjeto.value.charCodeAt(i) == 46) {
                    pObjeto.value = pObjeto.value.replace('.', ',');
                }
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
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" >
        <asp:TableRow>
            <asp:TableCell>
                <asp:Label ID="lblFecha" runat="server" Font-Size="11px" Text="Fecha: " ></asp:Label>
                <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" OnTextChanged="txtFecha_TextChanged" AutoPostBack="false" ></asp:TextBox>
                <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                &nbsp;&nbsp;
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
                                                                    <asp:DropDownList ID="drpOperadorT1" runat="server" BackColor="LightSalmon" ></asp:DropDownList>
                                                                </asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                        <div style="overflow:auto; width:1010px;" >
                                                            <asp:Table ID="tblLaminacionTurno1" runat="server" CellSpacing="0" Font-Size="8px" >
                                                                <asp:TableRow>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell ColumnSpan="3" BorderWidth="1px" HorizontalAlign="Center" >MUESTRA 1</asp:TableCell>
                                                                    <asp:TableCell ColumnSpan="3" BorderWidth="1px" HorizontalAlign="Center" >MUESTRA 2</asp:TableCell>
                                                                    <asp:TableCell ColumnSpan="3" BorderWidth="1px" HorizontalAlign="Center" >MUESTRA 3</asp:TableCell>
                                                                </asp:TableRow>
                                                                <asp:TableRow BackColor="#d8d8d8" >
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >N°</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >PRODUCTO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">HORA<br />INICIO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">HORA<br />FIN</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ANCHO<br />LÁMINA (cm)</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />CENTRO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />CENTRO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />CENTRO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >PESO<br />BOBINA (kg)</asp:TableCell>
                                                                </asp:TableRow>
                                                            </asp:Table>
                                                        </div>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                        <table>
                                            <tr>
                                                <td style="vertical-align: top;">
                                                    <asp:Panel ID="pnlMateriaPrimaT1" runat="server" GroupingText="Materia prima:" >
                                                        <asp:Table ID="tblMateriaPrimaT1" runat="server" Font-Size="8px" CellSpacing="0" >
                                                            <asp:TableRow BackColor="#d8d8d8" >
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >ESTIBAS PS<br />SACADAS</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >SACOS PS<br />UTILIZADAS</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >ESTIBAS PS<br />UTILIZADAS</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >N° LOTE PS</asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                    </asp:Panel>
                                                </td>
                                                <td style="vertical-align: top;">
                                                    <asp:Panel ID="pnlColoranteT1" runat="server" GroupingText="Colorante:" >
                                                        <asp:Table ID="tblColoranteT1" runat="server" Font-Size="8px" CellSpacing="0" >
                                                            <asp:TableRow BackColor="#d8d8d8" >
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >SACOS DE<br />COLORANTE</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >N° LOTE DE COLORANTE</asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:Label ID="lblInfoT1" runat="server" Font-Size="12px" ></asp:Label>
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
                                                                    <asp:DropDownList ID="drpOperadorT2" runat="server" ></asp:DropDownList>
                                                                </asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                        <div style="overflow:auto; width:1010px;" >
                                                            <asp:Table ID="tblLaminacionTurno2" runat="server" CellSpacing="0" Font-Size="8px" >
                                                                <asp:TableRow>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell ColumnSpan="3" BorderWidth="1px" HorizontalAlign="Center" >MUESTRA 1</asp:TableCell>
                                                                    <asp:TableCell ColumnSpan="3" BorderWidth="1px" HorizontalAlign="Center" >MUESTRA 2</asp:TableCell>
                                                                    <asp:TableCell ColumnSpan="3" BorderWidth="1px" HorizontalAlign="Center" >MUESTRA 3</asp:TableCell>
                                                                </asp:TableRow>
                                                                <asp:TableRow BackColor="#d8d8d8" >
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">N°</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PRODUCTO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">HORA<br />INICIO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">HORA<br />FIN</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">ANCHO<br />LÁMINA (cm)</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />CENTRO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />CENTRO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />CENTRO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO<br />BOBINA (kg)</asp:TableCell>
                                                                </asp:TableRow>
                                                            </asp:Table>
                                                        </div>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                        <table>
                                            <tr>
                                                <td style="vertical-align: top;">
                                                    <asp:Panel ID="pnlMateriaPrimaT2" runat="server" GroupingText="Materia prima:" >
                                                        <asp:Table ID="tblMateriaPrimaT2" runat="server" Font-Size="8px" CellSpacing="0" >
                                                            <asp:TableRow BackColor="#d8d8d8" >
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >ESTIBAS PS<br />SACADAS</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >SACOS PS<br />UTILIZADAS</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >ESTIBAS PS<br />UTILIZADAS</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >N° LOTE PS</asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                    </asp:Panel>
                                                </td>
                                                <td style="vertical-align: top;">
                                                    <asp:Panel ID="pnlColoranteT2" runat="server" GroupingText="Colorante:" >
                                                        <asp:Table ID="tblColoranteT2" runat="server" Font-Size="8px" CellSpacing="0" >
                                                            <asp:TableRow BackColor="#d8d8d8" >
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >SACOS DE<br />COLORANTE</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >N° LOTE DE COLORANTE</asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:Label ID="lblInfoT2" runat="server" Font-Size="12px" ></asp:Label>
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
                                                                    <asp:DropDownList ID="drpOperadorT3" runat="server" ></asp:DropDownList>
                                                                </asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                        <div style="overflow:auto; width:1010px;" >
                                                            <asp:Table ID="tblLaminacionTurno3" runat="server" CellSpacing="0"  Font-Size="8px" >
                                                                <asp:TableRow>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell></asp:TableCell>
                                                                    <asp:TableCell ColumnSpan="3" BorderWidth="1px" HorizontalAlign="Center" >MUESTRA 1</asp:TableCell>
                                                                    <asp:TableCell ColumnSpan="3" BorderWidth="1px" HorizontalAlign="Center" >MUESTRA 2</asp:TableCell>
                                                                    <asp:TableCell ColumnSpan="3" BorderWidth="1px" HorizontalAlign="Center" >MUESTRA 3</asp:TableCell>
                                                                </asp:TableRow>
                                                                <asp:TableRow BackColor="#d8d8d8" >
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">N°</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PRODUCTO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">HORA<br />INICIO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">HORA<br />FIN</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">ANCHO<br />LÁMINA (cm)</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />CENTRO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />CENTRO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />CENTRO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Wrap="false" >ESP. LAMINA<br />EXTREMO</asp:TableCell>
                                                                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO<br />BOBINA (kg)</asp:TableCell>
                                                                </asp:TableRow>
                                                            </asp:Table>
                                                        </div>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                        <table>
                                            <tr>
                                                <td style="vertical-align: top;">
                                                    <asp:Panel ID="pnlMateriaPrimaT3" runat="server" GroupingText="Materia prima:" >
                                                        <asp:Table ID="tblMateriaPrimaT3" runat="server" Font-Size="8px" CellSpacing="0" >
                                                            <asp:TableRow BackColor="#d8d8d8" >
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >ESTIBAS PS<br />SACADAS</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >SACOS PS<br />UTILIZADAS</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >ESTIBAS PS<br />UTILIZADAS</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >N° LOTE PS</asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                    </asp:Panel>
                                                </td>
                                                <td style="vertical-align: top;">
                                                    <asp:Panel ID="pnlColoranteT3" runat="server" GroupingText="Colorante:" >
                                                        <asp:Table ID="tblColoranteT3" runat="server" Font-Size="8px" CellSpacing="0" >
                                                            <asp:TableRow BackColor="#d8d8d8" >
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >SACOS DE<br />COLORANTE</asp:TableCell>
                                                                <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >N° LOTE DE COLORANTE</asp:TableCell>
                                                            </asp:TableRow>
                                                        </asp:Table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:Label ID="lblInfoT3" runat="server" Font-Size="12px" ></asp:Label>
                                    </Content>
                                </ajax:AccordionPane>
                            </Panes>
                        </ajax:Accordion>
                    </ContentTemplate>
                </ajax:TabPanel>
            </ajax:TabContainer>
            <br />
            <table>
                <tr>
                    <td>
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" Enabled="false" />&nbsp;
                    </td>
                    <td>
                        <div style="height:15px;">
                            <asp:UpdateProgress ID="UpdateProgress1" runat="server" >
                                <ProgressTemplate>
                                    <asp:Panel ID="pnlActualizando" runat="server" HorizontalAlign="Center" >
                                        <img alt="" src="../../../Images/progress_bar.gif" />
                                    </asp:Panel>
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </div>
                    </td>
                    <td>
                        <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                    </td>
                </tr>
            </table>
            <br />
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnConsultar" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>