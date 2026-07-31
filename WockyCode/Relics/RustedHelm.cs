using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using Wocky.WockyCode.Relics;

namespace Wocky.WockyCode.Relics;

public class RustedHelm() : WockyRelic
{
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VigorPower>(1)];
    
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != this.Owner || cardPlay.Card.Rarity != CardRarity.Basic)
            return;

        Flash();
        await PowerCmd.Apply<VigorPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, DynamicVars["VigorPower"].BaseValue, Owner.Creature, null);
        DynamicVars["VigorPower"].BaseValue++;
    }

    public override Task AfterCombatVictoryEarly(CombatRoom _)
    {
        DynamicVars["VigorPower"].BaseValue = 1;
        return Task.CompletedTask;
    }
}