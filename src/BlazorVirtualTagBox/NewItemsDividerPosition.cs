namespace BlazorVirtualTagBox;

/// <summary>
/// Controls where the divider between existing and newly added items is shown in the dropdown.
/// </summary>
public enum NewItemsDividerPosition
{
    /// <summary>
    /// No divider is shown.
    /// </summary>
    None,
    /// <summary>
    /// The divider is shown at the top of the list.
    /// </summary>
    Top,
    /// <summary>
    /// The divider is shown at the bottom of the list.
    /// </summary>
    Bottom
}
