using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using PlanetEvolution;

[Token(Token = "0x2000266")]
public abstract class bn
{
	[Token(Token = "0x2000267")]
	public enum BuffTypes
	{
		[Token(Token = "0x4000E54")]
		STARTER_PACK_MULTIPLICATOR,
		[Token(Token = "0x4000E55")]
		TAB_SCORE_MULTIPLICATOR,
		[Token(Token = "0x4000E56")]
		PRESTIGE_MULTIPLICATOR,
		[Token(Token = "0x4000E57")]
		GRAVITY_BOOSTER,
		[Token(Token = "0x4000E58")]
		NO_ADS,
		[Token(Token = "0x4000E59")]
		CURRENT_PLANET_MATTER,
		[Token(Token = "0x4000E5A")]
		PREVIOUS_PLANETS_MATTER
	}

	[Token(Token = "0x4000E52")]
	[FieldOffset(Offset = "0x18")]
	private BuffViewHolder cpk;

	[Token(Token = "0x170001D2")]
	protected internal bool cpi
	{
		[Token(Token = "0x600144D")]
		[Address(RVA = "0x2247678", Offset = "0x2243678", VA = "0x2247678")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6001456")]
		[Address(RVA = "0x22476E8", Offset = "0x22436E8", VA = "0x22476E8")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x170001D3")]
	protected internal bool cpj
	{
		[Token(Token = "0x6001453")]
		[Address(RVA = "0x22476D4", Offset = "0x22436D4", VA = "0x22476D4")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6001450")]
		[Address(RVA = "0x224768C", Offset = "0x224368C", VA = "0x224768C")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x170001D4")]
	internal BuffViewHolder drl
	{
		[Token(Token = "0x6001452")]
		[Address(RVA = "0x22476C8", Offset = "0x22436C8", VA = "0x22476C8")]
		get
		{
			return null;
		}
		[Token(Token = "0x600145C")]
		[Address(RVA = "0x2247784", Offset = "0x2243784", VA = "0x2247784")]
		set
		{
		}
	}

	[Token(Token = "0x600144E")]
	protected abstract void xi();

	[Token(Token = "0x600144F")]
	[Address(RVA = "0x2247684", Offset = "0x2243684", VA = "0x2247684", Slot = "5")]
	protected virtual void xl(BuffViewHolder a)
	{
	}

	[Token(Token = "0x6001451")]
	[Address(RVA = "0x2247698", Offset = "0x2243698", VA = "0x2247698")]
	public bn(bool a)
	{
	}

	[Token(Token = "0x6001454")]
	internal abstract void xg();

	[Token(Token = "0x6001455")]
	[Address(RVA = "0x22476E0", Offset = "0x22436E0", VA = "0x22476E0", Slot = "7")]
	internal virtual void xh(float a)
	{
	}

	[Token(Token = "0x6001457")]
	[Address(RVA = "0x22476F4", Offset = "0x22436F4", VA = "0x22476F4")]
	internal void coe()
	{
	}

	[Token(Token = "0x6001458")]
	[Address(RVA = "0x2247720", Offset = "0x2243720", VA = "0x2247720")]
	internal void ivd()
	{
	}

	[Token(Token = "0x6001459")]
	[Address(RVA = "0x224774C", Offset = "0x224374C", VA = "0x224774C")]
	internal void xm()
	{
	}

	[Token(Token = "0x600145A")]
	internal abstract BuffTypes xk();

	[Token(Token = "0x600145B")]
	[Address(RVA = "0x2247778", Offset = "0x2243778", VA = "0x2247778", Slot = "9")]
	internal virtual bool xj(bn a)
	{
		return default;
	}
}
