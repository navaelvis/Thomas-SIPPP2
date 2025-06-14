<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Cobranza.aspx.cs" Inherits="Ventas_Cobranza_Cobranza" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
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
<%--    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White"  ><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" Font-Size="11px" AutoPostBack="true" OnSelectedIndexChanged="drpMes_SelectedIndexChanged" >
                    <asp:ListItem Value="1" >Enero</asp:ListItem>
                    <asp:ListItem Value="2" >Febrero</asp:ListItem>
                    <asp:ListItem Value="3" >Marzo</asp:ListItem>
                    <asp:ListItem Value="4" >Abril</asp:ListItem>
                    <asp:ListItem Value="5" >Mayo</asp:ListItem>
                    <asp:ListItem Value="6" >Junio</asp:ListItem>
                    <asp:ListItem Value="7" >Julio</asp:ListItem>
                    <asp:ListItem Value="8" >Agosto</asp:ListItem>
                    <asp:ListItem Value="9" >Septiembre</asp:ListItem>
                    <asp:ListItem Value="10" >Octubre</asp:ListItem>
                    <asp:ListItem Value="11" >Noviembre</asp:ListItem>
                    <asp:ListItem Value="12" >Diciembre</asp:ListItem>
                </asp:DropDownList>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>--%>
    <asp:Table ID="tblFechas" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="60px"><asp:Label ID="lblFechaDesde" runat="server" Text="Desde:" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" >
                <asp:TextBox ID="txtFechaDesde" runat="server" Font-Size="12px" Width="70px" BorderStyle="None" ></asp:TextBox>
                <ajax:MaskedEditExtender ID="mskFechaDesde" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaDesde" ></ajax:MaskedEditExtender>
                <ajax:CalendarExtender ID="calFechaDesde" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaDesde" ></ajax:CalendarExtender>
            </asp:TableCell>
            <%--<asp:TableCell Width="200px" ></asp:TableCell>--%>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="60px"><asp:Label ID="lblFechaHasta" runat="server" Text="Hasta:" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" >
                <asp:TextBox ID="txtFechaHasta" runat="server" Font-Size="12px" Width="70px" BorderStyle="None" ></asp:TextBox>
                <ajax:MaskedEditExtender ID="mskFechaHasta" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaHasta" ></ajax:MaskedEditExtender>
                <ajax:CalendarExtender ID="calFechaHasta" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaHasta" ></ajax:CalendarExtender>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <br />
    <asp:Button ID="btnGenerarReporte" runat="server" Text="Generar reporte" Font-Size="12px" OnClick="btnGenerarReporte_Click" />
    <hr />
    <asp:UpdatePanel ID="updCobranza" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblResumenCobranza" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" >
                <asp:TableRow BackColor="#00b0f0" >
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ColumnSpan="7" >Resumen de cobranza</asp:TableCell>
                </asp:TableRow>
                <asp:TableRow BackColor="#00b0f0" >
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >Ruta</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >Cuota</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >Cobrado</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >% cumplimiento</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >Días calle</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >Días calle<br />sin cadenas</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >Días calle<br />solo cadenas</asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <br />
            <ajax:TabContainer ID="tabRutas" runat="server" ></ajax:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

