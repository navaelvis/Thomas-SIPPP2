<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Medicion.aspx.cs" Inherits="SGC_Indicadores_Medicion" %>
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
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#00b0f0" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" AutoPostBack="true" OnTextChanged="txtAno_TextChanged" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#00b0f0" ><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell runat="server" BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" Font-Size="11px" AutoPostBack="true" OnSelectedIndexChanged="drpMes_SelectedIndexChanged" >
                    <asp:ListItem>Enero</asp:ListItem>
                    <asp:ListItem>Febrero</asp:ListItem>
                    <asp:ListItem>Marzo</asp:ListItem>
                    <asp:ListItem>Abril</asp:ListItem>
                    <asp:ListItem>Mayo</asp:ListItem>
                    <asp:ListItem>Junio</asp:ListItem>
                    <asp:ListItem>Julio</asp:ListItem>
                    <asp:ListItem>Agosto</asp:ListItem>
                    <asp:ListItem>Septiembre</asp:ListItem>
                    <asp:ListItem>Octubre</asp:ListItem>
                    <asp:ListItem>Noviembre</asp:ListItem>
                    <asp:ListItem>Diciembre</asp:ListItem>
                </asp:DropDownList>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:UpdatePanel ID="updMedicion" runat="server" >
        <ContentTemplate>
            <asp:Panel ID="pnlMedicion" runat="server" HorizontalAlign="Center" Font-Size="12px" >
                <table style="margin: auto; background-color: aliceblue;">
                    <tr>
                        <td colspan="4">
                            <table>
                                <tr>
                                    <td style="text-align: left;" >Proceso:</td>
                                    <td style="text-align: left;" >Indicador:</td>
                                </tr>
                                <tr>
                                    <td style="text-align: left;" >
                                        <asp:DropDownList ID="drpProcesos" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpProcesos_SelectedIndexChanged" Width="450px" ></asp:DropDownList>
                                    </td>
                                    <td style="text-align: left;" >
                                        <asp:DropDownList ID="drpIndicadores" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpIndicadores_SelectedIndexChanged" Width="450px" ></asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table>
                                <tr>
                                    <td style="text-align: left;" >Meta:</td>
                                    <td style="text-align: left;" >Resultado de la medición:</td>
                                    <td style="text-align: left;" >Planificado:</td>
                                    <td style="text-align: left;" >Ejecutado:</td>
                                </tr>
                                <tr>
                                    <td style="text-align: left;" >
                                        <asp:TextBox ID="txtMeta" runat="server" ReadOnly="true" BackColor="LightGray" Font-Bold="true" style="text-align: center;" Width="218px" ></asp:TextBox>
                                    </td>
                                    <td style="text-align: left;" >
                                        <asp:TextBox ID="txtResultadoDeMedicion" runat="server" Font-Bold="true" style="text-align: center;" Width="218px" ></asp:TextBox>
                                    </td>
                                    <td style="text-align: left;" >
                                        <asp:TextBox ID="txtPlanificado" runat="server" Font-Bold="true" style="text-align: center;" Width="218px" ></asp:TextBox>
                                    </td>
                                    <td style="text-align: left;" >
                                        <asp:TextBox ID="txtEjecutado" runat="server" Font-Bold="true" style="text-align: center;" Width="218px" ></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: left;" colspan="2" >
                            Análisis de datos:
                        </td>
                        <td style="text-align: left;" colspan="2" >
                            Observaciones:
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: left;" colspan="2" >
                            <asp:TextBox ID="txtAnalisisDeDatos" runat="server" TextMode="MultiLine" Width="450px" Height="200px" ></asp:TextBox>
                        </td>
                        <td style="text-align: left;" colspan="2" >
                            <asp:TextBox ID="txtObservaciones" runat="server" TextMode="MultiLine" Width="450px" Height="200px" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;" colspan="4" >
                            Accion para su seguimiento:
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;" colspan="4" >
                            <asp:TextBox ID="txtAccionParaSeguimiento" runat="server" style="text-align: center;" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;" colspan="4" >
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;" colspan="4" >
                            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>