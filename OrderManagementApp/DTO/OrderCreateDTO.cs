using System.ComponentModel.DataAnnotations;

namespace OrderManagementApp.DTO
{
    public class OrderCreateDTO
    {
        public List<OrderItemCreateDTO> Items { get; set; } = new();
    }
}
