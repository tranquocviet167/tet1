using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BongDa.Models;
using System.Diagnostics;
using X.PagedList;
namespace BongDa.Controllers
{
    public class HomeController : Controller
    {
        QlgiaiBongDaContext db = new QlgiaiBongDaContext();

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(int ? page)
        {
            int pageSize = 7;
             int pageNumber =page==null ||page<0?1:page.Value;


            var lstsanvandong = db.Sanvandongs.AsNoTracking().OrderBy(x => x.TenSan);
            PagedList<Sanvandong> lst = new PagedList<Sanvandong>(lstsanvandong, pageNumber, pageSize);
            return View(lst);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
