<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="MultLang._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>

       

        <div class="row">
        <h1><%=GetString("Title")%></h1>
        </div>
    </main>

    <script>

       
        function GetString(key) {
            return "<%=GetString("Title")%>";
        }

        console.log(GetString("Title"));
    </script>
</asp:Content>
