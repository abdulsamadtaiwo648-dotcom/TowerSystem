namespace TowerSystem;

public class Searchs
{
    public static void Search(List<Tower> towers)
    {
        int choice = 0;

        while (choice != 4)
        {
            Console.WriteLine("1. Search By Name");
            Console.WriteLine("2. Search By Location");
            Console.WriteLine("3. Search By Status");
            Console.WriteLine("4. Back");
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
                    Console.WriteLine("Enter Tower Name: ");


                    string searchName = Console.ReadLine() ?? "";
                    List<Tower> result = new List<Tower>();
                    foreach (Tower t in towers)
                    {

                        if (t.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase))
                        {
                            result.Add(t);
                        }
                    }
                    if (result.Count == 0)
                    {
                        Console.WriteLine("No tower found with that name.");
                    }
                    else
                    {
                        Tower.View(result);
                    }
                    if (!Tower.Yes())
                    {
                        return;
                    }
                    break;
                case 2:
                    Console.WriteLine("Enter Tower Location: ");


                    string searchLocation = Console.ReadLine() ?? "";
                    List<Tower> results = new List<Tower>();
                    foreach (Tower t in towers)
                    {

                        if (t.Locate.Contains(searchLocation, StringComparison.OrdinalIgnoreCase))
                        {
                            results.Add(t);
                        }
                    }
                    if (results.Count == 0)
                    {
                        Console.WriteLine("No tower found with that location.");
                    }
                    else
                    {
                        Tower.View(results);
                    }
                    if (!Tower.Yes())
                    {
                        return;
                    }
                    break;
                case 3:
                    Console.WriteLine("Enter Tower Status: ");


                    string searchStatus = Console.ReadLine() ?? "";
                    List<Tower> res = new List<Tower>();
                    foreach (Tower t in towers)
                    {

                        if (t.Status.Contains(searchStatus, StringComparison.OrdinalIgnoreCase))
                        {
                            res.Add(t);
                        }
                    }
                    if (res.Count == 0)
                    {
                        Console.WriteLine("No Tower Found With That Status.");
                    }
                    else
                    {
                        Tower.View(res);
                    }
                    if (!Tower.Yes())
                    {
                        return;
                    }
                    break;
                case 4:
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

}