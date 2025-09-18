namespace cs_PokemonPart2
{
    public class ElectricPokemon : Pokemon
    {
        public ElectricPokemon(string name, int level, int hp) : base(name, level, hp)
        {


        }

        public override void Attack()
        {
            Console.WriteLine($"{Name} used Thunderbolt");
        }
    }
}
