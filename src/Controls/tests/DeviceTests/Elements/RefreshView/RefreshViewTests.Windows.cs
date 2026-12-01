using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.Platform;
using Xunit;
using static Microsoft.Maui.DeviceTests.AssertHelpers;
using WFrameworkElement = Microsoft.UI.Xaml.FrameworkElement;
using WPoint = global::Windows.Foundation.Point;
using WScrollViewer = Microsoft.UI.Xaml.Controls.ScrollViewer;
using WRefreshVisualizerState = Microsoft.UI.Xaml.Controls.RefreshVisualizerState;

namespace Microsoft.Maui.DeviceTests
{
	public partial class RefreshViewTests
	{
		[Theory]
		[InlineData(180)]
		[InlineData(300)]
		public async Task BottomContentRemainsReachableWhileRefreshing(double height)
		{
			EnsureHandlerCreated(builder =>
			{
				builder.ConfigureMauiHandlers(handlers =>
				{
					handlers.AddHandler<RefreshView, RefreshViewHandler>();
					handlers.AddHandler<ScrollView, ScrollViewHandler>();
					handlers.AddHandler<VerticalStackLayout, LayoutHandler>();
					handlers.AddHandler<Label, LabelHandler>();
				});
			});

			var bottomLabel = new Label { Text = "Bottom content", HeightRequest = 44 };
			var content = new ScrollView
			{
				Content = new VerticalStackLayout
				{
					Children =
					{
						new Label { Text = "Tall content", HeightRequest = 4000 },
						bottomLabel
					}
				}
			};

			var refreshView = new RefreshView
			{
				HeightRequest = height,
				WidthRequest = 300,
				VerticalOptions = LayoutOptions.Start,
				Content = content
			};

			await CreateHandlerAndAddToWindow<RefreshViewHandler>(refreshView, async handler =>
			{
				var container = handler.PlatformView;
				await AssertEventually(() => container.IsLoaded && container.Visualizer?.ActualHeight > 0 &&
					container.GetFirstDescendant<WScrollViewer>() is { ViewportHeight: > 0, ScrollableHeight: > 0 });

				var scrollViewer = container.GetFirstDescendant<WScrollViewer>();
				var nativeContent = Assert.IsAssignableFrom<WFrameworkElement>(scrollViewer.Content);
				var originalMargin = nativeContent.Margin;
				var originalExtent = scrollViewer.ExtentHeight;
				var initialTop = nativeContent.TransformToVisual(scrollViewer).TransformPoint(new WPoint()).Y;

				try
				{
					refreshView.IsRefreshing = true;
					// Wait for WinUI's translation, not just its synchronous Refreshing state.
					await AssertEventually(() => container.Visualizer.State == WRefreshVisualizerState.Refreshing &&
						Math.Abs(nativeContent.TransformToVisual(scrollViewer).TransformPoint(new WPoint()).Y -
							initialTop - container.Visualizer.ActualHeight * 0.8) < 1);

					scrollViewer.ChangeView(null, scrollViewer.ScrollableHeight, null, true);
					await AssertEventually(() => Math.Abs(scrollViewer.VerticalOffset - scrollViewer.ScrollableHeight) < 1);
					await AssertEventually(() => bottomLabel.Handler?.PlatformView is WFrameworkElement { IsLoaded: true, ActualHeight: > 0 });
					var nativeLabel = Assert.IsAssignableFrom<WFrameworkElement>(bottomLabel.Handler.PlatformView);

					await AssertEventually(() =>
					{
						var top = nativeLabel.TransformToVisual(scrollViewer).TransformPoint(new WPoint()).Y;
						return top >= -1 && top + nativeLabel.ActualHeight <= scrollViewer.ViewportHeight + 1;
					}, message: "The entire bottom label must be reachable while refresh is still active.");

					Assert.True(refreshView.IsRefreshing);
					Assert.Equal(WRefreshVisualizerState.Refreshing, container.Visualizer.State);
				}
				finally
				{
					refreshView.IsRefreshing = false;
				}

				await AssertEventually(() => container.Visualizer.State == WRefreshVisualizerState.Idle &&
					Math.Abs(scrollViewer.ExtentHeight - originalExtent) < 1);
				Assert.Equal(originalMargin, nativeContent.Margin);
			});
		}
	}
}
