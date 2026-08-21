using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace Wocky.WockyCode.Relics;

public class ShinyRock() : WockyRelic
{
    // Implementation
    public override bool ShowCounter => true;
    public override int DisplayAmount => (int)DynamicVars["PlatingPower"].BaseValue;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PlatingPower>(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PlatingPower>()];

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (this.Owner.Creature.IsDead) return;
        MapPoint? currentMapPoint = this.Owner.RunState.CurrentMapPoint;

        if ((currentMapPoint != null ? (currentMapPoint.PointType != MapPointType.Unknown ? 1 : 0) : 1) != 0)
        {
            if (room is not CombatRoom) return;
        
            // Normal Combat Room
            Flash();
            await PowerCmd.Apply<PlatingPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, DynamicVars["PlatingPower"].BaseValue, Owner.Creature, null);
            return;
        }
        
        // ? Room
        PlatingValue++;
        Flash();
        if (room is not CombatRoom) return;
        
        // Combat in a ? Room
        Flash();
        await PowerCmd.Apply<PlatingPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, DynamicVars["PlatingPower"].BaseValue, Owner.Creature, null);
    }
    
    // Save Data
    [SavedProperty]
    public int PlatingValue
    {
        get => this.DisplayAmount;
        private set
        {
            this.AssertMutable();
            DynamicVars["PlatingPower"].BaseValue = value;
            this.InvokeDisplayAmountChanged();
        }
    }
}