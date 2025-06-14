<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ResultadosDeFormaciones.aspx.cs" Inherits="RRHH_Reportes_ResultadosDeFormaciones" %>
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
    <asp:Table runat="server" style="margin: auto; font-size: 12px; border-spacing: 0px; border-color: black; border-width: 1px; border-style: groove;" >
        <asp:TableRow>
            <asp:TableCell Width="70px" >Desde:</asp:TableCell>
            <asp:TableCell Width="150px" >
                <asp:TextBox ID="txtDesde" runat="server" Font-Bold="true" Width="110px" Font-Size="11px" ></asp:TextBox>
                <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="MMMM yyyy" TargetControlID="txtDesde" DefaultView="Months" ></ajax:CalendarExtender>
            </asp:TableCell>
            <asp:TableCell Width="70px" >Hasta:</asp:TableCell>
            <asp:TableCell>
                <asp:TextBox ID="txtHasta" runat="server" Font-Bold="true" Width="110px" Font-Size="11px" ></asp:TextBox>
                <ajax:CalendarExtender ID="calFechaHasta" runat="server" Animated="true" Format="MMMM yyyy" TargetControlID="txtHasta" DefaultView="Months" ></ajax:CalendarExtender>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell ColumnSpan="4" >
                <table>
                    <tr >
                        <td>Formacion:</td>
                        <td><asp:DropDownList ID="drpFormaciones" runat="server" Font-Size="12px" ></asp:DropDownList>&nbsp;&nbsp;</td>
                        <td>Empresa:</td>
                        <td><asp:DropDownList ID="drpEmpresas" runat="server" Font-Size="12px" ></asp:DropDownList>&nbsp;&nbsp;</td>
                        <td>Tutor:</td>
                        <td><asp:DropDownList ID="drpTutores" runat="server" Font-Size="12px" ></asp:DropDownList>&nbsp;&nbsp;</td>
                        <td><asp:Button ID="btnGenerarReporte" runat="server" Text="Generar reporte" OnClick="btnGenerarReporte_Click" /></td>
                    </tr>
                </table>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow >
            <asp:TableCell ColumnSpan="4"><hr /></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell ColumnSpan="4">
                <div id="divResultado" >
                    <asp:Table ID="tblResultado" runat="server" HorizontalAlign="Left" Visible="false" CellSpacing="0" >
                        <asp:TableRow>
                            <asp:TableCell >
                                <img alt="" src="../../Images/ZuplaLogoRifFondoTrasnparente.png" />
                            </asp:TableCell>
                            <asp:TableCell Height="100px" ColumnSpan="50">
                                <b>Formaciones</b> <asp:Label ID="lblDesde" runat="server" Width="100px" Font-Bold="true" style="text-align:center;" ></asp:Label> <b>-</b> <asp:Label ID="lblHasta" runat="server" Font-Bold="true" style="text-align: center;" ></asp:Label>
                                <br />
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow ID="trCriterios" runat="server" >
                            <asp:TableCell BorderColor="Black" Height="170px"></asp:TableCell>
                            <%--<asp:TableCell  Height="200px">
                                <div id="divCriterios" runat="server" style="position:absolute; top: 250px;  " >

                                </div>
                            </asp:TableCell>--%>
                        </asp:TableRow>
                    </asp:Table>
                </div>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>

