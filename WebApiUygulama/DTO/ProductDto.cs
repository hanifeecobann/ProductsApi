namespace WebApiUygulama.DTO
{
    public class ProductDto
    {

        //kullanıcıya göndermek istediğim bilgileri buraya ekledim
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal Price { get; set; }

    }
}
