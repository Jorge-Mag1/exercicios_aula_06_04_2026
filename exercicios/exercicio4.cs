namespace exerciciosaula6deabrilde2026;

class exercicio4
{
    public void ExecutarExercicio4()
    {
        Console.WriteLine("Exercício 4: Nomes em Maiúsculas\n");

        //array de strings com nomes
        string[] nomes = ["Ana", "Bruno", "Carla", "Daniel", "Helena"];

        Console.WriteLine("Lista de nomes em maiúsculas: ");

        // Usamos o foreach para percorrer cada nome
        foreach (string nome in nomes)
        {
        // Usar ToUpper para colocar em MAIUSCULAS
        
        Console.WriteLine($"  - {nome.ToUpper()}");
        }
    }

}