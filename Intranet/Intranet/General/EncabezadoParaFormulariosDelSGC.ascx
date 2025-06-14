<%@ Control Language="C#" AutoEventWireup="true" CodeFile="EncabezadoParaFormulariosDelSGC.ascx.cs" Inherits="General_EncabezadoParaFormulariosDelSGC" %>
<table id="tblEncabezado" runat="server" style="margin: 0px; border-spacing:0px; padding: 0px; border-collapse: collapse;" >
    <tr>
        <td style="border-width: 1px; border-style: solid; width: 230px;" rowspan="4" >
            <asp:Image ID="imgLogoRif" runat="server" ImageUrl="~/Images/ZuplaLogoRifFondoTrasnparente.png" />
        </td>
        <td id="tcTituloDelFormulario" runat="server" style="text-align:center; border-width: 1px; border-style: solid;" rowspan="4" >
            <asp:Label ID="lblTituloDelFormulario" runat="server" Font-Bold="true" Text="[Título del formulario]" ></asp:Label>
        </td>
        <td style="border-width: 1px; border-style: solid; width: 240px;" >
            Código:&nbsp;
            <asp:Label ID="lblCodigoDelFormulario" runat="server" Font-Bold="true" Text="[Código]" ></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="border-width: 1px; border-style: solid;" >
            Fecha:&nbsp;
            <asp:Label ID="lblFecha" runat="server" Font-Bold="true" Text="[Fecha]" ></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="border-width: 1px; border-style: solid;" >
            Revisión:&nbsp;
            <asp:Label ID="lblRevision" runat="server" Font-Bold="true" Text="[Revisión]" ></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="border-width: 1px; border-style: solid;" >
            Pág.&nbsp;
            <asp:Label ID="lblPaginaActual" runat="server" Font-Bold="true" Text="[Pag. actual]" ></asp:Label>
            &nbsp;de&nbsp;
            <asp:Label ID="lblTotalDePaginas" runat="server" Font-Bold="true" Text="[Total de pag.]" ></asp:Label>
        </td>
    </tr>
</table>

