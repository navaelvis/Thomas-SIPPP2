<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="DiarioIndicadoresProduccionPP.aspx.cs" Inherits="Operaciones_Poliestireno_Reportes_DiarioIndicadoresProduccionPP" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit"%>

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
        <asp:Table ID="tblProduccionDiaria" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" >
        </asp:Table>
    </div>
    <br />
    <asp:Table ID="tblProduccionDelDia" runat="server" CellSpacing="0" HorizontalAlign="Center" Font-Size="12px" >
        <asp:TableRow BackColor="#00b0f0">
            <asp:TableCell ColumnSpan="4" BorderWidth="1px" HorizontalAlign="Center">
                <asp:TextBox ID="txtFecha" runat="server" BorderStyle="None" Font-Size="14px" Font-Bold="true" Width="100px" BackColor="Transparent" style="text-align:center;" OnTextChanged="txtFecha_TextChanged" AutoPostBack="true" ></asp:TextBox>
                <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                <ajax:CalendarExtender ID="calFecha" runat="server" PopupPosition="BottomLeft" TargetControlID="txtFecha" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow BackColor="#b8cce4">
            <asp:TableCell BorderWidth="1px">Producto</asp:TableCell>
            <asp:TableCell BorderWidth="1px" >Producción</asp:TableCell>
            <asp:TableCell BorderWidth="1px" >Estimada</asp:TableCell>
            <asp:TableCell BorderWidth="1px" >Eficacia</asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <br />
</asp:Content>