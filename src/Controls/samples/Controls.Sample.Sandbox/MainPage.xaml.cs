using System;
using System.Numerics;
using Microsoft.Maui.Graphics;

namespace Maui.Controls.Sample;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();

		ReplacementView.Drawable = new TransformDrawable(DrawReplacement);
		ResetView.Drawable = new TransformDrawable(DrawReset);
		RestoreView.Drawable = new TransformDrawable(DrawRestore);
		OverlayView.Drawable = new TransformDrawable(DrawOverlay);

		AbsoluteSwitch.Toggled += (_, _) =>
		{
			ReplacementResultLabel.Text = AbsoluteSwitch.IsToggled
				? "Expected: blue at d; orange at 2d."
				: "Expected: blue at d; orange at 3d (the moves add up).";
			ReplacementView.Invalidate();
		};
		ZoomSlider.ValueChanged += OnOverlayChanged;
		RotationSlider.ValueChanged += OnOverlayChanged;
	}

	void OnRedrawClicked(object? sender, EventArgs e)
	{
		ReplacementView.Invalidate();
		ResetView.Invalidate();
		RestoreView.Invalidate();
		OverlayView.Invalidate();
	}

	void OnOverlayChanged(object? sender, ValueChangedEventArgs e)
	{
		ZoomValueLabel.Text = $"Zoom: {ZoomSlider.Value:F2}x";
		RotationValueLabel.Text = $"Rotation: {RotationSlider.Value:F0} degrees";
		OverlayView.Invalidate();
	}

	void DrawReplacement(ICanvas canvas, RectF bounds)
	{
		float step = (bounds.Width - 60) / 3;
		for (int i = 1; i <= 3; i++)
		{
			DrawGuide(canvas, 12 + i * step, 14, 30, 30);
			canvas.FontColor = Colors.Black;
			canvas.FontSize = 12;
			canvas.DrawString(i == 1 ? "d" : $"{i}d", 12 + i * step, 64, HorizontalAlignment.Left);
		}

		canvas.FillColor = Colors.DodgerBlue;
		if (AbsoluteSwitch.IsToggled)
			canvas.SetTransform(Matrix3x2.CreateTranslation(step, 0));
		else
			canvas.Translate(step, 0);
		canvas.FillRectangle(12, 14, 30, 30);

		canvas.FillColor = Colors.DarkOrange;
		if (AbsoluteSwitch.IsToggled)
			canvas.SetTransform(Matrix3x2.CreateTranslation(2 * step, 0));
		else
			canvas.Translate(2 * step, 0);
		canvas.FillRectangle(12, 14, 30, 30);
	}

	static void DrawReset(ICanvas canvas, RectF bounds)
	{
		float right = bounds.Width / 2;
		DrawGuide(canvas, 12, 14, 32, 32);
		DrawGuide(canvas, right, 14, 48, 48);

		canvas.FillColor = Colors.MediumPurple;
		canvas.StrokeColor = Colors.Indigo;
		canvas.StrokeSize = 3;
		canvas.SetTransform(Matrix3x2.CreateScale(1.5f) * Matrix3x2.CreateTranslation(right, 14));
		canvas.FillRectangle(0, 0, 32, 32);
		canvas.DrawRectangle(0, 0, 32, 32);

		canvas.ResetTransform();
		canvas.FillRectangle(12, 14, 32, 32);
		canvas.DrawRectangle(12, 14, 32, 32);
	}

	static void DrawRestore(ICanvas canvas, RectF bounds)
	{
		DrawGuide(canvas, 20, 14, 32, 32);
		DrawGuide(canvas, bounds.Width / 2, 14, 32, 32);

		canvas.FillColor = Colors.DodgerBlue;
		canvas.Translate(20, 0);
		canvas.SaveState();
		try
		{
			canvas.SetTransform(Matrix3x2.CreateTranslation(bounds.Width / 2, 0));
			canvas.FillColor = Colors.DarkOrange;
			canvas.FillRectangle(0, 14, 32, 32);
		}
		finally
		{
			canvas.RestoreState();
		}

		canvas.FillRectangle(0, 14, 32, 32);
	}

	void DrawOverlay(ICanvas canvas, RectF bounds)
	{
		canvas.StrokeColor = Colors.SlateGray;
		canvas.StrokeSize = 1;
		canvas.DrawRectangle(6, 6, bounds.Width - 12, bounds.Height - 12);
		canvas.ClipRectangle(6, 6, bounds.Width - 12, bounds.Height - 12);

		var transform = Matrix3x2.CreateTranslation(-80, -50) *
			Matrix3x2.CreateScale((float)ZoomSlider.Value) *
			Matrix3x2.CreateRotation((float)(RotationSlider.Value * Math.PI / 180)) *
			Matrix3x2.CreateTranslation(bounds.Width / 2, 85);
		canvas.SetTransform(transform);

		canvas.StrokeColor = Colors.LightSlateGray;
		for (int x = 0; x <= 160; x += 20)
			canvas.DrawLine(x, 0, x, 100);
		for (int y = 0; y <= 100; y += 20)
			canvas.DrawLine(0, y, 160, y);

		canvas.FillColor = Colors.DodgerBlue;
		canvas.FillRectangle(16, 16, 28, 28);
		canvas.FillColor = Colors.DarkOrange;
		canvas.FillRectangle(110, 56, 32, 32);

		canvas.ResetTransform();
		canvas.FillColor = Colors.Honeydew;
		canvas.StrokeColor = Colors.DarkGreen;
		canvas.StrokeSize = 2;
		canvas.FillRectangle(12, bounds.Height - 38, bounds.Width - 24, 24);
		canvas.DrawRectangle(12, bounds.Height - 38, bounds.Width - 24, 24);
		canvas.FontColor = Colors.DarkGreen;
		canvas.FontSize = 12;
		canvas.DrawString("Fixed overlay", 18, bounds.Height - 33, bounds.Width - 36, 16,
			HorizontalAlignment.Left, VerticalAlignment.Center);
	}

	static void DrawGuide(ICanvas canvas, float x, float y, float width, float height)
	{
		canvas.SaveState();
		try
		{
			canvas.StrokeColor = Colors.SlateGray;
			canvas.StrokeSize = 1;
			canvas.StrokeDashPattern = new float[] { 4, 3 };
			canvas.DrawRectangle(x - 3, y - 3, width + 6, height + 6);
		}
		finally
		{
			canvas.RestoreState();
		}
	}

	sealed class TransformDrawable(Action<ICanvas, RectF> draw) : IDrawable
	{
		public void Draw(ICanvas canvas, RectF dirtyRect)
		{
			string? error = null;
			canvas.SaveState();
			try
			{
				draw(canvas, dirtyRect);
			}
			catch (NotSupportedException ex)
			{
				error = $"{ex.GetType().Name}: {ex.Message}";
			}
			catch (InvalidOperationException ex)
			{
				error = $"{ex.GetType().Name}: {ex.Message}";
			}
			finally
			{
				canvas.RestoreState();
			}

			if (error is not null)
			{
				canvas.SaveState();
				try
				{
					canvas.FillColor = Colors.White;
					canvas.FillRectangle(dirtyRect);
					canvas.FontColor = Colors.DarkRed;
					canvas.FontSize = 12;
					canvas.DrawString(error, 8, 8, dirtyRect.Width - 16, dirtyRect.Height - 16,
						HorizontalAlignment.Left, VerticalAlignment.Top, TextFlow.OverflowBounds);
				}
				finally
				{
					canvas.RestoreState();
				}
			}
		}
	}
}