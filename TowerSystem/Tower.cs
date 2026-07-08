namespace TowerSystem;

public class Tower
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Locate { get; set; } = "";

    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    public Tower() { }
    public Tower(string name, string location, string status)
    {
        Name = name;
        Locate = location;
        Status = status;
    }

    // static List<Tower> LoadTowers(string path)
    // {
    //      if (!File.Exists(path))
    // {
    //     return new List<Tower>();
    // }
    //     string json = File.ReadAllText(path);
    //     List<Tower> tower = JsonSerializer.Deserialize<List<Tower>>(json) ?? new List<Tower>();
    //     return tower;
    // }

    // static void SaveTower(List<Tower> towers, string path)
    // {
    //     string json = JsonSerializer.Serialize(towers, new JsonSerializerOptions
    //     {
    //         WriteIndented = true
    //     });
    //     File.WriteAllText(path, json);
    // }

    // static void Del(List<Tower> towers)
    // {
    //     while (true)
    //     {
    //         Console.Write("Enter Tower ID to delete (0 to cancel): ");

    //         if (!int.TryParse(Console.ReadLine(), out int id))
    //         {
    //             Console.WriteLine("Invalid ID.");
    //             continue;

    //         }


    //         if (id == 0)
    //         {
    //             return;
    //         }

    //         Tower? towerToDelete = null;

    //         foreach (Tower tower in towers)
    //         {
    //             ViewTower(tower);
    //             if (tower.Id == id)
    //             {
    //                 Console.WriteLine("Confirm to delete. yes/no");
    //                 string delete = Console.ReadLine() ?? "";
    //                 if (delete == "yes")
    //                 {
    //                     towerToDelete = tower;
    //                 }
    //                 else
    //                 {
    //                     return;
    //                 }
    //                 break;
    //             }
    //         }

    //         if (towerToDelete != null)
    //         {
    //             towers.Remove(towerToDelete);
    //             for (int i = 0; i < towers.Count; i++)
    //             {
    //                 towers[i].Id = i + 1;
    //             }
    //             Console.WriteLine("Tower deleted successfully.");
    //             return;
    //             // Successfully deleted, leave the method.

    //         }
    //         Console.WriteLine("Tower not found. Try again.");
    //         continue;

    //     }

    // }


    // static void Edit(List<Tower> towers)
    // {
    //     while (true)
    //     {
    //         bool found = false;
    //         Console.Write("Enter Tower ID to Edit (0 to cancel): ");

    //         if (!int.TryParse(Console.ReadLine(), out int id))
    //         {
    //             Console.WriteLine("Invalid ID.");
    //             continue;

    //         }
    //         if (id == 0)
    //         {
    //             return;
    //         }
    //         foreach (Tower t in towers)
    //         {
    //             if (t.Id == id)
    //                 while (true)
    //                 {
    //                     {
    //                         found = true;
    //                         ViewTower(t);
    //                         t.Name = GetInput("Enter Tower New Name: ");
    //                         t.Locate = GetInput("Enter Tower New Location: ");
    //                         t.Status = GetInput("Enter Tower New Status: ");
    //                         Console.WriteLine("Tower Edited successfully.");

    //                         ViewTower(t);
    //                         Console.WriteLine("Confirm Tower Information. Ok/ReEdit");
    //                         string Ok = Console.ReadLine() ?? "";

    //                         if (Ok == "Ok")
    //                         {
    //                             Console.WriteLine("Tower Successfully Edited");
    //                             return;
    //                         }
    //                         else if (Ok == "ReEdit")
    //                         {
    //                             continue;
    //                         }
    //                     }
    //                 }
    //             if (!found)
    //             {
    //                 Console.WriteLine("Id no Listed. Enter a listed id.");
    //             }
    //         }
    //     }
    // }
    public static void ViewTower(Tower tower)
    {

        Console.WriteLine("========================");
        Console.WriteLine(tower.Id);
        Console.WriteLine($"Name     : {tower.Name}");
        Console.WriteLine($"Location : {tower.Locate}");
        Console.WriteLine($"Status   : {tower.Status}");
        Console.WriteLine($"Created At  : {tower.CreatedAt:dd/MM/yyyy HH:mm:ss}");
        Console.WriteLine("========================");
    }

    static void Stat(List<Tower> towers)
    {
        int Others = 0;
        int TotalTowers;
        int activeTowers = 0;
        int inactiveTowers = 0;
        int MaintenanceTowers = 0;

        foreach (Tower t in towers)
        {
            if (t.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                activeTowers++;
            }
            else if (t.Status.Equals("InActive", StringComparison.OrdinalIgnoreCase))
            {
                inactiveTowers++;
            }
            else if (t.Status.Equals("Maintenance", StringComparison.OrdinalIgnoreCase))
            {
                MaintenanceTowers++;
            }
        }

        foreach (Tower t in towers)
        {
            if (t.Status != "Active" && t.Status != "Maintenance" && t.Status != "InActive")
            {
                Others++;
            }
        }


        TotalTowers = towers.Count;
        Console.WriteLine("=========== TOWER STATISTICS =============");
        Console.WriteLine($"Total Towers: {TotalTowers}");
        Console.WriteLine($"Active Towers: {activeTowers}");
        Console.WriteLine($"InActive Towers: {inactiveTowers}");
        Console.WriteLine($"Maintenance Towers: {MaintenanceTowers}");
        Console.WriteLine($"Other Tower Status: {Others}");

    }

    // public static void Search(List<Tower> towers)
    // {
    //     int choice = 0;

    //     while (choice != 4)
    //     {
    //         Console.WriteLine("1. Search By Name");
    //         Console.WriteLine("2. Search By Location");
    //         Console.WriteLine("3. Search By Status");
    //         Console.WriteLine("4. Back");
    //         Console.Write("Select An Option: ");
    //         string input = Console.ReadLine() ?? "";

    //         if (!int.TryParse(input, out choice))
    //         {
    //             Console.WriteLine("Invalid input. Please enter a number.");
    //             continue;
    //         }

    //         switch (choice)
    //         {
    //             case 1:
    //                 Console.WriteLine("Enter Tower Name: ");


    //                 string searchName = Console.ReadLine() ?? "";
    //                 List<Tower> result = new List<Tower>();
    //                 foreach (Tower t in towers)
    //                 {

    //                     if (t.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase))
    //                     {
    //                         result.Add(t);
    //                     }
    //                 }
    //                 if (result.Count == 0)
    //                 {
    //                     Console.WriteLine("No tower found with that name.");
    //                 }
    //                 else
    //                 {
    //                     View(result);
    //                 }
    //                 if (!Yes())
    //                 {
    //                     return;
    //                 }
    //                 break;
    //             case 2:
    //                 Console.WriteLine("Enter Tower Location: ");


    //                 string searchLocation = Console.ReadLine() ?? "";
    //                 List<Tower> results = new List<Tower>();
    //                 foreach (Tower t in towers)
    //                 {

    //                     if (t.Locate.Contains(searchLocation, StringComparison.OrdinalIgnoreCase))
    //                     {
    //                         results.Add(t);
    //                     }
    //                 }
    //                 if (results.Count == 0)
    //                 {
    //                     Console.WriteLine("No tower found with that location.");
    //                 }
    //                 else
    //                 {
    //                     View(results);
    //                 }
    //                 if (!Yes())
    //                 {
    //                     return;
    //                 }
    //                 break;
    //             case 3:
    //                 Console.WriteLine("Enter Tower Status: ");


    //                 string searchStatus = Console.ReadLine() ?? "";
    //                 List<Tower> res = new List<Tower>();
    //                 foreach (Tower t in towers)
    //                 {

    //                     if (t.Status.Contains(searchStatus, StringComparison.OrdinalIgnoreCase))
    //                     {
    //                         res.Add(t);
    //                     }
    //                 }
    //                 if (res.Count == 0)
    //                 {
    //                     Console.WriteLine("No Tower Found With That Status.");
    //                 }
    //                 else
    //                 {
    //                     View(res);
    //                 }
    //                 if (!Yes())
    //                 {
    //                     return;
    //                 }
    //                 break;
    //             case 4:
    //                 return;

    //             default:
    //                 Console.WriteLine("Invalid option.");
    //                 break;
    //         }
    //     }
    // }

    public static string GetInput(string prompt)
    {
        while (true)  // Only a while loop here
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input; // Valid! Exit the loop and method.
            }

            Console.WriteLine("Input cannot be empty. Please try again.");
            // Loop naturally repeats here. No foreach needed!
        }
    }

    public static Tower Add()
    {
        string name = "";
        string location = "";
        string status = "";
        while (true)
        {
            name = GetInput("Enter Tower Name: ");
            location = GetInput("Enter Tower Location: ");
            status = GetInput("Enter Tower Status: ");
            break;
        }

        Tower tower = new Tower(name, location, status);
        tower.CreatedAt = DateTime.Now;
        return tower;

    }

    public static bool Yes()
    {
        Console.WriteLine("Do You Want Perform Another Task? yes/no");
        String cont = Console.ReadLine() ?? "";
        if (cont == "yes")
        {
            return true;
        }
        if (cont == "no")
        {
            Console.WriteLine("Thank you");
            return false;
        }
        else
        {
            return false;
        }
    }

    public static void View(List<Tower> tower)
    {
        if (tower.Count == 0)
        {
            Console.WriteLine("No Tower Listed");
            return;
        }
        foreach (Tower tow in tower)
        {
            ViewTower(tow);
        }

    }



    static void Main()
    {
        string path = "tower.json";
        int choice = 0;

        List<Tower> Towers;
        Towers = Storage.LoadTowers(path);
        while (choice != 7)
        {

            Console.WriteLine("====================================");
            Console.WriteLine("     TOWER MANAGEMENT SYSTEM");
            Console.WriteLine("====================================");

            if (Towers != null)
            {
                Stat(Towers);
            }

            Console.WriteLine();
            Console.WriteLine("--------------- MENU ---------------");
            Console.WriteLine("1. Add Tower");
            Console.WriteLine("2. View Towers");
            Console.WriteLine("3. Search Tower");
            Console.WriteLine("4. Delete Tower");
            Console.WriteLine("5. Edit Tower");
            Console.WriteLine("6. Statistics");
            Console.WriteLine("7. Exit");
            Console.WriteLine("------------------------------------");
            Console.Write("Select An Option: ");

            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out choice))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Tower newTower = Add();
                    if (Towers != null)
                    {
                        newTower.Id = Towers.Count + 1;
                    }
                    Towers?.Add(newTower);
                    if (Towers != null)
                    {
                        Storage.SaveTower(Towers, path);
                    }
                    Console.WriteLine("Tower Added Succefully");
                    if (!Yes())
                    {
                        return;
                    }
                    break;
                case 2:
                    if (Towers == null)
                    {
                        Console.WriteLine("Tower is Empty");
                        if (!Yes())
                        {
                            return;
                        }
                        continue;
                    }
                    View(Towers);


                    if (!Yes())
                    {
                        return;
                    }
                    break;
                case 3:
                    if (Towers != null)
                    {
                        Searchs.Search(Towers);
                    }
                    break;
                case 4:
                    if (Towers != null)
                    {
                        Action.Del(Towers);
                        Storage.SaveTower(Towers, path);
                    }
                    if (!Yes())
                    {
                        return;
                    }
                    break;
                case 5:
                    if (Towers != null)
                    {
                        Action.Edit(Towers);
                        Storage.SaveTower(Towers, path);
                    }
                    if (!Yes())
                    {
                        return;
                    }
                    break;
                case 6:
                    if (Towers != null)
                    {
                        Stat(Towers);
                    }
                    if (!Yes())
                    {
                        return;
                    }
                    break;
                case 7:
                    Console.WriteLine("Thank You");
                    return;
                default:
                    Console.WriteLine("Invalid Selection.");
                    return;
            }

        }
    }
}

