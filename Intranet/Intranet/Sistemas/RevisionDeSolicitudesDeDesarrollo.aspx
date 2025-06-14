<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="RevisionDeSolicitudesDeDesarrollo.aspx.cs" Inherits="Sistemas_RevisionDeSolicitudesDeDesarrollo" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../Images/procesoIntranetZupla.png" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Panel ID="pnlSolicitudes" runat="server" GroupingText="Solicitudes:" Font-Size="12px" BackColor="AliceBlue" >
        <div style="overflow: auto; height: 650px" >
            <table style="margin: auto;">
                <tr>
                    <td>
                        <table >
                            <tr>
                                <td style="width: 65px;"></td>
                                <td style="width: 500px;"></td>
                                <td>
                                    <asp:DropDownList ID="drpFiltroDeSolicitante" runat="server" Font-Size="12px" AutoPostBack="true" OnSelectedIndexChanged="drpFiltroDeSolicitante_SelectedIndexChanged" ></asp:DropDownList>
                                </td>
                                <td>
                                    <asp:DropDownList ID="drpFiltroDeEstado" runat="server" Font-Size="12px" AutoPostBack="true" OnSelectedIndexChanged="drpFiltroDeEstado_SelectedIndexChanged" >
                                        <asp:ListItem Text="Todos" Value="Todos" />
                                        <asp:ListItem Text="Solicitada" Value="Solicitada" />
                                        <asp:ListItem Text="Diferida" Value="Diferida" />
                                        <asp:ListItem Text="Aprobada" Value="Aprobada" />
                                        <asp:ListItem Text="Desestimada" Value="Desestimada" />
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="grvSolicitudes" runat="server" AutoGenerateColumns="false" Font-Size="12px" SelectedRowStyle-BackColor="GreenYellow"
                            BackColor="White"
                            HorizontalAlign="Center"
                            HeaderStyle-BackColor="#8db4e3" >
                            <Columns>
                                <asp:TemplateField HeaderText="N°" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("fechaDeSolicitud") %>' ToolTip='<%# Bind("id") %>' OnClick="btnId_Click" Width="65px" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="titulo" HeaderText="Titulo" ItemStyle-Width="500px" />
                                <%--<asp:TemplateField HeaderText="Titulo" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate >
                                        <asp:TextBox ID="txtTitulo" runat="server" Text='<%# Bind("Titulo") %>' BorderStyle="None" Width="500px"  ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <%--<asp:TemplateField HeaderText="Descripcion" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate >
                                        <asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Height="50px" Text='<%# Bind("descripcion") %>' BorderStyle="None" Width="750px"  ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:BoundField DataField="solicitante" HeaderText="Solicitante" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="170px" />
                                <asp:BoundField DataField="estado" HeaderText="Estado" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="95px" />
                                <%--<asp:TemplateField HeaderText="Estado" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate >
                                        <asp:DropDownList ID="drpEstadoDeSolicitud" runat="server" style="border: none;" >
                                            <asp:ListItem Text="Solicitada" Value="Solicitada" />
                                            <asp:ListItem Text="Diferida" Value="Diferida" />
                                            <asp:ListItem Text="Aprobada" Value="Aprobada" />
                                            <asp:ListItem Text="Desestimada" Value="Desestimada" />
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <%--<asp:TemplateField HeaderText="Aprobada" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate >
                                        <asp:CheckBox ID="chkAprobada" runat="server" Checked='<%# Eval("aprobada").ToString() == "True" ? true : false %>' Enabled="false" />
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td>Titulo:</td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:TextBox ID="txtTitulo" runat="server" Width="720px" ReadOnly="true" ></asp:TextBox>
                    </td>
                </tr><tr>
                    <td><br/></td>
                </tr>
                <tr>
                    <td>
                        Descripción:
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Width="840px" Height="100px" ReadOnly="true" ></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>Fecha Inicio:</td>
                                <td style="width: 100px;"></td>
                                <td>Fecha Fin:</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:TextBox ID="txtFechaInicio" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFechaInicio" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaInicio" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFechaInicio" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaInicio" ></ajax:CalendarExtender>
                                </td>
                                <td></td>
                                <td>
                                    <asp:TextBox ID="txtFechaFin" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFechaFin" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaFin" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFechaFin" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaFin" ></ajax:CalendarExtender>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td>
                        Observación:
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtObservacion" runat="server" TextMode="MultiLine" Width="840px" Height="100px" ></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td>
                        Cambiar el Estado de la Solicitud:
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:DropDownList ID="drpCambiarEstadoDeSolicitud" runat="server" >
                            <asp:ListItem Text="" />
                            <asp:ListItem Text="Solicitada" Value="Solicitada" />
                            <asp:ListItem Text="Diferida" Value="Diferida" />
                            <asp:ListItem Text="Aprobada" Value="Aprobada" />
                            <asp:ListItem Text="Desestimada" Value="Desestimada" />
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
                        <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </asp:Panel>
</asp:Content>