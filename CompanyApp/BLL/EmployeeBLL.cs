using System.Data;

public class EmployeeBLL
{
    EmployeeDAL dal = new EmployeeDAL();

    public void Add(string n, string e, float s)
    {
        dal.Insert(n, e, s);
    }

    public void Update(int id, string n, string e, float s)
    {
        dal.Update(id, n, e, s);
    }

    public void Delete(int id)
    {
        dal.Delete(id);
    }

    public DataTable GetAll()
    {
        return dal.GetAll();
    }

    public DataTable Search(int id)
    {
        return dal.Search(id);
    }
}