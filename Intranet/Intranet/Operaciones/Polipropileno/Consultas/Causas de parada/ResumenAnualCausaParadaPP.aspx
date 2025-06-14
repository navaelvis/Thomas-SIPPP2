<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ResumenAnualCausaParadaPP.aspx.cs" Inherits="Operaciones_Polipropileno_Consultas_Causas_de_parada_ResumenAnualCausaParadaPP" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" AutoPostBack="true" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:Table ID="tblResumenCausas" runat="server" CellSpacing="0" BorderWidth="0px" Font-Size="12px" HorizontalAlign="Center" >
        <asp:TableRow BackColor="#c5be97" BorderWidth="1px" >
            <asp:TableCell Text="Grupo" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
            <asp:TableCell Text="Causa de parada" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
            <asp:TableCell Text="Cajas afectadas" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
            <asp:TableCell Text="%" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <ajax:TabContainer ID="tabsMaquinas" runat="server" >
    </ajax:TabContainer>
    <asp:Panel ID="pnlParadas" runat="server" Font-Size="12px" BackColor="White" HorizontalAlign="Center" >
<%--        <br />
        <asp:Label ID="lblMaquina" runat="server" Font-Size="12px" ></asp:Label>
        <br />
        <br />
        <asp:Table ID="tblParadas" runat="server" CellSpacing="0" Font-Size="12px" ></asp:Table>
        <br />--%>
    </asp:Panel>
    <asp:Button ID="btnParadas" Text="" runat="server" BackColor="White" BorderStyle="None" />
    <ajax:ModalPopupExtender ID="modParadas" runat="server" CancelControlID="pnlParadas" PopupControlID="pnlParadas" TargetControlID="btnParadas" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
</asp:Content>

