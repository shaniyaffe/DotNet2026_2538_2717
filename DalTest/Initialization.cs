using DalApi;
using DalFacade.Do;

namespace DalTest;

public static class Initialization
{
    private static IDal? s_dal;

    private static void createCustomers()
    {
        string[] names = { "דני כהן", "רונית לוי", "משה מזרחי", "שרה פרידמן", "יוסי אברהם",
                           "מיכל גולדברג", "אבי שפירא", "רחל ביטון", "דוד אזולאי", "נועה קפלן" };
        string[] addresses = { "הרצל 5 פתח תקווה", "ז'בוטינסקי 12 בני ברק", "בן יהודה 8 ירושלים", "הנשיא 3 פתח תקווה", "רבי עקיבא 20 בני ברק",
                               "יפו 40 ירושלים", "הגפן 7 פתח תקווה", "ויצמן 15 רחובות", "סוקולוב 9 חולון", "הרצל 30 אשדוד" };

        for (int i = 0; i < names.Length; i++)
        {
            Customer customer = new Customer
            {
                CustomerId = 200000001 + i,
                CustomerName = names[i],
                Address = addresses[i],
                Phone = "050-123456" + i
            };
            s_dal!.Customer.Create(customer);
        }
    }

    private static void createProducts()
    {
        string[] names = { "חלב", "לחם", "גבינה צהובה", "קפה נמס", "אורז",
                           "שמן זית", "סבון כלים", "נייר טואלט", "מיץ תפוזים", "שוקולד" };
        string[] categories = { "מוצרי חלב", "מאפים", "מוצרי חלב", "משקאות", "יבשים",
                                "שמנים", "ניקיון", "ניקיון", "משקאות", "מתוקים" };
        double[] prices = { 6.5, 12, 28, 24, 11, 35, 9, 30, 10, 8 };

        for (int i = 0; i < names.Length; i++)
        {
            Product product = new Product
            {
                ProductId = 1001 + i,
                ProductName = names[i],
                Category = categories[i],
                Price = prices[i],
                count = 20 + i * 5
            };
            s_dal!.Product.Create(product);
        }
    }

    private static void createSales()
    {
        List<Product> products = s_dal!.Product.ReadAll();

        for (int i = 0; i < 10; i++)
        {
            Product product = products[i % products.Count];
            int minCount = 2 + i % 3;

            Sale sale = new Sale
            {
                SaleId = 5001 + i,
                ProductId = product.ProductId,
                CountMinSale = minCount,
                CountAllPrice = (int)(product.Price * minCount * 0.9),
                Every = i % 2 == 0,
                dateStart = DateTime.Today.AddDays(-i),
                dateEnd = DateTime.Today.AddDays(14 - i)
            };
            s_dal!.Sale.Create(sale);
        }
    }

    public static void Initialize(IDal dal)
    {
        s_dal = dal;
        createCustomers();
        createProducts();
        createSales();
    }
}
