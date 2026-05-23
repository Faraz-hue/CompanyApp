using System;
using System.Data;
using System.Data.SqlClient;

public class SupplierDAL
{
    DbCon db = new DbCon();

    public void Insert(string name, string company)
    {
        SqlCommand cmd = new SqlCommand(
            "INSERT INTO Supplier VALUES(@n,@c)", db.GetConnection());

        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@c", company);

        db.GetConnection().Open();
        cmd.ExecuteNonQuery();
        db.GetConnection().Close();
    }

    public DataTable GetAll()
    {
        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Supplier", db.GetConnection());

        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    internal DataTable Search(int id)
    {
        DataTable dt = new DataTable();

        using (SqlCommand cmd = new SqlCommand(
            "SELECT * FROM Supplier WHERE SupplierId = @Id", db.GetConnection()))
        {
            cmd.Parameters.AddWithValue("@Id", id);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt); // Fill DataTable with search result
        }

        return dt; // Will be empty if no supplier found
    }
}