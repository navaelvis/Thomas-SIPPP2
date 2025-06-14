<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="RequisicionPP.aspx.cs" Inherits="Inventario_BolsasCartones_Requisicion_RequisicionPP" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        function enterToTab() {
            if (window.event.KeyCode == 13) {
                window.event.KeyCode = 9;
            }
        }
    </script>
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
    <asp:UpdatePanel ID="updAjuste" runat="server" >
        <ContentTemplate>
            <table style="font-size: 12px; margin:auto;">
                <tr>
                    <td style="visibility: hidden;">
                        N°: <asp:Label ID="lblId" runat="server" Font-Size="12px" ></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        Fecha: <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" Width="70px" OnTextChanged="txtFecha_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                        <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                    </td>
                    <td>
                        Turno: <asp:DropDownList ID="drpTurno" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpTurno_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                        <asp:Table ID="tblRequisicion" runat="server" Font-Size="12px" CellSpacing="0"  >
                            <asp:TableRow BackColor="#8db4e3" >
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >Referencia</asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >Cajas</asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >Bolsas</asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnGuardar" runat="server" Font-Size="12px" Text="Guardar" OnClick="btnGuardar_Click" UseSubmitBehavior="false" />
                        &nbsp;
                        <asp:Label ID="lblInfo" runat="server" Font-Size="12px" ></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

