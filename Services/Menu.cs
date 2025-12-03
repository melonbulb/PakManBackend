namespace PakManBackend.Services;

using PakManBackend.Models;

public class Menu
{
    public Menu()
    {
        while (true)
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine("Map Generator Menu");
            Console.WriteLine("---------------------------");
            Console.WriteLine("1. Generate Custom Map 1");
            Console.WriteLine("2. Generate Random Map");
            Console.WriteLine("0. Exit");
            Console.Write("Select an option: ");
            int.TryParse(Console.ReadLine(), out int choice);
            Console.Clear();
            switch (choice)
            {
                case 1:
                    GameState game = GameGenerator.GenerateCustomMap1();
                    SubMenu(game);
                    break;
                case 2:
                    game = GameGenerator.GenerateRandomMap();
                    SubMenu(game);
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
            Console.WriteLine();
        }


    }

    static void ManageEnemyMenu(GameState game)
    {
        while (true)
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine("Manage Enemy Menu");
            Console.WriteLine("---------------------------");
            Console.WriteLine("1. List Enemies");
            Console.WriteLine("2. Add Enemy");
            Console.WriteLine("3. Update Enemy Position");
            Console.WriteLine("4. Remove Enemy");
            Console.WriteLine("0. Return to Previous Menu");
            Console.Write("Select an option: ");
            int.TryParse(Console.ReadLine(), out int choice);
            Console.Clear();

            switch (choice)
            {
                case 1:
                    if (game.Enemies.Count == 0)
                    {
                        Console.WriteLine("No enemies found on the map.");
                    }
                    else
                    {
                        for (int index = 0; index < game.Enemies.Count; index++)
                        {
                            var enemy = game.Enemies[index];
                            Console.WriteLine($"{index + 1}. {enemy.Name} at ({enemy.Position.X}, {enemy.Position.Y})");
                        }
                    }
                    break;
                case 2:
                    Console.WriteLine("Enter Enemy Name: ");
                    string name = Console.ReadLine()?.Trim() ?? "";
                    if (string.IsNullOrEmpty(name))
                    {
                        Console.WriteLine("Invalid name for enemy.");
                        break;
                    }
                    Console.WriteLine("Enter Enemy Image Path: ");
                    string imgPath = Console.ReadLine()?.Trim() ?? "";
                    if (string.IsNullOrEmpty(imgPath))
                    {
                        Console.WriteLine("Invalid image path for enemy.");
                        break;
                    }
                    Console.Write("Enter new X position for enemy: ");
                    int.TryParse(Console.ReadLine(), out int x);
                    Console.Write("Enter new Y position for enemy: ");
                    int.TryParse(Console.ReadLine(), out int y);
                    if (game.Graph.AdjacencyList.ContainsKey(new Map.Position(x, y)) == false)
                    {
                        Console.WriteLine("Invalid position for enemy.");
                    }
                    else
                    {
                        game.AddEnemy(new Enemy(name, imgPath, new Map.Position(x, y)));
                        Console.WriteLine("Enemy added to the map.");
                    }
                    break;
                case 3:
                    for (int index = 0; index < game.Enemies.Count; index++)
                    {
                        var enemy = game.Enemies[index];
                        Console.WriteLine($"{index + 1}. {enemy.Name} at ({enemy.Position.X}, {enemy.Position.Y})");
                    }
                    Console.Write("Enter Enemy Index to Update (starting from 1): ");
                    int.TryParse(Console.ReadLine(), out int enemyIndex);
                    enemyIndex -= 1; // convert to 0-based index
                    if (enemyIndex < 0 || enemyIndex >= game.Enemies.Count)
                    {
                        Console.WriteLine("Invalid enemy index.");
                        break;
                    }
                    Console.Write("Enter new X position for enemy: ");
                    int.TryParse(Console.ReadLine(), out int newX);
                    Console.Write("Enter new Y position for enemy: ");
                    int.TryParse(Console.ReadLine(), out int newY);
                    if (game.Graph.AdjacencyList.ContainsKey(new Map.Position(newX, newY)) == false)
                    {
                        Console.WriteLine("Invalid position for enemy.");
                    }
                    else
                    {
                        game.Enemies[enemyIndex].Position = new Map.Position(newX, newY);
                        Console.WriteLine("Enemy position updated.");
                    }
                    break;
                case 4:
                    for (int index = 0; index < game.Enemies.Count; index++)
                    {
                        var enemy = game.Enemies[index];
                        Console.WriteLine($"{index + 1}. {enemy.Name} at ({enemy.Position.X}, {enemy.Position.Y})");
                    }
                    Console.Write("Enter Enemy Index to Remove (starting from 1): ");
                    int.TryParse(Console.ReadLine(), out int removeIndex);
                    removeIndex -= 1; // convert to 0-based index
                    if (removeIndex < 0 || removeIndex >= game.Enemies.Count)
                    {
                        Console.WriteLine("Invalid enemy index.");
                        break;
                    }
                    else
                    {
                        if (game.RemoveEnemyAt(removeIndex))
                        {
                            Console.WriteLine("Enemy removed from the map.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to remove enemy from the map.");
                        }
                    }
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    static void ManagePlayerMenu(GameState game)
    {
        while (true)
        {

            Console.WriteLine("---------------------------");
            Console.WriteLine("Manage Player Menu");
            Console.WriteLine("---------------------------");
            Console.WriteLine("1. Add Player");
            Console.WriteLine("2. Update Player Position");
            Console.WriteLine("3. Remove Player");
            Console.WriteLine("0. Return to Previous Menu");
            Console.Write("Select an option: ");
            int.TryParse(Console.ReadLine(), out int choice);
            Console.Clear();

            switch (choice)
            {
                case 1:
                    if (game.Player != null)
                    {
                        Console.WriteLine("Player found on the map.");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Enter Player Name: ");
                        string name = Console.ReadLine()?.Trim() ?? "";
                        if (string.IsNullOrEmpty(name))
                        {
                            Console.WriteLine("Invalid name for player.");
                            break;
                        }
                        Console.WriteLine("Enter Player Image Path: ");
                        string imgPath = Console.ReadLine()?.Trim() ?? "";
                        if (string.IsNullOrEmpty(imgPath))
                        {
                            Console.WriteLine("Invalid image path for player.");
                            break;
                        }
                        Console.Write("Enter new X position for player: ");
                        int.TryParse(Console.ReadLine(), out int x);
                        Console.Write("Enter new Y position for player: ");
                        int.TryParse(Console.ReadLine(), out int y);
                        if (game.SetPlayer(new Player(name, imgPath, new Map.Position(x, y))) == false)
                        {
                            Console.WriteLine("Invalid position for player.");
                        }
                        else
                        {
                            Console.WriteLine("Player added to the map.");
                        }
                    }
                    break;
                case 2:
                    if (game.Player == null)
                    {
                        Console.WriteLine("No player found on the map.");
                        break;
                    }
                    else
                    {
                        Console.Write("Enter new X position for player: ");
                        int.TryParse(Console.ReadLine(), out int x);
                        Console.Write("Enter new Y position for player: ");
                        int.TryParse(Console.ReadLine(), out int y);
                        if (game.UpdatePlayerPosition(new Map.Position(x, y)) == false)
                        {
                            Console.WriteLine("Invalid position for player.");
                        }
                        else
                        {
                            Console.WriteLine("Player position updated.");
                        }
                    }
                    break;
                case 3:
                    if (game.Player == null)
                    {
                        Console.WriteLine("No player found on the map.");
                        break;
                    }
                    else
                    {
                        if (game.RemovePlayer())
                        {
                            Console.WriteLine("Player removed from the map.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to remove player from the map.");
                        }
                    }
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    static void SubMenu(GameState game)
    {
        Console.WriteLine("Map generated successfully.");
        while (true)
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine("Map Configuration Menu");
            Console.WriteLine("---------------------------");
            Console.WriteLine("1. View Map (Graphical)");
            Console.WriteLine("2. View Map (Numeric)");
            Console.WriteLine("3. View Map Report");
            Console.WriteLine("4. View Map JSON Configuration");
            Console.WriteLine("5. View Enemies to Player Paths");
            Console.WriteLine("6. Manage Player");
            Console.WriteLine("7. Manage Enemies");
            Console.WriteLine("0. Exit to Main Menu");
            Console.WriteLine("Select an option: ");
            int.TryParse(Console.ReadLine(), out int choice);
            Console.Clear();
            switch (choice)
            {
                case 1:
                    Printer.PrintMap(game, "graphical");
                    break;
                case 2:
                    Printer.PrintMap(game, "default");
                    break;
                case 3:
                    Printer.PrintReport(game);
                    break;
                case 4:
                    Console.WriteLine("---------------------------");
                    Console.WriteLine("Map JSON:");
                    Console.WriteLine("---------------------------");
                    Console.WriteLine(game.Config);
                    break;
                case 5:
                    Printer.PrintEnemiesToPlayerPaths(game);
                    break;
                case 6:
                    ManagePlayerMenu(game);
                    break;
                case 7:
                    ManageEnemyMenu(game);
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
            Console.WriteLine();
        }
    }
}