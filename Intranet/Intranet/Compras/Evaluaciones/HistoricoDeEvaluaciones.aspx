<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="HistoricoDeEvaluaciones.aspx.cs" Inherits="Compras_Evaluaciones_HistoricoDeEvaluaciones" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updHistoricoDeEvaluaciones" runat="server" >
        <ContentTemplate>
            <div >
                <asp:Table ID="tblEvaluaciones" runat="server" HorizontalAlign="Center" Caption="Evaluaciones" >
                    <asp:TableRow>
                        <asp:TableCell VerticalAlign="Top" >
                            
                            <br />
                            <br />
                            <%--<asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />--%>
                        </asp:TableCell>
                        <asp:TableCell VerticalAlign="Top" >
                            <div style="height: 500px; width: 950px; overflow: auto; margin: auto;" >
                                <asp:GridView ID="grvEvaluaciones" runat="server" AutoGenerateColumns="false" Font-Size="12px" OnRowDataBound="grvEvaluaciones_RowDataBound"
                                    SelectedRowStyle-BackColor="GreenYellow"
                                    AlternatingRowStyle-BackColor="LightGray"
                                    HeaderStyle-BackColor="#8db4e3"
                                     >
                                    <Columns>
                                        <asp:TemplateField HeaderText="Proveedor" >
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpProveedor" runat="server" style="border-style: none;" BackColor="Transparent" OnSelectedIndexChanged="drpProveedor_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                <asp:Label ID="lblProveedor" runat="server" Visible="false" Text='<%# Bind("codigoDeProveedor") %>' ></asp:Label>
                                                <asp:Label ID="lblId" runat="server" Visible="false" Text='<%# Bind("id") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tipo de proveedor" >
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpTipoDeProveedor" runat="server" style="border-style: none;" BackColor="Transparent" Width="150px" ></asp:DropDownList>
                                                <asp:Label ID="lblTipoDeProveedor" runat="server" Visible="false" Text='<%# Bind("codigoTipoDeProveedor") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Año" >
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpAno" runat="server" style="border-style: none;" BackColor="Transparent" ></asp:DropDownList>
                                                <asp:Label ID="lblAno" runat="server" Visible="false" Text='<%# Bind("ano") %>' ></asp:Label>
                                                <asp:Label ID="lblIdProveedor" runat="server" Visible="false" Text='<%# Bind("idProveedor") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Evaluación" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEvaluacion" runat="server" BorderStyle="None" style="text-align: center;" Text='<%# Bind("evaluacion") %>' BackColor="Transparent" ></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField >
                                            <ItemTemplate>
                                                <asp:Button ID="btnGuardarEvaluacion" runat="server" Text="Guardar" BorderStyle="None" OnClick="btnGuardarEvaluacion_Click" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <br />
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell>
                            <div style="margin: auto;" >
                                <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click"  />
                            </div>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                <asp:Label ID="lblInfo" runat="server" ></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

