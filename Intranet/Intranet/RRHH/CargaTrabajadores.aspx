<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="CargaTrabajadores.aspx.cs" Inherits="RRHH_CargaTrabajadores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Label ID="lblTrabajadores" runat="server" Font-Size="12px" Text="Cargar trabajadores:" ></asp:Label><br />
    <asp:FileUpload ID="fupTrabajadores" runat="server" Font-Size="12px" />
    <asp:Button ID="btnCargarTrabajadores" runat="server" Font-Size="12px" Text="Cargar" OnClick="btnCargarTrabajadores_Click" BackColor="#8db4e3" />
    <br />
    <br />
    <asp:Label ID="lblError" runat="server" Font-Size="12px" Text="Error(es):" ></asp:Label>
    <br />
    <asp:TextBox ID="txtError" runat="server" Text="" TextMode="MultiLine" Font-Size="12px" ForeColor="Red" Height="90px" Width="518px" ></asp:TextBox>
</asp:Content>

