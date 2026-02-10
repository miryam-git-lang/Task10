class Program
{
	static void Main(string[] args)
	{
		ShapeBase shape = new ShapeBase("Orange");

		RectangleBase rectangle = new RectangleBase(4,"Pink");

		rectangle.FindArea();
		rectangle.GetInfo();
	}
}

