<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProgramaSemanalTurnoMaquinaPS.aspx.cs" Inherits="Operaciones_Poliestireno_Programas_de_produccion_ProgramaSemanalTurnoMaquinaPS" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updPrograma" runat="server" >
        <ContentTemplate>
            <ajax:TabContainer ID="tabTurnos" runat="server" >
                <ajax:TabPanel ID="tabTurno1" runat="server" HeaderText="&nbsp;&nbsp;&nbsp;&nbsp;T1&nbsp;&nbsp;&nbsp;&nbsp;" >
                    <ContentTemplate>
                        <asp:Table ID="tblTurno1" runat="server" Font-Size="11px" style="text-align:center;" CellSpacing="0" HorizontalAlign="Center" >
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" ColumnSpan="4" BorderWidth="1px" >
                                    TURNO I<br />
                                    SEMANA: DEL&nbsp;
                                    <asp:TextBox ID="txtDesde" runat="server" Font-Size="12px" OnTextChanged="txtDesde_TextChanged" AutoPostBack="true" Width="63px" BorderStyle="None" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskDesde" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtDesde" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calDesde" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtDesde" ></ajax:CalendarExtender>
                                    &nbsp;AL&nbsp;
                                    <asp:TextBox ID="txtHasta" runat="server" Font-Size="12px" OnTextChanged="txtHasta_TextChanged" AutoPostBack="true" Width="63px" BorderStyle="None" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskHasta" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtHasta" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calHasta" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtHasta" ></ajax:CalendarExtender>
                                </asp:TableCell>
                                <asp:TableCell runat="server" BackColor="#00b0f0" BorderWidth="1px" >
                                    CAJAS<br />
                                    PROGRAMADAS
                                </asp:TableCell>
                                <asp:TableCell runat="server" ColumnSpan="5" BackColor="#00b0f0" BorderWidth="1px" >
                                    CAJAS TERMINADAS
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" BackColor="#00b0f0" >
                                <asp:TableCell runat="server" BorderWidth="1px" >OPERADOR</asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" >MAQ.</asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" >PRODUCTO</asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" >EMPACADORA(OR)</asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" >CAJAS x MAQ.<br />TURNO</asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" ><asp:Label ID="lblDia1Turno1" runat="server" ></asp:Label></asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" ><asp:Label ID="lblDia2Turno1" runat="server" ></asp:Label></asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" ><asp:Label ID="lblDia3Turno1" runat="server" ></asp:Label></asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" ><asp:Label ID="lblDia4Turno1" runat="server" ></asp:Label></asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" ><asp:Label ID="lblDia5Turno1" runat="server" ></asp:Label></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <br />
                        <asp:Button ID="btnCalcularTotalesTurno1" runat="server" Text="Calcular totales" Font-Size="11px" OnClick="btnCalcularTotalesTurno1_Click" />
                        &nbsp;
                        <asp:Button ID="btnGuardarTurno1" runat="server" Text="Guardar T1" Font-Size="11px" OnClick="btnGuardarTurno1_Click" />
                        <ajax:ModalPopupExtender ID="modOperadoresTurno1" runat="server" CancelControlID="btnOperadoresTurno1" PopupControlID="pnlOperadoresTurno1" TargetControlID="btnOperadoresTurno1" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                        <ajax:ModalPopupExtender ID="modEmpacadoresTurno1" runat="server" CancelControlID="btnEmpacadoresTurno1" PopupControlID="pnlEmpacadoresTurno1" TargetControlID="btnEmpacadoresTurno1" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                        <asp:LinkButton ID="btnOperadoresTurno1" runat="server" ></asp:LinkButton>
                        <asp:LinkButton ID="btnEmpacadoresTurno1" runat="server" ></asp:LinkButton>
                    </ContentTemplate>
                </ajax:TabPanel>
                <ajax:TabPanel ID="tabTurno2" runat="server" HeaderText="&nbsp;&nbsp;&nbsp;&nbsp;T2&nbsp;&nbsp;&nbsp;&nbsp;" >
                    <ContentTemplate>
                        <asp:Table ID="tblTurno2" runat="server" Font-Size="11px" style="text-align:center;" CellSpacing="0" HorizontalAlign="Center" >
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" ColumnSpan="4" BorderWidth="1px" >
                                    TURNO II<br />
                                    SEMANA: DEL&nbsp;
                                    <asp:TextBox ID="txtDesdeTurno2" runat="server" Font-Size="12px" OnTextChanged="txtDesdeTurno2_TextChanged" AutoPostBack="true" Width="63px" BorderStyle="None" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskDesdeTurno2" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtDesdeTurno2" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calDesdeTurno2" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtDesdeTurno2" ></ajax:CalendarExtender>
                                    &nbsp;AL&nbsp;
                                    <asp:TextBox ID="txtHastaTurno2" runat="server" Font-Size="12px" OnTextChanged="txtHastaTurno2_TextChanged" AutoPostBack="true" Width="63px" BorderStyle="None" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskHastaTurno2" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtHastaTurno2" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calHastaTurno2" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtHastaTurno2" ></ajax:CalendarExtender>
                                </asp:TableCell>
                                <asp:TableCell runat="server" BackColor="#00b0f0" BorderWidth="1px" >
                                    CAJAS<br />
                                    PROGRAMADAS
                                </asp:TableCell>
                                <asp:TableCell runat="server" ColumnSpan="5" BackColor="#00b0f0" BorderWidth="1px" >
                                    CAJAS TERMINADAS
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" BackColor="#00b0f0" >
                                <asp:TableCell runat="server" BorderWidth="1px" >OPERADOR</asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" >MAQ.</asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" >PRODUCTO</asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" >EMPACADORA(OR)</asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" >CAJAS x MAQ.<br />TURNO</asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" ><asp:Label ID="lblDia1Turno2" runat="server" ></asp:Label></asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" ><asp:Label ID="lblDia2Turno2" runat="server" ></asp:Label></asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" ><asp:Label ID="lblDia3Turno2" runat="server" ></asp:Label></asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" ><asp:Label ID="lblDia4Turno2" runat="server" ></asp:Label></asp:TableCell>
                                <asp:TableCell runat="server" BorderWidth="1px" ><asp:Label ID="lblDia5Turno2" runat="server" ></asp:Label></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <%--<asp:Label ID="lblIdProduccionTurno2" runat="server" ForeColor="White" ></asp:Label>--%>
                        <br />
                        <asp:Button ID="btnCalcularTotalesTurno2" runat="server" Text="Calcular totales" Font-Size="11px" OnClick="btnCalcularTotalesTurno2_Click" />
                        &nbsp;
                        <asp:Button ID="btnGuarTurno2" runat="server" Text="Guardar T2" Font-Size="11px" OnClick="btnGuardarTurno2_Click" />
                        <ajax:ModalPopupExtender ID="modOperadoresTurno2" runat="server" CancelControlID="btnOperadoresTurno2" PopupControlID="pnlOperadoresTurno2" TargetControlID="btnOperadoresTurno2" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                        <ajax:ModalPopupExtender ID="modEmpacadoresTurno2" runat="server" CancelControlID="btnEmpacadoresTurno2" PopupControlID="pnlEmpacadoresTurno2" TargetControlID="btnEmpacadoresTurno2" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                        <asp:LinkButton ID="btnOperadoresTurno2" runat="server" ></asp:LinkButton>
                        <asp:LinkButton ID="btnEmpacadoresTurno2" runat="server" ></asp:LinkButton>
                    </ContentTemplate>
                </ajax:TabPanel>
            </ajax:TabContainer>
            <asp:Panel ID="pnlOperadoresTurno1" runat="server" BackColor="White" Font-Size="11px" >
                <asp:ListView ID="lstOperadoresTurno1" runat="server" >
                    <ItemTemplate>
                        <asp:CheckBox ID="chkOperadorTurno1" runat="server" Text='<%# Bind("nombre") %>' TextAlign="Right" />
                        <asp:Label ID="lblOperadorTurno1" runat="server" Text='<%# Bind("id") %>' Visible="false" ></asp:Label>
                        <asp:Label ID="lblBtnLlamador" runat="server" Text="" Visible="false" ></asp:Label>
                        <br />
                    </ItemTemplate>
                </asp:ListView>
                <asp:Button ID="btnAceptarOperadoresTurno1" runat="server" Text="Aceptar" Font-Size="10px" OnClick="btnAceptarOperadoresTurno1_Click" />
                <asp:Label ID="lblLlamadorOperadoresTurno1" runat="server" ForeColor="White" Text="" ></asp:Label>
            </asp:Panel>
            <asp:Panel ID="pnlEmpacadoresTurno1" runat="server" BackColor="White" Font-Size="11px" >
                <asp:ListView ID="lstEmpacadoresTurno1" runat="server" >
                    <ItemTemplate>
                        <asp:CheckBox ID="chkEmpacadorTurno1" runat="server" Text='<%# Bind("nombre") %>' TextAlign="Right" />
                        <asp:Label ID="lblEmpacadorTurno1" runat="server" Text='<%# Bind("id") %>' Visible="false" ></asp:Label>
                        <asp:Label ID="lblBtnLlamador" runat="server" Text="" Visible="false" ></asp:Label>
                        <br />
                    </ItemTemplate>
                </asp:ListView>
                <asp:Button ID="btnAceptarEmpacadoresTurno1" runat="server" Text="Aceptar" Font-Size="10px" OnClick="btnAceptarEmpacadoresTurno1_Click" />
                <asp:Label ID="lblLlamadorEmpacadoresTurno1" runat="server" ForeColor="White" Text="" ></asp:Label>
            </asp:Panel>
            <asp:Panel ID="pnlOperadoresTurno2" runat="server" BackColor="White" Font-Size="11px" >
                <asp:ListView ID="lstOperadoresTurno2" runat="server" >
                    <ItemTemplate>
                        <asp:CheckBox ID="chkOperadorTurno2" runat="server" Text='<%# Bind("nombre") %>' TextAlign="Right" />
                        <asp:Label ID="lblOperadorTurno2" runat="server" Text='<%# Bind("id") %>' Visible="false" ></asp:Label>
                        <asp:Label ID="lblBtnLlamador" runat="server" Text="" Visible="false" ></asp:Label>
                        <br />
                    </ItemTemplate>
                </asp:ListView>
                <asp:Button ID="btnAceptarOperadoresTurno2" runat="server" Text="Aceptar" Font-Size="10px" OnClick="btnAceptarOperadoresTurno2_Click" />
                <asp:Label ID="lblLlamadorOperadoresTurno2" runat="server" ForeColor="White" Text="" ></asp:Label>
            </asp:Panel>
            <asp:Panel ID="pnlEmpacadoresTurno2" runat="server" BackColor="White" Font-Size="11px" >
                <asp:ListView ID="lstEmpacadoresTurno2" runat="server" >
                    <ItemTemplate>
                        <asp:CheckBox ID="chkEmpacadorTurno2" runat="server" Text='<%# Bind("nombre") %>' TextAlign="Right" />
                        <asp:Label ID="lblEmpacadorTurno2" runat="server" Text='<%# Bind("id") %>' Visible="false" ></asp:Label>
                        <asp:Label ID="lblBtnLlamador" runat="server" Text="" Visible="false" ></asp:Label>
                        <br />
                    </ItemTemplate>
                </asp:ListView>
                <asp:Button ID="btnAceptarEmpacadoresTurno2" runat="server" Text="Aceptar" Font-Size="10px" OnClick="btnAceptarEmpacadoresTurno2_Click" />
                <asp:Label ID="lblLlamadorEmpacadoresTurno2" runat="server" ForeColor="White" Text="" ></asp:Label>
            </asp:Panel>
            <br />
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
        </ContentTemplate>
        <Triggers>
            <%--<asp:AsyncPostBackTrigger ControlID="btnAceptarOperadoresTurno1" EventName="Click" />--%>
            <%--<asp:PostBackTrigger ControlID="btnAceptarOperadoresTurno1" />--%>
        </Triggers>
    </asp:UpdatePanel>
    
</asp:Content>

