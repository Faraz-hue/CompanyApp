using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CompanyApp
{
    public partial class Supplier : System.Web.UI.Page
    {
        SupplierBLL bll = new SupplierBLL();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            bll.Add(txtName.Text, txtCompany.Text);
            Clear();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);

            DataTable dt = bll.Search(id);

            if (dt.Rows.Count == 1)
            {
                txtName.Text = dt.Rows[0]["Name"].ToString();
                txtCompany.Text = dt.Rows[0]["Company"].ToString();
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
            txtCompany.Text = "";
        }
    }
}