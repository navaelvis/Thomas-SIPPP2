<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProduccionMensualPorProductoPS.aspx.cs" Inherits="Operaciones_Poliestireno_Consultas_ProduccionMensualPorProductoPS" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            width: 11px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" Font-Size="11px" OnSelectedIndexChanged="drpMes_SelectedIndexChanged" AutoPostBack="true" >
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
    <br />
    <asp:Table ID="rblFecha" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px" ><asp:Label ID="lblFecha" runat="server" Font-Size="11px" Text="Fecha: " Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" OnTextChanged="txtFecha_TextChanged" AutoPostBack="true" BorderStyle="None" Width="125px" ></asp:TextBox>
                <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:UpdatePanel ID="updResumen" runat="server" >
        <ContentTemplate>
            <div style="overflow:scroll; width:1004px; font-size:13px;">
                <table style="border-spacing: 0px;">
                    <tr >
                        <td style="vertical-align:top; padding:0px;">
                            <asp:Table ID="tblProductos" runat="server" CellSpacing="0" BorderWidth="0px" >
                                <asp:TableHeaderRow  runat="server" BackColor="#00b0f0" BorderWidth="1px" Height="49px" >
                                    <asp:TableHeaderCell runat="server" Text="Producto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableHeaderCell>
                                    <asp:TableHeaderCell runat="server" Text="Referencia" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableHeaderCell>
                                    <asp:TableHeaderCell Text="Cajas programadas" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableHeaderCell>
                                    <asp:TableHeaderCell Text="Cajas fabricadas" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableHeaderCell>
                                    <asp:TableHeaderCell Text="Diferencia" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableHeaderCell>
                                    <asp:TableHeaderCell Text="Eficacia producto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableHeaderCell>
                                    <asp:TableHeaderCell Text="Total kg real" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableHeaderCell>
                                    <asp:TableHeaderCell Text="Total kg referencia" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableHeaderCell>
                                    <asp:TableHeaderCell Text="Diferencia kg" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableHeaderCell>
                                    <asp:TableHeaderCell Text="Peso ref. nominal caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableHeaderCell>
                                    <asp:TableHeaderCell Text="Rango ref. caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableHeaderCell>
                                    <asp:TableHeaderCell Text="Peso real promedio caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableHeaderCell>
                                </asp:TableHeaderRow>
                                <%--<asp:TableRow runat="server" >
                                    <asp:TableCell runat="server" Height="14px" ></asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow runat="server" BackColor="#00b0f0" BorderWidth="1px" Height="49px" >
                                    <asp:TableCell runat="server" Text="Producto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell runat="server" Text="Referencia" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Cajas programadas" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Cajas fabricadas" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Diferencia" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Eficacia producto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Total kg real" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Total kg referencia" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Diferencia kg" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Peso ref. nominal caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Rango ref. caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Peso real promedio caja" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                </asp:TableRow>--%>
                            </asp:Table>
                        </td>
                    </tr>
                    <tr>
                        <td style="vertical-align:top; padding:0px;">
                            <br />
                            <asp:Table ID="tblMateriaPrima" runat="server" CellSpacing="0" BorderWidth="0px" >
                                <asp:TableHeaderRow BackColor="#00b0f0" BorderWidth="1px" >
                                    <asp:TableCell ColumnSpan="12" HorizontalAlign="Center" >RESUMEN MENSUAL</asp:TableCell>
                                </asp:TableHeaderRow>
                                <asp:TableRow BackColor="#00b0f0" BorderWidth="1px" Height="49px" >
                                    <asp:TableCell Text="Materia prima" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Producción programadas" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Producción fabricadas" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Diferencia" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Eficacia producto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="kg entregados<br />/ mes" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Peso promedio<br />real<br />caja / bulto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="kg referencia<br />/ mes" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Peso promedio<br />referencia<br />caja / bulto" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Diferencia kg" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                    <asp:TableCell Text="Diferencia %" HorizontalAlign="Center" BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                        </td>
                    </tr>
                </table>
            </div>
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
    <table style="border-spacing: 0px;">
        <tr>
            <td>.</td>
        </tr>
    </table>
</asp:Content>

