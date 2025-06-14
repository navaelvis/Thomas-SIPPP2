<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="UsuarioProceso.aspx.cs" Inherits="SGC_Definicion_UsuarioProceso" %>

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
    <asp:UpdatePanel ID="updUsuarioProceso" runat="server" >
        <ContentTemplate>
            <table style="margin: auto; background-color: aliceblue;" >
                <tr>
                    <td style="vertical-align: text-top;" >
                        <asp:Panel ID="pnlUsuarioProceso" runat="server" GroupingText="Asociar usuarios a procesos:" Font-Names="Calibri" Font-Size="12px" HorizontalAlign="Center" >
                        <asp:Table ID="tblUsuariProceso" runat="server" HorizontalAlign="Center" >
                            <asp:TableRow>
                                <asp:TableCell VerticalAlign="Top" >
                                    <asp:Label ID="lblUsuario" runat="server" Text="Usuarios:" Font-Names="Calibri" Font-Size="12px" ></asp:Label><br />
                                    <asp:ListBox ID="lstUsuarios" runat="server" Height="400px" Font-Names="Calibri" Font-Size="12px" OnSelectedIndexChanged="lstUsuarios_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                </asp:TableCell>
                                <asp:TableCell Width="100px" HorizontalAlign="Center" >></asp:TableCell>
                                <asp:TableCell VerticalAlign="Top" >
                                    <asp:Label ID="lblProcesos" runat="server" Text="Procesos:" Font-Names="Calibri" Font-Size="12px" ></asp:Label><br />
                                    <asp:DropDownList ID="drpProcesos" runat="server" Width="170px" Font-Names="Calibri" Font-Size="12px" OnSelectedIndexChanged="drpProcesos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList><br />
                                    <asp:ListBox ID="lstProcesos" runat="server" Width="170px" Font-Names="Calibri" Font-Size="12px" OnSelectedIndexChanged="lstProcesos_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblInfo" runat="server" Font-Names="Calibri" Font-Size="12px" ></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>