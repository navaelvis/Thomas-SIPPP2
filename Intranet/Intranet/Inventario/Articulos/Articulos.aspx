<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Articulos.aspx.cs" Inherits="Inventario_Articulos_Articulos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" >
        function txtPrecioRef_Blur(sender) {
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
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <hr />
    <asp:UpdatePanel ID="updArticulos" runat="server" >
        <ContentTemplate>
            <table style="font-size:12px; background-color:aliceblue;">
                <tr>    
                    <td style="vertical-align: top;">
                        <asp:Panel ID="pnlArticulos" runat="server" GroupingText="Artículos:" Width="950px" >
                            <table>
                                <tr>
                                    <td style="vertical-align: top;" >
                                        <div style="overflow: auto; height: 300px;">
                                            <asp:GridView ID="grvArticulos" runat="server" Font-Size="12px" BackColor="LightGray"
                                                AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" HeaderStyle-BackColor="#8db4e3"
                                                SelectedRowStyle-BackColor="AliceBlue" >
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Id" >
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="codigoArticulo" HeaderText="Código" />
                                                    <asp:BoundField DataField="descripcion" HeaderText="Descripción" ItemStyle-Width="400px" />
                                                    <asp:BoundField DataField="tipoProveedor" HeaderText="Tipo proveedor" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </td>
                                    <td style="text-align: center; " >
                                        <%--<asp:CheckBoxList ID="chkLstTiposProveedor" runat="server" ></asp:CheckBoxList>--%>
                                        <%--<div id="divTiposProveedor" runat="server" style="text-align: left;" >--%>
                                        <div>
                                            <table id="tblFiltroTipoProveedor" runat="server" >
                                                <tr>
                                                    <td style="text-align: left;" >

                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnAplicarFiltro" runat="server" Text="Filtrar" Font-Size="12px" OnClick="btnAplicarFiltro_Click" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td style="border-style: outset;" >
                        <table>
                            <tr>
                                <td>
                                    <asp:Label ID="lblId" runat="server" Text="" Visible="false" ></asp:Label>
                                    Código de artículo:<asp:TextBox ID="txtCodigoArticulo" runat="server" ></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Descripción:<asp:TextBox ID="txtDescripcion" runat="server" Width="800px" ></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Activo:<asp:CheckBox ID="chkActivo" runat="server" />
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    Precio de referencia:<asp:TextBox ID="txtPrecioRef" runat="server" onblur="txtPrecioRef_Blur(this)" ></asp:TextBox>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    Excento:<asp:CheckBox ID="chkExcento" runat="server" />
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    Multiplicador de precio:<asp:TextBox ID="txtMultiplpicadorDePrecio" runat="server" ></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Unidad de medida:<asp:DropDownList ID="drpUnidadMedida" runat="server" ></asp:DropDownList>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    Tipo de proveedor:<asp:DropDownList ID="drpTipoProveedor" runat="server" OnSelectedIndexChanged="drpTipoProveedor_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                        <asp:Panel ID="pnlProveedores" runat="server" GroupingText="Proveedores:" >
                            <asp:GridView ID="grvProveedores" runat="server" Font-Size="12px" HeaderStyle-BackColor="#00b0f0"
                                            AutoGenerateColumns="false" AlternatingRowStyle-BackColor="LightGray"
                                            >
                                <Columns>
                                    <asp:TemplateField HeaderText="Proveedor" >
                                        <ItemTemplate>
                                            <asp:DropDownList ID="drpProveedor" runat="server" OnSelectedIndexChanged="drpId_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                            <asp:Label ID="lblIdProveedor" runat="server" Text="" ToolTip='<%# Bind("idProveedor") %>' Visible="false" ></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Código de artículo" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCodigoProveedor" runat="server" Text='<%# Bind("codigoProveedor") %>' BorderStyle="None" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <br />
                            <asp:Button ID="btnAgregarCodigoProveedor" runat="server" Text="Agregar" Font-Size="12px" OnClick="btnAgregarCodigoProveedor_Click" />
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Font-Size="11px" OnClick="btnNuevo_Click" />
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" Font-Size="11px" OnClick="btnEliminar_Click" />
                        <br />
                        <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" >
                        
                    </td>
                </tr>
                <tr>
                    <td colspan="2" >
                        
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>