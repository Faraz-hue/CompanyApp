using System.Data;
using System.Data.SqlClient;

public class EmployeeDAL
{
    DbCon db = new DbCon();

    public void Insert(string name, string email, float salary)
    {
        SqlCommand cmd = new SqlCommand(
            "INSERT INTO Employee VALUES(@n,@e,@s)", db.GetConnection());

        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@e", email);
        cmd.Parameters.AddWithValue("@s", salary);

        db.GetConnection().Open();
        cmd.ExecuteNonQuery();
        db.GetConnection().Close();
    }

    public void Update(int id, string name, string email, float salary)
    {
        SqlCommand cmd = new SqlCommand(
            "UPDATE Employee SET Name=@n,Email=@e,Salary=@s WHERE EmpId=@id", db.GetConnection());

        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@e", email);
        cmd.Parameters.AddWithValue("@s", salary);

        db.GetConnection().Open();
        cmd.ExecuteNonQuery();
        db.GetConnection().Close();
    }

    public void Delete(int id)
    {
        SqlCommand cmd = new SqlCommand(
            "DELETE FROM Employee WHERE EmpId=@id", db.GetConnection());

        cmd.Parameters.AddWithValue("@id", id);

        db.GetConnection().Open();
        cmd.ExecuteNonQuery();
        db.GetConnection().Close();
    }

    public DataTable GetAll()
    {
        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Employee", db.GetConnection());

        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public DataTable Search(int id)
    {
        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Employee WHERE EmpId=@id", db.GetConnection());

        da.SelectCommand.Parameters.AddWithValue("@id", id);

        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }
}