namespace SoloBrandsCatalog.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Image { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public class Category
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class StoreSettings
{
    public string StoreName { get; set; } = string.Empty;
    public string StoreDescription { get; set; } = string.Empty;
    public string LogoText { get; set; } = string.Empty;
    public string LogoColor { get; set; } = string.Empty;
    public string BannerImage { get; set; } = string.Empty;
    public string WhatsappNumber { get; set; } = string.Empty;
    public string InstagramHandle { get; set; } = "@hatzafon.brands";
}

public class StoreData
{
    public StoreSettings Settings { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Product> Products { get; set; } = new();
}
