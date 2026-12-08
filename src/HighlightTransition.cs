using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace HDTHighlightMinionType
{
	internal static class HighlightTransition
	{
		public static void SetOpacity(UIElement visual, double target, PluginSettings settings, Action? completed = null)
		{
			var current = visual.Opacity;
			visual.BeginAnimation(UIElement.OpacityProperty, null);
			visual.Opacity = target;
			if(!settings.SmoothHighlight || current == target)
			{
				completed?.Invoke();
				return;
			}

			var animation = new DoubleAnimation(current, target, TimeSpan.FromMilliseconds(settings.HighlightTransitionMs))
			{
				FillBehavior = FillBehavior.Stop
			};
			if(completed != null) animation.Completed += (_, __) => completed();
			visual.BeginAnimation(UIElement.OpacityProperty, animation, HandoffBehavior.SnapshotAndReplace);
		}
	}
}
