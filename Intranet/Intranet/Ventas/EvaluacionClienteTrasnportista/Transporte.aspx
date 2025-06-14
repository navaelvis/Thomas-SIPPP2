<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Transporte.aspx.cs" Inherits="Ventas_EvaluacionClienteTrasnportista_Transporte" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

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
    <asp:Table ID="tblTransportes" runat="server" HorizontalAlign="Center" BackColor="AliceBlue" Font-Size="12px" BorderWidth="1px" >
        <asp:TableRow>
            <asp:TableCell VerticalAlign="Top" Width="350px">
                <asp:GridView ID="grvTransportes" runat="server"
                    AutoGenerateColumns="false"
                    BorderStyle="None"
                    Font-Size="12px"
                    AlternatingRowStyle-BackColor="LightGray"
                    Width="340px"
                    SelectedRowStyle-BackColor="GreenYellow"
                        >
                    <Columns>
                        <asp:TemplateField ShowHeader="false" HeaderStyle-BorderStyle="None" ItemStyle-BorderWidth="1px" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20px" >
                            <ItemTemplate>
                                <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="codigoDeTransporte" HeaderText="Codigo de Transporte" HeaderStyle-BorderWidth="1px" ItemStyle-BorderWidth="1px" HeaderStyle-BackColor="#00b0f0" ItemStyle-HorizontalAlign="Left" />
                    </Columns>
                </asp:GridView>
            </asp:TableCell>
            <asp:TableCell VerticalAlign="Top" >
                <asp:Table ID="tblEditarTransporte" runat="server" CellSpacing="0" BorderStyle="Inset" BorderWidth="5px" BorderColor="LightGray" BackColor="#ddefff" >
                    <asp:TableRow>
                        <asp:TableCell VerticalAlign="Top" >
                            <table >
                                <tr>
                                    <td style="vertical-align: top;">Código:</td>
                                    <td style="vertical-align: top;"><asp:TextBox ID="txtCodigoDeTransporte" runat="server" Width="325px" ></asp:TextBox></td>
                                </tr>
                            </table>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell VerticalAlign="Top" >
                            <table>
                                <tr>
                                    <td style="vertical-align: top;">Activo:</td>
                                    <td style="vertical-align: top;"><asp:CheckBox ID="chkActivo" runat="server" TextAlign="Left" /></td>
                                </tr>
                            </table>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow><asp:TableCell ColumnSpan="2" ></asp:TableCell></asp:TableRow>
                    <asp:TableRow Visible="false">
                        <asp:TableCell VerticalAlign="Top" >
                            <table>
                                <tr>
                                    <td style="vertical-align: top;">Descripción:</td>
                                    <td style="vertical-align: top;"><asp:TextBox ID="txtDescripcion" runat="server" Width="300px" Height="150px" TextMode="MultiLine" ></asp:TextBox></td>
                                </tr>
                            </table>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow >
                        <asp:TableCell VerticalAlign="Top" >
                            <table>
                                <tr>
                                    <td colspan="2" >
                                        <table style="text-align: center; margin: auto;">
                                            <tr>
                                                <td>
                                                    <asp:ListBox ID="lstDespachadores" runat="server" Height="400px" Font-Size="11px" Width="220px" OnSelectedIndexChanged="lstDespachadores_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                                </td>
                                                <td style="width: 20px; font-size: 40px;" >
                                                    <b>></b>
                                                </td>
                                                <td>
                                                    <asp:ListBox ID="lstDespachadoresTransporte" runat="server" Height="400px" Font-Size="11px" Width="220px" SelectionMode="Multiple" OnSelectedIndexChanged="lstDespachadoresTransporte_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell HorizontalAlign="Center" ColumnSpan="2">
                            <br />
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />&nbsp;
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />&nbsp;
                            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />
                            <br />
                            <br />
                            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <ajax:RoundedCornersExtender ID="rndTblTransportes" runat="server" Radius="5" TargetControlID="tblTransportes" ></ajax:RoundedCornersExtender>
</asp:Content>

