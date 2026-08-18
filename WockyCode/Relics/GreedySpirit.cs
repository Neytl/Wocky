using MegaCrit.Sts2.Core.AutoSlay.Handlers.Screens;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;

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
    
    public override bool TryModifyCardRewardOptionsLate(
        Player player,
        List<CardCreationResult> cardRewards,
        CardCreationOptions options)
    {
        if (player != Owner)
            return false;

        foreach (CardCreationResult cardReward in cardRewards)
        {
            _ = Task.Run(async () => {
                CardCmd.PreviewCardPileAdd(
                    [await CardPileCmd.Add(Owner.RunState.CloneCard(cardReward.Card), PileType.Deck)], 2F);
            }); 
        }
        
        return true;
    }
    
    CardRewardScreenHandler
}