using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;

public class ProductDAL
{
    DbCon db = new DbCon();

    public void Insert(string name, float price)
    {
        SqlCommand cmd = new SqlCommand(
            "INSERT INTO Product VALUES(@n,@p)", db.GetConnection());

        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@p", price);

        db.GetConnection().Open();
        cmd.ExecuteNonQuery();
        db.GetConnection().Close();
    }

    public DataTable GetAll()
    {
        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Product", db.GetConnection());

        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    internal DataTable Search(int id)
    {
        // Query to search by ID
        string query = "SELECT * FROM Product WHERE ProductId = @ProductId";

        using (SqlCommand cmd = new SqlCommand(query, db.GetConnection()))
        {
            cmd.Parameters.AddWithValue("@ProductId", id);

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt; // Returns either empty DataTable or with the matching record
            }

        }
    }
}