class Program
{
	 static void Main(string[] args)
	 { 
		ShapeBase shape = new ShapeBase("Red");
		CircleBase circle = new CircleBase(3, "Blue");

		int pi = 3;
		circle.FindArea(pi);
		circle.GetInfo(); 
	 } 
}
