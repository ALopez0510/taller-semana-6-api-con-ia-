using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PokeApi.Models
{
    public class Pokemon
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Nombre { get; set; }

        [JsonProperty("height")]
        public int Altura { get; set; }

        [JsonProperty("weight")]
        public int Peso { get; set; }

        [JsonProperty("sprites")]
        public PokemonSprites Sprites { get; set; }
    }

    public class PokemonSprites
    {
        [JsonProperty("front_default")]
        public string ImagenUrl { get; set; }
    }
}