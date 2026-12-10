
using System;

public abstract class Tarefa
{
    public string Descricao { get; private set; }
    public bool Concluida { get; private set; }

    public Tarefa(string descricao)
    {
        Descricao = descricao;
        Concluida = false;
    }

    public void MarcarComoConcluida()
    {
        Concluida = true;
    }

    public virtual void ExibirDados()
    {
        Console.WriteLine($"Descrição: {Descricao}");
        Console.WriteLine($"Status: {(Concluida ? "Concluída" : "Pendente")}");
    }
}
