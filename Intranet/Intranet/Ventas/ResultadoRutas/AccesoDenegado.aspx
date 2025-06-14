<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="AccesoDenegado.aspx.cs" Inherits="AccesoDenegado" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="text-align:center;">
        <br />
        <asp:Label ID="lblAccesoDenegado" runat="server" Text="Ud. no tiene los permisos necesarios para acceder a este recurso.<br />Consulte a su jefe inmediato o al administrador de sistemas." Font-Size="13px" ></asp:Label><br />
        <br />
        <asp:LinkButton ID="lnkHome" runat="server" PostBackUrl="~/Home.aspx" Text="Ir al inicio." Font-Size="13px" ></asp:LinkButton>
    </div>
</asp:Content>