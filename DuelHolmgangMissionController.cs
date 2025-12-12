using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BecomeKing
{
	// Token: 0x02000005 RID: 5
	public class DuelHolmgangMissionController : MissionLogic
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002665 File Offset: 0x00000865
		public DuelHolmgangMissionController(CharacterObject duelCharacter, BecomeKingBehavior behavior)
		{
			this._duelCharacter = duelCharacter;
			this._behavior = behavior;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000267B File Offset: 0x0000087B
		public override void AfterStart()
		{
			base.AfterStart();
			this.InitializeMissionTeams();
			InformationManager.DisplayMessage(new InformationMessage(string.Format("[BecomeKing] ¡Duelo en la arena iniciado! Vence a {0}", this._duelCharacter.Name)));
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000026A8 File Offset: 0x000008A8
		private void InitializeMissionTeams()
		{
			try
			{
				if (base.Mission.Teams.Count == 0)
				{
					base.Mission.Teams.Add(BattleSideEnum.Attacker, Hero.MainHero.MapFaction.Color, Hero.MainHero.MapFaction.Color2, null, true, false, true);
				}
				if (base.Mission.Teams.Count == 1)
				{
					base.Mission.Teams.Add(BattleSideEnum.Defender, this._duelCharacter.Culture.Color, this._duelCharacter.Culture.Color2, null, false, true, true);
				}
				if (base.Mission.Teams.Count >= 1)
				{
					base.Mission.PlayerTeam = base.Mission.Teams[0];
				}
			}
			catch (Exception ex)
			{
				InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] Error inicializando equipos: " + ex.Message));
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000027A4 File Offset: 0x000009A4
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, killingBlow);
			if (this._duelHasEnded)
			{
				return;
			}
			if (!affectedAgent.IsHuman)
			{
				return;
			}
			if (agentState == AgentState.Killed)
			{
				if (affectedAgent.IsPlayerControlled)
				{
					this._duelWon = false;
					this._duelHasEnded = true;
					InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] ¡DERROTA! Has caído en el combate"));
					return;
				}
				this._duelWon = true;
				this._duelHasEnded = true;
				InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] ¡VICTORIA! ¡Tu oponente ha caído!"));
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002815 File Offset: 0x00000A15
		protected override void OnEndMission()
		{
			if (this._behavior != null && this._duelCharacter.HeroObject != null)
			{
				this._behavior.OnDuelFinished(this._duelCharacter.HeroObject, this._duelWon, false);
			}
			base.OnEndMission();
		}

		// Token: 0x04000004 RID: 4
		private CharacterObject _duelCharacter;

		// Token: 0x04000005 RID: 5
		private BecomeKingBehavior _behavior;

		// Token: 0x04000006 RID: 6
		private Agent _duelAgent;

		// Token: 0x04000007 RID: 7
		private bool _duelHasEnded;

		// Token: 0x04000008 RID: 8
		private bool _duelWon;
	}
}
