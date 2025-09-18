using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pokemonP2
{
    internal class ElectricPokemon : Pokemon
    {
        public ElectricPokemon(string name, int level, int hp) : base(name, level, hp)
        {

        }

        public override void Attack()
        {
            Console.WriteLine($"{Name} used Thunderbolt.");
        }
    }


}
