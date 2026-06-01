using WebApplication18.Models.Base;

namespace WebApplication18.Models
{
    public class Crypto: BaseEntity
    {
        public string Name { get; set; }
        public string Desc { get; set; }
        public Category Category { get; set; }
        public int CategoryId { get; set; }
        public string ImageUrl { get; set; }
    }
}
