using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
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

    public override string? CustomScenePath   => "Wocky/images/ancients/scene.tscn";

    protected override OptionPools MakeOptionPools => new OptionPools(
        [
            // Finished
            // AncientOption<HoardersRing>(),
            // AncientOption<PaperDragun>(),
            // AncientOption<ByrdFeed>(),
            AncientOption<RustedHelm>(),
            AncientOption<ShinyRock>(),
            AncientOption<FavorableWinds>(),
            // AncientOption<SlimyWatch>(),
            // AncientOption<RuffledPlume>(),
            // AncientOption<PilferedGoods>(),
            // AncientOption<GreedySpirit>()
        ]
    );

    public override bool IsValidForAct(ActModel act)
    {
        return act.ActNumber() == 2;
    }
    
    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        List<AncientOption> options = OptionPools.Roll(Rng, this);
        
        // Move Favorable Winds to the top
        for (int i = 1; i < options.Count; i++)
        {
            if (options[i].ModelForOption is FavorableWinds)
            {
                (options[0], options[i]) = (options[i], options[0]);
                break;
            }
        }

        // Move Greedy spirit to the bottom
        for (int i = 0; i < options.Count - 1; i++)
        {
            if (options[i].ModelForOption is GreedySpirit)
            {
                (options[2], options[i]) = (options[i], options[2]);
                break;
            }
        }

        List<EventOption> result = [.. options.Select((Func<AncientOption, EventOption>)(option => RelicOption(option.ModelForOption)))];
        CurrentRelicIds = [.. options.Select((Func<AncientOption, ModelId>)(option => option.ModelForOption.Id))];

        // Generate a pilfered relic
        for (int i = 0; i < options.Count; i++)
        {
            if (options[i].ModelForOption is PilferedGoods)
            {
                // Pilfered Goods - roll a random relic from the act 2 ancients
                List<EventOption> eventOptions =
                [
                    .. ModelDb.AncientEvent<Orobas>().AllPossibleOptions,
                    .. ModelDb.AncientEvent<Pael>().AllPossibleOptions,
                    .. ModelDb.AncientEvent<Tezcatara>().AllPossibleOptions, 
                    .. ModelDb.AncientEvent<Darv>().AllPossibleOptions
                ];

                EventOption selectedOption = eventOptions[Rng.NextInt(eventOptions.Count)];
                if (selectedOption.Relic == null) return result;
                
                CurrentRelicIds[i] = selectedOption.Relic.Id;
                result[i] = PilferedOption(selectedOption.Relic);
            }
        }

        // Generate a GreedySpirit relic option
        for (int i = 0; i < options.Count; i++)
        {
            if (options[i].ModelForOption is GreedySpirit)
            {
                result[i] = GreedySpiritOption(options[i].ModelForOption, options);
            }
        }

        return result;
    }

    private EventOption PilferedOption(RelicModel relic)
    {
        relic.AssertMutable();
        if (this.Owner != null) relic.Owner = this.Owner;
        string textKey =  $"{StringHelper.Slugify(this.GetType().Name)}.pages.INITIAL.options.{relic.Id.Entry}";
        LocString title = new LocString("relics", "WOCKY-PILFERED_GOODS.pilfered");
        title.Add("Relic", new LocString("relics", relic.Id.Entry + ".title"));
        LocString description = GetOptionDescription(textKey) ?? relic.DynamicEventDescription;
        return new EventOption(this, OnChosen, title, description, textKey, relic.HoverTipsExcludingRelic).WithRelic(relic);
        
        async Task OnChosen()
        {
            var player = this.Owner;
            if (player != null)
            {
                await RelicCmd.Obtain(relic, player);
            }

            this.Done();
        }
    }
    
    // Collect all relics when selected
    private EventOption GreedySpiritOption(RelicModel relic, List<AncientOption> options)
    {
        relic.AssertMutable();
        if (this.Owner != null) relic.Owner = this.Owner;
        string textKey =  $"{StringHelper.Slugify(this.GetType().Name)}.pages.INITIAL.options.{relic.Id.Entry}";
        LocString description = GetOptionDescription(textKey) ?? relic.DynamicEventDescription;
        return new EventOption(this, OnChosen, relic.Title, description, textKey, relic.HoverTipsExcludingRelic).WithRelic(relic);
        
        async Task OnChosen()
        {
            var player = this.Owner;
            if (player != null)
            {
                foreach (var ancientOption in options)
                {
                    await RelicCmd.Obtain(ancientOption.ModelForOption, player);
                }
            }

            this.Done();
        }
    }
    
    public static List<ModelId> CurrentRelicIds = [];
}