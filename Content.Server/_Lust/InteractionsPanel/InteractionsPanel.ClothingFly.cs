using Content.Shared._Lust.Clothing.Components;

#pragma warning disable IDE0130
namespace Content.Server._Sunrise.InteractionsPanel;

/// <summary>
///     Обновление открытой панели взаимодействий при расстёгивании ширинки.
///     Без этого тег NudeBottom меняется, но панель продолжает показывать старый набор действий,
///     пока её не закроют и не откроют заново.
/// </summary>
public partial class InteractionsPanel
{
    private void InitializeClothingFlyInteractions()
    {
        SubscribeLocalEvent<ClothingFlyToggledEvent>(OnClothingFlyToggled);
    }

    private void OnClothingFlyToggled(ClothingFlyToggledEvent args)
    {
        UpdateUIForClothingChange(args.Wearer);
    }
}
#pragma warning restore IDE0130
