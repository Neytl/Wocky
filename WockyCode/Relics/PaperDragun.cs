using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace Wocky.WockyCode.Relics;

public class PaperDragun() : WockyRelic
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        WockyTips.RelicHoverTip<PaperKrane>(),
        WockyTips.RelicHoverTip<PaperPhrog>(),
        WockyTips.RelicHoverTip<PaperFawx>()
    };
    public override async Task AfterObtained()
    {
        _ = await RelicCmd.Obtain(ModelDb.GetById<RelicModel>(ModelDb.GetId<PaperKrane>()).ToMutable(), Owner);
        _ = await RelicCmd.Obtain(ModelDb.GetById<RelicModel>(ModelDb.GetId<PaperPhrog>()).ToMutable(), Owner);
        _ = await RelicCmd.Obtain(ModelDb.GetById<RelicModel>(ModelDb.GetId<PaperFawx>()).ToMutable(), Owner);
    }
}