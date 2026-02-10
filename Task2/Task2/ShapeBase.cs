internal class ShapeBase
{
	public string Color;
	public double Area;
	public ShapeBase(string color)
	{ 
		Color = color;
	}
	public void GetInfo()
	{ 
		Console.WriteLine($"Color: {Color} Area: {Area}"); 
	}
	


}
