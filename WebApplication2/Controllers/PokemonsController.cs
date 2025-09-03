using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using WebApplication2.Services;

namespace WebApplication2.Controllers
{
    public class PokemonsController : Controller
    {
        private readonly PokeService _poke;

        public PokemonsController(PokeService poke)
        {
            _poke = poke;
        }

        // 🔹 Acción con paginación
        public async Task<IActionResult> Index(int page = 1, int limit = 20, string? q = null)
        {
            var list = new List<PokemonViewModel>();

            if (!string.IsNullOrWhiteSpace(q))
            {
                // Si hay búsqueda, muestra solo ese Pokémon
                var one = await _poke.GetPokemonAsync(q);
                if (one != null) list.Add(one);
                ViewBag.Total = 1;
                ViewBag.Page = 1;
                ViewBag.Limit = limit;
            }
            else
            {
                // Cálculo del offset en base a la página
                int offset = (page - 1) * limit;

                // Obtener lista paginada
                list = await _poke.GetPokemonsAsync(offset, limit);

                // PokeAPI tiene 1281 Pokémon registrados
                ViewBag.Total = 1281;
                ViewBag.Page = page;
                ViewBag.Limit = limit;
            }

            return View(list);
        }
    }
}
