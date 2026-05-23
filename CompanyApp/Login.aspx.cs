using System;
using System.Data;
using System.Web.UI;

namespace CompanyApp
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblMessage.Text = ""; // Clear message on first load
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Enter both username and password.";
                return;
            }

            try
            {
                // Use the LoginBLL which internally uses LoginDAL
                LoginBLL bll = new LoginBLL();
                DataTable dt = bll.Login(username, password);

                if (dt.Rows.Count > 0)
                {
                    string role = dt.Rows[0]["Role"].ToString();

                    // Store session
                    Session["Username"] = username;
                    Session["Role"] = role;
                    Response.Redirect("Dashboard.aspx");

                    // Redirect based on role
                    switch (role)
                    {
                        case "Employee":
                            Response.Redirect("Employee.aspx");
                            break;
                        case "Customer":
                            Response.Redirect("Customer.aspx");
                            break;
                        case "Supplier":
                            Response.Redirect("Supplier.aspx");
                            break;
                        case "Admin":
                            Response.Redirect("Dashboard.aspx"); 
                            break;
                        default:
                            lblMessage.Text = "Invalid role assigned to user.";
                            break;
                    }
                }
                else
                {
                    lblMessage.Text = "Invalid username or password.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }
    }
}