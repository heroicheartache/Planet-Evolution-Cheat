using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000062")]
public class LTBezierPath
{
	[Token(Token = "0x4000261")]
	[FieldOffset(Offset = "0x10")]
	public Vector3[] pts;

	[Token(Token = "0x4000262")]
	[FieldOffset(Offset = "0x18")]
	public float length;

	[Token(Token = "0x4000263")]
	[FieldOffset(Offset = "0x1C")]
	public bool orientToPath;

	[Token(Token = "0x4000264")]
	[FieldOffset(Offset = "0x1D")]
	public bool orientToPath2d;

	[Token(Token = "0x4000265")]
	[FieldOffset(Offset = "0x20")]
	private LTBezier[] beziers;

	[Token(Token = "0x4000266")]
	[FieldOffset(Offset = "0x28")]
	private float[] lengthRatio;

	[Token(Token = "0x4000267")]
	[FieldOffset(Offset = "0x30")]
	private int currentBezier;

	[Token(Token = "0x4000268")]
	[FieldOffset(Offset = "0x34")]
	private int previousBezier;

	[Token(Token = "0x17000027")]
	public float distance
	{
		[Token(Token = "0x60003CC")]
		[Address(RVA = "0x22E1E98", Offset = "0x22DDE98", VA = "0x22E1E98")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60003C9")]
	[Address(RVA = "0x22E1E8C", Offset = "0x22DDE8C", VA = "0x22E1E8C")]
	public LTBezierPath()
	{
	}

	[Token(Token = "0x60003CA")]
	[Address(RVA = "0x22D9A64", Offset = "0x22D5A64", VA = "0x22D9A64")]
	public LTBezierPath(Vector3[] pts_)
	{
	}

	[Token(Token = "0x60003CB")]
	[Address(RVA = "0x22D9A98", Offset = "0x22D5A98", VA = "0x22D9A98")]
	public void setPoints(Vector3[] pts_)
	{
	}

	[Token(Token = "0x60003CD")]
	[Address(RVA = "0x22E1EA4", Offset = "0x22DDEA4", VA = "0x22E1EA4")]
	public Vector3 point(float ratio)
	{
		return default;
	}

	[Token(Token = "0x60003CE")]
	[Address(RVA = "0x22E1F6C", Offset = "0x22DDF6C", VA = "0x22E1F6C")]
	public void place2d(Transform transform, float ratio)
	{
	}

	[Token(Token = "0x60003CF")]
	[Address(RVA = "0x22E2028", Offset = "0x22DE028", VA = "0x22E2028")]
	public void placeLocal2d(Transform transform, float ratio)
	{
	}

	[Token(Token = "0x60003D0")]
	[Address(RVA = "0x22E20E4", Offset = "0x22DE0E4", VA = "0x22E20E4")]
	public void place(Transform transform, float ratio)
	{
	}

	[Token(Token = "0x60003D1")]
	[Address(RVA = "0x22E2158", Offset = "0x22DE158", VA = "0x22E2158")]
	public void place(Transform transform, float ratio, Vector3 worldUp)
	{
	}

	[Token(Token = "0x60003D2")]
	[Address(RVA = "0x22E2200", Offset = "0x22DE200", VA = "0x22E2200")]
	public void placeLocal(Transform transform, float ratio)
	{
	}

	[Token(Token = "0x60003D3")]
	[Address(RVA = "0x22E2274", Offset = "0x22DE274", VA = "0x22E2274")]
	public void placeLocal(Transform transform, float ratio, Vector3 worldUp)
	{
	}

	[Token(Token = "0x60003D4")]
	[Address(RVA = "0x22E2370", Offset = "0x22DE370", VA = "0x22E2370")]
	public void gizmoDraw(float t = -1f)
	{
	}

	[Token(Token = "0x60003D5")]
	[Address(RVA = "0x22E245C", Offset = "0x22DE45C", VA = "0x22E245C")]
	public float ratioAtPoint(Vector3 pt, float precision = 0.01f)
	{
		return default;
	}
}
