<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Proveedores.aspx.cs" Inherits="Compras_Proveedores_Proveedores" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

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
    <hr />
    <asp:UpdatePanel ID="updProveedores" runat="server" >
        <ContentTemplate>
            <table style="font-size:12px; background-color:aliceblue; width: 1000px;">
                <tr>
                    <td style="vertical-align: top;">
                        <div style="overflow: auto; height:200px;">
                            <asp:Panel ID="pnlProveedores" runat="server" GroupingText="Proveedores:" >
                                <asp:GridView ID="grvProveedores" runat="server" ShowHeader="true" Font-Size="12px" BackColor="LightGray"
                                    HeaderStyle-BackColor="#00b0f0"
                                    AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White"
                                    SelectedRowStyle-BackColor="GreenYellow" AllowSorting="true" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="Id" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="btnOrdenarPorNombre" runat="server" Text="Nombre" OnClick="btnOrdenarGrvProveedores_Click" ></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombre" runat="server" Text='<%# Bind("nombreProveedor") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="btnOrdenarPorRazonSocial" runat="server" Text="Razón social" OnClick="btnOrdenarGrvProveedores_Click" ></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblRazonSocial" runat="server" Text='<%# Bind("razonSocial") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="btnOrdenarPorRif" runat="server" Text="Rif" OnClick="btnOrdenarGrvProveedores_Click" ></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblRif" runat="server" Text='<%# Bind("rif") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:Label ID="lblOrdenadoPor" runat="server" ></asp:Label>
                            </asp:Panel>
                        </div>
                    </td>
                </tr>
            </table>
            <table style="font-size:12px; background-color:aliceblue; width: 1000px;">
                <tr>
                    <td style="vertical-align: top; width: 750px;">
                        <asp:Panel ID="pnlEdicionProveedor" runat="server" GroupingText="-" BorderStyle="Outset" >
                            <table>
                                <tr>
                                    <td style="vertical-align: top;">
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblId" runat="server" Text="" Visible="false" ></asp:Label>
                                                    Nombre:&nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtNombreProveedor" runat="server" Width="170px" ></asp:TextBox>
                                                    
                                                    Razón social:<asp:TextBox ID="txtRazonSocial" runat="server" Width="300px" ></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    Dirección:<asp:TextBox ID="txtDirección" runat="server" Width="565px" ></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    Rif:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtRif" runat="server" onblur="" ></asp:TextBox>
                                                    &nbsp;&nbsp;
                                                    Nit:<asp:TextBox ID="txtNit" runat="server" Width="187px" ></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    Teléfonos:<asp:TextBox ID="txtTelefs" runat="server" ></asp:TextBox>
                                                    &nbsp;&nbsp;
                                                    Sitio web:<asp:TextBox ID="txtSitioWeb" runat="server" ></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    Fax(es):&nbsp;&nbsp;<asp:TextBox ID="txtFaxs" runat="server" ></asp:TextBox>
                                                    &nbsp;&nbsp;
                                                    Fecha de ingreso:<asp:TextBox ID="txtFechaIngreso" runat="server" Width="103px" ></asp:TextBox>
                                                    <ajax:MaskedEditExtender ID="mskTxtFechaIngreso" runat="server" MaskType="Date" Mask="99/99/9999" MessageValidatorTip="true" TargetControlID="txtFechaIngreso" ></ajax:MaskedEditExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    Activo:<asp:CheckBox ID="chkActivo" runat="server" />
                                                    &nbsp;
                                                    Crítico:<asp:CheckBox ID="chkCritico" runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td style="vertical-align: top;">
                                        <asp:Panel ID="pnlTipoProveedor" runat="server" Font-Size="12px" GroupingText="Tipos de proveedor" >
                                            <asp:GridView ID="grvTipoProveedor" runat="server" AutoGenerateColumns="false" Font-Size="12px"
                                                AlternatingRowStyle-BackColor="LightGray" HeaderStyle-BackColor="#00b0f0"
                                                OnRowDataBound="grvTipoProveedor_RowDataBound"  >
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" >
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="btnQuitarTipoProveedor" runat="server" Text="x" ForeColor="Red" OnClick="btnQuitarTipoProveedor_Click" ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Grupo de proveedor" >
                                                        <ItemTemplate>
                                                            <asp:DropDownList ID="drpGrupoProveedor" runat="server" Font-Size="12px" 
                                                                 ></asp:DropDownList>
                                                            <asp:Label ID="lblIdGrupoProveedor" runat="server" ToolTip='<%# Bind("idGrupoProveedor") %>' ></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <asp:LinkButton ID="btnAgregarTipoProveedor" runat="server" Font-Size="12px" Text="Agregar tipo" OnClick="btnAgregarTipoProveedor_Click" ></asp:LinkButton>
                                        </asp:Panel>
                                        <asp:Panel ID="pnlRequisitos" runat="server" GroupingText="Requisitos:" >
                                            <asp:GridView ID="grvRequisitos" runat="server" ShowHeader="false" Font-Size="12px" 
                                                          AutoGenerateColumns="false" AlternatingRowStyle-BackColor="LightGray" >
                                                <Columns>
                                                    <asp:BoundField DataField="id" />
                                                    <asp:BoundField DataField="nombreRequisito" />
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkEntregado" runat="server" Checked='<%# Eval("entregado").ToString() == "True" ? true : false %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                            <asp:Panel ID="pnlContactos" runat="server" GroupingText="Contactos:" >
                                <asp:GridView ID="grvContactos" runat="server" Font-Size="12px" HeaderStyle-BackColor="#00b0f0"
                                              AutoGenerateColumns="false" AlternatingRowStyle-BackColor="LightGray" >
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nombre" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtNombreContacto" runat="server" Text='<%# Bind("nombreContacto") %>' Width="100px" ></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cédula" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCedula" runat="server" Text='<%# Bind("cedula") %>' Width="100px" ></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cargo" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCargo" runat="server" Text='<%# Bind("cargo") %>' Width="150px" ></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Email" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmail" runat="server"  Text='<%# Bind("correoElectronico") %>' Width="150px" ></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Telefonos" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTelefsContacto" runat="server" Text='<%# Bind("telefonos") %>' Width="100px" ></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Extensión" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtExtContacto" runat="server" Text='<%# Bind("ext") %>' Width="70px" ></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:LinkButton ID="btnAgregarContacto" runat="server" Text="Agregar contacto" Font-Size="12px" OnClick="btnAgregarContacto_Click" ></asp:LinkButton>
                            </asp:Panel>
                            
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" >
                        <br />
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Font-Size="11px" OnClick="btnNuevo_Click" />
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" Font-Size="11px" OnClick="btnEliminar_Click" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" >
                        <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

