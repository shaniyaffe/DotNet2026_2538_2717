using Dal;
using DalApi;
using DalFacade.Do;

namespace DalTest;

internal class Program
{
    private static readonly IDal s_dal=new DalList();

    private static Product AskProduct(int code=0)
    {
        Console.Write("Enter product name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Enter category: ");
        string category = Console.ReadLine() ?? "";
        Console.Write("Enter price: ");
        double.TryParse(Console.ReadLine(), out double price);
        Console.Write("Enter count in stock: ");
        int.TryParse(Console.ReadLine(), out int count);

        return new Product
        {
            ProductName=name,
            ProductId = code,
            Category = category,
            Price = price,
            count = count
        };
    }
    private static Sale AskSale(int code=0)
    {
        Console.Write("Enter product id: ");
        int.TryParse(Console.ReadLine(), out int productId);
        Console.Write("Enter minimum count for sale: ");
        int.TryParse(Console.ReadLine(), out int countMin);
        Console.Write("Enter total price: ");
        int.TryParse(Console.ReadLine(), out int allPrice);
        Console.Write("Every (true/false): ");
        bool.TryParse(Console.ReadLine(), out bool every);
        Console.Write("Enter start date: ");
        DateTime.TryParse(Console.ReadLine(), out DateTime start);
        Console.Write("Enter end date: ");
        DateTime.TryParse(Console.ReadLine(),out DateTime end);

        return new Sale
        {
            SaleId = code,
            ProductId = productId,
            CountMinSale = countMin,
            CountAllPrice = allPrice,
            Every = every,
            dateStart = start,
            dateEnd = end
        };
    }
    private static Customer AskCustomer(int identity = 0)
    {
        if (identity == 0)
        {
            Console.Write("Enter customer id: ");
            int.TryParse(Console.ReadLine(), out identity);
        }
        Console.Write("Enter name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Enter address: ");
        string address = Console.ReadLine() ?? "";
        Console.Write("Enter phone: ");
        string phone = Console.ReadLine() ?? "";

        return new Customer
        {
            CustomerId= identity,
            CustomerName= name,
            Address= address,
            Phone= phone
        };
    }

    private static void AddProduct() { 
        Product product =AskProduct();
        int id=s_dal.Product.Create(product);
        Console.WriteLine($"Product created with id {id}");
    }
    private static void AddSale() {
         Sale sale =AskSale();
        int id=s_dal.Sale.Create(sale);
        Console.WriteLine($"Sale created with id {id}");
    }
    private static void AddCustomer() {
        Customer customer =AskCustomer();
        int id=s_dal.Customer.Create(customer);
        Console.WriteLine($"Customer created with id {id}");
    }

    private static void UpdateProduct() {
        Console.Write("Enter product id to update: ");
        int.TryParse(Console.ReadLine(),out int id);
        s_dal.Product.Update(AskProduct(id));
    }
    private static void UpdateSale() {
        Console.Write("Enter Sale id to update: ");
        int.TryParse (Console.ReadLine(),out int id);
        s_dal.Sale.Update(AskSale(id));
    }
    private static void UpdateCustomer() {
        Console.Write("Enter Customer id to update: ");
        int.TryParse(Console.ReadLine(), out int id);
        s_dal.Customer.Update(AskCustomer(id));
    }

    private static void Read<T>(ICrud<T> crud) {
        Console.Write("Enter id: ");
        int.TryParse(Console.ReadLine(), out int id);
        Console.WriteLine(crud.Read(id));
    }
    private static void ReadAll<T>(ICrud<T> crud,Func<T,bool>?filter=null) {
        foreach (T? item in crud.ReadAll(filter))
            Console.WriteLine(item);
    }
    private static void Delete<T>(ICrud<T> crud) {
        Console.WriteLine("Enter id: ");
        int.TryParse(Console.ReadLine(),out int id);
        crud.Delete(id);
    }

    public static int PrintMainMenu()
    {
        Console.WriteLine("Main Menu");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Product");
        Console.WriteLine("2. Sale");
        Console.WriteLine("3. Customer");
        int.TryParse(Console.ReadLine(), out int choice);
        return choice;
    }
    public static int PrintSubMenu(string item)
    {
        Console.WriteLine($"{item} Menu");
        Console.WriteLine("0. Back to Main Menu");
        Console.WriteLine($"1. Add {item}");
        Console.WriteLine($"2. Read {item}");
        Console.WriteLine($"3. Read all {item}s");
        Console.WriteLine($"4. Update {item}");
        Console.WriteLine($"5. Delete {item}");
        int.TryParse(Console.ReadLine(), out int choice);
        return choice;
    }

    private static void ProductMenu()
    {
        int choice;
        while ((choice = PrintSubMenu("Product")) != 0)
        {
            switch (choice)
            {
                case 1:
                    AddProduct();
                    break;
                case 2:
                    Read(s_dal.Product);
                    break;
                case 3:
                    ReadAll(s_dal.Product);
                    break;
                case 4:
                    UpdateProduct();
                    break;
                case 5:
                    Delete(s_dal.Product);
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
    private static void SaleMenu()
    {
        int choice;
        while ((choice = PrintSubMenu("Sale")) != 0)
        {
            switch (choice)
            {
                case 1:
                    AddSale();
                    break;
                case 2:
                    Read(s_dal.Sale);
                    break;
                case 3:
                    ReadAll(s_dal.Sale);
                    break;
                case 4:
                    UpdateSale();
                    break;
                case 5:
                    Delete(s_dal.Sale);
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
    private static void CustomerMenu()
    {
        int choice;
        while ((choice = PrintSubMenu("Customer")) != 0)
        {
            switch (choice)
            {
                case 1:
                    AddCustomer();
                    break;
                case 2:
                    Read(s_dal.Customer);
                    break;
                case 3:
                    ReadAll(s_dal.Customer);
                    break;
                case 4:
                    UpdateCustomer();
                    break;
                case 5:
                    Delete(s_dal.Customer);
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
   
    private static void Main(string[] args)
    {
        try
        {
            Initialization.Initialize(s_dal);
            Console.WriteLine("Data initialization completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }

        int choice;
        while ((choice = PrintMainMenu()) != 0)
        {
            try
            {
                switch (choice)
                {
                    case 1:
                        ProductMenu();
                        break;
                    case 2:
                        SaleMenu();
                        break;
                    case 3:
                        CustomerMenu();
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
            catch (DalDoesNotExistException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (DalAlreadyExistsException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
       
    
