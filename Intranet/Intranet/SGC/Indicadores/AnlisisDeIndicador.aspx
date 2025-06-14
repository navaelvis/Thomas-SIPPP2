<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="AnlisisDeIndicador.aspx.cs" Inherits="SGC_Indicadores_AnlisisDeIndicador" %>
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
    <asp:Panel ID="pnlEncabezado" runat="server" HorizontalAlign="Center" >
        <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" style="font-size: 15px;" >
        <asp:TableRow>
            <asp:TableCell Width="300px" ></asp:TableCell>
            <asp:TableCell >Año:</asp:TableCell>
            <asp:TableCell >Proceso:</asp:TableCell>
            <asp:TableCell >Indicador:</asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell ></asp:TableCell>
            <asp:TableCell >
                <asp:TextBox ID="txtAno" runat="server" Text="" Width="127" Font-Size="15px" AutoPostBack="true" OnTextChanged="txtAno_TextChanged" ></asp:TextBox>
            </asp:TableCell>
            <asp:TableCell >
                <asp:DropDownList ID="drpProcesos" runat="server" Font-Size="15px" AutoPostBack="true" OnSelectedIndexChanged="drpProcesos_SelectedIndexChanged" ></asp:DropDownList>
            </asp:TableCell>
            <asp:TableCell >
                <asp:DropDownList ID="drpIndicadores" runat="server" Font-Size="15px" AutoPostBack="true" OnSelectedIndexChanged="drpIndicadores_SelectedIndexChanged" ></asp:DropDownList>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    </asp:Panel>
    <hr />
    <asp:UpdatePanel ID="updAnalisis" runat="server" >
        <ContentTemplate>
            <asp:Panel ID="pnlAnalisisDeIndicador" runat="server" HorizontalAlign="Center" >
                <asp:Chart ID="graAnalisisDeIndicador" runat="server" Width="1000px" OnClick="graAnalisisDeIndicador_Click" >
                    <Legends>
                        <asp:Legend Docking="Bottom" Alignment="Center" Name="Leyenda" Title="" ></asp:Legend>
                    </Legends>
                    <Series >
                        <asp:Series Name="Meta" ChartType="Line" MarkerSize="10" MarkerStyle="Diamond" BorderWidth="2" ></asp:Series>
                        <asp:Series Name="Resultado" ChartType="Line" MarkerSize="10" MarkerStyle="Diamond" BorderWidth="2" IsValueShownAsLabel="true" ></asp:Series>
                        <asp:Series Name="Limite superior" ChartType="Line" MarkerSize="10" MarkerStyle="Diamond" BorderWidth="2" IsVisibleInLegend="false" ></asp:Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="charAnalisisDeIndicador">
                            <AxisX Title="" Interval="1" >
                                <MajorGrid Enabled="false" />
                            </AxisX>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </asp:Panel>
            <asp:Button ID="btn" runat="server" BackColor="White" BorderStyle="None" Enabled="false" />
            <ajax:ModalPopupExtender ID="modDetalleDeIndicador" runat="server"
                TargetControlID="btn"
                PopupControlID="pnlDetalle"
                CancelControlID="lnkVolver"
                BackgroundCssClass="modalEmpacadores"
                ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlDetalle" runat="server" HorizontalAlign="Center" Font-Size="12px" BackColor="White" >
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
        <Triggers>
            <asp:PostBackTrigger ControlID="drpIndicadores" />
            <asp:PostBackTrigger ControlID="txtAno" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>