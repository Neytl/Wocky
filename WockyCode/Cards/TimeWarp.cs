using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using Wocky.WockyCode.Cards;

namespace Wocky.WockyCode.Cards;

[Pool(typeof(EventCardPool))]
public class TimeWarp() : WockyCard(2, CardType.Skill,
    CardRarity.Ancient, TargetType.None)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // TODO...
        
    }

    protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);
}