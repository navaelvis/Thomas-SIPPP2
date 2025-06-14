<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="MttoCuotas.aspx.cs" Inherits="Ventas_MttoCuotas" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server" >
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Table ID="tblParameters" runat="server" Font-Names="Consolas" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow runat="server">
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
            <asp:TableCell ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow >
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" Font-Size="11px" >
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
            <asp:TableCell ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow >
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ><asp:Label ID="lblRuta" runat="server" Font-Bold="true" Text="Ruta" Font-Size="Small" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" >
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" >
                    <ContentTemplate>
                        <asp:DropDownList ID="drpRutas" runat="server" style="border-width:0px;" Width="129px" Font-Size="11px" AutoPostBack="true" OnSelectedIndexChanged="drpRutas_SelectedIndexChanged" >
                            <%--<asp:ListItem>01</asp:ListItem>
                            <asp:ListItem>02</asp:ListItem>
                            <asp:ListItem>03</asp:ListItem>
                            <asp:ListItem>04</asp:ListItem>
                            <asp:ListItem>05</asp:ListItem>
                            <asp:ListItem>06</asp:ListItem>
                            <asp:ListItem>07</asp:ListItem>
                            <asp:ListItem>08</asp:ListItem>
                            <asp:ListItem>09</asp:ListItem>
                            <asp:ListItem>10</asp:ListItem>
                            <asp:ListItem>11</asp:ListItem>
                            <asp:ListItem>12</asp:ListItem>
                            <asp:ListItem>13</asp:ListItem>
                            <asp:ListItem>14</asp:ListItem>
                            <asp:ListItem>15</asp:ListItem>
                            <asp:ListItem>16</asp:ListItem>
                            <asp:ListItem>17</asp:ListItem>--%>
                        </asp:DropDownList>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="drpRutasDesc" EventName="SelectedIndexChanged" />
                    </Triggers>
                </asp:UpdatePanel>
            </asp:TableCell>
            <asp:TableCell BorderWidth="1px" >
                <asp:UpdatePanel ID="updRutas" runat="server" >
                    <ContentTemplate>
                        <asp:DropDownList ID="drpRutasDesc" runat="server" style="border-width:0px;" Font-Size="11px" AutoPostBack="true" OnSelectedIndexChanged="drpRutasDesc_SelectedIndexChanged"  >
                            <%--<asp:ListItem>DISTRIBUIDOR ZULIA</asp:ListItem>
                            <asp:ListItem>OFICINA</asp:ListItem>
                            <asp:ListItem>WILLIAM DELGADO</asp:ListItem>
                            <asp:ListItem>VENDEDOR RUTA 04</asp:ListItem>
                            <asp:ListItem>CARLOS GARCIA</asp:ListItem>
                            <asp:ListItem>JOSE GARCIA</asp:ListItem>
                            <asp:ListItem>GUSTAVO OLMO</asp:ListItem>
                            <asp:ListItem>CADENA NACIONAL MAKRO</asp:ListItem>
                            <asp:ListItem>ANDES</asp:ListItem>
                            <asp:ListItem>ORIENTE</asp:ListItem>
                            <asp:ListItem>YSRAEL VALECILLOS</asp:ListItem>
                            <asp:ListItem>VENDEDOR RUTA 12</asp:ListItem>
                            <asp:ListItem>INACTIVOS</asp:ListItem>
                            <asp:ListItem>DISTRIBUIDOR CHARALLAVE</asp:ListItem>
                            <asp:ListItem>CADENAS FALCÓN</asp:ListItem>
                            <asp:ListItem>SUPERVISOR</asp:ListItem>
                            <asp:ListItem>HIGOR ARMAS</asp:ListItem>--%>
                        </asp:DropDownList>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="drpRutas" EventName="SelectedIndexChanged" />
                    </Triggers>
                </asp:UpdatePanel>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <br />
    <asp:UpdatePanel ID="updButtons" runat="server" >
        <ContentTemplate>
            <asp:Button ID="btnConsultar" Text="Consultar" runat="server" OnClick="btnConsultar_Click" Font-Size="11px" />&nbsp;
            <asp:Button ID="btnCargar" Text="Cargar" runat="server" OnClick="btnCargar_Click" Font-Size="11px" />&nbsp;&nbsp;<asp:Label ID="lblInfo" ForeColor="Green" runat="server" Text="" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="updButtons" >
        <ProgressTemplate>
            <asp:Panel ID="pnlActualizando" runat="server" HorizontalAlign="Center" >
                <asp:Image ID="imgActualizando" runat="server" ImageUrl="~/Images/Actualizando.gif" />
            </asp:Panel>
            <%--Actualizando...--%>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <br />
    <br />
    <asp:UpdatePanel ID="updTotales" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblCuotasHeader" runat="server" CellSpacing="0" Font-Size="12px" >
                <asp:TableRow >
                    <asp:TableCell Width="50px" ></asp:TableCell>
                    <asp:TableCell Width="50px" ></asp:TableCell>
                    <asp:TableCell Width="330px" ></asp:TableCell>
                    <asp:TableCell ID="tcSumCuotaProducto"  Width="275px" runat="server" BorderWidth="1px" HorizontalAlign="Center" BackColor="LightGray" >
                        <asp:Label ID="lblSumVolumen" runat="server" Text="." ></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell ID="tcSumCuotaActivacion"  Width="275px" runat="server" BorderWidth="1px" HorizontalAlign="Center" BackColor="LightGray" >
                        <asp:Label ID="lblSumActivacion" runat="server" Text="." ></asp:Label>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow BorderWidth="1px" HorizontalAlign="Center" Font-Bold ="true" BackColor="#8db4e3">
                    <asp:TableCell BorderWidth="1px" >#</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" >Código</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" >Producto</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" >Cuota volumen</asp:TableCell>
                    <asp:TableCell BorderWidth="1px" >Cuota activación</asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnConsultar" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
    <div runat="server" style="overflow:auto; height:400px; border-width:0px;" >
        <asp:UpdatePanel ID="updCuotas" runat="server">
            <ContentTemplate>
                <asp:GridView ID="grvCuotas" runat="server" ShowHeader="false" AutoGenerateColumns="false" Font-Size="12px"
                      OnRowCreated="grvCuotas_RowCreated" onkeydown="return (event.keyCode!=13);"
                                >
                    <Columns>
                        <asp:BoundField ItemStyle-Width="48px" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="codiProd" ItemStyle-Width="49px" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField dataField="descProd" ItemStyle-Width="330px" ItemStyle-HorizontalAlign="Left" />
                        <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtCuotaVolumen" runat="server" Text='<%# Bind("cuotaProducto") %>' Width="273px" BorderStyle="None" Style="text-align:center" AutoPostBack="false" ></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField >
                            <ItemTemplate>
                                <asp:TextBox ID="txtCuotaActivacion" runat="server" Text='<%# Bind("cuotaActivacion") %>' Width="273px" BorderStyle="None" Style="text-align:center" ></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnConsultar" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>

