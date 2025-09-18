namespace pokemonP2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            FirePokemon f1 = new FirePokemon("Charmander", 1, 100);
            ElectricPokemon e1 = new ElectricPokemon("Pikachu", 1, 100);
            Pokemon pokemon = new FirePokemon("Charizard", 10, 1000);

            f1.Info();
            f1.Attack();

            e1.Info();
            e1.Attack();
            List<Pokemon> pokemonList = new List<Pokemon>();
            pokemonList.Add(e1);

            



        }
    }
}
