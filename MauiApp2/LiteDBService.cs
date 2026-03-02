using LiteDB;
namespace MauiApp2;

public class LiteDBService : ContentPage
{
    private readonly string _dbPath;

    public LiteDBService()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "TodoData.db");
    }


    public void AddTask(TodoTask task)
    {
        using var db = new LiteDatabase(_dbPath);
        var col = db.GetCollection<TodoTask>("tasks");
        col.Insert(task);
    }


    public List<TodoTask> GetTasks()
    {
        using var db = new LiteDatabase(_dbPath);
        var col = db.GetCollection<TodoTask>("tasks");
        return col.FindAll().ToList();
    }

    
    public void UpdateTask(TodoTask task)
    {
        using var db = new LiteDatabase(_dbPath);
        var col = db.GetCollection<TodoTask>("tasks");
        col.Update(task);
    }


    public void DeleteTask(int id)
    {
        using var db = new LiteDatabase(_dbPath);
        var col = db.GetCollection<TodoTask>("tasks");
        col.Delete(id);
    }
}
