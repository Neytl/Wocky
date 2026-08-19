using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.CardRewardAlternatives;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;

namespace Wocky.WockyCode.Relics;

public class GreedySpirit() : WockyRelic
{
    public override bool HasUponPickupEffect => true;
    public override async Task AfterObtained()
    {
        foreach (ModelId option in Ancients.Wocky.CurrentRelicIds)
        {
            if (option == Id) continue;
            _ = await RelicCmd.Obtain(ModelDb.GetById<RelicModel>(option).ToMutable(), Owner);
        }
    }
    
    // Target the exact class and the "ShowScreen" method
    [HarmonyPatch(typeof(NCardRewardSelectionScreen), nameof(NCardRewardSelectionScreen.ShowScreen))]
    public class ShowScreenPatch
    {
        [HarmonyPostfix]
        public static void Postfix(
            NCardRewardSelectionScreen __result, // __result captures the returned screen instance
            IReadOnlyList<CardCreationResult> options,
            IReadOnlyList<CardRewardAlternative> extraOptions)
        {
            Log.Warn("Hooked!!!");
            // If TestMode was active, __result will be null
            if (__result == null || options.Count == 0) return;
            
            // Check if player doesn't have this relic, or if this reward was already opened
            Player owner = options[0].Card.Owner;
            if (!owner.Relics.Any(relic => relic is GreedySpirit)) return;
            
            
            Log.Warn("Options = "  + options.Count);
            Log.Warn("Deck = "  + owner.Deck.Cards.Count);
            
            if (options.Count <= owner.Deck.Cards.Count)
            {
                var alreadyCollected = true;
            
                for (var i = 0; i < options.Count; i++)
                {
                    var card = options[i].Card;
                    
                    Log.Warn("Card = "  + card.GetType());
                    Log.Warn("Check Card = "  + card.Owner.Deck.Cards[card.Owner.Deck.Cards.Count - options.Count + i].GetType());
                    
                    if (card.Owner.Deck.Cards[card.Owner.Deck.Cards.Count - options.Count + i].GetType() != card.GetType())
                    {
                        alreadyCollected = false;
                        break;
                    }
                }
            
                if (alreadyCollected) return;
            }
            
            // Add the card reward to the player
            int repeats = 0;

            foreach (RelicModel relic in owner.Relics)
            {
                if (relic is GreedySpirit)
                {
                  repeats++;
                  relic.Flash();
                }
            }
            
            _ = Task.Run(async () => {
                for (var i = 0; i < repeats; i++)
                { 
                    foreach (CardCreationResult cardReward in options)
                    {
                        CardModel cardToAdd = cardReward.Card.Owner.RunState.CloneCard(cardReward.Card);
                        cardToAdd.EndOfTurnCleanup();
                        CardCmd.PreviewCardPileAdd(
                            [await CardPileCmd.Add(cardToAdd, PileType.Deck)], .2F);
                    }
                }
            });
            
        }
    }
}
