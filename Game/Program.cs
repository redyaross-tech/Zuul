class Program
{
	public static async Task Main(string[] args)
	{
		// Create and play the Game.
		Game game = new Game();
		await game.Play();
	}
}
