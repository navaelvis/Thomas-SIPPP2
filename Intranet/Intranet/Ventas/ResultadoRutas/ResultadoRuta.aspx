<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ResultadoRuta.aspx.cs" Inherits="Ventas_ResultadoRutas_ResultadoRuta" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <ajax:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" ></ajax:ToolkitScriptManager>
    <asp:Table ID="tblParameters" runat="server" Font-Names="Consolas" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow ID="TableRow1" runat="server">
            <asp:TableCell ID="TableCell1" runat="server" BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell ID="TableCell9" runat="server" BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
            <asp:TableCell ID="TableCell2" runat="server" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow ID="TableRow2" runat="server">
            <asp:TableCell ID="TableCell3" runat="server" BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell ID="TableCell4" runat="server" BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" EnableViewState="true" Font-Size="11px" AutoPostBack="true" >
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
            <asp:TableCell ></asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <br />
    <asp:DropDownList ID="drpRutas" runat="server" EnableViewState="true" Font-Size="11px" AutoPostBack="true" ></asp:DropDownList>
    <br />
    <ajax:TabContainer ID="tabsRuta" runat="server" Font-Size="11px" >
        <ajax:TabPanel ID="tabPorProducto" HeaderText="Por producto" runat="server" >
            <ContentTemplate>
                <asp:Table ID="tblRuta" Font-Size="12px" runat="server" CellSpacing="0" >
                    <asp:TableRow ID="TableRow3" runat="server" HorizontalAlign="Center" >
                        <asp:TableCell ID="TableCell6" runat="server" ></asp:TableCell>
                        <asp:TableCell ID="TableCell7" runat="server" ></asp:TableCell>
                        <asp:TableCell ID="TableCell8" runat="server" BorderStyle="Groove" BorderWidth="1px" ColumnSpan="4" BackColor="#92d050" >Volumen</asp:TableCell>
                        <asp:TableCell ID="TableCell10" runat="server" BorderStyle="Groove" BorderWidth="1px" ColumnSpan="4" BackColor="#ffc000" >Activación</asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow ID="TableRow4" runat="server" HorizontalAlign="Center" >
                        <asp:TableCell ID="TableCell11" runat="server" ></asp:TableCell>
                        <asp:TableCell ID="TableCell12" runat="server" ></asp:TableCell>
                        <asp:TableCell ID="tcSumaCuotaVol" runat="server" BorderStyle="Groove" BorderWidth="1px" BackColor="#92d050" >.</asp:TableCell>
                        <asp:TableCell ID="tcSumaResultadoVol" runat="server" BorderStyle="Groove" BorderWidth="1px" BackColor="#92d050" >.</asp:TableCell>
                        <asp:TableCell ID="tcSumaFaltanteVol" runat="server" BorderStyle="Groove" BorderWidth="1px" BackColor="#92d050" >.</asp:TableCell>
                        <asp:TableCell ID="tcCumplimientoVol" runat="server" BorderStyle="Groove" BorderWidth="1px" BackColor="#92d050" >.</asp:TableCell>
                        <asp:TableCell ID="tcSumaCuotaAct" runat="server" BorderStyle="Groove" BorderWidth="1px" BackColor="#ffc000" >.</asp:TableCell>
                        <asp:TableCell ID="tcSumaResultadoAct" runat="server" BorderStyle="Groove" BorderWidth="1px" BackColor="#ffc000" >.</asp:TableCell>
                        <asp:TableCell ID="tcSumaFaltanteAct" runat="server" BorderStyle="Groove" BorderWidth="1px" BackColor="#ffc000" >.</asp:TableCell>
                        <asp:TableCell ID="tcCumplimientoAct" runat="server" BorderStyle="Groove" BorderWidth="1px" BackColor="#ffc000" >.</asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow ID="TableRow5" runat="server" HorizontalAlign="Center" BackColor="#8db4e3" >
                        <asp:TableCell ID="TableCell13" runat="server" BorderStyle="Groove" BorderWidth="1px" Width="75px" >Código</asp:TableCell>
                        <asp:TableCell ID="TableCell14" runat="server" BorderStyle="Groove" BorderWidth="1px" >Producto</asp:TableCell>
                        <asp:TableCell ID="TableCell15" runat="server" BorderStyle="Groove" BorderWidth="1px" >Cuota</asp:TableCell>
                        <asp:TableCell ID="TableCell16" runat="server" BorderStyle="Groove" BorderWidth="1px" >Resultado</asp:TableCell>
                        <asp:TableCell ID="TableCell17" runat="server" BorderStyle="Groove" BorderWidth="1px" >Faltante</asp:TableCell>
                        <asp:TableCell ID="TableCell18" runat="server" BorderStyle="Groove" BorderWidth="1px" >% cumplimiento</asp:TableCell>
                        <asp:TableCell ID="TableCell19" runat="server" BorderStyle="Groove" BorderWidth="1px" >Cuota</asp:TableCell>
                        <asp:TableCell ID="TableCell20" runat="server" BorderStyle="Groove" BorderWidth="1px" >Resultado</asp:TableCell>
                        <asp:TableCell ID="TableCell21" runat="server" BorderStyle="Groove" BorderWidth="1px" >Faltante</asp:TableCell>
                        <asp:TableCell ID="TableCell22" runat="server" BorderStyle="Groove" BorderWidth="1px" >% cumplimiento</asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </ContentTemplate>
        </ajax:TabPanel>
        <%--<ajax:TabPanel ID="tabPorCategoria" HeaderText="Por categoria" runat="server" >
            <ContentTemplate>
                <asp:Table ID="tblButtons" runat="server" >
                    <asp:TableRow >
                        <asp:TableCell  >
                            <asp:UpdatePanel ID="updButton" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnResumen" runat="server" Text="Generar resumen" OnClick="btnResumen_Click" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </ContentTemplate>
        </ajax:TabPanel>--%>
    </ajax:TabContainer>
</asp:Content>

