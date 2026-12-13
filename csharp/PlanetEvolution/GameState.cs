using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x200034F")]
public struct GameState
{
	[Token(Token = "0x40014B1")]
	[FieldOffset(Offset = "0x0")]
	public int Technical_GameVersion;

	[Token(Token = "0x40014B2")]
	[FieldOffset(Offset = "0x4")]
	public int Technical_AppInstallVersion;

	[Token(Token = "0x40014B3")]
	[FieldOffset(Offset = "0x8")]
	public string Technical_Platform;

	[Token(Token = "0x40014B4")]
	[FieldOffset(Offset = "0x10")]
	public string Technical_DeviceID;

	[Token(Token = "0x40014B5")]
	[FieldOffset(Offset = "0x18")]
	public string Player_PlayerIngameName;

	[Token(Token = "0x40014B6")]
	[FieldOffset(Offset = "0x20")]
	public string Player_UnqiueIDPublic;

	[Token(Token = "0x40014B7")]
	[FieldOffset(Offset = "0x28")]
	public string Player_UniqueIDPrivate;

	[Token(Token = "0x40014B8")]
	[FieldOffset(Offset = "0x30")]
	public string Player_UniqueIDAuth;

	[Token(Token = "0x40014B9")]
	[FieldOffset(Offset = "0x38")]
	public bool Player_InLoveWithUs;

	[Token(Token = "0x40014BA")]
	[FieldOffset(Offset = "0x40")]
	public long Player_IngamePlayTime;

	[Token(Token = "0x40014BB")]
	[FieldOffset(Offset = "0x48")]
	public double Progress_PlayerCurrentScore;

	[Token(Token = "0x40014BC")]
	[FieldOffset(Offset = "0x50")]
	public double Progress_PlayerTotalScore;

	[Token(Token = "0x40014BD")]
	[FieldOffset(Offset = "0x58")]
	public int Progress_PlayerPrestigeLevel;

	[Token(Token = "0x40014BE")]
	[FieldOffset(Offset = "0x60")]
	public double Progress_PlayerPrestigeMultiplicator;

	[Token(Token = "0x40014BF")]
	[FieldOffset(Offset = "0x68")]
	public int[] Progress_PlayerDoubleTapLevels;

	[Token(Token = "0x40014C0")]
	[FieldOffset(Offset = "0x70")]
	public int[] Progress_PlayerUpgradesLevels;

	[Token(Token = "0x40014C1")]
	[FieldOffset(Offset = "0x78")]
	public int Progress_CurrentActivePlanetIndex;

	[Token(Token = "0x40014C2")]
	[FieldOffset(Offset = "0x7C")]
	public int Progress_LastUnlockedPlanetIndex;

	[Token(Token = "0x40014C3")]
	[FieldOffset(Offset = "0x80")]
	public float[] Progress_PlanetTilesUnlockedPercentages;

	[Token(Token = "0x40014C4")]
	[FieldOffset(Offset = "0x88")]
	public int[] Progress_CurrentPlanetMatterLevels;

	[Token(Token = "0x40014C5")]
	[FieldOffset(Offset = "0x90")]
	public int[] Progress_PreviousPlanetsMatterLevels;

	[Token(Token = "0x40014C6")]
	[FieldOffset(Offset = "0x98")]
	public int Currency_PremiumCurrencyCount;

	[Token(Token = "0x40014C7")]
	[FieldOffset(Offset = "0x9C")]
	public int Currency_PremiumCurrencyTotalCount;

	[Token(Token = "0x40014C8")]
	[FieldOffset(Offset = "0xA0")]
	public int Currency_PremiumCurrencyPaidForMatterUpgradesCurrentPrestigeLevel;

	[Token(Token = "0x40014C9")]
	[FieldOffset(Offset = "0xA4")]
	public int Currency_PremiumCurrencyCollectedThroughTaps;

	[Token(Token = "0x40014CA")]
	[FieldOffset(Offset = "0xA8")]
	public int Currency_PremiumCurrencyCollectedThroughPassive;

	[Token(Token = "0x40014CB")]
	[FieldOffset(Offset = "0xAC")]
	public int Currency_PremiumCurrencyCollectedThroughIAPs;

	[Token(Token = "0x40014CC")]
	[FieldOffset(Offset = "0xB0")]
	public int Booster_LastActiveGravityBoosterType;

	[Token(Token = "0x40014CD")]
	[FieldOffset(Offset = "0xB4")]
	public int Booster_ActiveGravityBoosterRemainingSeconds;

	[Token(Token = "0x40014CE")]
	[FieldOffset(Offset = "0xB8")]
	public int Settings_LanguageIndex;

	[Token(Token = "0x40014CF")]
	[FieldOffset(Offset = "0xBC")]
	public int Settings_PlanetRotationSpeed;

	[Token(Token = "0x40014D0")]
	[FieldOffset(Offset = "0xC0")]
	public bool Settings_PlanetFallingObjectsEnabled;

	[Token(Token = "0x40014D1")]
	[FieldOffset(Offset = "0xC1")]
	public bool Settings_PlanetLasersEnabled;

	[Token(Token = "0x40014D2")]
	[FieldOffset(Offset = "0xC2")]
	public bool Settings_MusicEnabled;

	[Token(Token = "0x40014D3")]
	[FieldOffset(Offset = "0xC3")]
	public bool Settings_SoundEnabled;

	[Token(Token = "0x40014D4")]
	[FieldOffset(Offset = "0xC4")]
	public bool Settings_HapticEnabled;

	[Token(Token = "0x40014D5")]
	[FieldOffset(Offset = "0xC5")]
	public bool Settings_GDPRAgreed;

	[Token(Token = "0x40014D6")]
	[FieldOffset(Offset = "0xC6")]
	public bool Settings_ATTAgreed;

	[Token(Token = "0x40014D7")]
	[FieldOffset(Offset = "0xC7")]
	public bool Settings_PowerSavingModeEnabled;

	[Token(Token = "0x40014D8")]
	[FieldOffset(Offset = "0xC8")]
	public long IAP_LastPCADRewardTime;

	[Token(Token = "0x40014D9")]
	[FieldOffset(Offset = "0xD0")]
	public int IAP_PCRemainingAdsToShowCount;

	[Token(Token = "0x40014DA")]
	[FieldOffset(Offset = "0xD4")]
	public bool IAP_StarterPackPurchased;

	[Token(Token = "0x40014DB")]
	[FieldOffset(Offset = "0xD5")]
	public bool IAP_NoAdsPurchased;

	[Token(Token = "0x40014DC")]
	[FieldOffset(Offset = "0xD6")]
	public bool IAP_SpecialOffer1Purchased;

	[Token(Token = "0x40014DD")]
	[FieldOffset(Offset = "0xD8")]
	public int IAP_AdTicketsCount;

	[Token(Token = "0x40014DE")]
	[FieldOffset(Offset = "0xE0")]
	public List<ServerEvent> Events_ServerEvents;

	[Token(Token = "0x40014DF")]
	[FieldOffset(Offset = "0xE8")]
	public int Analytics_WatchedAdsCount;

	[Token(Token = "0x40014E0")]
	[FieldOffset(Offset = "0xEC")]
	public int Analytics_GameOpenedCount;

	[Token(Token = "0x40014E1")]
	[FieldOffset(Offset = "0xF0")]
	public int Analytics_BannerImpressionsCount;

	[Token(Token = "0x40014E2")]
	[FieldOffset(Offset = "0xF4")]
	public float Analytics_TotalAdRevenue;

	[Token(Token = "0x40014E3")]
	[FieldOffset(Offset = "0xF8")]
	public float Analytics_TotalIAPRevenue;

	[Token(Token = "0x40014E4")]
	[FieldOffset(Offset = "0xFC")]
	public int Analytics_SKADCV;

	[Token(Token = "0x40014E5")]
	[FieldOffset(Offset = "0x100")]
	public bool[] Tutorial_GameMenuTabsOpenedOnce;

	[Token(Token = "0x40014E6")]
	[FieldOffset(Offset = "0x108")]
	public bool Tutorial_PrestigePopupOpenedOnce;

	[Token(Token = "0x40014E7")]
	[FieldOffset(Offset = "0x110")]
	public bool[] Tutorial_PreviousPlanetMatterLevelWorldMapOpenedOnce;

	[Token(Token = "0x40014E8")]
	[FieldOffset(Offset = "0x118")]
	public int Others_PlanetSeed;

	[Token(Token = "0x40014E9")]
	[FieldOffset(Offset = "0x120")]
	public int[] Others_PlanetSeeds;

	[Token(Token = "0x40014EA")]
	[FieldOffset(Offset = "0x128")]
	public bool Others_Rate_Dialog_Shown;

	[Token(Token = "0x40014EB")]
	[FieldOffset(Offset = "0x12C")]
	public int Others_AB_Test_Group;

	[Token(Token = "0x40014EC")]
	[FieldOffset(Offset = "0x130")]
	public int Others_UploadRunner;

	[Token(Token = "0x6001C44")]
	[Address(RVA = "0x234E2F0", Offset = "0x234A2F0", VA = "0x234E2F0")]
	public string ccp()
	{
		return null;
	}
}
