using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionSuperheroes.Web.Entidades;
using Microsoft.EntityFrameworkCore;


namespace GestionSuperheroes.Servicio
{
    public interface ISuperHeroeService{
        void AgregarSuperheroe(Superheroe Superheroe);
        Superheroe? ObtenerSuperheroPorId(int id);
        List<Superheroe> ObtenerSuperheroes();
        void EliminarSuperheroe(int id);

        List<Superheroe> ObtenerSuperheroesFiltradosPorUniverso(int idUniverso);
    }
    public  class SuperheroeService : ISuperHeroeService
    {
        public readonly GestionDeSuperheroesContext _context;

        public SuperheroeService(GestionDeSuperheroesContext context)
        {
            _context = context;
        }
        public void AgregarSuperheroe(Superheroe Superheroe)
        {
            _context.Superheroes.Add(Superheroe);
            _context.SaveChanges();
        }

        public void EliminarSuperheroe(int id)
        {
            
            Superheroe? superheroe = ObtenerSuperheroPorId(id);
            if(superheroe != null) {
                superheroe.Eliminado = true;
                _context.SaveChanges();
            }
            

        }

        public List<Superheroe> ObtenerSuperheroes()
        {
            return _context.Superheroes.Include(e => e.IdUniversoNavigation).Where(e => e.Eliminado ==false).ToList();
        }

        public List<Superheroe> ObtenerSuperheroesFiltradosPorUniverso(int idUniverso)
        {
            return _context.Superheroes
                .Include(e => e.IdUniversoNavigation)
                .Where(d => d.Eliminado == false && d.IdUniverso == idUniverso)
                .OrderBy(d => d.IdUniversoNavigation.NombreUniverso)
                .ToList();
        }

        public Superheroe? ObtenerSuperheroPorId(int id)
        {
            return _context.Superheroes.Find(id);
        }
    }


}
