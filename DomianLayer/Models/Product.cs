
namespace DomainLayer.Models
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string PictureUrl { get; set; } = string.Empty;
        public int BrandId { get; set; }
        public ProductBrand ProductBrand { get; set; } = null!;

        public int TypeId { get; set; }
        public ProductType ProductType { get; set; } = null!;


    }
}
