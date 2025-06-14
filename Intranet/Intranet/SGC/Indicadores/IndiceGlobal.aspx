<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="IndiceGlobal.aspx.cs" Inherits="SGC_Indicadores_IndiceGlobal" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<%@ Register TagPrefix="usr" TagName="DetalleDeMedicion" Src="~/SGC/Indicadores/DetalleDeMedicion.ascx" %>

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
    <table>
        <tr>
            <td>
                <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
                    <asp:TableRow>
                        <asp:TableCell BorderWidth="1px" BackColor="#00b0f0" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" AutoPostBack="true" OnTextChanged="txtAno_TextChanged" ></asp:TextBox></asp:TableCell>
                        <asp:TableCell ></asp:TableCell>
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
            </td>
            <td>
                &nbsp;<asp:CheckBox ID="chkSoloIndiceGlobal" runat="server" Text="Mostrar solo Indice Global" TextAlign="Right" Font-Size="12px" AutoPostBack="true" />
            </td>
        </tr>
    </table>
    <hr />
    <asp:UpdatePanel ID="updResumen" runat="server" >
        <ContentTemplate>
            <asp:Panel ID="pnlGraficaDeIndiceGlobal" runat="server" HorizontalAlign="Center" >
                <asp:Chart ID="graIndiceGlobal" runat="server" Width="1000px" BackColor="LightGray" style="text-align: center;" >
                <Legends>
                    <asp:Legend Docking="Bottom" Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                </Legends>
                <Series >
                    <asp:Series Name="AñoActual" ChartType="Line" MarkerSize="10" MarkerStyle="Diamond" BorderWidth="2" IsValueShownAsLabel="true" LabelFormat="{0:p2}" ></asp:Series>
                    <asp:Series Name="AñoAntetior" ChartType="Line" MarkerSize="10" MarkerStyle="Diamond" BorderWidth="2"  ></asp:Series>
                </Series>
                <ChartAreas>
                    <asp:ChartArea Name="charIndiceGlobal" BackColor="AliceBlue" >
                        <AxisY>
                            <LabelStyle Format="{0:p0}" />
                        </AxisY>
                        <AxisX Title="" Interval="1" >
                            <MajorGrid Enabled="false" />
                        </AxisX>
                    </asp:ChartArea>
                </ChartAreas>
            </asp:Chart>
            </asp:Panel>
            <br />
            <asp:Table ID="tblResumenDeIndicadores" runat="server" HorizontalAlign="Center" Font-Size="12px" Font-Names="Segoe UI" 
                CellSpacing="0" CellPadding="0">
                <asp:TableRow style="background-color: #3a81ba; text-decoration-color: white;" >
                    <%--<asp:TableCell ForeColor="White" HorizontalAlign="Center" BorderColor="Gray" BorderStyle="Groove" BorderWidth="2px" Width="100px" ><b>PROCESO</b></asp:TableCell>
                    <asp:TableCell ForeColor="White" HorizontalAlign="Center" BorderColor="Gray" BorderStyle="Groove" BorderWidth="2px" Width="300px" ><b>OBJETIVO ESPECIFICO</b></asp:TableCell>
                    <asp:TableCell ForeColor="White" HorizontalAlign="Center" BorderColor="Gray" BorderStyle="Groove" BorderWidth="2px" Width="100px" ><b>META</b></asp:TableCell>
                    <asp:TableCell ForeColor="White" HorizontalAlign="Center" BorderColor="Gray" BorderStyle="Groove" BorderWidth="2px" Width="100px" ><b>RESULTADO<br /><asp:Label ID="lblPeriodo" runat="server" ></asp:Label></b></asp:TableCell>
                    <asp:TableCell ForeColor="White" HorizontalAlign="Center" BorderColor="Gray" BorderStyle="Groove" BorderWidth="2px" Width="100px" ><b>PESO<br />PONDERADO</b></asp:TableCell>
                    <asp:TableCell ForeColor="White" HorizontalAlign="Center" BorderColor="Gray" BorderStyle="Groove" BorderWidth="2px" Width="100px" ><b>INDICE<br />GLOBAL</b></asp:TableCell>--%>
                    <asp:TableCell ForeColor="White" HorizontalAlign="Center" BorderColor="Gray" BorderStyle="Groove" BorderWidth="2px"  ><b>PROCESO</b></asp:TableCell>
                    <asp:TableCell ForeColor="White" HorizontalAlign="Center" BorderColor="Gray" BorderStyle="Groove" BorderWidth="2px"  ><b>OBJETIVO ESPECIFICO</b></asp:TableCell>
                    <asp:TableCell ForeColor="White" HorizontalAlign="Center" BorderColor="Gray" BorderStyle="Groove" BorderWidth="2px"  Width="85px" ><b>META</b></asp:TableCell>
                    <asp:TableCell ForeColor="White" HorizontalAlign="Center" BorderColor="Gray" BorderStyle="Groove" BorderWidth="2px"  Width="85px" ><b>RESULTADO<br /><asp:Label ID="lblPeriodo" runat="server" ></asp:Label></b></asp:TableCell>
                    <asp:TableCell ForeColor="White" HorizontalAlign="Center" BorderColor="Gray" BorderStyle="Groove" BorderWidth="2px"  Width="85px" ><b>PESO<br />PONDERADO</b></asp:TableCell>
                    <asp:TableCell ForeColor="White" HorizontalAlign="Center" BorderColor="Gray" BorderStyle="Groove" BorderWidth="2px"  Width="85px" ><b>INDICE<br />GLOBAL</b></asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <asp:Button ID="btn" runat="server" BackColor="White" BorderStyle="None" Enabled="false" />
            <ajax:ModalPopupExtender ID="modDetalleDeIndicador" runat="server"
                TargetControlID="btn"
                PopupControlID="pnlDetalle"
                CancelControlID="lnkVolver"
                BackgroundCssClass="modalEmpacadores"
                ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlDetalle" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="AliceBlue" >
                <table>
                    <tr>
                        <td></td>
                        <td><asp:LinkButton ID="lnkVolver" runat="server" Text="X" ForeColor="Red" Font-Underline="false" /></td>
                    </tr>
                    <tr>
                        <td>
                            <usr:DetalleDeMedicion ID="detalleDeMedicion" runat="server" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>