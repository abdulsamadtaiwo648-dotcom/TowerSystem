namespace TowerSystem;

public class Action
{
    public static void Del(List<Tower> towers)
    {
        while (true)
        {
            Console.Write("Enter Tower ID to delete (0 to cancel): ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                continue;

            }


            if (id == 0)
            {
                return;
            }

            Tower? towerToDelete = null;

            foreach (Tower tower in towers)
            {
                if (tower.Id == id)
                {
                Tower.ViewTower(tower);
                    Console.WriteLine("Confirm to delete. yes/no");
                    string delete = Console.ReadLine() ?? "";
                    if (delete == "yes")
                    {
                        Storage.DeleteTower(id);
                         Console.WriteLine("Tower deleted successfully.");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Deletion Cancelled");
                        return;
                    }
                }
            }

            if (towerToDelete != null)
            {
                towers.Remove(towerToDelete);
                for (int i = 0; i < towers.Count; i++)
                {
                    towers[i].Id = i + 1;
                }
                Console.WriteLine("Tower deleted successfully.");
                return;
                // Successfully deleted, leave the method.

            }
            Console.WriteLine("Tower not found. Try again.");
            continue;

        }

    }


    public static void Edit(List<Tower> towers)
    {
        while (true)
        {
            bool found = false;
            Console.Write("Enter Tower ID to Edit (0 to cancel): ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                continue;

            }
            if (id == 0)
            {
                return;
            }
            foreach (Tower t in towers)
            {
                if (t.Id == id)
                    while (true)
                    {
                        {

                            found = true;
                            
                            Tower.ViewTower(t);

                            t.Name = Tower.GetInput("Enter Tower New Name: ");
                            t.Locate = Tower.GetInput("Enter Tower New Location: ");
                            t.Status = Tower.GetInput("Enter Tower New Status: ");
                            Console.WriteLine("Tower Edited successfully.");
                            Tower.ViewTower(t);
                            Console.WriteLine("Confirm Tower Information. Ok/ReEdit");
                            string Ok = Console.ReadLine() ?? "";

                            if (Ok.Equals("Ok", StringComparison.OrdinalIgnoreCase))
                            {
                                Storage.Edit(t);
                                Console.WriteLine("Tower Successfully Edited");
                                return;
                            }
                            else if (Ok.Equals("ReEdit", StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }
                        }
                    }
                if (!found)
                {
                    Console.WriteLine("Id no Listed. Enter a listed id.");
                }
            }
        }
    }

}