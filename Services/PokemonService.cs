using System.Text.Json;
using PokemonProxy.Models;
namespace PokemonProxy.Services
{
    public class PokemonService
    {
        private readonly HttpClient _http;

        public PokemonService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
        }

        // ---------------- GET LIST (MAX 10) ----------------
        public async Task<List<PokemonLimitResponseList>> GetPokemonListAsync(int limit)
        {
            var response = await _http.GetFromJsonAsync<PokemonListResponse>($"pokemon?limit={limit}");

            var results = new List<PokemonLimitResponseList>();

            foreach (var item in response.results)
            {
                var full = await GetPokemonDetailsAsync(item.name);
                if (full != null)
                    results.Add(full);
            }

            return results;
        }

        // ---------------- SEARCH BY NAME ----------------
        public async Task<PokemonLimitResponseList?> SearchPokemonByNameAsync(string nameOrId)
        {
            return await GetPokemonDetailsAsync(nameOrId.ToLower());
        }

        // ---------------- CORE DETAILS CALL ----------------
        private async Task<PokemonLimitResponseList?> GetPokemonDetailsAsync(string nameOrId)
        {
            try
            {
                var p = await _http.GetFromJsonAsync<PokemonFullResponse>($"pokemon/{nameOrId}");

                if (p == null) return null;

                return new PokemonLimitResponseList
                {
                    Name = p.name,
                    Order = p.order,
                    Abilities = string.Join(", ", p.abilities.Select(a => a.ability.name)),
                    Types = string.Join(", ", p.types.Select(t => t.type.name))
                };
            }
            catch
            {
                return null;
            }
        }
    }
}

