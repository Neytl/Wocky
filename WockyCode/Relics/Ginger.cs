using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Wocky.WockyCode.Relics;

public class Ginger() : WockyRelic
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
        if (target != this.Owner.Creature || power is not WeakPower)
        {
            return 1M;
        }
        
        Flash();
        return 0M;
    }
}