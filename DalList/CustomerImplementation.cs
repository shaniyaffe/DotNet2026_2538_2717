using DalApi;
using DalFacade.Do;
using System.Xml.Linq;

namespace Dal;

internal class CustomerImplementation : ICustomer
{
    public int Create(Customer item)
    {
        
            if (DataSource.Customers.Any(c=>c!=null&&c.CustomerId==item.CustomerId))
            {
                throw new DalAlreadyExistsException($"Customer with ID {item.CustomerId} already exists.");
            }
        

        DataSource.Customers.Add(item);
        return item.CustomerId;
    }

    public Customer? Read(int id)
    {

        return DataSource.Customers.FirstOrDefault(c => c != null && c.CustomerId == id);
    }
    public Customer? Read(Func<Customer, bool> filter)
    {
        return DataSource.Customers.FirstOrDefault(c => c != null && filter(c));
    }
    public List<Customer?> ReadAll(Func<Customer,bool>? filter=null)
    {
       return DataSource.Customers.Where(c=>c!=null&&(filter==null||filter(c))).ToList();
    }

    public void Update(Customer item)
    {
        Customer? customer = Read(item.CustomerId);

        if (customer == null)
        {
            throw new DalDoesNotExistException($"Customer with ID {item.CustomerId} does not exist.");
        }

        DataSource.Customers.Remove(customer);
        DataSource.Customers.Add(item);
    }

    public void Delete(int id)
    {
        Customer? customer = Read(id);

        if (customer == null)
        {
            throw new DalDoesNotExistException($"Customer with ID {id} does not exist.");
        }

        DataSource.Customers.Remove(customer);
    }
}