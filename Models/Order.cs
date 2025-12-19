using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LeoLombard.WPF.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int UserID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }

        // Список товаров внутри этого заказа
        public List<PawnItem> Items { get; set; } = new List<PawnItem>();

        // Для красивого отображения даты в XAML
        public string OrderDateString => OrderDate.ToString("dd MMMM yyyy HH:mm");
    }
}
