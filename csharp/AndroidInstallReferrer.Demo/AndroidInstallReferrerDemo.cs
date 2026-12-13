using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace AndroidInstallReferrer.Demo;

[Token(Token = "0x2000370")]
public class AndroidInstallReferrerDemo : MonoBehaviour
{
	[Token(Token = "0x4001590")]
	[FieldOffset(Offset = "0x20")]
	public GameObject InfoBlock;

	[Token(Token = "0x4001591")]
	[FieldOffset(Offset = "0x28")]
	public GameObject ErrorBlock;

	[Token(Token = "0x4001592")]
	[FieldOffset(Offset = "0x30")]
	public Text InstallReferrer;

	[Token(Token = "0x4001593")]
	[FieldOffset(Offset = "0x38")]
	public string InstallReferrerFormat;

	[Token(Token = "0x4001594")]
	[FieldOffset(Offset = "0x40")]
	public Text InstallVersion;

	[Token(Token = "0x4001595")]
	[FieldOffset(Offset = "0x48")]
	public string InstallVersionFormat;

	[Token(Token = "0x4001596")]
	[FieldOffset(Offset = "0x50")]
	public Text GooglePlayInstant;

	[Token(Token = "0x4001597")]
	[FieldOffset(Offset = "0x58")]
	public string GooglePlayInstantFormat;

	[Token(Token = "0x4001598")]
	[FieldOffset(Offset = "0x60")]
	public Text InstallBeginTimestampSeconds;

	[Token(Token = "0x4001599")]
	[FieldOffset(Offset = "0x68")]
	public string InstallBeginTimestampSecondsFormat;

	[Token(Token = "0x400159A")]
	[FieldOffset(Offset = "0x70")]
	public Text InstallBeginTimestampServerSeconds;

	[Token(Token = "0x400159B")]
	[FieldOffset(Offset = "0x78")]
	public string InstallBeginTimestampServerSecondsFormat;

	[Token(Token = "0x400159C")]
	[FieldOffset(Offset = "0x80")]
	public Text ReferrerClickTimestampSeconds;

	[Token(Token = "0x400159D")]
	[FieldOffset(Offset = "0x88")]
	public string ReferrerClickTimestampSecondsFormat;

	[Token(Token = "0x400159E")]
	[FieldOffset(Offset = "0x90")]
	public Text ReferrerClickTimestampServerSeconds;

	[Token(Token = "0x400159F")]
	[FieldOffset(Offset = "0x98")]
	public string ReferrerClickTimestampServerSecondsFormat;

	[Token(Token = "0x40015A0")]
	[FieldOffset(Offset = "0xA0")]
	public Text Error;

	[Token(Token = "0x40015A1")]
	[FieldOffset(Offset = "0xA8")]
	public string ErrorFormat;

	[Token(Token = "0x40015A2")]
	private const string Unknown = "Unknown";

	[Token(Token = "0x6001D4C")]
	[Address(RVA = "0x2427CA8", Offset = "0x2423CA8", VA = "0x2427CA8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D4D")]
	[Address(RVA = "0x2427D2C", Offset = "0x2423D2C", VA = "0x2427D2C")]
	private void Update()
	{
	}

	[Token(Token = "0x6001D4E")]
	[Address(RVA = "0x2427D98", Offset = "0x2423D98", VA = "0x2427D98")]
	private void OnGetData(InstallReferrerData data)
	{
	}

	[Token(Token = "0x6001D4F")]
	[Address(RVA = "0x2428290", Offset = "0x2424290", VA = "0x2428290")]
	public AndroidInstallReferrerDemo()
	{
	}
}
