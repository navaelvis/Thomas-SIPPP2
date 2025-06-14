<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Transferencias.aspx.cs" Inherits="Inventario_Movimientos_Transferencias" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <asp:Image ID="a" runat="server" />
                    <img id="imgProgressBar" runat="server" alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updTransferencia" runat="server" >
        <ContentTemplate>
            <table style="font-size:12px;
                          background-color:aliceblue;
                          margin: auto;
                          width: 625px;
                          ">
                <tr>
                    <td style="vertical-align: top;">
                        <br />
                        &nbsp;Fecha:
                        <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                        <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                        <br />
                        <br />
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;Almacén origen: <br />
                        &nbsp;<asp:DropDownList ID="drpAlmacenOrigen" runat="server" Font-Size="12px" ></asp:DropDownList>
                        <asp:CompareValidator ID="valAlmacenes" runat="server"
                            ControlToValidate="drpAlmacenOrigen"
                            ControlToCompare="drpAlmacenDestino"
                            Operator="NotEqual"
                            ErrorMessage="*" ></asp:CompareValidator>
                    </td>
                    <td>
                        Almacén destino: <br />
                        <asp:DropDownList ID="drpAlmacenDestino" runat="server" Font-Size="12px" ></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" >
                        &nbsp;Observación:<br />
                        &nbsp;<asp:TextBox ID="txtObservacion" runat="server" Font-Size="12px" TextMode="MultiLine"
                            Height="50px" Width="600px" ></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" >
                        &nbsp;
                        <asp:GridView ID="grvTransferenciaDetalle" runat="server" AutoGenerateColumns="false"
                             >
                            <Columns>

                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td>
                            <%--<asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Font-Size="11px" OnClick="btnNuevo_Click" />
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" Font-Size="11px" OnClick="btnEliminar_Click" />--%>
                    </td>
                </tr>
                <tr>
                    <td >
                        <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

