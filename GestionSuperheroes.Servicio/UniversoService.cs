using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionSuperheroes.Web.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GestionSuperheroes.Servicio
{
    public interface IUniversosServicio
    {
        List<Universo> ObtenerUniversos();
    }
    public class UniversoesServicio : IUniversosServicio
    {
        public readonly GestionDeSuperheroesContext _context;

        public UniversoesServicio(GestionDeSuperheroesContext context)
        {
            _context = context;
        }
        public List<Universo> ObtenerUniversos()
        {

            return _context.Universos
                .OrderBy(d => d.NombreUniverso)
                .ToList();
        }

    }
}