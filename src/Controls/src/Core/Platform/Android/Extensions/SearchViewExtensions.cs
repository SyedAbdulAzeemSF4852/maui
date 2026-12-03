#nullable disable
using Microsoft.Maui.Controls.Internals;
using SearchView = AndroidX.AppCompat.Widget.SearchView;

namespace Microsoft.Maui.Controls.Platform
{
	public static class SearchViewExtensions
	{
		public static void UpdateText(this SearchView searchView, InputView inputView)
		{
			var oldQuery = searchView.Query ?? string.Empty;
			var newQuery = TextTransformUtilities.GetTransformedText(inputView.Text, inputView.TextTransform);
			System.Diagnostics.Debug.WriteLine($"[TextTransform30084][Android.SearchBar.UpdateText] {inputView.GetType().Name}#{System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(inputView):x} transform={inputView.TextTransform} nativeLength={oldQuery.Length} resultLength={newQuery.Length} transformChangedInput={inputView.Text != newQuery} needsWrite={oldQuery != newQuery}");

			if (oldQuery != newQuery)
				searchView.SetQuery(newQuery, false);
		}
	}
}