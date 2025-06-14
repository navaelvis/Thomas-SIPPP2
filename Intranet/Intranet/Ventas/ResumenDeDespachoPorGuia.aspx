<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ResumenDeDespachoPorGuia.aspx.cs" Inherits="Ventas_ResumenDeDespachoPorGuia" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>
    <script src="Scripts/ScrollableGridPlugin.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%= grvDatos.ClientID %>').Scrollable();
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
    <%--<asp:UpdatePanel ID="updResumen" runat="server" >
        <ContentTemplate>--%>
            <div style="text-align:center; ">
                <asp:Table ID="tblParameters" runat="server" Font-Names="Consolas" Font-Size="11px" CellSpacing="0" >
                    <asp:TableRow>
                        <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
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
                    </asp:TableRow>
                </asp:Table>
                <br />
                <asp:Table runat="server" >
                    <asp:TableRow>
                        <asp:TableCell>
                            <asp:Button ID="btnConsultar" Text="Consultar" runat="server" OnClick="btnConsultar_Click"  />
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                <br />
                <asp:Table ID="tblResumenPorGuia" runat="server" Caption="Resumen por guia" Font-Size="11px" HorizontalAlign="Center" CellSpacing="0" >
                    <asp:TableRow BackColor="#8db4e3">
                        <asp:TableCell BorderStyle="Groove" BorderWidth="1px" >N° de guía</asp:TableCell>
                        <asp:TableCell BorderStyle="Groove" BorderWidth="1px" >N° de factura</asp:TableCell>
                        <asp:TableCell BorderStyle="Groove" BorderWidth="1px" >Cód. de cliente</asp:TableCell>
                        <asp:TableCell BorderStyle="Groove" BorderWidth="1px" >Cliente</asp:TableCell>
                        <asp:TableCell BorderStyle="Groove" BorderWidth="1px" >XXXX</asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                        <asp:Table ID="tblResumen" runat="server" Caption="Resumen por guia" Font-Size="11px" HorizontalAlign="Center" CellSpacing="0" >
                            <asp:TableRow>
                                <asp:TableCell BorderStyle="Groove" BorderWidth="1px" BackColor="#8db4e3" >Código de ruta</asp:TableCell>
                                <asp:TableCell BorderStyle="Groove" BorderWidth="1px" BackColor="#8db4e3" >Vendedor</asp:TableCell>
                                <asp:TableCell BorderStyle="Groove" BorderWidth="1px" BackColor="#8db4e3" >Prom. dif. Ped-Fac</asp:TableCell>
                                <asp:TableCell BorderStyle="Groove" BorderWidth="1px" BackColor="#8db4e3" >Prom. dif. Fac-Des</asp:TableCell>
                                <asp:TableCell BorderStyle="Groove" BorderWidth="1px" BackColor="#8db4e3" >Prom. dif. Des-Ent</asp:TableCell>
                                <asp:TableCell BorderStyle="Groove" BorderWidth="1px" BackColor="#8db4e3" >Prom. dif. Ped-Ent</asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    <%----%>
                <br />
                <%--<asp:UpdatePanel ID="updDatos" runat="server" >
                    <ContentTemplate>--%>
                        <div style="width:1000px; overflow:scroll; height:450px;" >            
                            <asp:GridView ID="grvDatos" runat="server" AutoGenerateColumns="false" Font-Size="11px" Width="2300px" HeaderStyle-BackColor="#8db4e3"
                                AlternatingRowStyle-BackColor="LightGray"
                                 >
                                <Columns>
                                    <asp:BoundField DataField="numepedi" HeaderText="N° de pedido" ItemStyle-Width="95px" />
                                    <asp:BoundField DataField="codiclie" HeaderText="Código de cliente" ItemStyle-Width="130px" />
                                    <asp:BoundField DataField="codiruta" HeaderText="Código de ruta" ItemStyle-Width="120px" />
                                    <asp:BoundField DataField="nombvend" HeaderText="Vendedor" ItemStyle-Width="150px" ItemStyle-HorizontalAlign="Left" />
                                    <asp:BoundField DataField="nombclie" HeaderText="Cliente"  ItemStyle-Width="630px" ItemStyle-HorizontalAlign="Left"/>
                                    <asp:BoundField DataField="fechaPedido" DataFormatString="{0:d}" ItemStyle-Width="125px" HeaderText="Fecha de pedido" />
                                    <asp:BoundField DataField="numedocu" DataFormatString="{0:d}" ItemStyle-Width="125px" HeaderText="N° de factura" />
                                    <asp:BoundField DataField="fechaFactura" DataFormatString="{0:d}" ItemStyle-Width="125px" HeaderText="Fecha de factura" />
                                    <asp:BoundField DataField="difPedFac" DataFormatString="{0:d}" ItemStyle-Width="125px" HeaderText="Dif. Ped-Fac" />
                                    <asp:BoundField DataField="numeguia" ItemStyle-Width="125px" HeaderText="Guía de despacho" />
                                    <asp:BoundField DataField="fechaDespacho" DataFormatString="{0:d}" ItemStyle-Width="125px" HeaderText="Fecha de despacho" />
                                    <asp:BoundField DataField="difFacDes" DataFormatString="{0:d}" ItemStyle-Width="125px" HeaderText="Dif. Fac-Des" />
                                    <asp:BoundField DataField="fechaEntrega" DataFormatString="{0:d}" ItemStyle-Width="125px" HeaderText="Fecha de entrega" />
                                    <asp:BoundField DataField="difDesEnt" DataFormatString="{0:d}" ItemStyle-Width="125px" HeaderText="Dif. Des-Ent" />
                                    <asp:BoundField DataField="dias" DataFormatString="{0:d}" ItemStyle-Width="125px" HeaderText="Dias" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    <%--</ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnConsultar" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>--%>
            </div>
<%--        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnConsultar" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>--%>
</asp:Content>