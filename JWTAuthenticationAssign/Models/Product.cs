using System.ComponentModel.DataAnnotations;

namespace JWTAuthenticationAssign.Models
{
    public class Product
    {
        [Key]

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public int  Price { get; set; }

    }
}
