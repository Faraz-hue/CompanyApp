using System.Data;
using System.Data.SqlClient;

public class CustomerDAL
{
    DbCon db = new DbCon();

    public void Insert(string name, string phone)
    {
        SqlCommand cmd = new SqlCommand(
            "INSERT INTO Customer VALUES(@n,@p)", db.GetConnection());

        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@p", phone);

        db.GetConnection().Open();
        cmd.ExecuteNonQuery();
        db.GetConnection().Close();
    }

    public DataTable GetAll()
    {
        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Customer", db.GetConnection());

        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }
    // Search customer by ID
    public DataTable Search(int id)
    {
        DataTable dt = new DataTable();

        using (SqlCommand cmd = new SqlCommand(
            "SELECT * FROM Customer WHERE CustomerId = @Id", db.GetConnection()))
        {
            cmd.Parameters.AddWithValue("@Id", id);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }

        return dt; // Will be empty if no customer found
    }
}