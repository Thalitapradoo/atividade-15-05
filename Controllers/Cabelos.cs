using Cabelos_do_Taeyong.Models;
using Cabelos_do_Taeyong.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Cabelos_do_Taeyong.Controllers
{
    [Route("[controller]")]
    public class CabelosController : Controller
    {
        private readonly CabelosRepository _repository;

        public CabelosController(CabelosRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            List<Cabelos> Cabelos = _repository.ObterCabelos();
            return View(Cabelos);
        }
    }
}