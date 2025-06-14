<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Roles.aspx.cs" Inherits="Operaciones_Plantas_Roles" %>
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
    <asp:Table ID="tblRoles" runat="server" BackColor="AliceBlue" >
        <asp:TableRow runat="server" >
            <asp:TableCell runat="server" VerticalAlign="Top"  >
                <%--<asp:UpdatePanel ID="updLstRoles" runat="server" >
                    <ContentTemplate>--%>
                        <asp:Label ID="lblRoles" runat="server" Text="Roles:" Font-Size="11px" ></asp:Label>
                        <asp:GridView ID="grvRoles" runat="server" ShowHeader="false" Font-Size="11px" BackColor="LightGray"
                            AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" >
                            <Columns>
                                <asp:TemplateField >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="nombre" />
                                <asp:BoundField DataField="descripcion" />
                            </Columns>
                            <SelectedRowStyle BackColor="AliceBlue" BorderWidth="1px" />
                        </asp:GridView>
<%--                    </ContentTemplate>
                    <Triggers>
                        
                    </Triggers>
                </asp:UpdatePanel>--%>
            </asp:TableCell>
            <asp:TableCell runat="server" >
                &nbsp;&nbsp;&nbsp;
            </asp:TableCell>
            <asp:TableCell runat="server" VerticalAlign="Top" >
<%--                <asp:UpdatePanel ID="updEdiRol" runat="server" >
                    <ContentTemplate>--%>
                        <asp:Table ID="tblEdiRol" runat="server" Font-Size="11px" >
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblId" runat="server" Text="" Visible="false" ></asp:Label>
                                    <asp:Label ID="lblNombre" runat="server" Text="Nombre: " ></asp:Label>
                                    <asp:TextBox ID="txtNombre" runat="server" Font-Size="11px" ></asp:TextBox>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblDescripcion" runat="server" Text="Descripción: " ></asp:Label>
                                    <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="11px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <br />
                                    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Font-Size="11px" OnClick="btnNuevo_Click" />
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" Font-Size="11px" OnClick="btnEliminar_Click" />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblError" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>                                    
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
<%--                    </ContentTemplate>
                    <Triggers>
                    </Triggers>
                </asp:UpdatePanel>--%>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <asp:Panel runat="server" GroupingText="Asignación de roles:" Font-Size="11px" >
        <asp:Table runat="server" BorderStyle="Double" Font-Size="11px" >
            <asp:TableRow runat="server" >
                <asp:TableCell runat="server" >
                    <div style="height:150px; overflow:auto;" >
                        <asp:GridView ID="grvTrabajadores" runat="server" ShowHeader="false" Font-Size="11px" BackColor="LightGray"
                            AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" OnRowDataBound="grvTrabajadores_RowDataBound" >
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lbl" runat="server" Visible="false" Text='<%# Bind("id") %>' ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="nombre" ItemStyle-Font-Size="11px" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lblId" runat="server" Visible="false" Text='<%# Bind("idRol") %>' ></asp:Label>
                                        <asp:DropDownList ID="drpRol" runat="server" Font-Size="11px" ></asp:DropDownList>
                                        <%--<asp:TextBox ID="txtRol" runat="server" ReadOnly="true" Font-Size="11px" ></asp:TextBox>
                                        <ajax:DropDownExtender ID="drpExtRol" runat="server" TargetControlID="txtRol" DropDownControlID="lstRoles" ></ajax:DropDownExtender>
                                        <asp:BulletedList ID="lstRoles" runat="server" OnClick="lstRoles_Click" DisplayMode="LinkButton" ></asp:BulletedList>--%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lblIdPlanta" runat="server" Visible="false" Text='<%# Bind("idPlanta") %>' ></asp:Label>
                                        <asp:DropDownList ID="drpPlanta" runat="server" Font-Size="11px" ></asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <SelectedRowStyle BackColor="AliceBlue" BorderWidth="1px" />
                        </asp:GridView>
                    </div>
                </asp:TableCell>
                <asp:TableCell runat="server" VerticalAlign="Top" >
                    &nbsp;&nbsp;
                    <asp:Button ID="btnGuardarAsignacion" runat="server" Text="Guardar asignación" Font-Size="11px" OnClick="btnGuardarAsignacion_Click" />
                </asp:TableCell>
            </asp:TableRow>
        </asp:Table>
    </asp:Panel>
</asp:Content>

