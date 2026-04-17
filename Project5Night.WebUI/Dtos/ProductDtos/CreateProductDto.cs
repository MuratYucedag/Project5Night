namespace Project5Night.WebUI.Dtos.ProductDtos
{
    public class CreateProductDto
    {
        public string productName { get; set; }
        public int productStock { get; set; }
        public decimal productPrice { get; set; }
        public int categoryId { get; set; }
    }
}