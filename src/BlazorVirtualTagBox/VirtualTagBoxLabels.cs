namespace BlazorVirtualTagBox;

/// <summary>
/// All user-facing (UI) and screen-reader text used by <c>VirtualTagBox</c>. Defaults are English.
/// Strings containing <c>{0}</c> have that token replaced with the item text, count or typed text.
/// </summary>
public sealed class VirtualTagBoxLabels
{
    /// <summary>
    /// Divider caption for items that already existed in the data source.
    /// </summary>
    public string Existing { get; set; } = "Existing";

    /// <summary>
    /// Divider caption and chip badge text for items added by the user.
    /// </summary>
    public string New { get; set; } = "New";

    /// <summary>
    /// Message shown when the data source contains no items.
    /// </summary>
    public string NoData { get; set; } = "No data";

    /// <summary>
    /// Message shown when the search text matches no items.
    /// </summary>
    public string NoMatches { get; set; } = "No matches";

    /// <summary>
    /// Hint shown when a new item can be added. <c>{0}</c> is the typed text.
    /// </summary>
    public string AddNewHint { get; set; } = "Press Enter to add \"{0}\"";

    /// <summary>
    /// Accessible name of the input when neither <c>AriaLabel</c> nor a placeholder is set.
    /// </summary>
    public string DefaultAriaLabel { get; set; } = "Select items";

    /// <summary>
    /// Accessible name of the selected items group. <c>{0}</c> is the number of selected items.
    /// </summary>
    public string SelectedItems { get; set; } = "Selected items ({0})";

    /// <summary>
    /// Tooltip of the chip remove button.
    /// </summary>
    public string Remove { get; set; } = "Remove";

    /// <summary>
    /// Accessible name of the chip remove button. <c>{0}</c> is the item text.
    /// </summary>
    public string RemoveItem { get; set; } = "Remove {0}";

    /// <summary>
    /// Tooltip of the chip remove button when multiple selection is enabled (removes one occurrence).
    /// </summary>
    public string RemoveOne { get; set; } = "Remove one";

    /// <summary>
    /// Accessible name of the remove-one button. <c>{0}</c> is the item text.
    /// </summary>
    public string RemoveOneItem { get; set; } = "Remove one {0}";

    /// <summary>
    /// Text for the button that adds one more occurrence of an item.
    /// </summary>
    public string AddOne { get; set; } = "Add one";

    /// <summary>
    /// Text for the button that clears an item's selection.
    /// </summary>
    public string Clear { get; set; } = "Clear";

    /// <summary>
    /// Text for the button that clears all selections.
    /// </summary>
    public string ClearAll { get; set; } = "Clear all";

    /// <summary>
    /// Accessible name of the per-item count input.
    /// </summary>
    public string Count { get; set; } = "Count";
}
