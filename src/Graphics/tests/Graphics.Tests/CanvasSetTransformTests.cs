using System;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;
using Microsoft.Maui.Graphics.Skia;
using SkiaSharp;
using Xunit;

namespace Microsoft.Maui.Graphics.Tests;

public class CanvasSetTransformTests
{
	[Fact]
	public void ScalingCanvasSetTransformForwardsTransformAndRestoresBaseScale()
	{
		var (inner, calls) = RecordingCanvas.Create();
		var canvas = new ScalingCanvas(inner);
		var transform = Matrix3x2.CreateScale(3) * Matrix3x2.CreateTranslation(10, 20);

		canvas.Scale(2, 2);
		Assert.Equal(2, canvas.GetScale());

		canvas.SetTransform(transform);

		Assert.Equal(1, canvas.GetScale());
		var call = Assert.Single(calls, c => c.Name == nameof(ICanvas.SetTransform));
		Assert.Equal(transform, (Matrix3x2)call.Args[0]);
	}

	[Fact]
	public void ScalingCanvasResetTransformForwardsIdentity()
	{
		var (inner, calls) = RecordingCanvas.Create();
		var canvas = new ScalingCanvas(inner);

		canvas.Scale(4, 4);
		canvas.ResetTransform();

		Assert.Equal(1, canvas.GetScale());
		var call = Assert.Single(calls, c => c.Name == nameof(ICanvas.SetTransform));
		Assert.Equal(Matrix3x2.Identity, (Matrix3x2)call.Args[0]);
	}

	[Fact]
	public void ScalingCanvasRestoreStateUndoesSetTransform()
	{
		var (inner, _) = RecordingCanvas.Create();
		var canvas = new ScalingCanvas(inner);

		canvas.Scale(2, 2);
		canvas.SaveState();
		canvas.SetTransform(Matrix3x2.CreateRotation(1f));
		Assert.Equal(1, canvas.GetScale());

		canvas.RestoreState();

		Assert.Equal(2, canvas.GetScale());
	}

	[Fact]
	public void PictureCanvasReplaysSetTransformAndResetTransform()
	{
		var picture = new PictureCanvas(0, 0, 100, 100);
		var transform = Matrix3x2.CreateSkew(0.5f, 0) * Matrix3x2.CreateTranslation(5, 6);

		picture.SetTransform(transform);
		picture.ResetTransform();

		var (target, calls) = RecordingCanvas.Create();
		picture.Picture.Draw(target);

		var replayed = calls.FindAll(c => c.Name is nameof(ICanvas.SetTransform) or nameof(ICanvas.ResetTransform));
		Assert.Equal(2, replayed.Count);
		Assert.Equal(nameof(ICanvas.SetTransform), replayed[0].Name);
		Assert.Equal(transform, (Matrix3x2)replayed[0].Args[0]);
		Assert.Equal(nameof(ICanvas.ResetTransform), replayed[1].Name);
	}

	[Fact]
	public void SkiaCanvasSetTransformIsNotSupported()
	{
		using var bitmap = new SKBitmap(10, 10);
		using var platformCanvas = new SKCanvas(bitmap);
		using var canvas = new SkiaCanvas { Canvas = platformCanvas };

		Assert.Throws<NotSupportedException>(() => canvas.SetTransform(Matrix3x2.CreateTranslation(1, 1)));
		Assert.Throws<NotSupportedException>(() => canvas.ResetTransform());
	}

	public record CanvasCall(string Name, object[] Args);

	public class RecordingCanvas : DispatchProxy
	{
		List<CanvasCall> _calls = new();

		public static (ICanvas Canvas, List<CanvasCall> Calls) Create()
		{
			var canvas = Create<ICanvas, RecordingCanvas>();
			return (canvas, ((RecordingCanvas)(object)canvas)._calls);
		}

		protected override object Invoke(MethodInfo targetMethod, object[] args)
		{
			_calls.Add(new CanvasCall(targetMethod.Name, args ?? Array.Empty<object>()));

			var returnType = targetMethod.ReturnType;
			return returnType == typeof(void) || !returnType.IsValueType
				? null
				: Activator.CreateInstance(returnType);
		}
	}
}
