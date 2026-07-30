using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models;
using Wocky.WockyCode.Relics;

namespace Wocky.WockyCode.Ancients;

public class Wocky : CustomAncientModel
{
    public override string? CustomMapIconPath => "Wocky/images/ancients/map_icon.png";
    public override string? CustomMapIconOutlinePath => "Wocky/images/ancients/map_icon_outline.png";

    public override string? CustomRunHistoryIconPath  => "Wocky/images/ancients/small_icon.png";

    protected override OptionPools MakeOptionPools => new OptionPools(
        [
            // Finished
            
            // Code Working
            // AncientOption<SlimyWatch>(),
            // AncientOption<HoardersRing>(),
            // AncientOption<PaperDragun>(),
            // AncientOption<ByrdFeed>(),
            
            // In Progress
            AncientOption<RustedHelm>(),
            AncientOption<ShinyRock>(),
            AncientOption<RuffledPlume>(),
            // AncientOption<GreedySpirit>(),
            // AncientOption<FavorableWinds>(),
            // AncientOption<PilferedGoods>()
        ]
    );

    public override string? CustomRunHistoryIconOutlinePath  => "Wocky/images/ancients/small_icon_outline.png";

    public override string? CustomScenePath   => "Wocky/images/ancients/scene.tscn";

    public override bool IsValidForAct(ActModel act)
    {
        return act.ActNumber() == 2;
    }
}