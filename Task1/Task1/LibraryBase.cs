internal class BookBase: ProductBase
{
	public string Genre;

	public BookBase(string Name, double Price, int Count, string genre):base(Name, Price, Count)
	{
		Genre = genre;
	}

	public void Detail()s
	{

		Console.WriteLine($"Name: {Name} Price: {Price} Count: {Count} Genre: {Genre}");
		
	}
}