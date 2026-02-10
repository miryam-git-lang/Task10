internal class ProductBase
{
	public string Name;
	public double Price;
	public int Count;

	public ProductBase(string name, double price, int count)
	{
		Name = name;
		Price = price;
		Count = count;

	}

	public void Detail()
	{
			Console.WriteLine($"Name: {Name} Price: {Price} Count: {Count}");
		
	}

	public void Discount(double Price, double Discount)
	{
		double discountedPrice = 0;

		discountedPrice = Price - (Price * Discount / 100);

		Console.WriteLine(discountedPrice);

	}
}