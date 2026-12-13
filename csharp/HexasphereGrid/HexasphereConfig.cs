using Il2CppDummyDll;
using UnityEngine;

namespace HexasphereGrid;

[Token(Token = "0x2000213")]
[ExecuteInEditMode]
public class HexasphereConfig : MonoBehaviour
{
	[Token(Token = "0x4000BA6")]
	[FieldOffset(Offset = "0x20")]
	[TextArea]
	public string info;

	[Token(Token = "0x4000BA7")]
	[FieldOffset(Offset = "0x28")]
	[TextArea]
	public string title;

	[Token(Token = "0x4000BA8")]
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public string config;

	[Token(Token = "0x4000BA9")]
	[FieldOffset(Offset = "0x38")]
	[HideInInspector]
	public Texture2D[] textures;

	[Token(Token = "0x6000EBF")]
	[Address(RVA = "0x21EB074", Offset = "0x21E7074", VA = "0x21EB074")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000EC0")]
	[Address(RVA = "0x21EB128", Offset = "0x21E7128", VA = "0x21EB128")]
	public void LoadConfiguration()
	{
	}

	[Token(Token = "0x6000EC1")]
	[Address(RVA = "0x21EB25C", Offset = "0x21E725C", VA = "0x21EB25C")]
	public HexasphereConfig()
	{
	}
}
