using Microsoft.AspNetCore.Components;
using MudBlazor;
using MudBlazor.Utilities;
using OSL_Utils;

namespace OSL_UI.Style
{
    /// <summary>
    /// Color picker component
    /// </summary>
    public partial class ColorPicker
    {
        /// <summary>
        /// Text written before the swatch (nothing by default)
        /// </summary>
        [Parameter] public string Label { get; set; } = string.Empty;

        /// <summary>
        /// Color
        /// </summary>
        [Parameter] public MudColor Value { get; set; } = new MudColor("#063742");

        /// <summary>
        /// If value change
        /// </summary>
        [Parameter] public EventCallback<MudColor> ValueChanged { get; set; }

        /// <summary>
        /// Info text to display
        /// </summary>
        [Parameter] public string? HelperText { get; set; }

        // Css color get from Value
        private string CssColor => ColorExtensions.ToCssString(Value);

        // Color display
        private string DisplayCode => Value.A < 255
            ? ColorExtensions.ToCssString(Value)
            : ColorExtensions.MudColorToHex(Value);

        // Open or close color picker
        private bool _open = false;

        // Changes when the code typed is refused, to put the previous code back in the field
        private int _codeVersion;

        /// <summary>
        /// When color change
        /// </summary>
        /// <param name="newColor">Color</param>
        /// <returns></returns>
        private async Task OnPickerValueChanged(MudColor newColor)
        {
            if (ValueChanged.HasDelegate)
                await ValueChanged.InvokeAsync(newColor);
        }

        /// <summary>
        /// When a color code is typed (#RRGGBB or #RRGGBBAA). Anything else is ignored and the old code is shown again.
        /// </summary>
        private async Task OnCodeTyped(ChangeEventArgs e)
        {
            string text = (e.Value?.ToString() ?? string.Empty).Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(text, "^#([0-9a-fA-F]{6}|[0-9a-fA-F]{8})$"))
            {
                // Not a color code: draw the field again so the previous code comes back
                _codeVersion++;
                return;
            }

            if (ValueChanged.HasDelegate)
                await ValueChanged.InvokeAsync(new MudColor(text));
        }

        /// <summary>
        /// Display or not color picker
        /// </summary>
        private void TogglePicker()
        {
            _open = !_open; // toggle simple open/close
        }
    }
}
