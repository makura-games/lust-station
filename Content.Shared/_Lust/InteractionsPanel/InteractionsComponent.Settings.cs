namespace Content.Shared._Sunrise.InteractionsPanel.Data.Components;

public sealed partial class InteractionsComponent
{
    /// <summary>
    /// Запрет ERP-взаимодействий других игроков с этим персонажем.
    /// Не ограничивает обычные взаимодействия через панель.
    /// Изменение настройки доступно только при статусе «Неполное ERP».
    /// Не сохраняется в профиль: в новом раунде значение снова false.
    /// </summary>
    [ViewVariables, AutoNetworkedField]
    public bool LockErpInteractions = false;
}
