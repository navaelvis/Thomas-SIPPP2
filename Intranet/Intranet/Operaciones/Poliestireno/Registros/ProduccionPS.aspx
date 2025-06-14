<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProduccionPS.aspx.cs" Inherits="Operaciones_Poliestireno_ProduccionPS" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style type="text/css">
        .accordion {  
            /*width: 400px;*/
        }  
          
        .accordionHeader {  
            border: 1px solid #2F4F4F;
            color: white;
            background-color: #5078B3;
            font-family: Arial, Sans-Serif;
            font-size: 12px;
            font-weight: bold;
            padding: 5px;
            margin-top: 5px;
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
            margin-top: 5px;
            cursor: pointer;
        }  
          
        .accordionContent {  
            /*background-color: #D3DEEF;*/
            border: 1px dashed #2F4F4F;
            border-top: none;
            padding: 5px;
            padding-top: 10px;
        }  
    </style>
    <script type="text/javascript" >
        function txtPeso_KeyPress(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioProducicon_tabPeso_acoTurno1_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
                return;
            }
            ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioProducicon_tabPeso_acoTurno2_content_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
                return;
            }
            ctrl = document.getElementById("ctl00_ContentPlaceHolder1_tabRegistroDiarioProducicon_tabPeso_acoTurno3_content_" + sender);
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
        <asp:TableRow runat="server" >
            <asp:TableCell runat="server" >
                <asp:Label ID="lblFecha" runat="server" Font-Size="11px" Text="Fecha: " ></asp:Label>
                <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" OnTextChanged="txtFecha_TextChanged" AutoPostBack="true" ></asp:TextBox>
                <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                &nbsp;&nbsp;
            </asp:TableCell>
            <asp:TableCell runat="server" >
                <%--<asp:DropDownList ID="drpMaquina" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpMaquina_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>--%>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:UpdatePanel ID="updProduccion" runat="server" >
        <ContentTemplate>
            <ajax:TabContainer ID="tabRegistroDiarioProducicon" runat="server" >
                <ajax:TabPanel ID="tabProduccion" runat="server" HeaderText="Registro de producción" >
                    <ContentTemplate>
                        <asp:Table ID="tblProduccion" runat="server" CellSpacing="0" HorizontalAlign="Center" >
                            <asp:TableRow runat="server" >
                                <asp:TableCell></asp:TableCell>
                                <asp:TableCell></asp:TableCell>
                                <asp:TableCell Text="TURNO I" BackColor="#00b0f0" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                                <asp:TableCell Text="TURNO II" BackColor="#00b0f0" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                                <asp:TableCell Text="TURNO III" BackColor="#00b0f0" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                                <asp:TableCell Text="FUNPARM" BackColor="#00b0f0" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                                <asp:TableCell Text="TOTAL CAJAS" BackColor="#00b0f0" HorizontalAlign="Center" BorderWidth="1px" RowSpan="2" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" BackColor="#00b0f0" >
                                <asp:TableCell Text="MÁQUINA" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                                <asp:TableCell Text="PRODUCTO" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                                <asp:TableCell Text="N° CAJAS" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                                <asp:TableCell Text="N° CAJAS" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                                <asp:TableCell Text="N° CAJAS" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                                <asp:TableCell Text="N° CAJAS" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
<%--                        <br />
                        Empacadoras / Día:
                        <asp:TextBox ID="txtEmpacadorasDia" runat="server" Font-Size="13px" MaxLength="2" Width="20px" ></asp:TextBox>--%>
                    </ContentTemplate>
                </ajax:TabPanel>
                <ajax:TabPanel ID="tabPeso" runat="server" HeaderText="Control de calidad (PESO)" >
                    <ContentTemplate>
                        <ajax:Accordion ID="acoTurnos" runat="server" HeaderCssClass="accordionHeader" HeaderSelectedCssClass="accordionHeaderSelected" >
                            <Panes>
                                <ajax:AccordionPane ID="acoTurno1" runat="server" >
                                    <Header><div style="text-align:center;" >TURNO I</div></Header>
                                    <Content>
                                        <asp:Table ID="tblPesoPromTurno1" runat="server" CellSpacing="0" HorizontalAlign="Center" >
                                            <asp:TableRow>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell BackColor="#d8d8d8" BorderWidth="1px" HorizontalAlign="Center" ColumnSpan="10" >PESAJE SEGÚN NÚMERO DE RECORRIDO</asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow runat="server">
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow BackColor="#d8d8d8" >
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">MÁQUINA</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PRODUCTO</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 1</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 2</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 3</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 4</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 5</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 6</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 7</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 8</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 9</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 10</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">TOTAL CAJAS</asp:TableCell>
                                            </asp:TableRow>
                                        </asp:Table>
                                        <asp:Button ID="btnTurno1" runat="server" BackColor="White" BorderStyle="None" />
                                        <ajax:ModalPopupExtender ID="modMaquinasTurno1" runat="server" PopupControlID="pnlMaquinasTurno1" TargetControlID="btnTurno1" CancelControlID="lstMaquinasTurno1" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                        <asp:Panel ID="pnlMaquinasTurno1" runat="server" HorizontalAlign="Center" >
                                            <asp:ListBox ID="lstMaquinasTurno1" runat="server" Height="300px" OnSelectedIndexChanged="lstMaquinasTurno1_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                        </asp:Panel>
                                    </Content>
                                </ajax:AccordionPane>
                                <ajax:AccordionPane ID="acoTurno2" runat="server" >
                                    <Header><div style="text-align:center;" >TURNO II</div></Header>
                                    <Content>
                                        <asp:Table ID="tblPesoPromTurno2" runat="server" CellSpacing="0" HorizontalAlign="Center" >
                                            <asp:TableRow>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell BackColor="#d8d8d8" BorderWidth="1px" HorizontalAlign="Center" ColumnSpan="10" >PESAJE SEGÚN NÚMERO DE RECORRIDO</asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow runat="server">
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow BackColor="#d8d8d8" >
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">MÁQUINA</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PRODUCTO</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 1</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 2</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 3</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 4</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 5</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 6</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 7</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 8</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 9</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 10</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">TOTAL CAJAS</asp:TableCell>
                                            </asp:TableRow>
                                        </asp:Table>
                                        <asp:Button ID="btnTurno2" runat="server" BackColor="White" BorderStyle="None" />
                                        <ajax:ModalPopupExtender ID="modMaquinasTurno2" runat="server" PopupControlID="pnlMaquinasTurno2" TargetControlID="btnTurno2" CancelControlID="lstMaquinasTurno2" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                        <asp:Panel ID="pnlMaquinasTurno2" runat="server" HorizontalAlign="Center" >
                                            <asp:ListBox ID="lstMaquinasTurno2" runat="server" Height="300px" OnSelectedIndexChanged="lstMaquinasTurno2_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                        </asp:Panel>
                                    </Content>
                                </ajax:AccordionPane>
                                <ajax:AccordionPane ID="acoTurno3" runat="server" >
                                    <Header><div style="text-align:center;" >TURNO III</div></Header>
                                    <Content>
                                        <asp:Table ID="tblPesoPromTurno3" runat="server" CellSpacing="0" HorizontalAlign="Center" >
                                            <asp:TableRow>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell BackColor="#d8d8d8" BorderWidth="1px" HorizontalAlign="Center" ColumnSpan="10" >PESAJE SEGÚN NÚMERO DE RECORRIDO</asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow runat="server">
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell runat="server" BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow BackColor="#d8d8d8" >
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">MÁQUINA</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PRODUCTO</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 1</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 2</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 3</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 4</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 5</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 6</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 7</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 8</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 9</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 10</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">TOTAL CAJAS</asp:TableCell>
                                            </asp:TableRow>
                                        </asp:Table>
                                        <asp:Button ID="btnTurno3" runat="server" BackColor="White" BorderStyle="None" />
                                        <ajax:ModalPopupExtender ID="modMaquinasTurno3" runat="server" PopupControlID="pnlMaquinasTurno3" TargetControlID="btnTurno3" CancelControlID="lstMaquinasTurno3" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                        <asp:Panel ID="pnlMaquinasTurno3" runat="server" HorizontalAlign="Center" >
                                            <asp:ListBox ID="lstMaquinasTurno3" runat="server" Height="300px" OnSelectedIndexChanged="lstMaquinasTurno3_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                        </asp:Panel>
                                    </Content>
                                </ajax:AccordionPane>
                                <ajax:AccordionPane ID="acoFunparm" runat="server" >
                                    <Header><div style="text-align:center;" >FUNPARM</div></Header>
                                    <Content>
                                        <asp:Table ID="tblPesoPromFunparm" runat="server" CellSpacing="0" HorizontalAlign="Center" >
                                            <asp:TableRow>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell BackColor="#d8d8d8" BorderWidth="1px" HorizontalAlign="Center" ColumnSpan="10" >PESAJE SEGÚN NÚMERO DE RECORRIDO</asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center"></asp:TableCell>
                                                <asp:TableCell></asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow BackColor="#d8d8d8" >
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">MÁQUINA</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PRODUCTO</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 1</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 2</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 3</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 4</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 5</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 6</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 7</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 8</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 9</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">PESO 10</asp:TableCell>
                                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center">TOTAL CAJAS</asp:TableCell>
                                            </asp:TableRow>
                                        </asp:Table>
                                        <asp:Button ID="btnFunparm" runat="server" BackColor="White" BorderStyle="None" />
                                        <ajax:ModalPopupExtender ID="modMaquinasFunparm" runat="server" PopupControlID="pnlMaquinasFunparm" TargetControlID="btnFunparm" CancelControlID="lstMaquinasFunparm" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                        <asp:Panel ID="pnlMaquinasFunparm" runat="server" HorizontalAlign="Center" >
                                            <asp:ListBox ID="lstMaquinasFunparm" runat="server" Height="300px" OnSelectedIndexChanged="lstMaquinasFunparm_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                        </asp:Panel>
                                    </Content>
                                </ajax:AccordionPane>
                            </Panes>
                        </ajax:Accordion>
                    </ContentTemplate>
                </ajax:TabPanel>
            </ajax:TabContainer>
            <br />
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />&nbsp;<asp:Label ID="lblInfo" runat="server" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>