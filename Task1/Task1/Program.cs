class Program
{
	static void Main(string[] args)
	{
		ProductBase product = new ProductBase("Laptop", 1500, 3);

		product.Name = "Laptop";
		product.Price = 1500;
		product.Count = 3;

		double discount = 10;

		product.Discount(product.Price, discount);
		product.Detail();

		BookBase book = new BookBase("Learn C#", 20, 5, "Programming");

		book.Name = "Learn C#";
		book.Price = 20;
		book.Count = 5;
		book.Genre = "Programming";

		book.Detail();

	}

}


