<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="DesempeñoEmpacadoresPS.aspx.cs" Inherits="Operaciones_Poliestireno_Consultas_DesempeñoEmpacadoresPS" %>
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
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow runat="server" >
            <asp:TableCell runat="server" BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell runat="server" BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow runat="server">
            <asp:TableCell runat="server" BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell runat="server" BorderWidth="1px" VerticalAlign="Top" >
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
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:UpdatePanel ID="updProduccion" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblEmpacadores" runat="server" CellSpacing="0" HorizontalAlign="Center" Font-Size="13px" >
                <asp:TableRow runat="server" >
                    <asp:TableCell runat="server" ></asp:TableCell>
                    <asp:TableCell runat="server" Text="EFICACIA" HorizontalAlign="Center" ColumnSpan="6" BackColor="#c5d9f1" BorderWidth="1px" ></asp:TableCell>
                    <asp:TableCell runat="server" ></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow runat="server" BackColor="#00b0f0" >
                    <asp:TableCell runat="server" Text="EMPACADORA" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                    <asp:TableCell runat="server" HorizontalAlign="Center" BorderWidth="1px" >
                        <asp:LinkButton ID="lnkSemana1" runat="server" OnClick="lnkSemana_Click" CommandArgument="1" Text="SEMANA 1" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell runat="server" HorizontalAlign="Center" BorderWidth="1px" >
                        <asp:LinkButton ID="lnkSemana2" runat="server" OnClick="lnkSemana_Click" CommandArgument="2" Text="SEMANA 2" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell runat="server" HorizontalAlign="Center" BorderWidth="1px" >
                        <asp:LinkButton ID="lnkSemana3" runat="server" OnClick="lnkSemana_Click" CommandArgument="3" Text="SEMANA 3" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell runat="server" HorizontalAlign="Center" BorderWidth="1px" >
                        <asp:LinkButton ID="lnkSemana4" runat="server" OnClick="lnkSemana_Click" CommandArgument="4" Text="SEMANA 4" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell runat="server" HorizontalAlign="Center" BorderWidth="1px" >
                        <asp:LinkButton ID="lnkSemana5" runat="server" OnClick="lnkSemana_Click" CommandArgument="5" Text="SEMANA 5" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell runat="server" HorizontalAlign="Center" BorderWidth="1px" >
                        <asp:LinkButton ID="lnkMes" runat="server" OnClick="lnkSemana_Click" CommandArgument="6" Text="MES" ></asp:LinkButton>
                    </asp:TableCell>
                    <asp:TableCell runat="server" Text="OBSERVACION" HorizontalAlign="Center" BorderWidth="1px" ></asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <br />
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
            <ajax:ModalPopupExtender ID="modSemanaEmpacador" runat="server" PopupControlID="pnlSemanaEmpacador" TargetControlID="btn" CancelControlID="tblSemanaEmpacador" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Button ID="btn" runat="server" BackColor="White" BorderStyle="None" />
            <asp:Panel ID="pnlSemanaEmpacador" runat="server" BackColor="White" >
                &nbsp;&nbsp;
                <asp:Label ID="lblEmpacadora" runat="server" Font-Size="13px" ></asp:Label>
                &nbsp;&nbsp;
                <asp:Label ID="lblSemana" runat="server" Font-Size="13px" ></asp:Label>
                <br />
                <asp:Table ID="tblSemanaEmpacador" runat="server" Font-Size="13px" CellSpacing="0" >

                </asp:Table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>