using Il2CppDummyDll;

namespace HexasphereGrid;

[Token(Token = "0x2000211")]
public class Triangle
{
	[Token(Token = "0x4000B9E")]
	[FieldOffset(Offset = "0x10")]
	public Point[] points;

	[Token(Token = "0x4000B9F")]
	[FieldOffset(Offset = "0x18")]
	public int getOrderedFlag;

	[Token(Token = "0x4000BA0")]
	[FieldOffset(Offset = "0x20")]
	private Point centroid;

	[Token(Token = "0x4000BA1")]
	[FieldOffset(Offset = "0x28")]
	private bool centroIdComputed;

	[Token(Token = "0x6000EBC")]
	[Address(RVA = "0x21EAD20", Offset = "0x21E6D20", VA = "0x21EAD20")]
	public Triangle(Point point1, Point point2, Point point3, bool register = true)
	{
	}

	[Token(Token = "0x6000EBD")]
	[Address(RVA = "0x21EAE88", Offset = "0x21E6E88", VA = "0x21EAE88")]
	public bool isAdjacentTo(Triangle tri2)
	{
		return default;
	}

	[Token(Token = "0x6000EBE")]
	[Address(RVA = "0x21EAF5C", Offset = "0x21E6F5C", VA = "0x21EAF5C")]
	public Point GetCentroid()
	{
		return null;
	}
}
