using System;
using System.Data;

public class CustomerBLL
{
    CustomerDAL dal = new CustomerDAL();

    // Add new customer
    public void Add(string n, string p)
    {
        dal.Insert(n, p);
    }

    // Get all customers
    public DataTable GetAll()
    {
        return dal.GetAll();
    }

    // Search customer by ID
    public DataTable Search(int id)
    {
        // Simply call DAL's Search method
        return dal.Search(id);
    }
}