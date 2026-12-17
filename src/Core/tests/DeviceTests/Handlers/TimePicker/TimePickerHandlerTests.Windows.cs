using System;
using System.Threading.Tasks;
using Microsoft.Maui.DeviceTests.Stubs;
using Microsoft.Maui.Platform;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Xunit;
using static Microsoft.Maui.DeviceTests.AssertHelpers;

namespace Microsoft.Maui.DeviceTests
{
	public partial class TimePickerHandlerTests
	{
		[Theory]
		[InlineData(false)]
		[InlineData(true)]
		public async Task TracksFocusOnWindows(bool useMauiFocus)
		{
			var timePicker = new TimePickerStub();
			var handler = await CreateHandlerAsync(timePicker);

			await InvokeOnMainThreadAsync(async () =>
			{
				var platformPicker = GetNativeTimePicker(handler);
				var otherButton = new Button();
				var panel = new StackPanel { Children = { otherButton, platformPicker } };

				await panel.AttachAndRun(async () =>
				{
					Assert.True(otherButton.Focus(FocusState.Programmatic));

					if (useMauiFocus)
					{
						Assert.True(timePicker.Focus());
					}
					else
					{
						var pickerButton = platformPicker.GetDescendantByName<Button>("FlyoutButton");
						Assert.NotNull(pickerButton);
						Assert.True(pickerButton.Focus(FocusState.Pointer));
					}

					await AssertEventually(() => timePicker.IsFocused);

					if (useMauiFocus)
						handler.Invoke(nameof(IView.Unfocus), null);
					else
						Assert.True(otherButton.Focus(FocusState.Programmatic));

					await AssertEventually(() => !timePicker.IsFocused);
				}, MauiContext);
			});
		}

		TimePicker GetNativeTimePicker(TimePickerHandler timePickerHandler) =>
			timePickerHandler.PlatformView;

		async Task ValidateTime(ITimePicker timePickerStub, Action action = null)
		{
			var actual = await GetValueAsync(timePickerStub, handler =>
			{
				var native = GetNativeTimePicker(handler);
				action?.Invoke();

				return native.Time.ToString();
			});

			var expected = timePickerStub.ToFormattedString();

			bool condition = actual.StartsWith(expected);

			Assert.True(condition);
		}
	}
}