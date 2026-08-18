using BaseLib.Cards.Variables;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Wocky.WockyCode.Cards;

[Pool(typeof(EventCardPool))]
public class TimeWarp() : WockyCard(2, CardType.Skill,
    CardRarity.Ancient, TargetType.None)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState?.HittableEnemies != null)
        {
            foreach (var enemy in CombatState.HittableEnemies)
            {
                await CreatureCmd.Stun(enemy);
            }
        }
        
        PlayerCmd.EndTurn(this.Owner, false);
    }

    protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);
}