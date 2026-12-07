using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel;

namespace Torimel
{
    public class CartLine
    {
        public int StockItemId { get; set; }
        public string Name { get; set; }
        public decimal Size { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
    }

    internal class Session
    {
        public static int UserId;
        public static string FullName = "";
        public static string Role = "";
        public static bool LoggedOut;
        public static BindingList<CartLine> Cart = new BindingList<CartLine>();

        public static bool IsAuth { get { return UserId > 0; } }
        public static bool IsAdmin { get { return Role.StartsWith("Админ"); } }
        public static bool IsStaff { get { return IsAdmin || Role.StartsWith("Менед"); } }

        public static void Clear()
        {
            UserId = 0; FullName = ""; Role = "";
            Cart.Clear();
        }
    }
}
