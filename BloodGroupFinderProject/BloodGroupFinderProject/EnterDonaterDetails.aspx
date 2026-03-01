<%@ Page Title="" Language="C#" MasterPageFile="~/Home.Master" AutoEventWireup="true" CodeBehind="EnterDonaterDetails.aspx.cs" Inherits="BloodGroupFinderProject.WebForm2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="EnterDonaterDetails.css" rel="Stylesheet"/>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="EnterDonaterDetailsBody">
<div class="CancleButton">
    <asp:Button ID="lblCancleButton" class="EnterDonaterDetailsCancleButton" runat="server" Text="X" Height="30px" 
        onclick="lblCancleButton_Click" Width="31px" />
    
</div>
<div class="EnterDonaterDetailsForm">
<div class="EnterDonaterDetailsFormHeading">
<div class="EnterDonaterDetailsFormHeadingTitle">
<b >Enter Donater Details</b>
</div>
</div>
<div class="LeftEnterDonaterDetailsdiv">
<div  class="EnterDonaterNamediv">
 <asp:Label ID="Label1" runat="server" Text="Full Name"></asp:Label>
</div>
<div class="EnterDonaterNameTextdiv">
<asp:TextBox style="height:20px"  ID="txtEnterDonaterDetailsFullName"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblEnterDonaterDetailsFullNameAlert" runat="server" Text=""></asp:Label>

<div  class="EnterDonaterBloodGroupdiv">
 <asp:Label ID="Label4" runat="server" Text="Blood Group"></asp:Label>
</div>
<div class="EnterDonaterBloodGroupTextdiv">
<asp:TextBox style="height:20px"  ID="txtEnterDonaterDetailsBloodGroup"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblEnterDonaterDetailsBloodGroupAlert" runat="server" Text=""></asp:Label>


<div  class="EnterDonaterGmaildiv">
 <asp:Label ID="Label8" runat="server" Text="Gmail"></asp:Label>
</div>
<div class="EnterDonaterGmailTextdiv">
<asp:TextBox style="height:20px"  ID="txtEnterDonaterDetailsGmail"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblEnterDonaterDetailsGmailAlert" runat="server" Text=""></asp:Label>

<div  class="EnterDonaterBlockNamediv">
 <asp:Label ID="Label12" runat="server" Text="Block Name"></asp:Label>
</div>
<div class="EnterDonaterBlockNameTextdiv">
<asp:TextBox style="height:20px"  ID="txtEnterDonaterDetailsBlockName"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblEnterDonaterDetailsBlocknameAlert" runat="server" Text=""></asp:Label>



</div>
<div class="RightEnterDonaterDetailsdiv">
<div  class="EnterDonaterPhNodiv">
 <asp:Label ID="Label2" runat="server" Text="Phone Number"></asp:Label>
</div>
<div class="EnterDonaterPHNOTextdiv">
<asp:TextBox style="height:20px"  ID="txtEnterDonaterDetailsPhNo"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblEnterDonaterDetailsPhNoAlert" runat="server" Text=""></asp:Label>

<div  class="EnterDonaterAgediv">
 <asp:Label ID="Label6" runat="server" Text="Age"></asp:Label>
</div>
<div class="EnterDonaterAgeTextdiv">
<asp:TextBox style="height:20px"  ID="txtEnterDonaterDetailsAge"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblEnterDonaterDetailsAgeAlert" runat="server" Text=""></asp:Label>

<div  class="EnterDonaterDistrictNamediv">
 <asp:Label ID="Label10" runat="server" Text="District Name"></asp:Label>
</div>
<div class="EnterDonaterDistrictNameTextdiv">
<asp:TextBox style="height:20px"  ID="txtEnterDonaterDetailsDistrictName"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblEnterDonaterDetailsDistrictnameAlert" runat="server" Text=""></asp:Label>


<div  class="EnterDonaterVillageNamediv">
 <asp:Label ID="Label14" runat="server" Text="Village Name"></asp:Label>
</div>
<div class="EnterDonaterVillageNameTextdiv">
<asp:TextBox style="height:20px"  ID="txtEnterDonaterDetailsVIllageName"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblEnterDonaterDetailsVillagenameAlert" runat="server" Text=""></asp:Label>
</div>
<div class="EnterDonaterDetailsSubmitButton">
<asp:Button ID="btmEnterDonaterDetails" class="btmEnterDonaterDetailsButton" 
        runat="server" Text="Submit" Height="34px" Width="105px" 
        onclick="btmEnterDonaterDetails_Click" />
</div>
<div class="Showoutput">
<asp:Label ID="lblShowOutput" runat="server" Text=""></asp:Label>
</div>
</div>
    
</div>
</asp:Content>
