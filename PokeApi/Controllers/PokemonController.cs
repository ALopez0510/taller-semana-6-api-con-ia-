using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using PokeApi.Models; 
using Newtonsoft.Json;

namespace PokeApi.Controllers 
{
    public class PokemonController : Controller
    {
        // GET
        public async Task<ActionResult> Index(string buscarPokemon)
        {
            // Por defecto, si no busca nada, mostramos a pikachu
            string pokemonABuscar = string.IsNullOrEmpty(buscarPokemon) ? "pikachu" : buscarPokemon.ToLower().Trim();

            Pokemon pokemon = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://pokeapi.co/api/v2/");

                try
                {
                    HttpResponseMessage response = await client.GetAsync($"pokemon/{pokemonABuscar}");

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResponse = await response.Content.ReadAsStringAsync();
                        pokemon = JsonConvert.DeserializeObject<Pokemon>(jsonResponse);
                    }
                    else
                    {
                        ViewBag.Error = "¡Pokémon no encontrado! Revisa el nombre o ID.";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Error al conectar con la API: " + ex.Message;
                }
            }

            return View(pokemon);
        }
    }
}