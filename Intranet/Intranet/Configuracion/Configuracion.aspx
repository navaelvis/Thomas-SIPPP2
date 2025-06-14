<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Configuracion.aspx.cs" Inherits="Configuracion_Configuracion" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updGeneral" runat="server" >
        <ContentTemplate>
            <asp:Panel ID="pnlConfiguracion" runat="server" GroupingText="Configuración:" BackColor="AliceBlue" Font-Size="12px" >
                <table>
                    <tr>
                        <td style="vertical-align:top;">
                            <asp:Panel ID="pnlTurnos" runat="server" GroupingText="Identificación de turnos:" >
                                Turno 1&nbsp;<asp:DropDownList ID="drpTurno1" runat="server" ></asp:DropDownList><br />
                                Turno 2&nbsp;<asp:DropDownList ID="drpTurno2" runat="server" ></asp:DropDownList><br />
                                Turno 3&nbsp;<asp:DropDownList ID="drpTurno3" runat="server" ></asp:DropDownList>
                            </asp:Panel>
                        </td>
                        <td style="vertical-align:top;">
                            <asp:Panel ID="pnlSupervisoresPS" runat="server" GroupingText="Supervisores de PS:" >
                                Supervisor T1&nbsp;<asp:DropDownList ID="drpSupervisorT1PS" runat="server" ></asp:DropDownList><br />
                                Supervisor T2&nbsp;<asp:DropDownList ID="drpSupervisorT2PS" runat="server" ></asp:DropDownList><br />
                                Supervisor T3&nbsp;<asp:DropDownList ID="drpSupervisorT3PS" runat="server" ></asp:DropDownList>
                            </asp:Panel>
                        </td>
                        <td style="vertical-align:top;">
                            <asp:Panel ID="Panel1" runat="server" GroupingText="Supervisores de PP:" >
                                Supervisor T1&nbsp;<asp:DropDownList ID="drpSupervisorT1PP" runat="server" ></asp:DropDownList><br />
                                Supervisor T2&nbsp;<asp:DropDownList ID="drpSupervisorT2PP" runat="server" ></asp:DropDownList><br />
                                Supervisor T3&nbsp;<asp:DropDownList ID="drpSupervisorT3PP" runat="server" ></asp:DropDownList>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                
                    </tr>
                </table>
                <table>
                    <tr>
                        <td>
                    
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <table>
                <tr>
                    <td style="vertical-align: text-top;" >
                        <asp:Panel ID="pnlCalendario" runat="server" GroupingText="Días laborables:" BackColor="AliceBlue" Font-Size="12px" >
                            <asp:GridView ID="grvCalendario" runat="server" AutoGenerateColumns="false" HeaderStyle-BackColor="#00b0f0" BackColor="White" OnRowCommand="grvCalendario_RowCommand" >
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnQuitarFecha" runat="server" Text='<%# Bind("id") %>' ForeColor="Red" CommandName='<%# Bind("id") %>' CommandArgument='<%# Bind("id") %>' ></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFecha" runat="server" Text='<%# Bind("fecha") %>' Width="75px" Font-Size="12px" style="text-align:center;" BorderStyle="None" ></asp:TextBox>
                                            <ajax:CalendarExtender ID="calExtFecha" runat="server" TargetControlID="txtFecha" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="fecha" DataFormatString="{0:d}" ReadOnly="true" HeaderText="Fecha" />--%>
                                    <asp:TemplateField HeaderText="Laborable" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkLaborable" runat="server" Checked='<%# Eval("laborable").ToString().Equals("True") %>' Text="" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <br />
                            <asp:Button ID="btnAgregarFecha" runat="server" Text="Agregar" Font-Size="12px" OnClick="btnAgregarFecha_Click" />
                        </asp:Panel>
                    </td>
                    <td style="vertical-align: text-top;" >
                        <asp:Panel ID="pnlImpuestos" runat="server" GroupingText="Impuestos:" Font-Size="12px" BackColor="AliceBlue" >
                            <asp:GridView ID="grvImpuestos" runat="server" AutoGenerateColumns="false" HeaderStyle-BackColor="#00b0f0" BackColor="White" >
                                <Columns>
                                    <asp:BoundField DataField="id" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="vigencia" HeaderText="Vigencia" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:d}" />
                                    <asp:BoundField DataField="valor" HeaderText="Valor" ItemStyle-HorizontalAlign="Center" />
                                    <asp:TemplateField HeaderText="Compras" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkCompras" runat="server" Checked='<%# Eval("compras").ToString() == "True" ? true : false %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ventas" ItemStyle-HorizontalAlign="Center"  >
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkVentas" runat="server" Checked='<%# Eval("ventas").ToString() == "True" ? true : false %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <br />
                            <asp:Button ID="btnAgregarImpuesto" runat="server" Font-Size="12px" Text="Agregar" />
                        </asp:Panel>
                    </td>
                    <td style="vertical-align: text-top;" >
                        <asp:Panel ID="pnlCompras" runat="server" GroupingText="Compras:" Font-Size="12px" BackColor="AliceBlue" >
                            <table>
                                <tr>
                                    <td>Dias para envio de alertas de OCs:</td><td><asp:TextBox ID="txtDiasParaEnvioDeAlertaDeCompra" runat="server" Width="25px" ></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Correo para envío de alertas de OCs:</td><td><asp:TextBox ID="txtCorreoParaEnvioDeAlertaDeCompra" runat="server" ></asp:TextBox></td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            <br />
            <asp:Button ID="btnGuardarConfiguracion" runat="server" Text="Guardar configuración" OnClick="btnGuardarConfiguracion_Click" />&nbsp;
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
            <asp:Label ID="lblId" runat="server" Visible="false" ></asp:Label>
            <asp:Panel ID="pnlAgregarImpuesto" runat="server" BackColor="White" HorizontalAlign="Center" Font-Size="12px" >
                <br />
                <table>
                    <tr>
                        <td>
                            Valor: 
                        </td>
                        <td>
                            <asp:TextBox ID="txtValorImpuesto" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Vigencia:
                        </td>
                        <td>
                            <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                            <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                            <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Compras:
                        </td>
                        <td>
                            <asp:CheckBox ID="chkCompras" runat="server" Checked="true" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Ventas:
                        </td>
                        <td>
                            <asp:CheckBox ID="chkVentas" runat="server" Checked="true" />
                        </td>
                    </tr>
                </table>
                <br />
                <asp:Button ID="btnConfirmarImpuesto" runat="server" Text="Confirmar" Font-Size="12px" OnClick="btnConfirmarImpuesto_Click" />
                &nbsp;
                <asp:Button ID="btnCancelarImpuesto" runat="server" Text="Cancelar" Font-Size="12px" />
            </asp:Panel>
            <ajax:ModalPopupExtender ID="modAgregarImpuesto" runat="server" PopupControlID="pnlAgregarImpuesto"
                TargetControlID="btnAgregarImpuesto"
                CancelControlID="btnCancelarImpuesto"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

