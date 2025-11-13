
using BaseProjet.Abstractions;
using BaseProjet.Enums;

namespace BaseProjet.Models
{
    public class Order:BaceEntiti
    {
        public User User { get; set; }
        public List<Product> Product { get; set; }
        public decimal CurrentPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Count { get; set; }
        public OrderStatus status { get; set; }
        public Adderss? address { get; set; }
        public DateTime? SendAt { get; set; }
        public string? DeliveryFullName { get; set; }
        public string? DeliveryPhoneNumber { get; set; }
    }
}
