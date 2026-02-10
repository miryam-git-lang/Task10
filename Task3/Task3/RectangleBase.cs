internal class RectangleBase : ShapeBase
{
	public double Length;

	public RectangleBase(double length, string Color) : base(Color)
	{
		Length = length;
	}

	public void FindArea()
	{
		Area = Length * Length;

		Console.WriteLine(Area);
	}
}