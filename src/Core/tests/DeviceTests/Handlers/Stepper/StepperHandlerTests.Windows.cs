using System;
using System.Threading.Tasks;
using Microsoft.Maui.DeviceTests.Stubs;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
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

		[Fact]
		public async Task StepperCustomTemplateAutomationNameBindingsUpdateAfterTemplateApplication()
		{
			var stepper = new StepperStub { Minimum = 0, Maximum = 10, Value = 5, Interval = 0.1 };

			await AttachAndRun(stepper, async handler =>
			{
				await AssertHelpers.AssertEventually(() => handler.PlatformView.IsLoaded());
				var names = new TextBlock { Text = string.Empty, Tag = string.Empty };
				handler.PlatformView.DataContext = names;
				handler.PlatformView.Template = (ControlTemplate)XamlReader.Load(
					"""
					<ControlTemplate
						xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
						xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
						<StackPanel Orientation="Horizontal">
							<Button x:Name="Minus" Content="-" AutomationProperties.Name="{Binding Text, Mode=OneWay}" />
							<Button x:Name="Plus" Content="+" AutomationProperties.Name="{Binding Tag, Mode=OneWay}" />
						</StackPanel>
					</ControlTemplate>
					""");
				handler.PlatformView.ApplyTemplate();

				var minus = handler.PlatformView.GetDescendantByName<Button>("Minus");
				var plus = handler.PlatformView.GetDescendantByName<Button>("Plus");
				Assert.NotNull(minus);
				Assert.NotNull(plus);
				Assert.NotNull(minus.GetBindingExpression(AutomationProperties.NameProperty));
				Assert.NotNull(plus.GetBindingExpression(AutomationProperties.NameProperty));
				Assert.Equal(string.Empty, AutomationProperties.GetName(minus));
				Assert.Equal(string.Empty, AutomationProperties.GetName(plus));

				var minusPeer = FrameworkElementAutomationPeer.CreatePeerForElement(minus);
				var plusPeer = FrameworkElementAutomationPeer.CreatePeerForElement(plus);
				names.Text = "Decrease rating";
				names.Tag = "Increase rating";

				await AssertHelpers.AssertEventually(() =>
					minusPeer.GetName() == "Decrease rating" && plusPeer.GetName() == "Increase rating");
				Assert.Equal("Decrease rating", minusPeer.GetName());
				Assert.Equal("Increase rating", plusPeer.GetName());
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