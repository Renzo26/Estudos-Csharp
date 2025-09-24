using System;

class MainClass
{
    static void Main(string[] args)
    {
        TaskManager manager = new TaskManager();
        int option;

        do
        {
            Console.WriteLine("\n===== GERENCIADOR DE TAREFAS =====");
            Console.WriteLine("1 - Adicionar tarefa");
            Console.WriteLine("2 - Listar tarefas");
            Console.WriteLine("3 - Concluir tarefa");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out option))
            {
                Console.WriteLine("Opção inválida!");
                continue;
            }

            switch (option)
            {
                case 1:
                    Console.Write("Digite a descrição da tarefa: ");
                  string desc = Console.ReadLine() ?? "";
                    if (string.IsNullOrWhiteSpace(desc))
                    {
                        Console.WriteLine("Descrição não pode ser vazia.");
                        break;
                    }
                    manager.AddTask(desc.Trim());
                    break;

                case 2:
                    manager.ListTasks();
                    break;

                case 3:
                    Console.Write("Digite o ID da tarefa para concluir: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                        manager.CompleteTasks(id);
                    else
                        Console.WriteLine("ID inválido!");
                    break;

                case 0:
                    Console.WriteLine("Saindo...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
        while (option != 0);
    }
}
