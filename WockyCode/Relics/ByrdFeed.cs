using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;
using Wocky.WockyCode.Relics;

namespace Wocky.WockyCode.Relics;

public class ByrdFeed() : WockyRelic
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        WockyTips.RelicHoverTip<Turnip>(),
        WockyTips.RelicHoverTip<Ginger>(),
        WockyTips.RelicHoverTip<Strawberry>()
    };
    public override async Task AfterObtained()
    {
        _ = await RelicCmd.Obtain(ModelDb.GetById<RelicModel>(ModelDb.GetId<Turnip>()).ToMutable(), Owner);
        _ = await RelicCmd.Obtain(ModelDb.GetById<RelicModel>(ModelDb.GetId<Ginger>()).ToMutable(), Owner);
        _ = await RelicCmd.Obtain(ModelDb.GetById<RelicModel>(ModelDb.GetId<Strawberry>()).ToMutable(), Owner);
    }
    
}