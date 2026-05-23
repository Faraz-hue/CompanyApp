using System.Data;

public class SupplierBLL
{
    SupplierDAL dal = new SupplierDAL();

    public void Add(string n, string c)
    {
        dal.Insert(n, c);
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