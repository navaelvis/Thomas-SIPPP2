<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ActivarTrabajador.aspx.cs" Inherits="RRHH_ActivarTrabajador" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Panel ID="pnlActivarTrabajador" runat="server" Font-Size="12px" HorizontalAlign="Center" >
        <asp:Table ID="tblActivarTrabajador" runat="server" CellSpacing="0" HorizontalAlign="Center" Font-Size="12px" >
            <asp:TableRow>
                <asp:TableCell ColumnSpan="3">
                    <table style="border-spacing: 0px; padding: 0px; font-size: 12px;">
                        <tr>
                            <td style="background-color: #8db4e3; text-align: left; border-width: 1px; border-color: black; border-style: groove;" ><b>Nombre</b></td>
                            <td style="border-width: 1px; border-color: black; border-style: groove;" ><asp:TextBox ID="txtNombreCriterio" runat="server" BorderStyle="None" ></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td style="background-color: #8db4e3; text-align: left; border-width: 1px; border-color: black; border-style: groove;" ><b>Cedula</b></td>
                            <td style="border-width: 1px; border-color: black; border-style: groove;" ><asp:TextBox ID="txtCedulaCriterio" runat="server" BorderStyle="None" ></asp:TextBox></td>
                            <td>
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                                <ajax:RoundedCornersExtender ID="rouBuscar" runat="server" TargetControlID="btnBuscar" Radius="4" ></ajax:RoundedCornersExtender>
                            </td>
                        </tr>
                    </table>
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow>
                <asp:TableCell ColumnSpan="3">
                    <hr />
                    <br />
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow>
                <asp:TableCell BackColor="SlateGray">
                    <asp:Table ID="tblEditar" runat="server" BorderColor="LightGray" CellSpacing="0" >
                        <asp:TableRow>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" style="border-radius: 4px;" >
                                <asp:Label ID="lblCodigo" runat="server" Text="Código:" Font-Size="11px" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" HorizontalAlign="Left" >
                                <asp:TextBox ID="txtCodigo" runat="server" Font-Size="11px" Width="120px" BorderStyle="None" ReadOnly="true" ></asp:TextBox>
                            </asp:TableCell>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" style="border-radius: 4px;" >
                                <asp:Label ID="lblCedula" runat="server" Text="Cédula:" Font-Size="11px" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" HorizontalAlign="Left" >
                                <asp:TextBox ID="txtCedula" runat="server" Font-Size="11px" Width="200px" BorderStyle="None" ReadOnly="true" ></asp:TextBox>
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" style="border-radius: 4px;" >
                                <asp:Label ID="lblNombre" runat="server" Text="Nombre:" Font-Size="11px" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell ColumnSpan="3" BorderColor="Gray" BorderWidth="1px" HorizontalAlign="Left" >
                                <asp:TextBox ID="txtNombre" runat="server" Font-Size="11px" Width="370px" BorderStyle="None" ReadOnly="true" ></asp:TextBox>
                            </asp:TableCell>
                        </asp:TableRow>
                        <%--<asp:TableRow>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" >
                                <asp:Label ID="lblIdIbix" runat="server" Text="Id Ibix:" Font-Size="11px" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" >
                                <asp:TextBox ID="txtIdIbix" runat="server" Font-Size="11px" BorderStyle="None" ReadOnly="true" ></asp:TextBox>
                            </asp:TableCell>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" >
                                <asp:Label ID="lblIdHandPunch" runat="server" Text="Id HandPunch:" Font-Size="11px" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" >
                                <asp:TextBox ID="txtIdHandPunch" runat="server" Font-Size="11px" BorderStyle="None" ReadOnly="true" ></asp:TextBox>
                            </asp:TableCell>
                        </asp:TableRow>--%>
                        <asp:TableRow>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" style="border-radius: 4px;" >
                                <asp:Label ID="lblClase" runat="server" Text="Clase:" Font-Size="11px" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" HorizontalAlign="Left" >
                                <asp:TextBox ID="txtClase" runat="server" Font-Size="11px" BorderStyle="None" ReadOnly="true" Width="120px" ></asp:TextBox>
                            </asp:TableCell>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" style="border-radius: 4px;" >
                                <asp:Label ID="lblCargo" runat="server" Text="Cargo:" Font-Size="11px" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" HorizontalAlign="Left" >
                                <asp:TextBox ID="txtCargo" runat="server" Font-Size="11px" Width="200px" BorderStyle="None" ReadOnly="true" ></asp:TextBox>
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow>
                            <%--<asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" >
                                <asp:Label ID="lblActivo" runat="server" Text="Activo:" Font-Size="11px" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" >
                                <asp:CheckBox ID="chkActivo" runat="server" />
                            </asp:TableCell>--%>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" BackColor="LightGray" style="border-radius: 4px;" >
                                <asp:Label ID="lblDepart" runat="server" Text="Departamento:" Font-Size="11px" ></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell BorderColor="Gray" BorderWidth="1px" HorizontalAlign="Left" >
                                <asp:TextBox ID="txtDepartamento" runat="server" Font-Size="11px" Width="120px" BorderStyle="None" ReadOnly="true" ></asp:TextBox>
                            </asp:TableCell>
                        </asp:TableRow>
                        
                        <asp:TableRow>
                            <asp:TableCell HorizontalAlign="Center" ColumnSpan="4" >
                                <br />
                                <%--<asp:Button ID="btnGuardar" runat="server" Font-Size="11px" Text="Guardar" OnClick="btnGuardar_Click" />--%>
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </asp:TableCell>
                <asp:TableCell BackColor="LightGray" >&nbsp;</asp:TableCell>
                <asp:TableCell BackColor="LightGray" >
                    <table>
                        <tr>
                            <td>
                                Activo:
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:CheckBox ID="chkActivo" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Fecha de desactivación:
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox ID="txtFechaDesactivacion" runat="server" style="text-align: center;" ></asp:TextBox>
                                <ajax:MaskedEditExtender ID="mskFechaDesactivacion" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaDesactivacion" ></ajax:MaskedEditExtender>
                                <ajax:CalendarExtender ID="calFechaDesactivacion" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaDesactivacion" ></ajax:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Button ID="btnProcesar" runat="server" Text="Procesar" OnClick="btnProcesar_Click" style="border-radius: 4px;" />
                            </td>
                        </tr>
                    </table>
                </asp:TableCell>
                <asp:TableCell BackColor="LightGray" >&nbsp;</asp:TableCell>
            </asp:TableRow>
        </asp:Table>
    </asp:Panel>
</asp:Content>