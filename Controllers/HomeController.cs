using Customer.Command;
using Employee.Contracts;
using MediatR;

using Microsoft.AspNetCore.Mvc;
using SOLID.Framwork;
using SOLID.Models;
using System.Diagnostics;


namespace SOLID.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMediator _mediator;

        public HomeController(ILogger<HomeController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }     


        public async Task<IActionResult> Index()
        {
            //var query = new CustomerQuery { CustId = "ALFKI" };
            //Result<CustomerResult> result = await  _mediator.Send(query) ;
            //if(result.isSuccessful)
            //{
            //    return View(result.data);
            //}
            //else            {
            //    _logger.LogError(result.exception, "Error occurred while fetching customer data.");
            //    return View("Error");
            //}

            var query = new EmployeeQuery { CustId = "ALFKI" };
            Result<EmployeeResult> result = await _mediator.Send(query);
            if (result.isSuccessful)
            {
                return View(result.data);
            }
            else
            {
                _logger.LogError(result.exception, "Error occurred while fetching customer data.");
                return View("Error");
            }
            //return Ok(product);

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
