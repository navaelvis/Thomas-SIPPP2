<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="SugerenciasDeFormacion.aspx.cs" Inherits="RRHH_Reportes_SugerenciasDeFormacion" %>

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
    <table style="margin: auto; font-size: 12px; border-spacing: 0px; border-color: black; border-width: 1px; border-style: groove;">
        <tr style="background-color: #f0f0f0;">
            <td>Gerencia o departamento: <asp:DropDownList ID="drpDepartamento" runat="server" ></asp:DropDownList>&nbsp;&nbsp;</td>
            <%--<td>Periodo: <asp:DropDownList ID="drpPeriodo" runat="server" OnSelectedIndexChanged="drpPeriodo_SelectedIndexChanged" AutoPostBack="true" BackColor="Orange" ></asp:DropDownList></td>--%>
            <td>Periodo: <asp:DropDownList ID="drpPeriodo" runat="server" ></asp:DropDownList></td>
            <td></td>
        </tr>
        <tr style="background-color: #f0f0f0;">
            <td>Cargo: <asp:DropDownList ID="drpCargo" runat="server" ></asp:DropDownList>&nbsp;&nbsp;</td><td>Evaluador: <asp:DropDownList ID="drpEvaluador" runat="server" ></asp:DropDownList>&nbsp;&nbsp;</td>
            <td><asp:Button ID="btnGenerarReporte" runat="server" Text="Generar reporte" OnClick="btnGenerarReporte_Click" /></td>
        </tr>
        <tr >
            <td colspan="3">
                <div id="divResultado" >
                    <asp:Table ID="tblResultado" runat="server" HorizontalAlign="Center" Visible="false" >
                        <asp:TableRow>
                            <asp:TableCell>
                                <table>
                                    <tr>
                                        <td>
                                            <img alt="" src="../../Images/ZuplaLogoRifFondoTrasnparente.png" />
                                        </td>
                                        <td>
                                            <b>Sugerencias de Formación</b> <asp:Label ID="lblDesde" runat="server" Width="70px" Font-Bold="true" style="text-align:center;" ></asp:Label> <b>-</b> <asp:Label ID="lblHasta" runat="server" Font-Bold="true" style="text-align: center;" ></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow>
                            <asp:TableCell>
                                <asp:GridView ID="grvResultado" runat="server" AutoGenerateColumns="false" HeaderStyle-BackColor="#4f81bd" HorizontalAlign="Center" Width="1010px" Font-Size="9px"
                                    AllowSorting="true"
                                    OnSorting="grvResultado_Sorting">
                                    <HeaderStyle Font-Size="12px" />
                                    <Columns>
                                        <asp:BoundField HeaderText="Evaluador" DataField="evaluador" ItemStyle-Wrap="false" />
                                        <asp:BoundField HeaderText="Evaluado" DataField="evaluado" ItemStyle-Wrap="false" />
                                        <asp:BoundField HeaderText="Cargo" DataField="cargo" ItemStyle-Wrap="false" />
                                        <asp:BoundField HeaderText="Formacion" DataField="formacion" SortExpression="formacion" HeaderStyle-ForeColor="Black" />
                                        <asp:BoundField HeaderText="Mejoramiento" DataField="mejoramiento" SortExpression="mejoramiento" HeaderStyle-ForeColor="Black" />
                                        <asp:BoundField HeaderText="Desarrollo" DataField="desarrollo" SortExpression="desarrollo" HeaderStyle-ForeColor="Black" />
                                    </Columns>
                                </asp:GridView>
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

