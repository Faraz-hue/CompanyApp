using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CompanyApp
{
    public partial class Signup : System.Web.UI.Page
    {
        LoginBLL bll = new LoginBLL();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSignup_Click(object sender, EventArgs e)
        {
            try
            {
                bll.Signup(
                    txtUser.Text,
                    txtPass.Text,
                    ddlRole.SelectedValue
                );

                lblMsg.Text = "Signup successful! Please login.";

                // optional redirect after signup
                Response.Redirect("Login.aspx");
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Error: " + ex.Message;
            }
        }

        protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            string role = ddlRole.SelectedValue;

            lblMsg.Text = "Role selected: " + role;

            if (role == "Employee")
            {
                lblMsg.ForeColor = System.Drawing.Color.Blue;
            }
            else if (role == "Customer")
            {
                lblMsg.ForeColor = System.Drawing.Color.Green;
            }
            else if (role == "Supplier")
            {
                lblMsg.ForeColor = System.Drawing.Color.Purple;
            }
            else if (role == "Admin")
            {
                lblMsg.ForeColor = System.Drawing.Color.Purple;
            }
        }
    }
}