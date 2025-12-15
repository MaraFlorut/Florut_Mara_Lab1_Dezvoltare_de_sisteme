using Microsoft.AspNetCore.Mvc;

namespace Florut_Mara_Lab1.Controllers
{
    public class FirstController : Controller
    {
        public string Index()
        {
            return "Welcome, user!";
        }

        public string Greeting()
        {
            return "Hello!";
        }

        public string ParametersMessage(string nume, int varsta)
        {
            return $"{nume} has {varsta} and this is a parameter message!";
        }
    }
}
