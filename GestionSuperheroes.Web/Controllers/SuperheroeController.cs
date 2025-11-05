using Microsoft.AspNetCore.Mvc;
using GestionSuperheroes.Web.Entidades;
using GestionSuperheroes.Servicio;

namespace GestionSuperheroes.Web.Controllers
{
    public class SuperheroeController : Controller
    {
        private readonly ISuperHeroeService _superheroeService;
        private readonly IUniversosServicio _universoService;

        public SuperheroeController (ISuperHeroeService superheroeService, IUniversosServicio universoService)
        {
            _superheroeService = superheroeService;
            _universoService = universoService;
        }
        [HttpGet]
        public IActionResult ListaSuperHeroes()
        {
            int? idUniverso = TempData["IdUniverso"] as int?;
            List<Superheroe> model = new List<Superheroe>();
            if (idUniverso.HasValue) {
                model = _superheroeService.ObtenerSuperheroesFiltradosPorUniverso(idUniverso.Value);
                ViewBag.Universos = _universoService.ObtenerUniversos();
                    }
            else {
                 model = _superheroeService.ObtenerSuperheroes();
                ViewBag.Universos = _universoService.ObtenerUniversos();
            }
            
                
            return View(model);

        }
        [HttpPost]
        public IActionResult FiltrarPorUniverso( int idUniverso)
        {
            TempData["IdUniverso"] = idUniverso;
            return RedirectToAction("ListaSuperHeroes");
        }

        [HttpGet]
        public IActionResult EliminarSuperheroe(int idSuperheroe)
        {
            _superheroeService.EliminarSuperheroe(idSuperheroe);
            return RedirectToAction("ListaSuperHeroes");
        }
    }
}
