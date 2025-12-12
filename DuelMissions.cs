using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace BecomeKing
{
	// Token: 0x02000006 RID: 6
	public static class DuelMissions
	{
		// Token: 0x06000019 RID: 25 RVA: 0x0000284F File Offset: 0x00000A4F
		public static MissionInitializerRecord CreateDuelMissionInitializerRecord(string sceneName)
		{
			return new MissionInitializerRecord(sceneName);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002858 File Offset: 0x00000A58
		public static Mission OpenDuelMission(string scene, CharacterObject duelCharacter, BecomeKingBehavior behavior, bool isInsideSettlement = true)
		{
			return MissionState.OpenNew("DuelMission", DuelMissions.CreateDuelMissionInitializerRecord(scene), (Mission mission) => new MissionBehavior[]
			{
				new DuelHolmgangMissionController(duelCharacter, behavior)
			}, true, true);
		}
	}
}
