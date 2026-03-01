using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BusinessLogicLayer;
using Dataacceslayer;
using System.Data;

namespace BloodGroupFinderProject
{
    public partial class WebForm5 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FIndDistrictNameDistrictName();
              
            }
        }
        private void FIndDistrictNameDistrictName()
        {
            BLL bll = new BLL();
            List<DALDonaterDetails> Name = bll.getDistrictName();
            
            if (Name != null)
            {
                foreach (DALDonaterDetails DistrictName in Name)
                {
                    string Dname = DistrictName.DonaterDistrictName;
                    DDSelectDistrictId.Items.Add(Dname);
                }
            }
        }

        protected void DDSelectDistrictId_SelectedIndexChanged(object sender, EventArgs e)
        {
          
                FindBlockName();
            
        }
        private void FindBlockName()
        {
            BLL bll = new BLL();
            bll.DonaterDistrictName = DDSelectDistrictId.Text;
            List<DALDonaterDetails> BName = bll.getBlockName();

           
            DDSelectBlockId.Items.Clear();

       
            DDSelectBlockId.Items.Add(new ListItem("--- Select Block ---", "0"));

            if (BName != null)
            {
              
                foreach (DALDonaterDetails dal in BName)
                {
                
                    DDSelectBlockId.Items.Add(dal.DonaterBlockName);
                }
            }
        }

        protected void DDSelectBlockId_SelectedIndexChanged(object sender, EventArgs e)
        {
            FindVillageName();
        }
        private void FindVillageName()
        {
            BLL bll = new BLL();
            bll.DonaterBlockName = DDSelectBlockId.Text;
            List<DALDonaterDetails> BName = bll.GetNameOfVillage();


           DDSelectVillageId.Items.Clear();


           DDSelectVillageId.Items.Add(new ListItem(" Select Village", "0"));

            if (BName != null)
            {

                foreach (DALDonaterDetails dal in BName)
                {

                    DDSelectVillageId.Items.Add(dal.DonaterVillageName);
                }
            }
        }

        protected void DDSelectVillageId_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            
                FindBloodGroupNames();
            
        }
        private void FindBloodGroupNames()
        {
            BLL bll = new BLL();
            bll.DonaterVillageName = DDSelectVillageId.SelectedItem.Text;
            List<DALDonaterDetails> BName = bll.FindBloodGroupName();


         DDSelectBloodGroupId.Items.Clear();


         DDSelectBloodGroupId.Items.Add(new ListItem("---Select Blood Group---", "0"));

            if (BName != null)
            {

                foreach (DALDonaterDetails dal in BName)
                {

                    DDSelectBloodGroupId.Items.Add(dal.DonaterBloodGroup);
                }
            }
        }

        protected void DDSelectBloodGroupId_SelectedIndexChanged(object sender, EventArgs e)
        {
            getFUllInfo();
        }

        private void getFUllInfo()
        {
            BLL bll = new BLL();

            bll.DonaterDistrictName = DDSelectDistrictId.SelectedValue;
            bll.DonaterBlockName = DDSelectBlockId.SelectedValue;
            bll.DonaterVillageName = DDSelectVillageId.SelectedValue;
            bll.DonaterBloodGroup = DDSelectBloodGroupId.SelectedValue;

            DataSet ds = bll.GetfullDetailsAboutDonater();

            if (ds != null && ds.Tables.Count > 0)
            {
                GVShowDonaterDetails.DataSource = ds.Tables[0];
                GVShowDonaterDetails.DataBind();
            }
        }

        protected void CancleButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("DashboardDetails.aspx");
        }



    }
}