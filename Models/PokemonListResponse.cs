namespace PokemonProxy.Models
{
    public class PokemonListResponse
    {
        public List<PokemonListItem> results { get; set; }
    }
    public class PokemonListItem
    {
        public string name { get; set; }
        public string url { get; set; }
    }

}
