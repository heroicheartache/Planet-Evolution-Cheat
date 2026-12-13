using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace Solo.MOST_IN_ONE;

[Token(Token = "0x200012F")]
public class HapticsExample : MonoBehaviour
{
	[Token(Token = "0x400074B")]
	[FieldOffset(Offset = "0x20")]
	public Toggle HapticToggle;

	[Token(Token = "0x400074C")]
	[FieldOffset(Offset = "0x28")]
	public MOST_HapticFeedback.CustomHapticPattern CustomHapticPatternA;

	[Token(Token = "0x400074D")]
	[FieldOffset(Offset = "0x38")]
	public MOST_HapticFeedback.CustomHapticPattern CustomHapticPatternB;

	[Token(Token = "0x60008AA")]
	[Address(RVA = "0x2483EA0", Offset = "0x247FEA0", VA = "0x2483EA0")]
	private void Start()
	{
	}

	[Token(Token = "0x60008AB")]
	[Address(RVA = "0x2483F18", Offset = "0x247FF18", VA = "0x2483F18")]
	public void GenerateBasicHaptic(MOST_HapticFeedback.HapticTypes type)
	{
	}

	[Token(Token = "0x60008AC")]
	[Address(RVA = "0x2483F78", Offset = "0x247FF78", VA = "0x2483F78")]
	public void GenerateBasicHapticWithCoolDown(MOST_HapticFeedback.HapticTypes type, float cooldown)
	{
	}

	[Token(Token = "0x60008AD")]
	[Address(RVA = "0x2483FE8", Offset = "0x247FFE8", VA = "0x2483FE8")]
	public void GenerateCustomHapticA()
	{
	}

	[Token(Token = "0x60008AE")]
	[Address(RVA = "0x2484050", Offset = "0x2480050", VA = "0x2484050")]
	public void GenerateCustomHapticB()
	{
	}

	[Token(Token = "0x60008AF")]
	[Address(RVA = "0x24840B8", Offset = "0x24800B8", VA = "0x24840B8")]
	public void HapticEnable(bool enable)
	{
	}

	[Token(Token = "0x60008B0")]
	[Address(RVA = "0x2484118", Offset = "0x2480118", VA = "0x2484118")]
	public void SelectionHaptic()
	{
	}

	[Token(Token = "0x60008B1")]
	[Address(RVA = "0x2484174", Offset = "0x2480174", VA = "0x2484174")]
	public void SuccessHaptic()
	{
	}

	[Token(Token = "0x60008B2")]
	[Address(RVA = "0x24841D0", Offset = "0x24801D0", VA = "0x24841D0")]
	public void WarningHaptic()
	{
	}

	[Token(Token = "0x60008B3")]
	[Address(RVA = "0x248422C", Offset = "0x248022C", VA = "0x248422C")]
	public void FailureHaptic()
	{
	}

	[Token(Token = "0x60008B4")]
	[Address(RVA = "0x2484288", Offset = "0x2480288", VA = "0x2484288")]
	public void LightImpactHaptic()
	{
	}

	[Token(Token = "0x60008B5")]
	[Address(RVA = "0x24842E4", Offset = "0x24802E4", VA = "0x24842E4")]
	public void MediumImpactHaptic()
	{
	}

	[Token(Token = "0x60008B6")]
	[Address(RVA = "0x2484340", Offset = "0x2480340", VA = "0x2484340")]
	public void HeavyImpactHaptic()
	{
	}

	[Token(Token = "0x60008B7")]
	[Address(RVA = "0x248439C", Offset = "0x248039C", VA = "0x248439C")]
	public void RigidImpactHaptic()
	{
	}

	[Token(Token = "0x60008B8")]
	[Address(RVA = "0x24843F8", Offset = "0x24803F8", VA = "0x24843F8")]
	public void SoftImpactHaptic()
	{
	}

	[Token(Token = "0x60008B9")]
	[Address(RVA = "0x2484454", Offset = "0x2480454", VA = "0x2484454")]
	public void SelectionHapticWithCooldown(float cooldown)
	{
	}

	[Token(Token = "0x60008BA")]
	[Address(RVA = "0x24844C0", Offset = "0x24804C0", VA = "0x24844C0")]
	public void SuccessHapticWithCooldown(float cooldown)
	{
	}

	[Token(Token = "0x60008BB")]
	[Address(RVA = "0x248452C", Offset = "0x248052C", VA = "0x248452C")]
	public void WarningHapticWithCooldown(float cooldown)
	{
	}

	[Token(Token = "0x60008BC")]
	[Address(RVA = "0x2484598", Offset = "0x2480598", VA = "0x2484598")]
	public void FailureHapticWithCooldown(float cooldown)
	{
	}

	[Token(Token = "0x60008BD")]
	[Address(RVA = "0x2484604", Offset = "0x2480604", VA = "0x2484604")]
	public void LightImpactHapticWithCooldown(float cooldown)
	{
	}

	[Token(Token = "0x60008BE")]
	[Address(RVA = "0x2484670", Offset = "0x2480670", VA = "0x2484670")]
	public void MediumImpactHapticWithCooldown(float cooldown)
	{
	}

	[Token(Token = "0x60008BF")]
	[Address(RVA = "0x24846DC", Offset = "0x24806DC", VA = "0x24846DC")]
	public void HeavyImpactHapticWithCooldown(float cooldown)
	{
	}

	[Token(Token = "0x60008C0")]
	[Address(RVA = "0x2484748", Offset = "0x2480748", VA = "0x2484748")]
	public void RigidImpactHapticWithCooldown(float cooldown)
	{
	}

	[Token(Token = "0x60008C1")]
	[Address(RVA = "0x24847B4", Offset = "0x24807B4", VA = "0x24847B4")]
	public void SoftImpactHapticWithCooldown(float cooldown)
	{
	}

	[Token(Token = "0x60008C2")]
	[Address(RVA = "0x2484820", Offset = "0x2480820", VA = "0x2484820")]
	public void ToggleHaptics(bool enabled)
	{
	}

	[Token(Token = "0x60008C3")]
	[Address(RVA = "0x2484880", Offset = "0x2480880", VA = "0x2484880")]
	public void OpenURL()
	{
	}

	[Token(Token = "0x60008C4")]
	[Address(RVA = "0x2484910", Offset = "0x2480910", VA = "0x2484910")]
	public HapticsExample()
	{
	}
}
