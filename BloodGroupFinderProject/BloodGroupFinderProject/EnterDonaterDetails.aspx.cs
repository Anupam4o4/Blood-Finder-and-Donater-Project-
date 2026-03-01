using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BusinessLogicLayer;

namespace BloodGroupFinderProject
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btmEnterDonaterDetails_Click(object sender, EventArgs e)
        {
            InsertDonater();
            Clear();
        }
        private void InsertDonater()
        {
            BLL bll = new BLL();
            bll.DonaterName = txtEnterDonaterDetailsFullName.Text;
            bll.DonaterPhNo = txtEnterDonaterDetailsPhNo.Text;
            bll.DonaterBloodGroup = txtEnterDonaterDetailsBloodGroup.Text;
            bll.DonaterAge =Convert.ToInt32( txtEnterDonaterDetailsAge.Text);
            bll.DonaterGmail = txtEnterDonaterDetailsGmail.Text;
            bll.DonaterDistrictName = txtEnterDonaterDetailsDistrictName.Text;
            bll.DonaterBlockName = txtEnterDonaterDetailsBlockName.Text;
            bll.DonaterVillageName = txtEnterDonaterDetailsVIllageName.Text;
            if (Valid.CheckName(txtEnterDonaterDetailsFullName.Text))
            {
                if (Valid.CheckPhNo(txtEnterDonaterDetailsPhNo.Text))
                {
                    if (Valid.CheckGroup(txtEnterDonaterDetailsBloodGroup.Text))
                    {
                        if (Convert.ToInt32(txtEnterDonaterDetailsAge.Text) < 60 && Convert.ToInt32( txtEnterDonaterDetailsAge.Text)>=18)
                        {
                            if (Valid.CheckEmail(txtEnterDonaterDetailsGmail.Text))
                            {
                                if (Valid.CheckName(txtEnterDonaterDetailsDistrictName.Text))
                                {
                                    if (Valid.CheckName(txtEnterDonaterDetailsBlockName.Text))
                                    {
                                        if (Valid.CheckName(txtEnterDonaterDetailsVIllageName.Text))
                                        {
                                            int rowseffected = bll.InsertNewDonater();
                                            if (rowseffected > 0)
                                            {
                                                lblShowOutput.Text = "Insert Succesfully";
              
                                            }
                                            else
                                            {
                                                lblShowOutput.Text = "Error Occur";
                                            }
                                        }
                                        else
                                        {
                                            lblEnterDonaterDetailsVillagenameAlert.Text = "Enter Village Name";
                                        }
                                    }
                                    else
                                    {
                                        lblEnterDonaterDetailsBlocknameAlert.Text = "Enter Block Name";
                                    }
                                }
                                else
                                {
                                    lblEnterDonaterDetailsDistrictnameAlert.Text = "Enter District Name";
                                }
                            }
                            else
                            {
                                lblEnterDonaterDetailsGmailAlert.Text = "Enter a valid Gmail Id";
                            }
                        }
                        else
                        {
                            lblEnterDonaterDetailsAgeAlert.Text = "You are not able to donate blood";
                        }
                    }
                    else
                    {
                        lblEnterDonaterDetailsBloodGroupAlert.Text = "Enter A Valid Blood group";
                    }
                }

                else
                {
                    lblEnterDonaterDetailsPhNoAlert.Text = "Enter Correct Mobile Number";
                }
            }
            else
            {
                lblEnterDonaterDetailsFullNameAlert.Text = "Enter Your Name";
            }
        }

        protected void lblCancleButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("DashboardDetails.aspx");
        }
        private void Clear()
        {
            txtEnterDonaterDetailsAge.Text = "";
            txtEnterDonaterDetailsBlockName.Text = "";
            txtEnterDonaterDetailsBloodGroup.Text = "";
            txtEnterDonaterDetailsDistrictName.Text = "";
            txtEnterDonaterDetailsFullName.Text = "";
            txtEnterDonaterDetailsGmail.Text = "";
            txtEnterDonaterDetailsPhNo.Text = "";
            txtEnterDonaterDetailsVIllageName.Text = "";
        }
    }
}