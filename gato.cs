using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto_CSharp
{
    public class gato : Animal

    {
        public virtual void emitirSom()
        {
            Console.WriteLine("Miauuuuuuuu!! 😺");
            
        }

                    public override void comer()
            {
                Console.WriteLine(" comeu a ração"); 
            }
    }
}