<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="CrearOrdenCompra.aspx.cs" Inherits="Compras_OrdenesCompra_CrearOrdenCompra" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
        /*AutoComplete flyout */
        .autocomplete_completionListElement
        {
            margin : 0px!important ;
            background-color : inherit ;
            color : windowtext ;
            border : buttonshadow ;
            border-width : 1px ;
            border-style : solid ;
            cursor : default ;
            overflow : auto ;
            height : 200px ;
            font-family : Tahoma ;
            font-size : small ;
            text-align : left ;
            list-style-type : none ;
            }
        /* AutoComplete highlighted item */
        .autocomplete_highlightedListItem
           {
            background-color : #ffff99 ;
            color : black ;
            padding : 1px ;
            }

            /* AutoComplete item */
        .autocomplete_listItem
            {
            background-color : window ;
            color : windowtext ;
            padding : 1px ;
           }
    </style>
    <script type="text/javascript" >
        function txtPrecio_Change(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }
        }

        function CambiarPuntoPorComa(pObjeto) {
            for (var i = 0; i < pObjeto.value.length; i++) {
                if (pObjeto.value.charCodeAt(i) == 46) {
                    pObjeto.value = pObjeto.value.replace('.', ',');
                }
            }
        }
    </script>
    <div style="height:15px;">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updModificarOrdenCompra" runat="server" >
        <ContentTemplate>
            <table style="font-size: 12px; margin: auto;">
                <tr>
                    <td style="text-align: center;" colspan="2">
                        <br />
                        ORDEN DE COMPRA N° <asp:Label ID="lblNumeroCompra" runat="server" ></asp:Label>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td style="font-size: 12px;" colspan="2">
                        <table>
                            <tr>
                                <td>
                                    Maracaibo, <asp:Label ID="lblDia" runat="server" ></asp:Label>
                                    de <asp:Label ID="lblMes" runat="server" ></asp:Label>
                                    de <asp:Label ID="lblAno" runat="server" ></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Nombre o razón social: <asp:DropDownList ID="drpProveedor" runat="server" OnSelectedIndexChanged="drpProveedor_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                    <br />
                                    RIF: <asp:Label ID="lblRif" runat="server" ></asp:Label>
                                    <br />
                                    Grupo de proveedor: <asp:DropDownList ID="drpGrupoProveedor" runat="server" OnSelectedIndexChanged="drpGrupoProveedor_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Dirección: <asp:Label ID="lblDir" runat="server" ></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Condiciones de pago: <asp:DropDownList ID="drpCondicionesPago" runat="server" ></asp:DropDownList>
                                    &nbsp;&nbsp;&nbsp;
                                    Solicitante: <asp:DropDownList ID="drpSolicitantes" runat="server" ></asp:DropDownList>
                                </td>
                                <td>
                                    
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center;" >
                        <asp:Table ID="tblDetalle" runat="server" CellSpacing="0" HorizontalAlign="Center" Font-Size="12px" >
                            <asp:TableRow BackColor="#8db4e3" ForeColor="White"  >
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Width="100px" >
                                    Cantidad
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" Width="500px" >
                                    D E S C R I P C I Ó N
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    Precio<br />
                                    Unitario
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    Precio Total
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad01" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo01" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion01" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario01" runat="server" BorderStyle="None" onchange="txtPrecio_Change()" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal01" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad02" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo02" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion02" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario02" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal02" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad03" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo03" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion03" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario03" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal03" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad04" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo04" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion04" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario04" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal04" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad05" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo05" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion05" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario05" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal05" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad06" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo06" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion06" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario06" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal06" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad07" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo07" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion07" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario07" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal07" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad08" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo08" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion08" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario08" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal08" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad09" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo09" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion09" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario09" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal09" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad10" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo10" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion10" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario10" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal10" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad11" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo11" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion11" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario11" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal11" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad12" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo12" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion12" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario12" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal12" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad13" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo13" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion13" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario13" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal13" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad14" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo14" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion14" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario14" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal14" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad15" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo15" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion15" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario15" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal15" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad16" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo16" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion16" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario16" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal16" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    <asp:TextBox ID="txtCantidad17" runat="server" BorderStyle="None" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" style="text-align: left;" >
                                    <asp:DropDownList ID="drpArticulo17" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>-
                                    <asp:Label ID="lblDescripcion17" runat="server" Font-Size="11px" ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:TextBox ID="txtPrecioUnitario17" runat="server" BorderStyle="None" OnTextChanged="txtPrecioUnitario_TextChanged" AutoPostBack="true" style="text-align: right;" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" >
                                    <asp:Label ID="lblPrecioTotal17" runat="server" BorderStyle="None" style="text-align: right;" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell></asp:TableCell>
                                <asp:TableCell HorizontalAlign="Center" ></asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >SUB-TOTAL</asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell></asp:TableCell>
                                <asp:TableCell></asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" >
                                    I.V.A.
                                    <asp:Label ID="lblImpuesto" runat="server" Text="" ></asp:Label>
                                    %
                                </asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell></asp:TableCell>
                                <asp:TableCell></asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ><b>TOTAL</b></asp:TableCell>
                                <asp:TableCell BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </td>
                </tr>
        <%--        <tr>
                    <td colspan="2" >
                        <br />
                        Autorizado por: ________________________________
                    </td>
                </tr>--%>
                <tr>
                    <td colspan="2" >
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Font-Size="11px" OnClick="btnNuevo_Click" />
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" >
                        <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
                    </td>
                </tr>
            </table>
            <ajax:ModalPopupExtender ID="modNumeroOrdenCompra" runat="server"
                PopupControlID="pnlNumeroOrdenCompra"
                CancelControlID="pnlNumeroOrdenCompra"
                TargetControlID="lblInfo"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlNumeroOrdenCompra" runat="server" HorizontalAlign="Center" BackColor="White" >
                Numero de orden de compra:<br />
                <asp:Label ID="lblNumeroOrdenCompra" runat="server" Font-Size="20px" ></asp:Label>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

