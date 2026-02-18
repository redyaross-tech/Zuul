
using System;
using System.Diagnostics;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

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
	private CancellationTokenSource fightCancellationTokenSource; // Токен для отмены боя
	private System.Timers.Timer statsTimer;
	private System.Timers.Timer fightTimer; // Таймер для обновления статистики
	private Enemy enemy;

	// Constructor
	public Game()
	{
		IsFighting = false;
		player = new Player();
		parser = new Parser();
		CreateRooms();
		fightCancellationTokenSource = new CancellationTokenSource(); // Инициализация для боя

		// Инициализация таймера для обновления статистики каждую секунду
		statsTimer = new System.Timers.Timer(1000);
		statsTimer.Elapsed += (sender, e) => Stats();
		statsTimer.AutoReset = true;
		fightTimer = new System.Timers.Timer(5000);
		fightTimer.Elapsed += (sender, e) => enemy.Fight(player);
		fightTimer.AutoReset = true;
		statsTimer.Start();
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
		office.Chest.Put("Infinity_chestplate", Infinity_chestplate);
		theatre.Chest.Put("Infinity_leggings", Infinity_leggings);
		//Enemies
		Enemy Time_guard = new Enemy("Time_guard", 200, 100, 320);
		Enemy Allmight_creature = new Enemy("Allmight_creature", 1200, 100, 100);
		//Add enemies
		hallway.AddEnemy("Time_guard", Time_guard);
		bossfight.AddEnemy("Allmight_creature", Allmight_creature);
		// Start game outside
		player.CurrentRoom = outside;
		if(player.CurrentRoom == bossfight)
		{
			BossFight bossFight = new BossFight();
			IsFighting = true;
			bossFight.StartBossFight();
		}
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
			//StopFightTimer();
			//StopStatsTimer();
            break;
        }
        else
        {
            Command command = parser.GetCommand();
            finished = await ProcessCommand(command);
        }
	}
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
				statsTimer.Stop(); // Останавливаем таймер при выходе из игры
				fightCancellationTokenSource?.Cancel();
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
				if(player.backpack.items.TryGetValue("Shield", out Item item) && item.Itemtype == ItemType.shield)
				{
					player.IsBlocked = true;
					Console.WriteLine("You are ready to block the next attack!");
				}
				else
				{
					Console.WriteLine("You don't have a shield to block an attack");
				}
				break;
			case "dodge":
				player.IsDodged = true;
				break;
			case "attack":
				player.Attack(command);
				break;
			case "death":
				player.health = -1;
				wantToQuit = true;
				statsTimer.Stop(); // Останавливаем таймер при смерти через команду
				fightCancellationTokenSource?.Cancel();
				player.LastMessage();
				break;
			case "win":
				wantToQuit = true;
				statsTimer.Stop(); // Останавливаем таймер при победе
				fightCancellationTokenSource?.Cancel();
				player.LastMessage();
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
			await Task.Delay(5000);
			enemy.Fight(player);
		}
	}
	
	private void Stats()
	{
		Console.Write("\x1b[s");
		for(int i = 1; i < 6; i++){
			Console.SetCursorPosition(60, i);
			Console.Write("             ");
		}
		player.Heal(1F);
		Console.SetCursorPosition(60, p);
		Console.Write(@$"HP: {player.health}  ");
		Console.SetCursorPosition(60, p+1);
		Console.Write(@$"Def: {player.Defense}");
		Console.Write("\x1b[u");
		Console.Out.Flush();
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