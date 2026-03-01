using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BusinessLogicLayer;
namespace BloodGroupFinderProject
{
    public partial class LoginFrom : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btmLogin_Click(object sender, EventArgs e)
        {
            LoginNewUser();
            CLear();
        }
        private void CLear()
        {
            txtuserame.Text = "";
            Txtpassword.Text = "";
        }
        private void LoginNewUser()
        {
            BLL bll = new BLL();
            bll.UserName = txtuserame.Text;
            bll.UserPassword = Txtpassword.Text;
            if (Valid.CheckName(txtuserame.Text))
            {
                if (Valid.CheckPassWors(Txtpassword.Text))
                {
                    int log = bll.LoginInfo();
                    if (log > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "popup",
    "alert('Login Successful!'); window.location='DashBoard.aspx';", true);
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert",
    "alert('You Dont Have Account  So Registration First');", true);
                    }
                 
                }
                else
                {
                    Txtpassword.Text = "Enter Valid Password";
                }
            }
            else
            {
                txtuserame.Text = "Enter User Name";
                txtuserame.ForeColor = System.Drawing.Color.Red;
            }

        }

        protected void ToOpenRegistrationpage_Click(object sender, EventArgs e)
        {
         
        }
    }
}