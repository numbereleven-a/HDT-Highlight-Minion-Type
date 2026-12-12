using System;
using System.IO;
using System.Xml.Serialization;
using Hearthstone_Deck_Tracker;

namespace HDTHighlightMinionType
{
	public sealed class PluginSettings
	{
		private const int CurrentSettingsVersion = 1800;
		private bool _saveBlocked;
		public int SettingsVersion { get; set; }
		public double Left { get; set; } = 80;
		public double Top { get; set; } = 80;
		public double Opacity { get; set; } = 0.8;
		public double Scale { get; set; } = 0.8;
		public HighlightStyle HighlightStyle { get; set; } = HighlightStyle.Combo;
		public string GlowColor { get; set; } = "#FF58D8FF";
		public double BorderOpacity { get; set; } = 0.8;
		public double HighlightOpacity { get; set; } = 0.8;
		public double DimStrength { get; set; } = 0.8;
		public bool AlwaysHighlightAll { get; set; }
		public bool ShowNeutral { get; set; } = true;
		public bool IgnoreSpells { get; set; } = true;
		public bool HideHighlightOnHover { get; set; }
		public bool SmoothHighlight { get; set; } = true;
		public double HighlightTransitionMs { get; set; } = 180;
		public bool LockOverlayPosition { get; set; }
		public bool HideOverlayDuringCombat { get; set; } = true;

		public void Normalize()
		{
			HighlightTransitionMs = Finite(HighlightTransitionMs) ? Math.Max(50, Math.Min(500, HighlightTransitionMs)) : 180;
			if(!Finite(Left)) Left = 80;
			if(!Finite(Top)) Top = 80;
			if(!Finite(Opacity) || Opacity < 0.25 || Opacity > 1) Opacity = 0.8;
			if(!Finite(Scale) || Scale < 0.6 || Scale > 2) Scale = 0.8;
			if(!Finite(DimStrength) || DimStrength < 0 || DimStrength > 1) DimStrength = 0.8;
			if(!Finite(BorderOpacity) || BorderOpacity < 0 || BorderOpacity > 1) BorderOpacity = 0.8;
			if(!Finite(HighlightOpacity) || HighlightOpacity < 0 || HighlightOpacity > 1) HighlightOpacity = 0.8;
			if(!Enum.IsDefined(typeof(HighlightStyle), HighlightStyle)) HighlightStyle = HighlightStyle.Combo;
			if(string.IsNullOrWhiteSpace(GlowColor)) GlowColor = "#FF58D8FF";
			else
			{
				try
				{
					if(System.Windows.Media.ColorConverter.ConvertFromString(GlowColor) is not System.Windows.Media.Color)
						GlowColor = "#FF58D8FF";
				}
				catch { GlowColor = "#FF58D8FF"; }
			}
		}

		public static PluginSettings Load() => LoadFrom(GetPath());

		internal static PluginSettings LoadFrom(string path)
		{
			try
			{
				PluginSettings value;
				using(var stream = File.OpenRead(path))
					value = (PluginSettings?)new XmlSerializer(typeof(PluginSettings)).Deserialize(stream) ?? new PluginSettings();
				if(value.SettingsVersion > CurrentSettingsVersion)
				{
					value._saveBlocked = true;
					Diagnostics.Warn("Settings were created by a newer plugin version and will not be overwritten.");
				}
				var migrated = value.Migrate();
				value.Normalize();
				if(migrated) value.SaveTo(path);
				return value;
			}
			catch(FileNotFoundException) { return new PluginSettings(); }
			catch(DirectoryNotFoundException) { return new PluginSettings(); }
			catch(Exception ex)
			{
				Diagnostics.Warn("Could not load settings; saving disabled until reload: " + ex.Message);
				return new PluginSettings { _saveBlocked = true };
			}
		}

		public void Save() => SaveTo(GetPath());

		internal void SaveTo(string path)
		{
			if(_saveBlocked) return;
			Normalize();
			SettingsVersion = CurrentSettingsVersion;
			try
			{
				var directory = Path.GetDirectoryName(path);
				if(string.IsNullOrWhiteSpace(directory)) throw new InvalidOperationException("The settings directory could not be determined.");
				Directory.CreateDirectory(directory);
				var serializer = new XmlSerializer(typeof(PluginSettings));
				AtomicFile.Write(path, stream => serializer.Serialize(stream, this));
			}
			catch(Exception ex) { Diagnostics.Warn("Could not save settings: " + ex.Message); }
		}

		private static string GetPath()
		{
			var root = Config.Instance.ConfigDir;
			if(string.IsNullOrWhiteSpace(root))
				root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HearthstoneDeckTracker");
			return Path.Combine(root, "HighlightMinionType", "settings.xml");
		}

		private static bool Finite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

		private bool Migrate()
		{
			if(SettingsVersion >= CurrentSettingsVersion) return false;
			if(SettingsVersion < 1200) AlwaysHighlightAll = false;
			if(SettingsVersion < 1300) HideOverlayDuringCombat = true;
			if(SettingsVersion < 1600) IgnoreSpells = true;
			if(SettingsVersion < 1700) HideHighlightOnHover = false;
			if(SettingsVersion < 1800) { SmoothHighlight = true; HighlightTransitionMs = 180; }
			SettingsVersion = CurrentSettingsVersion;
			return true;
		}
	}
}
