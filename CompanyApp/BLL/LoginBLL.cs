using System.Data;

public class LoginBLL
{
    LoginDAL dal = new LoginDAL();

    public DataTable Login(string u, string p)
    {
        return dal.Login(u, p);
    }

    public void Signup(string u, string p, string r)
    {
        dal.Signup(u, p, r);
    }
}