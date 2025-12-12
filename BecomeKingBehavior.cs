using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.Library;

namespace BecomeKing
{
	// Token: 0x02000004 RID: 4
	public class BecomeKingBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002067 File Offset: 0x00000267
		public override void RegisterEvents()
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002069 File Offset: 0x00000269
		public void OnGameStarted(CampaignGameStarter starter)
		{
			this.AddDialogs(starter);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002072 File Offset: 0x00000272
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002074 File Offset: 0x00000274
		private void AddDialogs(CampaignGameStarter starter)
		{
			InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] Diálogos de liderazgo registrados."));
			starter.AddPlayerLine("bk_leadership_root_player", "hero_main_options", "bk_leadership_root", "Quiero hablar del liderazgo del reino.", new ConversationSentence.OnConditionDelegate(this.LeadershipRootCondition), null, 100, null, null);
			starter.AddDialogLine("bk_leadership_root_lord", "bk_leadership_root", "bk_leadership_options", "Habla, {PLAYER_NAME}. ¿Qué propones?", null, null, 100, null);
			starter.AddPlayerLine("bk_call_election_player", "bk_leadership_options", "bk_call_election_answer", "Creo que es momento de que el consejo elija un nuevo gobernante.", new ConversationSentence.OnConditionDelegate(this.CanCallElection), null, 100, null, null);
			starter.AddDialogLine("bk_call_election_answer", "bk_call_election_answer", "close_window", "{=bk_call_election_ok}Muy bien, que el consejo se reúna.", null, new ConversationSentence.OnConsequenceDelegate(this.CallElection), 100, null);
			starter.AddPlayerLine("bk_challenge_duel_player", "bk_leadership_options", "bk_challenge_duel_reason", "Te desafío a un holmgang por el mando.", new ConversationSentence.OnConditionDelegate(this.CanOfferDuel), null, 100, null, null);
			starter.AddDialogLine("bk_challenge_duel_lord", "bk_challenge_duel_reason", "bk_challenge_duel_reason_player", "{=bk_duel_intro}¿Un duelo por la corona? No esperaba menos de ti.", null, null, 100, null);
			starter.AddPlayerLine("bk_duel_reason_harsh", "bk_challenge_duel_reason_player", "bk_duel_reason_end", "Estás llevando este reino al abismo. Tomaré las riendas.", null, new ConversationSentence.OnConsequenceDelegate(this.OnChooseHarshReason), 100, null, null);
			starter.AddPlayerLine("bk_duel_reason_respect", "bk_challenge_duel_reason_player", "bk_duel_reason_end", "No estoy de acuerdo con muchas de tus decisiones, pero te respeto. Quiero el trono por el bien de nuestros clanes.", null, new ConversationSentence.OnConsequenceDelegate(this.OnChooseRespectReason), 100, null, null);
			starter.AddPlayerLine("bk_duel_reason_cancel", "bk_challenge_duel_reason_player", "lord_pretalk", "Me equivoqué, no fue lo que quise decir.", null, new ConversationSentence.OnConsequenceDelegate(this.OnCancelDuel), 100, null, null);
			starter.AddDialogLine("bk_duel_reason_lord_end", "bk_duel_reason_end", "close_window", "{=bk_duel_ok}Sea. Nos batiremos según la costumbre.", null, new ConversationSentence.OnConsequenceDelegate(this.StartLeadershipDuel), 100, null);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002230 File Offset: 0x00000430
		private bool LeadershipRootCondition()
		{
			Clan playerClan = Clan.PlayerClan;
			Kingdom kingdom = (playerClan != null) ? playerClan.Kingdom : null;
			return kingdom != null && kingdom.Leader == Hero.OneToOneConversationHero && kingdom.Leader != Hero.MainHero && playerClan.Tier >= 5;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002280 File Offset: 0x00000480
		private static bool IsVikingCulture(Kingdom kingdom)
		{
			CultureObject culture = kingdom.Culture;
			string a = (culture != null) ? culture.StringId : null;
			return a == "battania" || a == "sturgia" || a == "nord";
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022C7 File Offset: 0x000004C7
		private bool HasCouncilPolicy(Kingdom kingdom)
		{
			return kingdom.ActivePolicies.Any<PolicyObject>();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022D4 File Offset: 0x000004D4
		private bool CanCallElection()
		{
			Clan playerClan = Clan.PlayerClan;
			Kingdom kingdom = (playerClan != null) ? playerClan.Kingdom : null;
			return kingdom != null && kingdom.Leader == Hero.OneToOneConversationHero && kingdom.Leader != Hero.MainHero && playerClan.Tier >= 5 && (!BecomeKingBehavior.IsVikingCulture(kingdom) || this.HasCouncilPolicy(kingdom));
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002333 File Offset: 0x00000533
		private void CallElection()
		{
			this.CreateElectionDecision();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000233C File Offset: 0x0000053C
		private void CreateElectionDecision()
		{
			Clan playerClan = Clan.PlayerClan;
			Kingdom kingdom = (playerClan != null) ? playerClan.Kingdom : null;
			if (kingdom == null)
			{
				InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] Error: No hay reino."));
				return;
			}
			Clan playerClan2 = Clan.PlayerClan;
			if (playerClan2 == null)
			{
				InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] Error: No hay clan del jugador."));
				return;
			}
			if ((from c in kingdom.Clans
			where !c.IsEliminated && c.Leader != null
			select c).ToList<Clan>().Count < 2)
			{
				InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] Error: No hay suficientes clanes para una elección."));
				return;
			}
			try
			{
				KingSelectionKingdomDecision kingdomDecision = new KingSelectionKingdomDecision(playerClan2, null);
				kingdom.AddDecision(kingdomDecision, false);
				InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] ✓ Decisión de elección agregada. Abre el menú del reino (K) y ve a 'Decisiones' para votar."));
			}
			catch (Exception ex)
			{
				InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] Error al crear decisión: " + ex.Message));
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002420 File Offset: 0x00000620
		private bool CanOfferDuel()
		{
			Clan playerClan = Clan.PlayerClan;
			Kingdom kingdom = (playerClan != null) ? playerClan.Kingdom : null;
			return kingdom != null && kingdom.Leader == Hero.OneToOneConversationHero && kingdom.Leader != Hero.MainHero && playerClan.Tier >= 5 && BecomeKingBehavior.IsVikingCulture(kingdom);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000247C File Offset: 0x0000067C
		private void OnChooseHarshReason()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			if (oneToOneConversationHero != null)
			{
				ChangeRelationAction.ApplyPlayerRelation(oneToOneConversationHero, -10, true, true);
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000249C File Offset: 0x0000069C
		private void OnChooseRespectReason()
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000024A0 File Offset: 0x000006A0
		private void OnCancelDuel()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			if (oneToOneConversationHero != null)
			{
				ChangeRelationAction.ApplyPlayerRelation(oneToOneConversationHero, -1, true, true);
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000024C0 File Offset: 0x000006C0
		private void StartLeadershipDuel()
		{
			InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] ✓ DUELO INICIADO (SIMULADO)"));
			Clan playerClan = Clan.PlayerClan;
			Kingdom kingdom = (playerClan != null) ? playerClan.Kingdom : null;
			if (kingdom == null)
			{
				InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] ✗ Error: No hay reino."));
				return;
			}
			Hero leader = kingdom.Leader;
			if (leader == null)
			{
				InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] ✗ Error: No hay rey."));
				return;
			}
			InformationManager.DisplayMessage(new InformationMessage(string.Format("[BecomeKing] ¡VICTORIA SIMULADA contra {0}!", leader.Name)));
			bool flag = (float)Hero.MainHero.GetRelation(leader) <= -5f;
			try
			{
				ChangeRulingClanAction.Apply(kingdom, Clan.PlayerClan);
				InformationManager.DisplayMessage(new InformationMessage(string.Format("[BecomeKing] ✓ ¡{0} es ahora la casa gobernante de {1}!", Clan.PlayerClan.Name, kingdom.Name)));
				if (flag)
				{
					KillCharacterAction.ApplyByMurder(leader, Hero.MainHero, true);
					InformationManager.DisplayMessage(new InformationMessage(string.Format("[BecomeKing] {0} ha sido asesinado.", leader.Name)));
				}
			}
			catch (Exception ex)
			{
				InformationManager.DisplayMessage(new InformationMessage("[BecomeKing] ✗ Error al aplicar cambio: " + ex.Message));
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000025D4 File Offset: 0x000007D4
		public void OnDuelFinished(Hero king, bool playerWon, bool toDeath)
		{
			InformationManager.DisplayMessage(new InformationMessage(string.Format("[BecomeKing] Duelo finalizado. Victoria: {0}", playerWon)));
			if (!playerWon)
			{
				return;
			}
			Kingdom kingdom = king.Clan.Kingdom;
			if (kingdom == null)
			{
				return;
			}
			if (toDeath)
			{
				KillCharacterAction.ApplyByMurder(king, Hero.MainHero, true);
				InformationManager.DisplayMessage(new InformationMessage(string.Format("[BecomeKing] {0} ha sido asesinado.", king.Name)));
			}
			ChangeRulingClanAction.Apply(kingdom, Clan.PlayerClan);
			InformationManager.DisplayMessage(new InformationMessage(string.Format("[BecomeKing] ¡Eres ahora el gobernante de {0}!", kingdom.Name)));
		}

		// Token: 0x04000002 RID: 2
		private Hero _duelKing;

		// Token: 0x04000003 RID: 3
		private bool _duelToDeath;
	}
}
