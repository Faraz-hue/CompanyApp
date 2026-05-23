using System.Data;
using System.Data.SqlClient;

public class LoginDAL
{
    DbCon db = new DbCon();

    public DataTable Login(string user, string pass)
    {
        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Users WHERE Username=@u AND Password=@p",
            db.GetConnection());

        da.SelectCommand.Parameters.AddWithValue("@u", user);
        da.SelectCommand.Parameters.AddWithValue("@p", pass);

        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public void Signup(string user, string pass, string role)
    {
        SqlCommand cmd = new SqlCommand(
            "INSERT INTO Users VALUES(@u,@p,@r)", db.GetConnection());

        cmd.Parameters.AddWithValue("@u", user);
        cmd.Parameters.AddWithValue("@p", pass);
        cmd.Parameters.AddWithValue("@r", role);

        db.GetConnection().Open();
        cmd.ExecuteNonQuery();
        db.GetConnection().Close();
    }
}