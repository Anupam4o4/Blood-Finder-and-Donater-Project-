<%@ Page Title="" Language="C#" MasterPageFile="~/Home.Master" AutoEventWireup="true" CodeBehind="FindDonaterDetails.aspx.cs" Inherits="BloodGroupFinderProject.WebForm5" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="FindDonaterDetails.css" rel="Stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="FindDonaterDetailsBody">
    <div class="Cancle">
        <asp:Button ID="CancleButton" class="FindDonaterDetailsCnacleButton" 
            runat="server" Text="X" Height="30px" 
            Width="30px" onclick="CancleButton_Click" />
    </div>
<div class="DonaterComboboxChoosenDiv">
<div class="DonaterComboboxChoosenDivHeading">
<div class="DonaterComboboxChoosenDivTitle">Find Donater According to Your Need</div>
</div>
<div class="SelectDonaterDistrictdiv">
<b >Select  District</b><br />
<asp:DropDownList ID="DDSelectDistrictId" class="DDSelectDistrictClass" 
        runat="server" AppendDataBoundItems="True" AutoPostBack="True" 
        onselectedindexchanged="DDSelectDistrictId_SelectedIndexChanged">
        <asp:ListItem Text ="---Select District---" Value= "0"></asp:ListItem>
 </asp:DropDownList>

    <asp:SqlDataSource ID="SqlDataSourceFindDistrictName" runat="server" 
        ConnectionString="<%$ ConnectionStrings:dbBloodDonaterAndFinderProjectConnectionString %>" 
        SelectCommand="spGetDiatrictName" SelectCommandType="StoredProcedure">
        
    </asp:SqlDataSource>

</div>
<div class="SelectDonaterBlockdiv">
<b >Select  Block</b><br />
<asp:DropDownList ID="DDSelectBlockId" class="DDSelectBlockClass" 
        runat="server" AppendDataBoundItems="True" AutoPostBack="True" 
        onselectedindexchanged="DDSelectBlockId_SelectedIndexChanged">
        <asp:ListItem Text="---Select Block---" Value="0"></asp:ListItem>
 </asp:DropDownList>

    <asp:SqlDataSource ID="SqlDataSourceFindBlockName" runat="server" 
        ConnectionString="<%$ ConnectionStrings:dbBloodDonaterAndFinderProjectConnectionString2 %>" 
        SelectCommand="spGetBlockName" SelectCommandType="StoredProcedure">
        <SelectParameters>
            <asp:Parameter Name="DistrictName" Type="String" />
        </SelectParameters>
    </asp:SqlDataSource>

</div>
<div class="SelectDonaterVillagediv">
<b >Select  Village</b><br />
<asp:DropDownList ID="DDSelectVillageId" class="DDSelectVillageClass" 
        runat="server" 
        onselectedindexchanged="DDSelectVillageId_SelectedIndexChanged" AutoPostBack="true">
        <asp:ListItem Text="---Select Village---" Value="0"></asp:ListItem>
 </asp:DropDownList>

</div>
<div class="SelectDonaterBloodGroupdiv">
<b >Select  Blood Group</b><br />
<asp:DropDownList ID="DDSelectBloodGroupId" class="DDSelectBloodGroupClass" 
        runat="server" 
        onselectedindexchanged="DDSelectBloodGroupId_SelectedIndexChanged" AutoPostBack="true">
        <asp:ListItem Text="---Select Blood Group---" Value="0"></asp:ListItem>
 </asp:DropDownList>

</div>
</div>
<div class="ShowDonaterDetailsDiv">
<asp:GridView ID="GVShowDonaterDetails" runat="server" BorderColor="Black" 
        Width="748px">
        
    </asp:GridView>
</div>
    
</div>
</asp:Content>
