using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CompanyApp
{
    public partial class Employee : System.Web.UI.Page
    {
        EmployeeBLL bll = new EmployeeBLL();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            bll.Add(txtName.Text, txtEmail.Text, float.Parse(txtSalary.Text));
            Clear();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            // Clear previous messages
            lblMessage.Text = "";
            lblMessage.ForeColor = System.Drawing.Color.Red;

            // Validate Employee ID
            if (!int.TryParse(txtId.Text.Trim(), out int empId))
            {
                lblMessage.Text = "Please enter a valid numeric Employee ID.";
                txtId.Focus();
                return;
            }

            // Validate Name
            string name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                lblMessage.Text = "Name cannot be empty.";
                txtName.Focus();
                return;
            }

            // Validate Email
            string email = txtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                lblMessage.Text = "Email cannot be empty.";
                txtEmail.Focus();
                return;
            }

            // Optional: basic email format check
            if (!email.Contains("@") || !email.Contains("."))
            {
                lblMessage.Text = "Enter a valid Email address.";
                txtEmail.Focus();
                return;
            }

            // Validate Salary
            if (!float.TryParse(txtSalary.Text.Trim(), out float salary))
            {
                lblMessage.Text = "Please enter a valid numeric Salary.";
                txtSalary.Focus();
                return;
            }

            try
            {
                // Call BLL Update method
                bll.Update(empId, name, email, salary);

                lblMessage.Text = "Employee record updated successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;

                // Clear input fields after successful update
                Clear();
            }
            catch (Exception ex)
            {
                // Handle unexpected errors
                lblMessage.Text = "Error updating employee: " + ex.Message;
            }

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            // Clear previous messages
            lblMessage.Text = "";
            lblMessage.ForeColor = System.Drawing.Color.Red;

            // Validate Employee ID
            if (!int.TryParse(txtId.Text.Trim(), out int empId))
            {
                lblMessage.Text = "Please enter a valid numeric Employee ID.";
                txtId.Focus();
                return;
            }

            try
            {
                // Call BLL delete method
                bll.Delete(empId);

                lblMessage.Text = "Employee record deleted successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;

                // Clear input fields after successful delete
                Clear();
            }
            catch (Exception ex)
            {
                // Handle unexpected errors
                lblMessage.Text = "Error deleting employee: " + ex.Message;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = bll.Search(int.Parse(txtId.Text));

            if (dt.Rows.Count == 1)
            {
                txtName.Text = dt.Rows[0]["Name"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                txtSalary.Text = dt.Rows[0]["Salary"].ToString();
            }
            else
            {
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        protected void btnViewAll_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = bll.GetAll();
            GridView1.DataBind();
        }

        private void Clear()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtSalary.Text = "";
        }
    }
}