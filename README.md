# Blazor Virtual Tag Box

A high-performance, virtualized tag box component for Blazor with searchable dropdown selection, inline tag editing, and support for very large item collections. This repository contains the reusable `VirtualTagBox` component and a demo app showing its features.

Project: *BlazorVirtualTagBox.csproj*

Target Framework: *.NET 10+*

[NuGet Package Available!](https://www.nuget.org/packages/BlazorVirtualTagBox)

If viewing from NuGet, GitHub Respository can be found [here](https://github.com/jluthi/BlazorVirtualTagBox).

> NuGet has a basic README rendering engine - hence the alarming red text in places. For the full README experience, please visit the GitHub repository linked above.

## 💫 Key Features

- <u>Virtualization (<u>Key Feature</u>)</u>: Uses Blazor virtualization so only visible dropdown rows are rendered, keeping the UI responsive even with very large data sets.
- <u>Single or Multi-Select</u>: Works as a standard tag picker or a multi-select tag box.
- <u>Duplicate Count Management</u>: When `AllowMultiple` is enabled, repeated selections are grouped and can be incremented, decremented, or cleared.
- <u>Searchable Dropdown</u>: Inline search filters the available tags as the user types.
- <u>Add and Edit Tags</u>: Supports adding new items from free text and editing selected chips inline.
- <u>Supports Strings and Complex Types</u>: Use it with simple string values or richer models via `DisplayProperty` and `ValueProperty`.
- <u>Event Hooks</u>: Intercept add and edit operations with cancelable events.
- <u>Style and Behavior Options</u>: Width, dropdown height, row height, placeholder, readonly, and disabled behavior are all configurable.

See the demo app in `examples/BlazorVirtualTagBox.Demo` for working examples.

## 🖼️ Demo

![Virtual Tag Box Demo gif](https://raw.githubusercontent.com/jluthi/BlazorVirtualTagBox/master/demo.gif)

### Run Demo (Optional)

In your IDE, navigate to the demo source folder: `examples/BlazorVirtualTagBox.Demo`.

Open the `BlazorVirtualTagBox.Demo.csproj` file, set it as the startup project, then build and run the application.

## 🚀 VirtualTagBox Component - Getting Started

### Prerequisites

The component has no external dependencies: its icons are inline SVGs, so no icon font or extra stylesheet is required.

Add the component's namespace to your `_Imports.razor`:

```razor
@using BlazorVirtualTagBox
```

### ℹ️ Basic Usage

- Provide the available items via `Tags`.
- Bind the selected values with `SelectedTags` and `SelectedTagsChanged`.
- Set `AllowMultiple="true"` if you want multi-select behavior.
- Use `DisplayProperty` and `ValueProperty` for complex item types.
- Enable `AllowAdd` to let users create new tags from typed text.
- Enable `AllowEdit` to let users edit selected chips inline.

Example with strings:

```razor
<VirtualTagBox TItem="string"
               Tags="@AllTags"
               SelectedTags="@SelectedTags"
               SelectedTagsChanged="OnSelectedTagsChanged"
               AllowMultiple="true"
               Width="640px"
               DropdownHeight="320px"
               Placeholder="Type here (press enter to add)..."
               AllowAdd="true"
               AllowEdit="true" />
```

Example with complex objects:

```razor
<VirtualTagBox TItem="SupplyItem"
               Tags="@SupplyCatalog"
               SelectedTags="@RequestedSupplies"
               SelectedTagsChanged="OnRequestedSuppliesChanged"
               DisplayProperty="x => x.Name"
               ValueProperty="x => x.Id"
               AllowMultiple="true"
               AllowAdd="true"
               AllowEdit="true"
               SelectedTagsAdding="OnSelectedTagsAdding"
               SelectedTagsAdded="OnSelectedTagsAdded"
               SelectedTagsEditing="OnSelectedTagsEditing"
               SelectedTagsEdited="OnSelectedTagsEdited" />
```

See `examples/BlazorVirtualTagBox.Demo/Components/Pages/Home.razor` for a full usage example.

### 🔑 Item Identity (`ValueProperty`)

For complex types, `ValueProperty` is the most important setting.

The component uses it to:

- identify unique items
- determine whether an item is already selected
- group repeated selections when `AllowMultiple` is enabled
- update counts for duplicate selections

If `ValueProperty` is not supplied, the component falls back to `item?.ToString()`. That is usually fine for `string`, but for custom objects you will typically want to provide a stable unique value such as `Id`.

`DisplayProperty` controls the visible text shown in the input chips and dropdown rows.

For example, a supply request picker can treat repeated selections of the same `SupplyItem` as quantity, which makes duplicate counts from `AllowMultiple` feel natural.

### 🏃🏽‍♂️ Tag Flexibility

Although the demo shows a `SupplyItem` model, the component is data-agnostic and can represent many tag-based workflows.

Examples include:

- product labels and categories
- user or team assignment pickers
- searchable keyword/tag entry
- document classification values
- skills, technologies, or certifications

In short: if you have a list of selectable items and want a compact searchable tag UI that can scale to large collections, this component is a fit.

### 👕 Tag Customization

The component exposes several parameters and events to adapt behavior to your data model.

Common parameters:

- `Tags` - available items shown in the dropdown
- `SelectedTags` - current selection
- `SelectedTagsChanged` - selection changed callback
- `DisplayProperty` - text renderer for complex types
- `ValueProperty` - unique key selector for complex types
- `AllowMultiple` - enables multi-select and duplicate counts
- `AllowAdd` - allows new items to be added from typed text
- `AllowEdit` - allows selected chips to be edited inline
- `CreateItemFromText` - custom item creation logic when editing or adding text-backed values
- `Width` - component width
- `DropdownHeight` - max dropdown height
- `RowHeight` - row height used by virtualization (defaults to a value derived from `Size`: 28/32/40 px)
- `Size` - `VirtualTagBoxSize.Small`, `Medium` (default) or `Large`; scales font, padding, chips and rows
- `Placeholder` - input placeholder text
- `AriaLabel` - accessible name for the input and dropdown (falls back to `Placeholder`, then `Labels.DefaultAriaLabel`)
- `Labels` - a `VirtualTagBoxLabels` object with all built-in text (see Localization)
- `ReadOnly` - allows viewing without modification
- `Disabled` - disables the control

Event callbacks:

- `SelectedTagsAdding` - called before an item is added; can cancel the add
- `SelectedTagsAdded` - called after an item is added
- `SelectedTagsEditing` - called before a chip edit is committed; can cancel the edit
- `SelectedTagsEdited` - called after a chip edit is committed
- `SelectedTagsRemoving` - called before an item is removed (including Clear all); set `args.Cancel = true` to cancel the removal
- `SelectedTagsRemoved` - called after an item is removed
- `SearchChanged` - called with the search text after the `SearchDelay` debounce

The demo's `SupplyItem` example shows how these hooks can be used to assign IDs, validate user input, reject invalid edits, and model quantity through repeated selections.


### 🎨 Theming

Colors can be overridden with CSS variables on the component or any ancestor (all optional):

```css
.my-theme {
    --vtb-primary: #7b1fa2;       /* chips, selection, focus rings */
    --vtb-primary-text: #4a148c;  /* badge text */
    --vtb-bg: #1e1e1e;            /* input and dropdown background */
    --vtb-bg-readonly: #2a2a2a;
    --vtb-bg-disabled: #333;
    --vtb-border: #555;
    --vtb-border-subtle: #444;
    --vtb-placeholder: #aaa;
    --vtb-muted: #aaa;            /* empty-state text */
    --vtb-text-disabled: #777;
    --vtb-highlight: #fbc02d;     /* search match highlight */
    --vtb-invalid: #ff5252;
    --vtb-valid: #4caf50;
}
```

### 📝 Forms and Validation

Inside an `EditForm`, bind with `@bind-SelectedTags` to enable DataAnnotations validation (Blazor supplies `SelectedTagsExpression` automatically; set it explicitly only when using `SelectedTags`/`SelectedTagsChanged` separately). The component notifies the `EditContext` on every change, applies `valid`/`invalid`/`modified` CSS classes and sets `aria-invalid`. Use `AriaDescribedBy` to link a `ValidationMessage`.

```razor
<VirtualTagBox TItem="string" @bind-SelectedTags="model.Tags" />
<ValidationMessage For="@(() => model.Tags)" />
```

Use `[MinLength(1)]` on the list for required-selection validation.

## 🌍 Localization

All built-in text (button titles, screen-reader labels, empty-state messages, section labels) is in one `VirtualTagBoxLabels` object with English defaults. Set only the strings you want to change:

```razor
<VirtualTagBox TItem="string"
               Tags="_tags"
               Placeholder="Elemente auswählen"
               Labels="_labels" />

@code {
    private readonly VirtualTagBoxLabels _labels = new()
    {
        Existing = "Vorhanden",
        New = "Neu",
        NoData = "Keine Daten",
        NoMatches = "Keine Treffer",
        AddNewHint = "Eingabetaste zum Hinzufügen von „{0}“",
        DefaultAriaLabel = "Elemente auswählen",
        SelectedItems = "Ausgewählte Elemente ({0})",
        Remove = "Entfernen",
        RemoveItem = "{0} entfernen",
        RemoveOne = "Eines entfernen",
        RemoveOneItem = "Eines von {0} entfernen",
        AddOne = "Eines hinzufügen",
        Clear = "Löschen",
        ClearAll = "Alle löschen",
        Count = "Anzahl"
    };
}
```

Strings containing `{0}` have it replaced with the item text, count or typed text. `Placeholder` and `AriaLabel` remain separate per-instance parameters. The older `ExistingLabel`, `NewLabel`, `NoDataText`, `NoMatchesText` and `AddNewHintText` parameters still work and take precedence over `Labels` when set. Right-to-left layout has not been verified.

## ♿ Accessibility

The component implements ARIA combobox/listbox semantics:

- the input uses `role="combobox"` with `aria-expanded`, `aria-controls`, `aria-autocomplete` and `aria-activedescendant`
- the dropdown uses `role="listbox"` (with `aria-multiselectable` when `AllowMultiple` is enabled) and rows use `role="option"` with `aria-selected`
- chip remove buttons are labelled with the item name
- keyboard support: Arrow Up/Down to move through items, Enter to select, Escape to close or clear, Backspace on an empty input to select the last chip (Backspace or Enter again removes it)
- use `AriaLabel` to give the control an accessible name

Limitations: the component has not been formally audited (WCAG/ADA) or tested with screen readers, and does not yet provide live-region announcements. Please verify against your own accessibility requirements.

## 📖 Project Background

This project was created to provide a reusable Blazor tag input that stays responsive with large data sets. Many tag pickers work well at small scale, but once the source list grows significantly, rendering every option at once becomes expensive. This component addresses that by virtualizing the dropdown while keeping the editing and selection experience familiar.

The result is a lightweight Blazor component that works well for both simple `string` tags and richer application models.

## 📃 Contributing

Contributions are welcome.

Feel free to submit a pull request or open a GitHub issue.

## 🤵🏽 License

This project is licensed under the MIT License - see the `LICENSE` file for details.
