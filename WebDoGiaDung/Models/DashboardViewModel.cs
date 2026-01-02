using System.Collections.Generic;
using WebDoGiaDung.Models.EF;

namespace WebDoGiaDung.Models
{
    public class DashboardViewModel
    {
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int PaidOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal TotalRevenue { get; set; }

        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int TotalCategories { get; set; }

        public int TotalNews { get; set; }
        public int TotalPosts { get; set; }
        public int TotalUsers { get; set; }

        public IList<Order> RecentOrders { get; set; }
    }
}
