using System.Data;

public class ProductBLL
{
    ProductDAL dal = new ProductDAL();

    public void Add(string n, float p)
    {
        dal.Insert(n, p);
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