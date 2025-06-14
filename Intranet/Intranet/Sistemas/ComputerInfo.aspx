<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ComputerInfo.aspx.cs" Inherits="Sistemas_ComputerInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server" >
    <div id="axmsg" onload="myLoad();"></div>
    <script type ="text/javascript">
        function myload() {
            var myAx = new ActiveXObject("ComputerInfoActiveX.ComputerInfo");
            if (myAx != null) {
                var d = document.getElementById("axmsg");
                var s = myAx.ComputerName();
                d.outerText = s;
            }
            else
                alert("NOOOO... we failed");
        }
    </script>
</asp:Content>

