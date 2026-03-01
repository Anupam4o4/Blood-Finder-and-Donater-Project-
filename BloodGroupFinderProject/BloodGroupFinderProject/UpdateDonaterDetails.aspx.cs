using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dataacceslayer;
using BusinessLogicLayer;
namespace BloodGroupFinderProject
{
    public partial class WebForm4 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void UpdateDonaterDetailsID_Click(object sender, EventArgs e)
        {

        }

        protected void btmUpdateDonaterDetails_Click(object sender, EventArgs e)
        {
            Update();
            Clear();
        }
        private void Clear()
        {
            txtSearchDonaterDetails.Text = "";
            txtUpdateDetailsDonaterId.Text = "";
            txtUpdateDonaterDetailsAge.Text = "";
            txtUpdateDonaterDetailsBlockName.Text = "";
            txtUpdateDonaterDetailsBloodGroup.Text = "";
            txtUpdateDonaterDetailsDistrictName.Text = "";
            txtUpdateDonaterDetailsFullName.Text = "";
            txtUpdateDonaterDetailsGmail.Text = "";
            txtUpdateDonaterDetailsPhNo.Text = "";
            txtUpdateDonaterDetailsVIllageName.Text = "";
        }
        private void Update()
        {
            BLL bll = new BLL();
            bll.DonaterId =Convert.ToInt32(txtUpdateDetailsDonaterId.Text);
            bll.DonaterName = txtUpdateDonaterDetailsFullName.Text;
            bll.DonaterPhNo = txtUpdateDonaterDetailsPhNo.Text;
            bll.DonaterBloodGroup = txtUpdateDonaterDetailsBloodGroup.Text;
            bll.DonaterAge =Convert.ToInt32( txtUpdateDonaterDetailsAge.Text);
            bll.DonaterGmail = txtUpdateDonaterDetailsGmail.Text;
            bll.DonaterDistrictName = txtUpdateDonaterDetailsDistrictName.Text;
            bll.DonaterBlockName = txtUpdateDonaterDetailsBlockName.Text;
            bll.DonaterVillageName = txtUpdateDonaterDetailsVIllageName.Text;
            if (Valid.CheckName(txtUpdateDonaterDetailsFullName.Text))
            {
                if (Valid.CheckPhNo(txtUpdateDonaterDetailsPhNo.Text))
                {
                    if (Valid.CheckGroup(txtUpdateDonaterDetailsBloodGroup .Text))
                    {
                        if (Convert.ToInt32(txtUpdateDonaterDetailsAge .Text) < 60 && Convert.ToInt32(txtUpdateDonaterDetailsAge.Text) >= 18)
                        {
                            if (Valid.CheckEmail(txtUpdateDonaterDetailsGmail .Text))
                            {
                                if (Valid.CheckName(txtUpdateDonaterDetailsDistrictName.Text))
                                {
                                    if (Valid.CheckName(txtUpdateDonaterDetailsBlockName .Text))
                                    {
                                        if (Valid.CheckName(txtUpdateDonaterDetailsVIllageName .Text))
                                        {
                                            int rowseffected = bll.UpdateInfo();
                                            if (rowseffected > 0)
                                            {
                                                lblShowOutput.Text = "Update Succesfully";
                                                lblShowOutput.ForeColor = System.Drawing.Color.Green;

                                            }
                                            else
                                            {
                                                lblShowOutput.Text = "Error Occur";
                                                lblShowOutput.ForeColor = System.Drawing.Color.Red;
                                            }
                                        }
                                        else
                                        {
                                           lblUpdateDonaterDetailsVillagenameAlert .Text = "Enter Village Name";
                                           lblUpdateDonaterDetailsVillagenameAlert.ForeColor = System.Drawing.Color.Red;
                                        }
                                    }
                                    else
                                    {
                                      lblUpdateDonaterDetailsBlocknameAlert  .Text = "Enter Block Name";
                                      lblUpdateDonaterDetailsBlocknameAlert.ForeColor = System.Drawing.Color.Red;
                                    }
                                }
                                else
                                {
                                   lblUpdateDonaterDetailsDistrictnameAlert .Text = "Enter District Name";
                                   lblUpdateDonaterDetailsDistrictnameAlert.ForeColor = System.Drawing.Color.Red;
                                }
                            }
                            else
                            {
                              lblUpdateDonaterDetailsGmailAlert .Text = "Enter a valid Gmail Id";
                              lblUpdateDonaterDetailsGmailAlert.ForeColor = System.Drawing.Color.Red;
                            }
                        }
                        else
                        {
                          lblUpdateDonaterDetailsAgeAlert .Text = "You are not able to donate blood";
                          lblUpdateDonaterDetailsAgeAlert.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    else
                    {
                      lblUpdateDonaterDetailsBloodGroupAlert.Text = "Enter A Valid Blood group";
                      lblUpdateDonaterDetailsBloodGroupAlert.ForeColor = System.Drawing.Color.Red;
                    }
                }

                else
                {
                 lblUpdateDonaterDetailsPhNoAlert.Text = "Enter Correct Mobile Number";
                 lblUpdateDonaterDetailsPhNoAlert.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
              lblUpdateDonaterDetailsFullNameAlert.Text = "Enter Your Name";
              lblUpdateDonaterDetailsFullNameAlert.ForeColor = System.Drawing.Color.Red;
            }
           

        }

        protected void UpdateDonaterDetailsID_Click1(object sender, EventArgs e)
        {
            Response.Redirect("DashboardDetails.aspx");
        }

        protected void BtmGetDonaterDetailsId_Click(object sender, EventArgs e)
        {
            Getetails();
        }
        private void Getetails()
        {
            BLL bll = new BLL();
            bll.DonaterPhNo = txtSearchDonaterDetails.Text;
            
            
                List<DALDonaterDetails> info = bll.getDonaterInfoForUpdate();
                if (info != null)
                {
                    foreach (DALDonaterDetails details in info)
                    {
                        txtUpdateDetailsDonaterId.Text = details.DonaterId.ToString();
                        txtUpdateDonaterDetailsFullName.Text = details.DonaterName;
                        txtUpdateDonaterDetailsPhNo.Text = details.DonaterPhNo;
                        txtUpdateDonaterDetailsBloodGroup.Text = details.DonaterBloodGroup;
                        txtUpdateDonaterDetailsAge.Text = details.DonaterAge.ToString();
                        txtUpdateDonaterDetailsGmail.Text = details.DonaterGmail;
                        txtUpdateDonaterDetailsDistrictName.Text = details.DonaterDistrictName;
                        txtUpdateDonaterDetailsBlockName.Text = details.DonaterBlockName;
                        txtUpdateDonaterDetailsVIllageName.Text = details.DonaterVillageName;

                    }
                }
              
            }
           
          
            
        }
    }
