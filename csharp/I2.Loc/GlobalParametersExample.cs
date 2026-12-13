using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x2000158")]
public class GlobalParametersExample : RegisterGlobalParameters
{
	[Token(Token = "0x600098B")]
	[Address(RVA = "0x2493054", Offset = "0x248F054", VA = "0x2493054", Slot = "7")]
	public override string GetParameterValue(string ParamName)
	{
		return null;
	}

	[Token(Token = "0x600098C")]
	[Address(RVA = "0x2493140", Offset = "0x248F140", VA = "0x2493140")]
	public GlobalParametersExample()
	{
	}
}
