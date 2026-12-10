using System;

class Program
{
    static void Main(string[] args)
    {
        Tarefa tarefaPessoal = new TarefaPessoal(
            "Organizar o quarto",
            "Organização"
        );

        Tarefa tarefaEscolar = new TarefaEscolar(
            "Finalizar atividade de C#",
            "Desenvolvimento de Sistemas",
            new DateTime(2026, 12, 15)
        );

        Console.WriteLine("===== MINHAS TAREFAS =====\n");

        tarefaPessoal.ExibirDados();

        Console.WriteLine();

        tarefaEscolar.ExibirDados();

        Console.WriteLine("\n===== ATUALIZANDO STATUS =====\n");

        tarefaPessoal.MarcarComoConcluida();

        Console.WriteLine("Após marcar a tarefa pessoal como concluída:\n");

        tarefaPessoal.ExibirDados();

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}