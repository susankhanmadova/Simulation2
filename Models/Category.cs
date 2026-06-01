using WebApplication18.Models.Base;

namespace WebApplication18.Models
{
    public class Category: BaseEntity
    {
        public string Name { get; set; }
        public List<Crypto> Cryptos { get; set; }
    }
}
