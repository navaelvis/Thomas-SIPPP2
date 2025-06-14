<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Periodo.aspx.cs" Inherits="RRHH_Evaluacion_Periodo" %>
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
    <asp:Table ID="tblPeriodos" runat="server" HorizontalAlign="Center" BackColor="AliceBlue" Font-Size="12px" BorderWidth="1px" >
        <asp:TableRow>
            <asp:TableCell VerticalAlign="Top" Width="350px">
                <asp:GridView ID="grvPeriodos" runat="server"
                    AutoGenerateColumns="false"
                    BorderStyle="None"
                    Font-Size="12px"
                    AlternatingRowStyle-BackColor="LightGray"
                    Width="340px"
                        >
                    <Columns>
                        <asp:TemplateField ShowHeader="false" HeaderStyle-BorderStyle="None" ItemStyle-BorderWidth="1px" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20px" >
                            <ItemTemplate>
                                <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="codigoDePeriodo" HeaderText="Codigo de Periodo" HeaderStyle-BorderWidth="1px" ItemStyle-BorderWidth="1px" HeaderStyle-BackColor="#00b0f0" ItemStyle-HorizontalAlign="Left" />
                    </Columns>
                </asp:GridView>
            </asp:TableCell>
            <asp:TableCell VerticalAlign="Top" >
                <asp:Table ID="tblEditarPeriodo" runat="server" CellSpacing="0" BorderStyle="Inset" BorderWidth="5px" BorderColor="LightGray" BackColor="#ddefff" >
                    <asp:TableRow>
                        <asp:TableCell VerticalAlign="Top" >
                            <table >
                                <tr>
                                    <td style="vertical-align: top;">Código:</td>
                                    <td style="vertical-align: top;"><asp:TextBox ID="txtCodigoDePeriodo" runat="server" Width="325px" ></asp:TextBox></td>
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
                                <tr>
                                    <td style="vertical-align: top;">Desde:</td>
                                    <td style="vertical-align: top; width: 150px;">
                                        <asp:TextBox ID="txtDesde" runat="server" Width="50px" ></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="mskDesde" runat="server" Mask="LLL-99" MessageValidatorTip="true" TargetControlID="txtDesde" ></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="calDesde" runat="server" Animated="true" Format="MMM-yy" TargetControlID="txtDesde" ></ajax:CalendarExtender>
                                    </td>
                                    <td style="vertical-align: top;">Hasta:</td>
                                    <td style="vertical-align: top;">
                                        <asp:TextBox ID="txtHasta" runat="server" Width="50px" ></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="mskHasta" runat="server" Mask="LLL-99" MessageValidatorTip="true" TargetControlID="txtHasta" ></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="calHasta" runat="server" Animated="true" Format="MMM-yy" TargetControlID="txtHasta" ></ajax:CalendarExtender>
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
    <ajax:RoundedCornersExtender ID="rndTblPeriodos" runat="server" Radius="5" TargetControlID="tblPeriodos" ></ajax:RoundedCornersExtender>
</asp:Content>

