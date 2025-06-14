<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="MttoTrabajadores.aspx.cs" Inherits="RRHH_MttoTrabajadores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>
    <script src="Scripts/ScrollableGridPlugin.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%= grvTrabajadores.ClientID %>').Scrollable();
        })
	</script>
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Panel ID="pnlTrabajadores" runat="server" GroupingText="Trabajadores" Font-Size="13px" >
        <asp:Label ID="lblDepartamento" runat="server" Font-Size="12px" Text="Departamentos:" ></asp:Label>
        <asp:DropDownList ID="drpDepartamentos" runat="server" Font-Size="12px" AutoPostBack="true" OnSelectedIndexChanged="drpDepartamentos_SelectedIndexChanged" >
            <asp:ListItem Text="Todos" Value="Todos" ></asp:ListItem>
        </asp:DropDownList>
        <br />
        <asp:UpdatePanel ID="updGrv" runat="server" >
            <ContentTemplate>
                <table>
                    <tr>
                        <td>
                            <div style="overflow:scroll; height:300px;" >
                                <asp:GridView ID="grvTrabajadores" runat="server" Font-Size="12px" AutoGenerateColumns="false" HeaderStyle-BackColor="#8db4e3" 
                                    OnSelectedIndexChanged="grvTrabajadores_SelectedIndexChanged"  >
                                    <SelectedRowStyle BackColor="LightGray" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Código" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnCodigo" runat="server" Text='<%# Bind("codigo") %>' OnClick="btnCodigo_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:BoundField DataField="codigo" HeaderText="Código" />--%>
                                        <asp:BoundField DataField="nombre" HeaderText="Nombre" ItemStyle-Width="210px" />
                                        <asp:BoundField DataField="cedula" HeaderText="Cédula" />
                                        <asp:BoundField DataField="id" HeaderText="Id" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </td>
                        <td style="vertical-align: top;">
                            <asp:Table ID="tblEditar" runat="server" BorderWidth="1px" BorderColor="LightGray" CellSpacing="0" >
                                <asp:TableRow>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" >
                                        <asp:Label ID="lblActivo" runat="server" Text="Activo:" Font-Size="11px" ></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" >
                                        <asp:CheckBox ID="chkActivo" runat="server" />
                                    </asp:TableCell>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" >
                                        <asp:Label ID="lblDepart" runat="server" Text="Departamento:" Font-Size="11px" ></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" >
                                        <asp:DropDownList ID="drpDepartamento" runat="server" Font-Size="11px" BorderStyle="None" OnSelectedIndexChanged="drpDepartamento_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                    </asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" >
                                        <asp:Label ID="lblFechaInactivo" runat="server" Text="Fecha de egreso:" Font-Size="11px" ></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" >
                                        <asp:TextBox ID="txtFechaDeEgreso" runat="server" Font-Size="11px" Width="120px" BorderStyle="None" ></asp:TextBox>
                                    </asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" >
                                        <asp:Label ID="lblCodigo" runat="server" Text="Código:" Font-Size="11px" ></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" >
                                        <asp:TextBox ID="txtCodigo" runat="server" Font-Size="11px" ReadOnly="true" Width="120px" BorderStyle="None" ></asp:TextBox>
                                    </asp:TableCell>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" >
                                        <asp:Label ID="lblCedula" runat="server" Text="Cédula:" Font-Size="11px" ></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" >
                                        <asp:TextBox ID="txtCedula" runat="server" Font-Size="11px" Width="120px" BorderStyle="None" ReadOnly="true" ></asp:TextBox>
                                    </asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" >
                                        <asp:Label ID="lblNombre" runat="server" Text="Nombre:" Font-Size="11px" ></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell ColumnSpan="3" BorderColor="Gray" BorderWidth="1px" >
                                        <asp:TextBox ID="txtNombre" runat="server" Font-Size="11px" Width="400px" BorderStyle="None" ></asp:TextBox>
                                    </asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" >
                                        <asp:Label ID="lblClase" runat="server" Text="Clase:" Font-Size="11px" ></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" >
                                        <asp:TextBox ID="txtClase" runat="server" Font-Size="11px" BorderStyle="None" ></asp:TextBox>
                                    </asp:TableCell>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" >
                                        <asp:Label ID="lblCargo" runat="server" Text="Cargo:" Font-Size="11px" ></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderColor="Gray" BorderWidth="1px" >
                                        <asp:DropDownList ID="drpCargos" runat="server" Font-Size="11px" BorderStyle="None" OnSelectedIndexChanged="drpCargos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                        <%--<asp:TextBox ID="txtCargo" runat="server" Font-Size="11px" Width="200px" BorderStyle="None" ></asp:TextBox>--%>
                                    </asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow>
                                    <asp:TableCell HorizontalAlign="Center" ColumnSpan="4" >
                                        <br />
                                        <asp:Button ID="btnGuardar" runat="server" Font-Size="11px" Text="Guardar" OnClick="btnGuardar_Click" />
                                        <br />
                                        <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                                    </asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="grvTrabajadores" EventName="SelectedIndexChanged" />
                <asp:AsyncPostBackTrigger ControlID="drpDepartamentos" EventName="SelectedIndexChanged" />
            </Triggers>
        </asp:UpdatePanel>
    </asp:Panel>
    <br />
    <asp:UpdatePanel ID="updEditar" runat="server" >
        <ContentTemplate>
            
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="grvTrabajadores" EventName="SelectedIndexChanged" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>