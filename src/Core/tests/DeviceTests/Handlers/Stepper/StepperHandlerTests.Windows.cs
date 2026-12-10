using System;
using System.Threading.Tasks;
using Microsoft.Maui.DeviceTests.Stubs;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Xunit;

namespace Microsoft.Maui.DeviceTests
{
	public partial class StepperHandlerTests
	{
		[Fact]
		public async Task StepperButtonAutomationNamesDescribeActions()
		{
			var stepper = new StepperStub { Minimum = 0, Maximum = 10, Value = 5, Interval = 0.1 };

			await AttachAndRun(stepper, async handler =>
			{
				await AssertHelpers.AssertEventually(() => handler.PlatformView.IsLoaded());
				var minus = handler.PlatformView.GetDescendantByName<Button>("Minus");
				var plus = handler.PlatformView.GetDescendantByName<Button>("Plus");
				Assert.NotNull(minus);
				Assert.NotNull(plus);
				Assert.Equal("Decrement", FrameworkElementAutomationPeer.CreatePeerForElement(minus).GetName());
				Assert.Equal("Increment", FrameworkElementAutomationPeer.CreatePeerForElement(plus).GetName());
				Assert.Equal("-", minus.Content);
				Assert.Equal("+", plus.Content);
			});
		}

		MauiStepper GetNativeStepper(StepperHandler stepperHandler) =>
			stepperHandler.PlatformView;

		double GetPlatformValue(StepperHandler stepperHandler) =>
			GetNativeStepper(stepperHandler).Value;

		double GetNativeMaximum(StepperHandler stepperHandler) =>
			GetNativeStepper(stepperHandler).Maximum;

		double GetNativeMinimum(StepperHandler stepperHandler) =>
			GetNativeStepper(stepperHandler).Minimum;
	}
}