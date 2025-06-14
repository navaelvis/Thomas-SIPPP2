<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProgramaMensualProductoMaquinaPS.aspx.cs" Inherits="Operaciones_Poliestireno_Programas_de_produccion_ProgramaMensualProductoMaquinaPS" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" CellPadding="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White"  ><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" Font-Size="11px" OnSelectedIndexChanged="drpMes_SelectedIndexChanged" AutoPostBack="true" >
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
            <asp:TableCell>
                <asp:Button ID="btnConsultar" runat="server" Text="Consultar" Font-Size="11px" OnClick="btnConsultar_Click" />
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:UpdatePanel ID="updProgramaMensual" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblProgramaMensual" runat="server" HorizontalAlign="Center" CellSpacing="0" BorderWidth="2px" Font-Size="13px" CellPadding="0" >
                <asp:TableRow>
                    <asp:TableCell></asp:TableCell>
                    <asp:TableCell ColumnSpan="5" BackColor="#c5d9f1" Text="Programa de producción " HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                    <asp:TableCell Visible="false" ></asp:TableCell>
                    <asp:TableCell ColumnSpan="5" BackColor="#c5d9f1" Text="Asignación de empacadoras" HorizontalAlign="Center" BorderWidth="1px" Visible="false" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow BackColor="#00b0f0" >
                    <asp:TableCell HorizontalAlign="Center" BorderWidth="1px" >Referencia</asp:TableCell>
                    <asp:TableCell Text="Semana 1<br />" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                    <asp:TableCell Text="Semana 2<br />" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                    <asp:TableCell Text="Semana 3<br />" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                    <asp:TableCell Text="Semana 4<br />" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                    <asp:TableCell Text="Semana 5<br />" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                    <asp:TableCell Text="Total" ForeColor="Black" BackColor="#c5d9f1" HorizontalAlign="Center" BorderWidth="1px" Width="60px" ></asp:TableCell>
                    <asp:TableCell Text="Semana 1<br />T1 T2 T3" HorizontalAlign="Center" BorderWidth="1px" Visible="false" ></asp:TableCell>
                    <asp:TableCell Text="Semana 2<br />T1 T2 T3" HorizontalAlign="Center" BorderWidth="1px" Visible="false" ></asp:TableCell>
                    <asp:TableCell Text="Semana 3<br />T1 T2 T3" HorizontalAlign="Center" BorderWidth="1px" Visible="false" ></asp:TableCell>
                    <asp:TableCell Text="Semana 4<br />T1 T2 T3" HorizontalAlign="Center" BorderWidth="1px" Visible="false" ></asp:TableCell>
                    <asp:TableCell Text="Semana 5<br />T1 T2 T3" HorizontalAlign="Center" BorderWidth="1px" Visible="false" ></asp:TableCell>
                    <asp:TableCell Text="Kg. PS requeridos" ForeColor="Black" BackColor="#c5d9f1" HorizontalAlign="Center" BorderWidth="1px" Width="100px" ></asp:TableCell>
                    <asp:TableCell Text="Kg. Polipropileno requeridos" ForeColor="Black" BackColor="#c5d9f1" HorizontalAlign="Center" BorderWidth="1px" Width="100px" ></asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <br />
            <asp:Button ID="btnGuardarProgramaMensual" runat="server" Text="Guardar programa" Font-Size="12px" OnClick="btnGuardarProgramaMensual_Click" />
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
            <ajax:ModalPopupExtender ID="modMaquinas" runat="server" CancelControlID="lstMaquinas" PopupControlID="pnlMaquinas" TargetControlID="btn" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Button ID="btn" runat="server" BackColor="White" BorderStyle="None" />
            <asp:Panel ID="pnlMaquinas" runat="server" BackColor="White" HorizontalAlign="Center" >
                <asp:ListBox ID="lstMaquinas" runat="server" OnSelectedIndexChanged="lstMaquinas_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>