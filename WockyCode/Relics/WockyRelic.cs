using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using Wocky.WockyCode.Extensions;

namespace Wocky.WockyCode.Relics;

/// <summary>
/// This is the base class for your mod's relics, which is set up to load the relic's images from your mod's resources.
/// When creating a relic, right click the Relics folder and create a new file with the Custom Relic template.
/// This will generate a class that extends this one.
/// You can also just create the class manually; just make sure to inherit from this class.
/// </summary>

[Pool(typeof(EventRelicPool))]
public abstract class WockyRelic : CustomRelicModel
{
    //Wocky/images/relics
    public override string PackedIconPath => $"{this.GetType().Name}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{this.GetType().Name}-O.png".RelicImagePath();

    // protected override string BigIconPath => $"{this.GetType().Name}.png".BigRelicImagePath();
    protected override string BigIconPath => PackedIconPath;
    
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;
}