using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;
using VisibleSmithingStaminaWhileWaiting.Core;

namespace VisibleSmithingStaminaWhileWaiting.Models;

// VSSW-FEATURE: Unlimited smithing stamina: refining, smelting and smithing cost no stamina | gate: setting:UnlimitedSmithingStamina | Wrapper: only the three energy costs become 0, everything else is the active model's
internal sealed class VsswSmithingModel : SmithingModel
{
    public override int GetEnergyCostForRefining(ref Crafting.RefiningFormula refineFormula, Hero hero) =>
        ModSettings.UnlimitedSmithingStamina ? 0 : BaseModel.GetEnergyCostForRefining(ref refineFormula, hero);

    public override int GetEnergyCostForSmithing(ItemObject item, Hero hero) =>
        ModSettings.UnlimitedSmithingStamina ? 0 : BaseModel.GetEnergyCostForSmithing(item, hero);

    public override int GetEnergyCostForSmelting(ItemObject item, Hero hero) =>
        ModSettings.UnlimitedSmithingStamina ? 0 : BaseModel.GetEnergyCostForSmelting(item, hero);

    public override int GetCraftingPartDifficulty(CraftingPiece craftingPiece) => BaseModel.GetCraftingPartDifficulty(craftingPiece);

    public override int CalculateWeaponDesignDifficulty(WeaponDesign weaponDesign) => BaseModel.CalculateWeaponDesignDifficulty(weaponDesign);

    public override ItemModifier GetCraftedWeaponModifier(WeaponDesign weaponDesign, Hero weaponsmith) => BaseModel.GetCraftedWeaponModifier(weaponDesign, weaponsmith);

    public override IEnumerable<Crafting.RefiningFormula> GetRefiningFormulas(Hero weaponsmith) => BaseModel.GetRefiningFormulas(weaponsmith);

    public override ItemObject GetCraftingMaterialItem(CraftingMaterials craftingMaterial) => BaseModel.GetCraftingMaterialItem(craftingMaterial);

    public override int[] GetSmeltingOutputForItem(ItemObject item) => BaseModel.GetSmeltingOutputForItem(item);

    public override int GetSkillXpForRefining(ref Crafting.RefiningFormula refineFormula) => BaseModel.GetSkillXpForRefining(ref refineFormula);

    public override int GetSkillXpForSmelting(ItemObject item) => BaseModel.GetSkillXpForSmelting(item);

    public override int GetSkillXpForSmithingInFreeBuildMode(ItemObject item) => BaseModel.GetSkillXpForSmithingInFreeBuildMode(item);

    public override int GetSkillXpForSmithingInCraftingOrderMode(ItemObject item) => BaseModel.GetSkillXpForSmithingInCraftingOrderMode(item);

    public override int[] GetSmithingCostsForWeaponDesign(WeaponDesign weaponDesign) => BaseModel.GetSmithingCostsForWeaponDesign(weaponDesign);

    public override float ResearchPointsNeedForNewPart(int totalPartCount, int openedPartCount) => BaseModel.ResearchPointsNeedForNewPart(totalPartCount, openedPartCount);

    public override int GetPartResearchGainForSmeltingItem(ItemObject item, Hero hero) => BaseModel.GetPartResearchGainForSmeltingItem(item, hero);

    public override int GetPartResearchGainForSmithingItem(ItemObject item, Hero hero, bool isFreeBuildMode) => BaseModel.GetPartResearchGainForSmithingItem(item, hero, isFreeBuildMode);
}
