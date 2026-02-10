using System.Formats.Asn1;

internal class CircleBase : ShapeBase
{
	public double Radius;

	public CircleBase(double radius, string Color) : base(Color)
	{
		Radius = radius;
	}

	public void FindArea(int pi)
	{
		Area = pi * Radius * Radius;

		Console.WriteLine(Area);
	}
}



