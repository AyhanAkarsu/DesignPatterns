using FactortyMetodPattern.Abstracts.Drinks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactortyMetodPattern.Concrate.Drinks
{
    public class Tea : IDrink
    {
        public void Prepare()
        {
            Console.WriteLine("Prepareing tea: Hot water added, tea bag steeping");
        }
    }
}
