using employeeManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace employeeManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;
        // Constructor (Dependency Injection)
        public HomeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;

        }

        //Action Method
        public String Index()
        {
            return _employeeRepository.GetEmployee(1).Name;
        }

        ////Action Method Method
        public ViewResult Details()
        {
            Employee model = _employeeRepository.GetEmployee(1);
            return View("../../MyViews/Test/Update");
        }
    }
}