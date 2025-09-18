namespace cs_PokemonPart2
{
    public class FirePokemon : Pokemon
    {
        public FirePokemon(string name, int level, int hp) : base(name, level, hp)
        {

        }

        public override void Attack()
        {
            Console.WriteLine($"{Name} used Fireball");
        }

    }
}
