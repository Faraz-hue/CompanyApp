using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CompanyApp
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null)
                Response.Redirect("Login.aspx");

            lblWelcome.Text = "Welcome, " + Session["Username"] + " | Role: " + Session["Role"];

            string role = Session["Role"].ToString();

            // Hide buttons not allowed for this role
            btnEmployee.Visible = role == "Employee" || role == "Admin";
            btnProduct.Visible = role == "Employee" || role == "Admin";
            btnCustomer.Visible = role == "Customer" || role == "Admin";
            btnSupplier.Visible = role == "Supplier" || role == "Admin";
        }

        protected void btnEmployee_Click(object sender, EventArgs e)
        {
            Response.Redirect("Employee.aspx");
        }

        protected void btnProduct_Click(object sender, EventArgs e)
        {
            Response.Redirect("Product.aspx");
        }

        protected void btnCustomer_Click(object sender, EventArgs e)
        {
            Response.Redirect("Customer.aspx");
        }

        protected void btnSupplier_Click(object sender, EventArgs e)
        {
            Response.Redirect("Supplier.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}