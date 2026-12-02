using DalApi;
using DalFacade.Do;

namespace Dal;

internal class SaleImplementation : ISale
{
    public int Create(Sale item)
    {
        int id = DataSource.Config.NextSaleId;
        
        Sale sale = item with { SaleId = id };

        DataSource.Sales.Add(sale);

        return id;
    }

    public Sale? Read(int id)
    {
        return DataSource.Sales.FirstOrDefault(s=>s!=null&&s.SaleId==id); 
    }
    public Sale? Read(Func<Sale, bool> filter)
    {
        return DataSource.Sales.FirstOrDefault(s => s != null && filter(s));
    }
    public List<Sale?> ReadAll(Func<Sale,bool>? filter=null)
    {
        
        return DataSource.Sales.Where(s => s != null && (filter == null || filter(s))).ToList();
    }

    public void Update(Sale item)
    {
        Sale? sale = Read(item.SaleId);

        if (sale == null)
        {
            throw new DalDoesNotExistException($"Sale with ID {item.SaleId} does not exist.");
        }

        DataSource.Sales.Remove(sale);
        DataSource.Sales.Add(item);
    }

    public void Delete(int id)
    {
        Sale? sale = Read(id);

        if (sale == null)
        {
            throw new DalDoesNotExistException($"Sale with ID {id} does not exist.");
        }

        DataSource.Sales.Remove(sale);
    }
}