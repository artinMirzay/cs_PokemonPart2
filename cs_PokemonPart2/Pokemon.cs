namespace cs_PokemonPart2
{
    //This class cant be instanced (cant create object) (used for heritage)
    public abstract class Pokemon
    {
        //Properties
        public string Name { get; private set; }
        public int Level { get; private set; }
        public int HP { get; private set; }

        //Constructor
        public Pokemon(string name, int level, int hp)
        {
            Name = name;
            Level = level;
            HP = hp;
        }

        public abstract void Attack();

        public void Info()
        {
            Console.WriteLine($"Lvl: {Level} | Name: {Name} | HP: {HP}/100");
        }
    }
}
