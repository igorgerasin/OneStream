
namespace SharedLibrary
{
    public class Product
    {
        public int Id { get; set; }
        public int CategId { get; set; }
        public string? ProdName { get; set; }
        public string? ImageUrl { get; set; }

    }

    public class ProductView
    {
        public int Id { get; set; }
        public int CategId { get; set; }
        public string? CategName { get; set; }
        public string? ProdName { get; set; }
        public string? ImageUrl { get; set; }

    }
}
