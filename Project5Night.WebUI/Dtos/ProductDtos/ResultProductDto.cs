namespace Project5Night.WebUI.Dtos.ProductDtos
{
    public class ResultProductDto
    {
        public int productId { get; set; }
        public string productName { get; set; }
        public int productStock { get; set; }
        public decimal productPrice { get; set; }
        public int categoryId { get; set; }
        public string categoryName { get; set; }

    }
}