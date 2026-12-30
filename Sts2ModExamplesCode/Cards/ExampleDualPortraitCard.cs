using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using Sts2ModExamples.Core;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Sts2ModExamples.Cards;

/// <summary>
/// 示例：双尺寸卡面原生覆写（ModTemplate 2.5.4 改法）。对照 skill：card/card-portrait-sizes.md。
/// 真实原生签名（sts2.dll 0.113 元数据核对）：
/// - PortraitPngPath：protected virtual（大图 png 路径，2.5.4 起官方模板改为覆写它）
/// - PortraitPath：public virtual（小图/列表卡图路径；BaseLib CustomCardModel 在 CustomPortraitPath 非空时会拦截它，不能只靠它）
/// - BetaPortraitPath：public virtual（beta/ 测试图路径；同名 Png 版 BetaPortraitPngPath 是 private 非 virtual，不可 override）
/// 官方模板写法（RemovePrefix 来自 BaseLib，CardImagePath/BigCardImagePath 为模板自带扩展，查 ResourceLoader.Exists 回退 card.png）：
///   protected override string PortraitPngPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();
///   public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
///   public override string BetaPortraitPath => $"beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
/// 本仓保持「纯原生、只引用 sts2.dll + 0Harmony.dll」，因此这里直接写显式 res:// 路径锁定原生覆写签名。
/// </summary>
[CardPool(typeof(ColorlessCardPool))]
public class ExampleDualPortraitCard : CardModel
{
    public ExampleDualPortraitCard() : base(
        1,
        type: CardType.Skill,
        rarity: CardRarity.Common,
        targetType: TargetType.None)
    {
    }

    // 大图（战斗手牌/大图展示）：覆写 protected PortraitPngPath，避免只覆写 PortraitPath 被外层拦截
    protected override string PortraitPngPath =>
        "res://Sts2ModExamples/images/cards/example_dual_portrait_big.png";

    // 小图（奖励/商店/图鉴列表展示）
    public override string PortraitPath =>
        "res://Sts2ModExamples/images/cards/example_dual_portrait_small.png";

    // 测试图：覆写 public BetaPortraitPath（不要覆写 private 非 virtual 的 BetaPortraitPngPath）
    public override string BetaPortraitPath =>
        "res://Sts2ModExamples/images/cards/beta/example_dual_portrait_small.png";

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new BlockVar(4m, ValueProp.Move);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Block.UpgradeValueBy(2m);
    }
}
