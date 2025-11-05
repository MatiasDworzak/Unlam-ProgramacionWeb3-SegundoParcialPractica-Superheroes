using GestionSuperheroes.Servicio;
using GestionSuperheroes.Web.Entidades;
using GestionSuperheroes.Web.Models;
using Microsoft.AspNetCore.Mvc;
namespace GestionSuperheroes.Web.Controllers
{
    public class AgregarController : Controller
    {
        private readonly ISuperHeroeService _superheroeService;
        private readonly IUniversosServicio _universosServicio;

        public AgregarController(ISuperHeroeService superheroeService, IUniversosServicio universosServicio)
        {
            _superheroeService = superheroeService;
            _universosServicio = universosServicio;
        }
        [HttpGet]
        public IActionResult AgregarSuperheroe()
        {
            var model = new SuperheroeViewModel
            {
                UniversosDisponibles = _universosServicio.ObtenerUniversos().Select(Universo => new Universo
                {
                    IdUniverso = Universo.IdUniverso,
                    NombreUniverso = Universo.NombreUniverso
                }).ToList()
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult AgregarSuperheroe(SuperheroeViewModel superheroe)
        {

            Superheroe nuevoSuperheroe = new Superheroe
            {
                NombreSuperheroe = superheroe.NombreSuperheroe,
                IdUniverso = superheroe.IdUniverso,
                Eliminado = false
            };

            _superheroeService.AgregarSuperheroe(nuevoSuperheroe);
            return RedirectToAction("ListaSuperHeroes", "Superheroe");
        }
    }
}
