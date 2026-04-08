namespace exerciciosaula6deabrilde2026;

class exercicio1
{
    public void ExecutarExercicio1()
    {
        Console.WriteLine("Exercício 1: Tabuada\n"); //com o FOR
        Console.Write("Digite um número para a tabuada: ");

        int numero = int.Parse(Console.ReadLine());

        Console.WriteLine($"\nTabuada do {numero}:");

        for (int i = 1; i <= 10; i++)
        {
            // fazemos o calculo de cada resultado
            int resultado = numero * i;

            // fazemos o formato do calculo
            Console.WriteLine($"{numero} x {i} = {resultado}");
        }

        Console.WriteLine("\nFim da tabuada!");

    }

}