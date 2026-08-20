using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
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
    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is EventRoom)
        {
            DynamicVars["PlatingPower"].BaseValue++;
            Flash();
            return;
        }
        
        if (room is not CombatRoom)
            return;
        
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