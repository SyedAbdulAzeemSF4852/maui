#nullable enable
using Microsoft.Maui.Handlers;

namespace Microsoft.Maui.Controls
{
	public partial class TriStateCheckbox
	{
		static TriStateCheckbox()
		{
			CommandProperty.DependsOn(CommandParameterProperty);
			RemapForControls();
		}

		private new static void RemapForControls()
		{
			VisualElement.RemapForControls();
			TriStateCheckboxHandler.Mapper.ReplaceMapping<ITriStateCheckbox, ITriStateCheckboxHandler>(nameof(Color), MapColor);
		}

		internal static void MapColor(ITriStateCheckboxHandler handler, ITriStateCheckbox view)
		{
			handler?.UpdateValue(nameof(ITriStateCheckbox.Foreground));
		}
	}
}
