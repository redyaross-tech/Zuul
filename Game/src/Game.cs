
using System;
using System.Diagnostics;
using System.Security;
using System.Threading.Tasks;

class Game
{
	interface IKeyboard
	{
		void PressEnter();
	}
	// Private fields
	private Parser parser;
	private Player player;
	private int p = 4;
	private bool IsFighting;
	private bool HasEnemy;
	private CancellationTokenSource statsCancellationTokenSource; // Добавлено для управления задачей

	// Constructor
	public Game()
	{
		IsFighting = false;
		player = new Player();
		parser = new Parser();
		CreateRooms();
		statsCancellationTokenSource = new CancellationTokenSource(); // Инициализация
		Task.Run(() => Stats_cout(statsCancellationTokenSource.Token)); // Передаем токен отмены
	}

	// Initialise the Rooms (and the Items)
	private void CreateRooms()
	{
		// Create the rooms
		Room outside = new Room("outside the main entrance of the university");
		Room theatre = new Room("in a theatre");
		Room pub = new Room("in the campus pub");
		Room lab = new Room("in a computing lab");
		Room office = new Room("in the computing admin office");
		Room basement = new Room("in the basement of lab with the warehouse");
		Room balconies = new Room("looking at the scene from above");
		Room hallway = new Room("in the hallway");
		Room bossfight = new Room("in the bossfight room");

		// Initialise room exits
		outside.AddExit("east", theatre);
		outside.AddExit("south", lab);
		outside.AddExit("west", pub);

		theatre.AddExit("west", outside);
		theatre.AddExit("up", balconies);

		pub.AddExit("east", outside);

		lab.AddExit("north", outside);
		lab.AddExit("east", office);
		lab.AddExit("down", basement);

		office.AddExit("west", lab);
		office.AddExit("south", hallway);

		hallway.AddExit("north", office);
		hallway.AddExit("east", bossfight);

		basement.AddExit("up", lab);
		balconies.AddExit("down", theatre);

		switch (IsFighting)
		{
			case true:
				break;
			default:
				bossfight.AddExit("west", hallway);
				break;
		}

		// Create your Items here
		Item EndTime_sword = new Item(7, "Sword with the power outside of this world", 200, 0, ItemType.weapon);
		Item Infinity_chestplate = new Item(5, "Chestplate made of clear energy", 0, 100, ItemType.armor);
		Item Infinity_helmet = new Item(5, "Helmet made of clear energy", 0, 100, ItemType.armor);
		Item Infinity_leggings = new Item(5, "Leggings made of clear energy", 0, 100, ItemType.armor);
		Item Shadow_neclace = new Item(3, "Gains 20% chance to devour all damage (WIP)", 0, 0, ItemType.misc);
		Item Shield = new Item(5, "Allows to block some attacks", 0, 0, ItemType.shield);
		// And add them to the Rooms
		lab.Chest.Put("Shadow_neclace", Shadow_neclace);
		pub.Chest.Put("Shield", Shield);
		balconies.Chest.Put("Infinity_helmet", Infinity_helmet);
		basement.Chest.Put("EndTime_sword", EndTime_sword);
		office.Chest.Put("Infifnity_chestplate", Infinity_chestplate);
		theatre.Chest.Put("Infinity_leggings", Infinity_leggings);
		//Enemies
		Enemy Time_guard = new Enemy("Time_guard", 200, 100);
		Enemy Allmight_creature = new Enemy("Allmight_creature", 1200, 100);
		//Add enemies
		hallway.AddEnemy("Time_guard", Time_guard);
		bossfight.AddEnemy("Allmight_creature", Allmight_creature);
		// Start game outside
		player.CurrentRoom = outside;
	}

	//  Main play routine. Loops until end of play.
	bool finished = false;
	public async Task Play()
{
    Console.Clear();
    Console.Write("\x1b[3J");
    PrintWelcome();

    // Главный игровой цикл
    while (!finished)
    {
        if (!player.IsAlive())
        {
            finished = true;
            statsCancellationTokenSource.Cancel();
            break;
        }
        else
        {
            Command command = parser.GetCommand();
            finished = await ProcessCommand(command);
        }
    }

    // Выводим итоговое сообщение в зависимости от состояния игрока
    if (player.IsAlive())
    {
        Console.WriteLine("Congratulations! You have won the game!");
    }
    else
    {
        Console.WriteLine("You have lost the game. Better luck next time!");
        // Не ждём нажатия Enter — сразу завершаем
    }
	Console.WriteLine("Thank you for playing.");
	Console.WriteLine("Press [Enter] to exit.");
    Console.ReadLine();
}

	// Print out the opening message for the player.
	private void PrintWelcome()
	{
		Console.WriteLine();
		Console.WriteLine("Welcome to Zuul!");
		Console.WriteLine("Zuul is a new, incredibly boring adventure game.");
		Console.WriteLine("Type 'help' if you need help.");
		Console.WriteLine();
		Console.WriteLine(player.CurrentRoom.GetLongDescription());
	}

	// Given a command, process (that is: execute) the command.
	// If this command ends the game, it returns true.
	// Otherwise false is returned.
	private async Task<bool> ProcessCommand(Command command)
	{
		bool wantToQuit = false;

		if(command.IsUnknown() && player.IsAlive())
		{
			Console.WriteLine("I don't know what you mean...");
			return wantToQuit; // false
		}

		switch (command.CommandWord)
		{
			case "help":
				PrintHelp();
				break;
			case "go":
				await GoRoom(command);
				player.Damage(10);
				break;
			case "quit":
				wantToQuit = true;
				statsCancellationTokenSource.Cancel(); // Отменяем задачу при выходе из игры
				break;
			case "look":
				Console.WriteLine(player.CurrentRoom.GetLongDescription());
				break;
			case "take":
				player.TakeFromChest(command);
				break;
			case "drop":
				player.DropToChest(command);
				break;
			case "show":
				player.ShowInventory(command);
				break;
			case "block":
				player.IsBlocked = true;
				break;
			case "dodge":
				player.IsDodged = true;
				break;
			case "attack":
				player.Attack(command);
				break;
			case "death":
				wantToQuit = true;
				statsCancellationTokenSource.Cancel(); // Отменяем задачу при смерти через команду
				break;
			case "win":
				wantToQuit = true;
				statsCancellationTokenSource.Cancel(); // Отменяем задачу при победе
				break;
		}

		return wantToQuit;
	}

	// ######################################
	// implementations of user commands:
	// ######################################
	// Print out some help information.
	// Here we print the mission and a list of the command words.
	private void PrintHelp()
	{
		Console.WriteLine("You are lost. You are alone.");
		Console.WriteLine("You wander around at the university.");
		Console.WriteLine();
		// let the parser print the commands
		parser.PrintValidCommands();
	}

	// Try to go to one direction. If there is an exit, enter the new
	// room, otherwise print an error message.
	private async Task GoRoom(Command command)
	{
		if(!command.HasSecondWord())
		{
			// if there is no second word, we don't know where to go...
			Console.WriteLine("Go where? (command + definition)");
			return;
		}

		string direction = command.SecondWord;

		// Try to go to the next room.
		Room nextRoom = player.CurrentRoom.GetExit(direction);
		if (nextRoom == null)
		{
			Console.WriteLine("There is no door to "+direction+"!");
			return;
		}

		player.CurrentRoom = nextRoom;
		Console.WriteLine(player.CurrentRoom.GetLongDescription());
		if (player.CurrentRoom.Enemies.Count > 0)
		{
			Enemy enemy = player.CurrentRoom.Enemies.Values.FirstOrDefault();
			Console.WriteLine("You see an enemy!");
			_ = Task.Run(async () => await enemy.Fight(player));
		}
	}
	
	private void Stats()
	{
		for(int i = 1; i < 4; i++){
			Console.Write($"\x1b[{p-i};60H");
			Console.Write("             ");
		}
		player.Heal(1F);
		Console.Write($"\x1b[{p};60H"); 
		Console.Write(@$"HP: {player.health}");
		Console.Out.Flush();
	}
	
	private async Task Stats_cout(CancellationToken cancellationToken) // Изменен на асинхронный метод с токеном
	{
		try
		{
			while (!cancellationToken.IsCancellationRequested && player.IsAlive())
			{
				if (player.health < 100)
				{
					Console.Write("\x1b[s");
					Stats();
					Console.Write("\x1b[u");
				}
				else if (player.health <= 0)
				{
					Console.WriteLine("You are dead!");
					break;
				}
				
				// Используем Task.Delay с токеном отмены вместо Thread.Sleep
				await Task.Delay(1000, cancellationToken);
			}
		}
		catch (TaskCanceledException)
		{
			// Задача была отменена - нормальное завершение
		}
	}
}
/*TODO List:
	Final boss room:
		No common command allowed inside
		Alowed commands:
			Attack
			Block
			Dodge
	Hallway for the boss room(appart room)
	Guards in the room before final boss(no respawning)

	Map with current position
	*/