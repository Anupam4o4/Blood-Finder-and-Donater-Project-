<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LoginFrom.aspx.cs" Inherits="BloodGroupFinderProject.LoginFrom" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="LoginFromDesign.css" rel="Stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
    <div class="Box">
    <pre>
    <div class="Loginbox">
    <b>Login</b><br/>
     <asp:Label ID="lblusername"  runat="server" Text="User Name">User Name:-</asp:Label>
     <asp:TextBox ID="txtuserame" runat="server" Visible="true"  Height="30px" Width="204px" BorderStyle="Solid"></asp:TextBox>

     <asp:Label ID="lblpassword" runat="server" Text="Password">Password:-</asp:Label>
     <asp:TextBox ID="Txtpassword" runat="server" Visible="true"  Height="30px" Width="204px" BorderStyle="Solid"></asp:TextBox>

             <asp:Button ID="btmLogin" runat="server" Text="Login" onclick="btmLogin_Click" />



            <asp:Label ID="NoAccount" runat="server" Text="Not Have Acccout">New User?</asp:Label>  <asp:LinkButton ID="ToOpenRegistrationpage" runat="server"  onclick="ToOpenRegistrationpage_Click" ><a class="RegPageTransfer" href="RegistrationFrom.aspx">Sign up</a></asp:LinkButton>
    </div>
    </pre>
    </div>
    </form>
</body>
</html>
