using System.Linq;
using System.Web.Mvc;
using WebDoGiaDung.Models;

namespace WebDoGiaDung.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminHomeController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/Home
        public ActionResult Index()
        {
            var orders = db.Orders.ToList();
            var model = new DashboardViewModel
            {
                TotalOrders = orders.Count,
                PendingOrders = orders.Count(x => x.Status == 1),
                PaidOrders = orders.Count(x => x.Status == 2),
                CompletedOrders = orders.Count(x => x.Status == 3),
                CancelledOrders = orders.Count(x => x.Status == 4),
                TotalRevenue = orders.Where(x => x.Status == 2 || x.Status == 3).Sum(x => (decimal?)x.TotalAmount) ?? 0,
                TotalProducts = db.Products.Count(),
                ActiveProducts = db.Products.Count(x => x.IsActive),
                TotalCategories = db.ProductCategories.Count(),
                TotalNews = db.News.Count(),
                TotalPosts = db.Posts.Count(),
                TotalUsers = db.Users.Count(),
                RecentOrders = orders.OrderByDescending(x => x.CreatedDate).Take(5).ToList()
            };

            return View(model);
        }
    }
}
