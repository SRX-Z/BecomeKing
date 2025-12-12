using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace BecomeKing
{
	// Token: 0x02000007 RID: 7
	public class SubModule : MBSubModuleBase
	{
		// Token: 0x0600001B RID: 27 RVA: 0x00002898 File Offset: 0x00000A98
		protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			base.OnGameStart(game, gameStarterObject);
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			if (campaignGameStarter != null)
			{
				BecomeKingBehavior becomeKingBehavior = new BecomeKingBehavior();
				campaignGameStarter.AddBehavior(becomeKingBehavior);
				becomeKingBehavior.OnGameStarted(campaignGameStarter);
			}
		}
	}
}
