using Microsoft.AspNetCore.Mvc;
using Dapper;
using Microsoft.Data.Sqlite;
using System.Linq;

[Route("/")]
public class HomeController : ControllerBase
{
    public class Tasks
    {
        public int Id {get;set;}
        public string Name {get;set;}
        public string Description {get;set;}
        public DateTime CreatedAt {get;set;}
        public DateTime? FinishedAt {get;set;}
        public bool IsCompleted {get;set;}
        public int Priority {get;set;}
    }
    [HttpGet]
    public IActionResult Get()
    {
        using SqliteConnection connection = new SqliteConnection($"Data Source ={Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/mysql", "test.db")}");
        
        // connection.Execute("""
        // CREATE TABLE IF NOT EXISTS task (
        //     id INTEGER PRIMARY KEY AUTOINCREMENT,
        //     name TEXT NOT NULL,
        //     description TEXT,
        //     is_completed INTEGER NOT NULL DEFAULT 0,
        //     created_at TEXT NOT NULL,
        //     finished_at TEXT,
        //     priority INTEGER NOT NULL DEFAULT 0
        // );
        // """);

        // connection.Execute("""
        // insert into task (name, description, is_completed, created_at, finished_at, priority) values
        // ('clean my room', 'its filthy', false, DATE(), null, 1),
        // ('do my homework', 'i dont want a bad grade', false, DATE(), null, 1),
        // ('walk my dog', 'so it poops', false, DATE(), null, 1)
        // """);
        
        //string sql = "select * from task t where t.id = 1";

        string sql = @"select
        id as Id,
        name as Name,
        description as Description,
        is_completed as IsCompleted,
        created_at as CreatedAt,
        finished_at as FinishedAt,
        priority as Priority
        from task";

        List<Tasks> tasks = connection.Query<Tasks>(sql).ToList();

        StreamReader templateReader = new("wwwroot/index.html");
        StreamReader cardReader = new("wwwroot/card.html");

        string index = templateReader.ReadToEnd();
        string card = cardReader.ReadToEnd();
        string cards = "";

        foreach(Tasks task in tasks.OrderBy(task => task.IsCompleted).ThenBy(task => task.Priority))
        {
            cards += string.Format(
                card,
                task.Id,
                task.Name,
                task.Description,
                task.FinishedAt != null ? "Finished" : "Active",
                task.CreatedAt,
                task.CreatedAt,
                task.FinishedAt == null ? "-" : task.FinishedAt.ToString(),
                task.Priority
            );
        }

        index = string.Format(index, cards);

        return Content(index, "text/html", System.Text.Encoding.UTF8);

        //return Ok(tasks);
        //var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "index.html");
        //return PhysicalFile(filePath, "text/html");
    }

    
    [HttpPost]
    public IActionResult Post([FromForm] TasksDto dto)
    {
        using SqliteConnection connection = new SqliteConnection($"Data Source ={Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/mysql", "test.db")}");

        string sql = @"insert into task 
                        (name, description, created_at, is_completed, priority)
                        values (@Name, @Description, @CreatedAt, true, 0)";

        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new("@Name", dto.Name));
        command.Parameters.Add(new("@Description", dto.Description));
        command.Parameters.Add(new("@CreatedAt", DateTime.Now));
        command.ExecuteNonQuery();
        connection.Close();
        return Get();
    }

    [HttpPost("/complete")]
    public IActionResult Patch([FromQuery] int id)
    {
        using SqliteConnection connection = new SqliteConnection($"Data Source ={Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/mysql", "test.db")}");

        string sql = @"update task set finished_at = @FinishedAt, is_completed=true where id = @id";

        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(new("@id", id));
        command.Parameters.Add(new("@FinishedAt", DateTime.Now));
        command.ExecuteNonQuery();
        connection.Close();
        return Redirect("/");
    }

    public class TasksDto
    {
        public string Name {get;set;}
        public string Description {get;set;}
    }
}
