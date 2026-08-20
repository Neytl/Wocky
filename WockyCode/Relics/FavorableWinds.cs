using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace Wocky.WockyCode.Relics;

public class FavorableWinds() : WockyRelic
{
    // Give three relics away
    public override bool HasUponPickupEffect => true;
    public override async Task AfterObtained()
    {
        for (int i = 0; i < 2; i++)
        {
            RelicModel? relicToRemove = this.Owner.Relics.LastOrDefault(relic => relic != this);
            if (relicToRemove == null) return;
            await RelicCmd.Remove(relicToRemove);
        }
    }

    // Energy gain
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.ForEnergy(this)];
    public override Decimal ModifyMaxEnergy(Player player, Decimal amount)
    {
        return player != Owner ? amount : amount + DynamicVars.Energy.IntValue;
    }
}