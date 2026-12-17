using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using WBrush = Microsoft.UI.Xaml.Media.Brush;

namespace Microsoft.Maui.Handlers
{
	public partial class TimePickerHandler : ViewHandler<ITimePicker, TimePicker>
	{
		protected override TimePicker CreatePlatformView() => new TimePicker();

		protected override void ConnectHandler(TimePicker platformView)
		{
			platformView.SelectedTimeChanged += OnSelectedTimeChanged;
			// WinUI focuses the template's FlyoutButton rather than the TimePicker itself,
			// so the FocusManager mapping in ViewHandler never matches; track the bubbled events instead.
			platformView.GotFocus += OnGotFocus;
			platformView.LostFocus += OnLostFocus;
		}

		protected override void DisconnectHandler(TimePicker platformView)
		{
			platformView.SelectedTimeChanged -= OnSelectedTimeChanged;
			platformView.GotFocus -= OnGotFocus;
			platformView.LostFocus -= OnLostFocus;
			base.DisconnectHandler(platformView);
		}

		void OnGotFocus(object sender, RoutedEventArgs e) => UpdateIsFocused(true);

		void OnLostFocus(object sender, RoutedEventArgs e)
		{
			// Focus moving between template parts of this picker is not an unfocus.
			var picker = (TimePicker)sender;
			if (picker.XamlRoot is { } root)
			{
				for (var element = FocusManager.GetFocusedElement(root) as DependencyObject;
					element is not null;
					element = VisualTreeHelper.GetParent(element))
				{
					if (element == picker)
					{
						return;
					}
				}
			}

			UpdateIsFocused(false);
		}

		public static void MapFormat(ITimePickerHandler handler, ITimePicker timePicker)
		{
			handler.PlatformView.UpdateTime(timePicker);
		}

		public static void MapTime(ITimePickerHandler handler, ITimePicker timePicker)
		{
			handler.PlatformView.UpdateTime(timePicker);
		}

		public static void MapCharacterSpacing(ITimePickerHandler handler, ITimePicker timePicker)
		{
			handler.PlatformView.UpdateCharacterSpacing(timePicker);
		}

		public static void MapFont(ITimePickerHandler handler, ITimePicker timePicker)
		{
			var fontManager = handler.GetRequiredService<IFontManager>();

			handler.PlatformView.UpdateFont(timePicker, fontManager);
		}

		public static void MapTextColor(ITimePickerHandler handler, ITimePicker timePicker)
		{
			handler.PlatformView.UpdateTextColor(timePicker);
		}

		public static void MapBackground(ITimePickerHandler handler, ITimePicker timePicker)
		{
			handler.PlatformView?.UpdateBackground(timePicker);
		}

		internal static void MapIsOpen(ITimePickerHandler handler, ITimePicker timePicker)
		{
			handler.PlatformView?.UpdateIsOpen(timePicker);
		}

		void OnSelectedTimeChanged(TimePicker sender, TimePickerSelectedValueChangedEventArgs e)
		{
			if (VirtualView is not null)
			{
				VirtualView.Time = e.NewTime;
				VirtualView.InvalidateMeasure();
			}
		}
	}
}