using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BusinessLogicLayer;

namespace BloodGroupFinderProject
{
    public partial class RegistrationFrom : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btmRegistrer_Click(object sender, EventArgs e)
        {

        }

        protected void btmRegistration_Click(object sender, EventArgs e)
        {
            Registration();
            Clear();
        }
        private void Clear()
        {
            txtmailid.Text = "";
            txtPassword.Text = "";
            txtPhNo.Text = "";
            txtUsername.Text = "";
        }
        private void Registration()
        {
            BLL bll = new BLL();
            bll.UserName = txtUsername.Text;
            bll.UserPassword = txtPassword.Text;
            bll.UserPhNo = txtPhNo.Text;
            bll.Gmailid = txtmailid.Text;
            if (Valid.CheckName(txtUsername.Text))
            {
                if (Valid.CheckPassWors(txtPassword.Text))
                {
                    if (Valid.CheckPhNo(txtPhNo.Text))
                    {
                        if (Valid.CheckEmail(txtmailid.Text))
                        {
                            int reg = bll.RegistrationUserinfo();
                            if (reg > 0)
                            {
                                ClientScript.RegisterStartupScript(this.GetType(), "alert",
     "alert('Registration Successful!');", true);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup",
          "alert('Error Occur');", true);
                            }
                        }
                        else
                        {
                            txtmailid.Text = "Enter Valid Mail Id";
                            txtmailid.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    else
                    {
                        txtPhNo.Text = "Enter Valid Mobile Number";
                        txtPhNo.ForeColor = System.Drawing.Color.Red;
                    }
                }
                else
                {
                    txtPassword.Text = "Enter Valid Password";
                    txtPassword.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                txtUsername.Text = "please Enter User Name";
                txtUsername.ForeColor = System.Drawing.Color.Red;
            }

        }

        protected void btmLoginPage_Click(object sender, EventArgs e)
        {
            Response.Redirect("LoginFrom.aspx");
        }
    }
}