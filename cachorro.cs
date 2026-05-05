using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto_CSharp
{
    public class cachorro : Animal
    {
       public override void emitirSom()
        {
            Console.WriteLine("Au Au Au!! 🐶");
            
        } 

            public override void comer()
            {
                Console.WriteLine(" comeu a ração"); 
            }
    }
}