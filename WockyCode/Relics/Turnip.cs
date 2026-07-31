using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using Wocky.WockyCode.Relics;

namespace Wocky.WockyCode.Relics;

public class Turnip() : WockyRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Event;

    // Reference: UnsettlingLamp
    public override Decimal ModifyPowerAmountGivenMultiplicative(
        PowerModel power,
        Creature giver,
        Decimal amount,
        Creature? target,
        CardModel? cardSource)
    {
        if (target != this.Owner.Creature || power is not FrailPower)
        {
            return 1M;
        }

        Flash();
        return 0M;
    }
}