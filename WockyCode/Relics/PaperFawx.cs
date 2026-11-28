using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace Wocky.WockyCode.Relics;

public class PaperFawx() : WockyRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Event;
    
    public override Decimal ModifyDamageMultiplicative(
        Creature? target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (!props.IsPoweredAttack() || cardSource == null || dealer != this.Owner.Creature && dealer != this.Owner.Osty)
            return 1M;
        
        if (target == null || target.Block <= 0)
            return 1M;
            
        // Reference: PenNib
        return 1.2M;
    }

}