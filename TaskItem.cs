using System.Reflection;

public class TaskItem
{
    public int id { get; set; }
    public string Description { get; set; }
    public bool IsComplete { get; set; }

    public TaskItem(int id, string description)
{
    this.id = id;
    this.Description = description;
    this.IsComplete = false;
}

    public void MarkAsCompleted()
    {
        IsComplete = true;

    }

    public override string ToString()
    {
        return $"{id}- {Description} {(IsComplete ? "[Concluída]" : "[Pendente]")}";
    }
}