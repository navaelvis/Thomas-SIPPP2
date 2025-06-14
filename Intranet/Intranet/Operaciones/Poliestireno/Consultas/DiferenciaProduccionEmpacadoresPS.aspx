<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="DiferenciaProduccionEmpacadoresPS.aspx.cs" Inherits="Operaciones_Poliestireno_Consultas_DiferenciaProduccionEmpacadoresPS" %>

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
    <asp:Table ID="tblParameters" runat="server" Font-Names="Consolas" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow >
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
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
        </asp:TableRow>
    </asp:Table>
    <br />
    <asp:Button ID="btnConsultar" Text="Consultar" runat="server" OnClick="btnConsultar_Click" Font-Size="11px" />
    <asp:UpdatePanel ID="updProduccion" runat="server" >
        <ContentTemplate>
            <div style="height:500px; overflow:scroll;" >
                <asp:GridView ID="grvProduccion" runat="server" AutoGenerateColumns="false" HorizontalAlign="Center" Font-Size="12px" >
                    <AlternatingRowStyle BackColor="WhiteSmoke" />
                    <HeaderStyle BackColor="#8db4e3" />
                    <Columns>
                        <asp:BoundField DataField="fecha" DataFormatString="{0:d}" HeaderText="Fecha" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="turno" HeaderText="Turno" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="maquina" HeaderText="Máquina" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="produccion" HeaderText="Produccion" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="empacadores" HeaderText="&#8721; Producción Empacadores" HeaderStyle-Wrap="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="diferencia" HeaderText="Diferencia" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                    </Columns>
                </asp:GridView>
            </div>
            <%--<asp:Table ID="tblProducicon" runat="server" HorizontalAlign="Center" CellSpacing="0" >
                <asp:TableRow BackColor="#8db4e3" >
                    <asp:TableCell>Fecha</asp:TableCell>
                    <asp:TableCell>Turno</asp:TableCell>
                    <asp:TableCell>Máquina</asp:TableCell>
                    <asp:TableCell>Producción</asp:TableCell>
                    <asp:TableCell>&#8721; Producción<br />Empacadores</asp:TableCell>
                    <asp:TableCell>Diferencia</asp:TableCell>
                </asp:TableRow>
            </asp:Table>--%>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

