using DalApi;
using DalFacade.Do;

namespace Dal;
internal class ProductImplementation : IProduct
{
    public int Create(Product item)
    {
        int id = DataSource.Config.NextProductId;
        Product product = item with { ProductId = id };

        DataSource.Products.Add(product);

        return id;
    }

    public Product? Read(int id)
    {
       return DataSource.Products.FirstOrDefault(p => p != null && p.ProductId == id);
    }
    public Product? Read(Func<Product, bool> filter)
    {
        return DataSource.Products
            .FirstOrDefault(p => p != null && filter(p));
    }
    public List<Product?> ReadAll(Func<Product,bool>? filter=null)
    {

       return DataSource.Products.Where(p=>p!=null&&(filter==null||filter(p))).ToList();
    }
    
    public void Update(Product item)
    {
        Product? product = Read(item.ProductId);

        if (product == null)
        {
            throw new DalDoesNotExistException($"product with ID ={item.ProductId} does not exist.");
        }

        DataSource.Products.Remove(product);
        DataSource.Products.Add(item);
    }

    public void Delete(int id)
    {
        Product? product = Read(id);

        if (product == null)
        {
            throw new DalDoesNotExistException($"product with id={id} doesnt exist");
        }

            DataSource.Products.Remove(product);
    }
}