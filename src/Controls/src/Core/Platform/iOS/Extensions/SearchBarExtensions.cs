#nullable disable
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using UIKit;

namespace Microsoft.Maui.Controls.Platform
{
	public static class SearchBarExtensions
	{
		public static void UpdateSearchBarStyle(this UISearchBar uiSearchBar, SearchBar searchBar)
		{
			uiSearchBar.SearchBarStyle = searchBar.OnThisPlatform().GetSearchBarStyle().ToPlatformSearchBarStyle();
		}

		public static void UpdateText(this UISearchBar uiSearchBar, SearchBar searchBar)
		{
			System.Diagnostics.Debug.WriteLine($"[TextTransform30084][Apple.SearchBar.NativeWrite.Begin] {searchBar.GetType().Name}#{System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(searchBar):x} transform={searchBar.TextTransform} managedLength={searchBar.Text?.Length ?? -1} nativeLength={uiSearchBar.Text?.Length ?? -1}");
			uiSearchBar.Text = TextTransformUtilities.GetTransformedText(searchBar.Text, searchBar.TextTransform);
			System.Diagnostics.Debug.WriteLine($"[TextTransform30084][Apple.SearchBar.NativeWrite.End] {searchBar.GetType().Name}#{System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(searchBar):x} nativeLength={uiSearchBar.Text?.Length ?? -1} nativeEqualsManaged={uiSearchBar.Text == searchBar.Text}");
		}
	}
}
