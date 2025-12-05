namespace PokemonProxy.Models
{
    public class PokemonFullResponse
    {
        public string name { get; set; }
        public int order { get; set; }
        public List<AbilityItem> abilities { get; set; }
        public List<TypeItem> types { get; set; }
    }
    public class AbilityItem
    {
        public Ability ability { get; set; }
    }

    public class Ability
    {
        public string name { get; set; }
    }

    public class TypeItem
    {
        public TypeDetail type { get; set; }
    }

    public class TypeDetail
    {
        public string name { get; set; }
    }
}
