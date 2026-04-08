namespace exerciciosaula6deabrilde2026;

class exercicio2
{
    public void ExecutarExercicio2()
    {
        Console.WriteLine("Exercício 2: Soma de números\n"); //com While
        Console.Write("Digite um número: ");

        int numero = int.Parse(Console.ReadLine());

        int soma = 0;

        while (numero != 0) //ou seja, enquanto o número for diferente de 0, o loop continua
        {
        soma = soma + numero; 

        Console.WriteLine($"Soma atual: {soma}");

        // Voltamos a solicitar o próximo número para a próxima volta do loop
        Console.Write("Digite o próximo número (ou 0 para parar): ");
        numero = int.Parse(Console.ReadLine());
        }

        Console.WriteLine($"\n✅ A soma final é: {soma}");
    }

}