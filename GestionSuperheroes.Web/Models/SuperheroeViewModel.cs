using GestionSuperheroes.Web.Entidades;
using static GestionSuperheroes.Web.Models.SuperheroeViewModel;

namespace GestionSuperheroes.Web.Models
{
    public class SuperheroeViewModel
    {
        
            public string NombreSuperheroe { get; set; }

            public int IdUniverso { get; set; }

            public List<Universo> UniversosDisponibles { get; set; }

        }
    }

