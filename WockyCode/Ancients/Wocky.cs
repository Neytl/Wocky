using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Relics;
using Wocky.WockyCode.Relics;

namespace Wocky.WockyCode.Ancients;

public class Wocky : CustomAncientModel
{
    public override string? CustomMapIconPath => "Wocky/images/ancients/map_icon.png";
    public override string? CustomMapIconOutlinePath => "Wocky/images/ancients/map_icon_outline.png";

    public override string? CustomRunHistoryIconPath  => "Wocky/images/ancients/small_icon.png";

    public override string? CustomRunHistoryIconOutlinePath  => "Wocky/images/ancients/small_icon_outline.png";

    protected override OptionPools MakeOptionPools => new OptionPools(
        [
            // Finished
            
            // Code Working
            // AncientOption<HoardersRing>(),
            AncientOption<PaperDragun>(),
            AncientOption<ByrdFeed>(),
            // AncientOption<RustedHelm>(),
            // AncientOption<ShinyRock>(),
            // AncientOption<FavorableWinds>(),
            // AncientOption<SlimyWatch>(),
            // AncientOption<RuffledPlume>(),
            
            // In Progress
            AncientOption<GreedySpirit>(),
            // AncientOption<PilferedGoods>()
        ]
    );

    public override string? CustomScenePath   => "Wocky/images/ancients/scene.tscn";

    public override bool IsValidForAct(ActModel act)
    {
        return act.ActNumber() == 2;
    }
    
    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        List<AncientOption> options = OptionPools.Roll(Rng, this);
        
        CurrentRelicIds = [.. options.Select((Func<AncientOption, ModelId>)(option => option.ModelForOption.Id))];

        Log.Warn(" = Searching...");
        for (int i = 0; i < options.Count; i++)
        {
            if (options[i].ModelForOption is PilferedGoods)
            {
                Log.Warn(" = Found!");

                // Pilfered Goods - roll a random relic from the act 2 ancients
                List<AncientOption> eventOptions =
                [
                    .. OptionPools.Roll(Rng, ModelDb.AncientEvent<Orobas>()),
                    .. OptionPools.Roll(Rng, ModelDb.AncientEvent<Pael>()),
                    .. OptionPools.Roll(Rng, ModelDb.AncientEvent<Tezcatara>()),
                    .. OptionPools.Roll(Rng, ModelDb.AncientEvent<Darv>())
                ];

                foreach (var option in eventOptions)
                {
                    Log.Warn(" = " + option.ModelForOption.Id);
                }
                
                CurrentRelicIds[i] = eventOptions[Rng.NextInt(eventOptions.Count)].ModelForOption.Id;
            }
        }
        
        return [.. options.Select((Func<AncientOption, EventOption>)(option => RelicOption(option.ModelForOption)))];
    }

    public static List<ModelId> CurrentRelicIds = [];
}