namespace Projeto_CSharp;

class Program
{
    static void Main(string[] args)
    {
        // ContaBancaria conta = new ContaBancaria();
        // conta.Sacar(200);
        // conta.MostrarSaldo();

        cachorro c1 = new cachorro();
        c1.nome = "Oakley";
        c1.idade = 6;
        c1.raca = "Chow-Chow";
        c1.cor = "caramelo";
        c1.emitirSom();
        c1.mostrarDados();

Console.WriteLine("--------------------------------------------------");


        gato g1 = new gato();
        g1.nome = "feijão";
        g1.idade = 5;
        g1.raca = "indefinica";
        g1.cor = "preto";
        g1.emitirSom();
        g1.mostrarDados();

        // Animal a1 = new Animal();
        // a1.nome ="batatinha"
    }
}
