using System;
using System.Collections.Generic;

public class TaskManager
{
    private List<TaskItem> tasks = new List<TaskItem>();
    private int nextId = 1;

    // Adicionar nova tarefa
    public void AddTask(string description)
    {
        tasks.Add(new TaskItem(nextId, description));
        nextId++;
    }

    // Listar todas as tarefas
    public void ListTasks()
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("Nenhuma tarefa cadastrada.");
            return;
        }

        foreach (var t in tasks)
        {
            Console.WriteLine(t); // chama ToString da TaskItem
        }
    }

    // Concluir uma tarefa pelo id
    public void CompleteTasks(int id)
    {
        var t = tasks.Find(x => x.id == id);

        if (t != null)
        {
            t.MarkAsCompleted();
            Console.WriteLine("Tarefa concluída com sucesso!");
        }
        else
        {
            Console.WriteLine("Tarefa não encontrada.");
        }
    }
}
