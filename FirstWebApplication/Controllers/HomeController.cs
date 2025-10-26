using System.Diagnostics;
using FirstWebApplication.Models;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace FirstWebApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        //}

        private readonly string _connectionString;

        // Dependency Injection (send dependency to constructor)
        public HomeController(IConfiguration config, ILogger<HomeController> logger)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")!;
            _logger = logger;
        }

        // Index() håndterer http forespørselen
        //[HttpGet]
        //public IActionResult Index()
        //{
        //    return View();
        //}

        public async Task<IActionResult> Index()
        {
            string viewModel1 = "Connected to MariaDB successfully!";
            string viewModel2 = "Failed to connect to MariaDB";
            try
            {
                await using var conn = new MySqlConnection(_connectionString);
                await conn.OpenAsync();
                //return Content("Connected to MariaDB successfully!");
                return View("Index", viewModel1);
            }
            catch (Exception ex)
            {
                //return Content("Failed to connect to MariaDB: " + ex.Message);
                return View("Index", viewModel2+" "+ex.Message);
            }
        }


        //// blir kalt etter at vi trykker på "Register Obstacle" lenken i Index viewet
        //[HttpGet]
        //public ActionResult DataForm()
        //{
        //    return View();
        //}


        //// blir kalt etter at vi trykker på "Submit Data" knapp i DataForm viewet
        //[HttpPost]
        //public ActionResult DataForm(ObstacleData obstacledata)
        //{
        //    return View("Overview", obstacledata);
        //}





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
