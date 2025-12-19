using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeoLombard.WPF.Models;


namespace LeoLombard.WPF.Services // <--- ВАЖНО: LeoLombard.WPF.Services
{
    public static class CartService
    {
        private static List<PawnItem> _cartItems = new List<PawnItem>();

        public static void AddToCart(PawnItem item)
        {
            // Используем ItemID, так как в твоей модели это свойство точно есть
            if (!_cartItems.Any(i => i.ItemID == item.ItemID))
            {
                _cartItems.Add(item);
            }
        }

        public static void RemoveFromCart(PawnItem item)
        {
            var itemToRemove = _cartItems.FirstOrDefault(i => i.ItemID == item.ItemID);
            if (itemToRemove != null) _cartItems.Remove(itemToRemove);
        }

        public static List<PawnItem> GetItems() => _cartItems;
        public static void Clear() => _cartItems.Clear();
        public static decimal GetTotalAmount() => _cartItems.Sum(i => i.EstimatedValue);
    }
}
