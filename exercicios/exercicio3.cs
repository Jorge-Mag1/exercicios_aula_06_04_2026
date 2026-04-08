namespace exerciciosaula6deabrilde2026;

class exercicio3
{
    public void ExecutarExercicio3()
    {
        Console.WriteLine("Exercício 3: Validação de senha\n"); //com do-while
        
        string senha = "2026";
        string senhaInserida;

        do
        {
        Console.Write("Digite a senha: ");
        senhaInserida = Console.ReadLine();

        if (senhaInserida != senha) //vamos dar aviso se a senha estiver errada
        {
        Console.WriteLine("Senha incorreta! Tente novamente.\n");
        }

        } while (senhaInserida != senha); // Enquanto a senha estiver errada continua

        
        Console.WriteLine("Acesso permitido. Bem vindo!");
    }

}