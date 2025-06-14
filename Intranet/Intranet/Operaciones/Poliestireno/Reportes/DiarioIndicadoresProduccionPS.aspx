<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="DiarioIndicadoresProduccionPS.aspx.cs" Inherits="Operaciones_Poliestireno_Reportes_DiarioIndicadoresProduccionPS" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit"%>
<%@ Register TagPrefix="sgc" TagName="Formulario" Src="~/General/EncabezadoParaFormulariosDelSGC.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server" >
    <style type="text/css">
        .ModalPopupBG {
            background-color: #666699;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }
    </style>

    <ajax:ModalPopupExtender ID="modPopExtender" runat="server" BackgroundCssClass="ModalPopupBG" TargetControlID="txtException" PopupControlID="modException" OkControlID="OKButton" />
    <asp:Panel ID="modException" runat="server" Width="500px" HorizontalAlign="Center" Font-Size="12px" BackColor="White" BorderStyle="Double" >
        <br />
        <asp:Label ID="txtException" runat="server" ></asp:Label><br /><br />
        <asp:Button ID="OKButton" runat="server" Text="Cerrar" Font-Size="12px" />
        <br />
        <br />
    </asp:Panel>
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" Font-Size="11px" AutoPostBack="true" >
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
    <div style="overflow: scroll; width: 1000px;">
        <sgc:Formulario ID="FORPS004" runat="server"
            TituloDelFormulario="FORMULARIO REPORTE DIARIO DE<br />INDICADORES DE PRODUCCIÓN PLANTA POLIESTIRENO"
            CodigoDelFormulario="POR ASIGNAR"
            
            AnchoDelTitulo="1760" />
        <%--Fecha="04/13"
            Revision="1"
            PaginaActual="1"
            TotalDePaginas="1"--%>
        <asp:Table ID="tblProduccionDiaria" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" >
        </asp:Table>
    </div>
    <br />
</asp:Content>