<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Existencia.aspx.cs" Inherits="Inventario_ProductosTerminados_Existencia" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        function enterToTab() {
            if (window.event.KeyCode == 13) {
                window.event.KeyCode = 9;
            }
        }

        function txtCantidad_Blur(sender) {
            alert(sender);
        }
    </script>
    <ajax:TabContainer ID="tabExistenciaDeProductoTerminado" runat="server" >
        <ajax:TabPanel ID="tabAlmacen01" runat="server" HeaderText="Almacen01" >
            <ContentTemplate>
                <table oninit="txtCantidad_Blur(sender)">
                    <tr><td></td></tr>
                </table>
                <asp:Table ID="tblAmlmacen01" runat="server" CellSpacing="0" HorizontalAlign="Center" BackColor="#e0e0e0" >
                    <asp:TableRow>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell>
                            <asp:Table ID="Table1" runat="server" CellSpacing="0" onshow="txtCantidad_Blur(sender)" >
                                <asp:TableRow ><asp:TableCell Height="25px" Width="150px" BorderWidth="1px" BorderColor="Transparent" ></asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell Height="25px" Width="150px" BorderWidth="1px" BorderColor="Transparent" ></asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell Height="25px" Width="150px" BorderWidth="1px" BorderColor="Transparent" ></asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell Height="25px" Width="150px" BorderWidth="1px" BorderColor="Transparent" ></asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell Height="25px" Width="150px" ></asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo01" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" VerticalAlign="Top" >
                                    <%--<div id="pnlP1E01" runat="server" style="height: 16px; width: 16px; border-width: 1px; border-style: groove; border-color: black; background-color: orange; position: absolute;" oninit="txtCantidad_Blur(this)" ></div>--%>

                                    <input id="Text1" runat="server" onblur="txtCantidad_Blur(this)" />
                                    <asp:Panel ID="pnlP1E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 338px; left: 255px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP2E01" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 348px; left: 255px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP1E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 338px; left: 272px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP2E02" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 348px; left: 272px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP1E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 338px; left: 289px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP2E03" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 348px; left: 289px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP1E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 338px; left: 306px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP2E04" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 348px; left: 306px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP1E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 338px; left: 323px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP2E05" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 348px; left: 323px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP1E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 338px; left: 340px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP2E06" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 348px; left: 340px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP1E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 338px; left: 357px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP2E07" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 348px; left: 357px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP1E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 338px; left: 374px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP2E08" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 348px; left: 374px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP1E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Orange" style="top: 338px; left: 391px; position: absolute;" ></asp:Panel>
                                    <asp:Panel ID="pnlP2E09" runat="server" Height="16px" Width="16px" BorderWidth="1px" BackColor="Blue" style="top: 348px; left: 391px; position: absolute;" ></asp:Panel>
                                               </asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo02" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo02</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo03" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo03</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo04" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo04</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo05" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo05</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo06" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo06</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo07" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo07</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo08" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo08</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo09" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo09</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo10" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo10</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo11" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo11</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo12" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo12</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo13" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo13</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo14" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo14</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo15" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo15</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo16" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo16</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo17" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo17</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo18" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo18</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo19" runat="server" Height="25px" Width="150px" BorderWidth="1px" BorderColor="LightGray" >Pasillo19</asp:TableCell></asp:TableRow>
                            </asp:Table>
                        </asp:TableCell>
                        <asp:TableCell Width="100px"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Table ID="tblPasillo02" runat="server" CellSpacing="0" >
                                <asp:TableRow ><asp:TableCell ID="tcPasillo20" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo20</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo21" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo21</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo22" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo22</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo23" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo23</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo24" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo24</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo25" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo25</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo26" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo26</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo27" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo27</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo28" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo28</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo29" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo29</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo30" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo30</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo31" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo31</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo32" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo32</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo33" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo33</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo34" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo34</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo35" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo35</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo36" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo36</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo37" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo37</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo38" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo38</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo39" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo39</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo40" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo40</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo41" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo41</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo42" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo42</asp:TableCell></asp:TableRow>
                                <asp:TableRow ><asp:TableCell ID="tcPasillo43" runat="server" Height="25px" Width="225px" BorderWidth="1px" BorderColor="LightGray" >Pasillo43</asp:TableCell></asp:TableRow>
                            </asp:Table>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                    
                <%--<table id="tblAlmacen01" runat="server" style="margin: auto; background-color: #e0e0e0;" >
                    <tr>
                        <td id="celda0" runat="server" ></td>
                        <td id="celda1" runat="server" >
                            
                        </td>
                        <td id="celda2" runat="server" style="width:100px;" ></td>
                        <td id="celda3" runat="server" >
                            
                        </td>
                    </tr>
                </table>--%>
            </ContentTemplate>
        </ajax:TabPanel>
    </ajax:TabContainer>
    
</asp:Content>

