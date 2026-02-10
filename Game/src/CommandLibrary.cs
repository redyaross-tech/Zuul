using System.Collections.Generic;

class CommandLibrary
{
	// A List that holds all valid command words
	private readonly List<string> validCommands;

	// Constructor - initialise the command words.
	public CommandLibrary()
	{
		validCommands = new List<string>();

		validCommands.Add("help");
		validCommands.Add("go");
		validCommands.Add("quit");
		validCommands.Add("look");
		validCommands.Add("take");
		validCommands.Add("drop");
		validCommands.Add("show");
		validCommands.Add("block");
		validCommands.Add("attack");
		validCommands.Add("death");
		validCommands.Add("win");
		validCommands.Add("dodge");
	}

	// Check whether a given string is a valid command word.
	// Return true if it is, false if it isn't.
	public bool IsValidCommandWord(string instring)
	{
		return validCommands.Contains(instring);
	}

	// returns a list of valid command words as a comma separated string.
	public string GetCommandsString()
	{
		return String.Join(", ", validCommands);
	}
}
/*TODO List:
  	Attcks:         ----
		Punch(hand)    |
					   |-- "attack"
		Time cut(sword)|
					----
	Block:
		Block(with hands / with shield, if is in inventory) -- "block" 
	Dodge:
		Dodge(dodge the attack) -- "dodge"
	/ \
	 |
	 |
	 |
	"all attacks are allowed if there is an enуmy nearby"*/