using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Wocky.WockyCode.Relics;

public class HoardersRing() : WockyRelic
{
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != this.Owner || player.Creature.CombatState == null)
            return;
        this.Flash();

        IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage(choiceContext, player.Creature.CombatState.HittableEnemies, player.Relics.Count, ValueProp.Unpowered, this.Owner.Creature);
    }
}