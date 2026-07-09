using Microsoft.Data.Sqlite;

namespace TowerSystem;

public static class Storage
{
    private const string DbFilePath = "TowerManagement.db";  
   public static void InitializeDatabase()
{
    string connectionString = "Data Source=TowerManagement.db";

    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();

        string sql = @"CREATE TABLE IF NOT EXISTS Towers (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            Location TEXT NOT NULL,
            Status TEXT NOT NULL,
            CreatedAt DATETIME NOT NULL
        );";

        using (var command = new SqliteCommand(sql, connection))
        {
            command.ExecuteNonQuery();
        }
    }
}
    public static List<Tower> LoadTowers()
    {
        List<Tower> towers = new List<Tower>();

        string connectionString = "Data source=TowerManagement.db";

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            string sql = "SELECT * FROM Towers";

            using (var command = new SqliteCommand(sql, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Tower t = new Tower();
                        t.Id = reader.GetInt32(0);
                        t.Name = reader.GetString(1);
                        t.Locate = reader.GetString(2);
                        t.Status = reader.GetString(3);
                        t.CreatedAt = reader.GetDateTime(4);

                        towers.Add(t);
                        

                    }
                }
            }
        }
        return towers;
    }

    public static void AddTower(Tower tower)
    {

        string connectionString = "Data source = TowerManagement.db";

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            string sql = "INSERT INTO Towers (Name, Location, Status, CreatedAt) VALUES (@name, @location, @status, datetime('now'))";

            using (var command = new SqliteCommand(sql, connection))
            {


                command.Parameters.AddWithValue("@name", tower.Name);
                command.Parameters.AddWithValue("@location", tower.Locate);
                command.Parameters.AddWithValue("@status", tower.Status);
                // command.Parameters.AddWithValue("@createdAt", t.CreatedAt);

                command.ExecuteNonQuery();
                
            }
        }
    }
    public static void DeleteTower(int id)
    {

        string connectionString = "Data source=TowerManagement.db";

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            string sql = "DELETE FROM Towers WHERE Id = @id";

            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("id", id);
                command.ExecuteNonQuery();
            }
        }
    }


    public static void Edit(Tower tower)
    {

       string connectionString = "Data source = TowerManagement.db";

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

                string sql = "UPDATE Towers SET Name = @name, Location = @location, Status = @status WHERE Id = @id";

            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", tower.Id);
                command.Parameters.AddWithValue("@name", tower.Name);
                command.Parameters.AddWithValue("@location", tower.Locate);
                command.Parameters.AddWithValue("@status", tower.Status);
                // command.Parameters.AddWithValue("@createdAt", t.CreatedAt);

                command.ExecuteNonQuery();
            }
        }
    }
}
