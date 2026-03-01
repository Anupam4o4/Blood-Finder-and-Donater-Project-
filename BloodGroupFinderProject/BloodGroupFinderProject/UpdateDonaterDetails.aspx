<%@ Page Title="" Language="C#" MasterPageFile="~/Home.Master" AutoEventWireup="true" CodeBehind="UpdateDonaterDetails.aspx.cs" Inherits="BloodGroupFinderProject.WebForm4" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="UpdateDonaterDetails.css" rel="Stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="UpdateDonaterDetailsBody">
<div class="UpdatePageDeleteButtom">
<asp:Button ID="UpdateDonaterDetailsID" 
        class="UpdatedonaterDetailsCancleButtonClass" runat="server" Text="X" 
        onclick="UpdateDonaterDetailsID_Click1" Height="30px" Width="30px" />
</div>
<div class="SearchboxDiv">
<b class="SearchSlotHeading">Enter Mobile Number Here:-</b><br /><br />
 <asp:TextBox ID="txtSearchDonaterDetails" class="txtSearchDonaterDetailsClass" runat="server"></asp:TextBox><asp:Button
     ID="BtmGetDonaterDetailsId" class="btmGetDonaterdetailsClass" runat="server" 
        Text="Press Here" onclick="BtmGetDonaterDetailsId_Click" />
 <br />
 <asp:Label ID="lblMobileNumbernotFoundError" runat="server" Text=""></asp:Label>
</div>
<div class="UpdateDetailsBox">
<div class="UpdateDonaterDetailsFormHeading">
<div class="UpdateDonaterDetailsFormHeadingTitle">
<b >Update Donater Details</b>
</div>
</div>
<div class="LeftUpdateDonaterDetailsdiv">
<div  class="UpdateDonaterIddiv">
 <asp:Label ID="Label1" runat="server" Text=" Donater Id"></asp:Label>
</div>
<div class="UpdateDonaterIdTextdiv">
<asp:TextBox style="height:20px"  ID="txtUpdateDetailsDonaterId"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblUpdateDonaterDetailsIdAlert" runat="server" Text=""></asp:Label>
<div  class="UpdateDonaterNamediv">
 <asp:Label ID="leble" runat="server" Text="Full Name"></asp:Label>
</div>
<div class="UpdateDonaterNameTextdiv">
<asp:TextBox style="height:20px"  ID="txtUpdateDonaterDetailsFullName"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblUpdateDonaterDetailsFullNameAlert" runat="server" Text=""></asp:Label>

<div  class="UpdateDonaterBloodGroupdiv">
 <asp:Label ID="Label4" runat="server" Text="Blood Group"></asp:Label>
</div>
<div class="UpdateDonaterBloodGroupTextdiv">
<asp:TextBox style="height:20px"  ID="txtUpdateDonaterDetailsBloodGroup"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblUpdateDonaterDetailsBloodGroupAlert" runat="server" Text=""></asp:Label>


<div  class="UpdateDonaterGmaildiv">
 <asp:Label ID="Label8" runat="server" Text="Gmail"></asp:Label>
</div>
<div class="UpdateDonaterGmailTextdiv">
<asp:TextBox style="height:20px"  ID="txtUpdateDonaterDetailsGmail"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblUpdateDonaterDetailsGmailAlert" runat="server" Text=""></asp:Label>

<div  class="UpdateDonaterBlockNamediv">
 <asp:Label ID="Label12" runat="server" Text="Block Name"></asp:Label>
</div>
<div class="UpdateDonaterBlockNameTextdiv">
<asp:TextBox style="height:20px"  ID="txtUpdateDonaterDetailsBlockName"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblUpdateDonaterDetailsBlocknameAlert" runat="server" Text=""></asp:Label>



</div>
<div class="RightUpdateDonaterDetailsdiv">
<div  class="UpdateDonaterPhNodiv">
 <asp:Label ID="Label2" runat="server" Text="Phone Number"></asp:Label>
</div>
<div class="UpdateDonaterPHNOTextdiv">
<asp:TextBox style="height:20px"  ID="txtUpdateDonaterDetailsPhNo"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblUpdateDonaterDetailsPhNoAlert" runat="server" Text=""></asp:Label>

<div  class="UpdateDonaterAgediv">
 <asp:Label ID="Label6" runat="server" Text="Age"></asp:Label>
</div>
<div class="UpdateDonaterAgeTextdiv">
<asp:TextBox style="height:20px"  ID="txtUpdateDonaterDetailsAge"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblUpdateDonaterDetailsAgeAlert" runat="server" Text=""></asp:Label>

<div  class="UpdateDonaterDistrictNamediv">
 <asp:Label ID="Label10" runat="server" Text="District Name"></asp:Label>
</div>
<div class="UpdateDonaterDistrictNameTextdiv">
<asp:TextBox style="height:20px"  ID="txtUpdateDonaterDetailsDistrictName"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblUpdateDonaterDetailsDistrictnameAlert" runat="server" Text=""></asp:Label>


<div  class="UpdateDonaterVillageNamediv">
 <asp:Label ID="Label14" runat="server" Text="Village Name"></asp:Label>
</div>
<div class="UpdateDonaterVillageNameTextdiv">
<asp:TextBox style="height:20px"  ID="txtUpdateDonaterDetailsVIllageName"  runat="server"></asp:TextBox>
</div>
<asp:Label ID="lblUpdateDonaterDetailsVillagenameAlert" runat="server" Text=""></asp:Label>
</div>
<div class="UpdateDonaterDetailsSubmitButton">
<asp:Button ID="btmUpdateDonaterDetails" class="btmUpdateDonaterDetailsButton" 
        runat="server" Text="Submit" Height="34px" Width="105px" 
        onclick="btmUpdateDonaterDetails_Click" />
</div>
<div class="Showoutput">
<asp:Label ID="lblShowOutput" runat="server" Text=""></asp:Label>
</div>
</div>
</div>
</asp:Content>
