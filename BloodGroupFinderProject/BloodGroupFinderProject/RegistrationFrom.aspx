<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RegistrationFrom.aspx.cs" Inherits="BloodGroupFinderProject.RegistrationFrom" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="RegistrstionDesignFrom.css" rel="Stylesheet" />
</head>
<body class="Mainbody">
    <form id="RegForm" runat="server">
     <pre>
    <div class="RegistrationForm">
    <b class="Heading">Registration</b>

      <asp:Label ID="lblUserName" runat="server" Text="Name" Font-Size="15px">Name</asp:Label>
      <asp:TextBox ID="txtUsername" Height="30px" Width="204px" BorderStyle="Solid" runat="server"></asp:TextBox>

      <asp:Label ID="lblPassword" runat="server" Text="Password" Font-Size="15px">Password</asp:Label>
      <asp:TextBox ID="txtPassword" Height="30px" Width="204px" BorderStyle="Solid" runat="server"></asp:TextBox>

      <asp:Label ID="lblPhoneNumber" runat="server" Text="Phone Number" Font-Size="15px">Phone Number</asp:Label>
      <asp:TextBox ID="txtPhNo" Height="30px" Width="204px" BorderStyle="Solid" runat="server"></asp:TextBox>

      <asp:Label ID="lblGmail" runat="server" Text="Gmail" Font-Size="15px">Gmail Id</asp:Label>
      <asp:TextBox ID="txtmailid" Height="30px" Width="204px" BorderStyle="Solid" runat="server"></asp:TextBox>
      <div class="btmDiv">
     <asp:Button ID="btmLoginPage" runat="server" Text="Login" 
              onclick="btmLoginPage_Click" /> <asp:Button ID="btmRegistration" class="Registrationbtm" runat="server" 
              Text="Register" onclick="btmRegistration_Click" />
        </div>
    </div>
  </pre>
    </form>
</body>
</html>
