using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AylasLab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleControllers : ControllerBase
    {
        // 8. Endpoint protegido sin especificar rol (solo autenticado)
        [HttpGet("get2")]
        [Authorize]
        public IEnumerable<object> Get2()
        {
            var personas = new List<object>();
            for (int i = 1; i <= 100; i++)
            {
                personas.Add(new { FirstName = "Persona" + i, LastName = "Apellido" + i });
            }
            return personas;
        }

        // 9. Endpoint protegido especificando rol correcto (Administrador)
        [HttpGet("get")]
        [Authorize(Roles = "Administrador")]
        public IEnumerable<object> Get()
        {
            var personas = new List<object>();
            for (int i = 1; i <= 100; i++)
            {
                personas.Add(new { FirstName = "Persona" + i, LastName = "Apellido" + i });
            }
            return personas;
        }

        // 10. Endpoint con rol incorrecto (Vendedor) para producir 403
        [HttpGet("get-vendedor")]
        [Authorize(Roles = "Vendedor")]
        public IEnumerable<object> GetVendedor()
        {
            var personas = new List<object>();
            for (int i = 1; i <= 100; i++)
            {
                personas.Add(new { FirstName = "Persona" + i, LastName = "Apellido" + i });
            }
            return personas;
        }
    }
}