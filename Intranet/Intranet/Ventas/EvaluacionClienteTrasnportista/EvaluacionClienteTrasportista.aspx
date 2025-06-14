<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="EvaluacionClienteTrasportista.aspx.cs" Inherits="Ventas_EvaluacionClienteTrasnportista_EvaluacionClienteTrasportista" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server" >
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" >
        <asp:TableRow>
            <asp:TableCell>
                <asp:Label ID="lblGuia" runat="server" Font-Size="11px" Text="Guia: " ></asp:Label>
                <asp:TextBox ID="txtGuia" runat="server" Font-Size="12px" OnTextChanged="txtGuia_TextChanged" AutoPostBack="true" ></asp:TextBox>
                <asp:Button ID="btnBuscarGuia" runat="server" Text="Buscar" OnClick="btnBuscarGuia_Click" />
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <asp:UpdatePanel ID="updEvaluacionClienteTransportista" runat="server" >
        <ContentTemplate>
            <table style="margin: auto;">
                <tr>
                    <td>
                        <br />
                        <asp:Table ID="tblEvaluacionClienteTransportista" runat="server" Font-Size="12px" CellSpacing="0" CellPadding="0"
                            HorizontalAlign="Center" 
                            >
                            <asp:TableRow BackColor="#8db4e3" Font-Size="11" Font-Bold="true" >
                                <asp:TableCell BorderWidth="1" Width="80px" HorizontalAlign="Center" >Factura</asp:TableCell>
                                <asp:TableCell BorderWidth="1" HorizontalAlign="Center" >Aspecto</asp:TableCell>
                                <asp:TableCell BorderWidth="1" Width="60px" HorizontalAlign="Center" >Malo</asp:TableCell>
                                <asp:TableCell BorderWidth="1" Width="60px" HorizontalAlign="Center" >Regular</asp:TableCell>
                                <asp:TableCell BorderWidth="1" Width="60px" HorizontalAlign="Center" >Bueno</asp:TableCell>
                                <asp:TableCell BorderWidth="1" Width="60px" HorizontalAlign="Center" >Excelente</asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center;">
                        <br />
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" style="margin: auto;" OnClick="btnGuardar_Click" />
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center;">
                        <br />
                        <asp:Label ID="lblInfo" runat="server" />
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>