<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Turnos.aspx.cs" Inherits="Operaciones_Plantas_Turnos" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Table ID="tblTurnos" runat="server" BackColor="AliceBlue" >
        <asp:TableRow runat="server" >
            <asp:TableCell runat="server" VerticalAlign="Top"  >
                <asp:UpdatePanel ID="updLstTurnos" runat="server" >
                    <ContentTemplate>
                        <asp:Label ID="lblTurnos" runat="server" Text="Turnos:" Font-Size="11px" ></asp:Label>
                        <asp:GridView ID="grvTurnos" runat="server" ShowHeader="false" Font-Size="11px" BackColor="LightGray"
                            AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" >
                            <Columns>
                                <asp:TemplateField >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="codigoTurno" />
                                <asp:BoundField DataField="descripcion" />
                            </Columns>
                            <SelectedRowStyle BackColor="AliceBlue" BorderWidth="1px" />
                        </asp:GridView>
                    </ContentTemplate>
                    <Triggers>
                        <%--<asp:AsyncPostBackTrigger ControlID="grvTurnos" EventName="RowCommand" />--%>
                    </Triggers>
                </asp:UpdatePanel>
            </asp:TableCell>
            <asp:TableCell runat="server" >
                &nbsp;&nbsp;&nbsp;
            </asp:TableCell>
            <asp:TableCell runat="server" VerticalAlign="Top" >
                <asp:UpdatePanel ID="updEdiTurno" runat="server" >
                    <ContentTemplate>
                        <asp:Table ID="tblEdiTurno" runat="server" Font-Size="11px" >
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblId" runat="server" Text="" Visible="false" ></asp:Label>
                                    <asp:Label ID="lblCodigo" runat="server" Text="Código de turno: " ></asp:Label>
                                    <asp:TextBox ID="txtCodigo" runat="server" Font-Size="11px" ></asp:TextBox>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblDescripcion" runat="server" Text="Descripción: " ></asp:Label>
                                    <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="11px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblHoraEntrada" runat="server" Text="Hora de entrada: " ></asp:Label>
                                    <asp:TextBox ID="txtHoraEntrada" runat="server" Font-Size="11px" ></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="valHoraEntrada" runat="server" ControlToValidate="txtHoraEntrada" ValidationExpression="^(0[0-9]|1[0-9]|2[0-3])\:[0-5][0-9]$" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblHoraSalida" runat="server" Text="Hora de salida: " ></asp:Label>
                                    <asp:TextBox ID="txtHoraSalida" runat="server" Font-Size="11px" ></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="valHoraSalida" runat="server" ControlToValidate="txtHoraSalida" ValidationExpression="^(0[0-9]|1[0-9]|2[0-3])\:[0-5][0-9]$" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblHoras" runat="server" Text="Horas: " ></asp:Label>
                                    <asp:TextBox ID="txtHoras" runat="server" Font-Size="11px" ></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="valHoras" runat="server" ControlToValidate="txtHoras" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <br />
                                    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Font-Size="11px" OnClick="btnNuevo_Click" />
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" Font-Size="11px" OnClick="btnEliminar_Click" />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblError" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>                                    
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </ContentTemplate>
                    <Triggers>
                        <%--<asp:AsyncPostBackTrigger ControlID="lstTurnos" EventName="SelectedIndexChanged" />--%>
                    </Triggers>
                </asp:UpdatePanel>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>

