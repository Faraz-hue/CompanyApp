using System.Data.SqlClient;

public class DbCon
{
    private SqlConnection con;

    public DbCon()
    {
        con = new SqlConnection(
            "Data Source=DESKTOP-1AD4B3I;Initial Catalog=CompanyDB;Integrated Security=True");
    }

    public SqlConnection GetConnection()
    {
        return con;
    }
}