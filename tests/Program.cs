using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Serialization;
using HDTHighlightMinionType;

internal static class Program
{
	private static int _failures;

	[STAThread]
	private static void Main()
	{
		NothingSelectedDoesNotMatch();
		IncludesAndMultiRaceWork();
		ExcludeHasPriority();
		ExcludeOnlyIsReverseMode();
		NeutralWorks();
		AllRaceWorks();
		ToggleIsThreeStateAware();
		VersionComparisonWorks();
		BetaTagParsingIsAnchored();
		TavernSpellHighlightingWorks();
		BattlegroundsSessionsAreDetected();
		ShoppingPhaseSurvivesReconnectReplay();
		CombatPhaseSurvivesReconnectReplay();
		NewGameAfterMenuDoesNotUseReconnectPhase();
		AtomicWritePreservesExistingFileOnFailure();
		LockedSettingsSurviveReload();
		SettingsMigrationEnablesSpellIgnoring();
		CurrentSettingsPreserveSpellIgnoringChoice();
		VisibleShopSourceSurvivesReconnectReset();
		HighlightLayerStaysHiddenBetweenHoveredCards();
		HoverHidingDefaultsOff();
		OverlayClicksMapToSelectionModes();
		AllDoesNotMatchNeutralOnly();
		RequiredSnapshotRejectsCachedCards();
		SnapshotReadsInvalidateOldCards();
		RecoveryRequiresConfirmedShopping();
		DelayedGameHandleDoesNotEmitSecondStart();
		DelayedGameIdDoesNotEmitFalseReconnect();
		LongReconnectEntersPhaseRecovery();
		NullAndInvalidGlowColorNormalizeToDefault();
		NonBetaSuffixDigitsDoNotAffectVersionOrder();
		SelectionPruneRemovesHiddenAndUnavailableTypes();
		OverlayButtonRequiresMatchingPressAndRelease();
		SettingsPreviewKeepsOpaqueCardUnderZeroDim();
		HighlightTransitionRespectsOptIn();

		if(_failures > 0)
			throw new Exception(_failures + " tests failed.");
		Console.WriteLine("All tests passed.");
	}

	private static void NothingSelectedDoesNotMatch()
	{
		var sut = new SelectionLogic();
		Check(!sut.Matches(new[] { "BEAST" }, false, true), nameof(NothingSelectedDoesNotMatch));
	}

	private static void IncludesAndMultiRaceWork()
	{
		var sut = new SelectionLogic();
		sut.Toggle("BEAST", SelectionState.Include);
		Check(sut.Matches(new[] { "DEMON", "BEAST" }, false, true), nameof(IncludesAndMultiRaceWork), "a dual-type card should match an included race");
		Check(!sut.Matches(new[] { "DEMON" }, false, true), nameof(IncludesAndMultiRaceWork), "an unrelated race should not match");
	}

	private static void ExcludeHasPriority()
	{
		var sut = new SelectionLogic();
		sut.Toggle("BEAST", SelectionState.Include);
		sut.Toggle("DEMON", SelectionState.Exclude);
		Check(!sut.Matches(new[] { "BEAST", "DEMON" }, false, true), nameof(ExcludeHasPriority));
	}

	private static void ExcludeOnlyIsReverseMode()
	{
		var sut = new SelectionLogic();
		sut.Toggle("DEMON", SelectionState.Exclude);
		Check(sut.Matches(new[] { "BEAST" }, false, true), nameof(ExcludeOnlyIsReverseMode), "non-excluded races should match in exclude-only mode");
		Check(!sut.Matches(new[] { "DEMON" }, false, true), nameof(ExcludeOnlyIsReverseMode), "the excluded race should not match");
	}

	private static void NeutralWorks()
	{
		var sut = new SelectionLogic();
		sut.Toggle(SelectionLogic.NeutralKey, SelectionState.Include);
		Check(sut.Matches(Array.Empty<string>(), false, true), nameof(NeutralWorks), "a typeless card should match Neutral");
		Check(!sut.Matches(new[] { "BEAST" }, false, true), nameof(NeutralWorks), "a typed card should not match Neutral");
	}

	private static void AllRaceWorks()
	{
		var sut = new SelectionLogic();
		sut.Toggle("BEAST", SelectionState.Include);
		Check(sut.Matches(Array.Empty<string>(), true, true), nameof(AllRaceWorks), "AlwaysHighlightAll should override exclusions");
		sut.Toggle("DEMON", SelectionState.Exclude);
		Check(sut.Matches(Array.Empty<string>(), true, true), nameof(AllRaceWorks), "AlwaysHighlightAll should continue to override exclusions");
		Check(!sut.Matches(Array.Empty<string>(), true, false), nameof(AllRaceWorks), "an All-type card should honor exclusions when the override is disabled");
	}

	private static void ToggleIsThreeStateAware()
	{
		var sut = new SelectionLogic();
		sut.Toggle("BEAST", SelectionState.Include);
		sut.Toggle("BEAST", SelectionState.Include);
		Check(sut.Get("BEAST") == SelectionState.None, nameof(ToggleIsThreeStateAware));
		sut.Toggle("BEAST", SelectionState.Exclude);
		Check(sut.Get("BEAST") == SelectionState.Exclude, nameof(ToggleIsThreeStateAware));
	}

	private static void VersionComparisonWorks()
	{
		Check(UpdateChecker.Compare("1.8", "1.7b") > 0, nameof(VersionComparisonWorks), "a newer stable version should compare greater");
		Check(UpdateChecker.Compare("1.7", "1.7b") > 0, nameof(VersionComparisonWorks), "stable should compare greater than beta with the same core version");
		Check(UpdateChecker.Compare("1.7b2", "1.7b1") > 0, nameof(VersionComparisonWorks), "beta sequence numbers should be ordered");
		Check(UpdateChecker.Compare("v1.7.0", "1.7") == 0, nameof(VersionComparisonWorks), "prefixes and trailing zero components should compare equally");
	}

	private static void BetaTagParsingIsAnchored()
	{
		Check(UpdateChecker.Compare("2.0-bugfix", "2.0") == 0, nameof(BetaTagParsingIsAnchored), "the word bugfix must not be treated as a beta marker");
		Check(UpdateChecker.Compare("2.0-beta.1", "2.0") < 0, nameof(BetaTagParsingIsAnchored), "an explicit beta suffix should compare below stable");
	}

	private static void TavernSpellHighlightingWorks()
	{
		Check(HighlightLogic.Resolve(false, true, false, true, HighlightStyle.Combo) == HighlightEffect.None,
			nameof(TavernSpellHighlightingWorks), "ignored Tavern spells should receive no effect");
		Check(HighlightLogic.Resolve(false, true, false, false, HighlightStyle.Combo) == HighlightEffect.Dim,
			nameof(TavernSpellHighlightingWorks), "non-ignored Tavern spells should be dimmed in Combo mode");
		Check(HighlightLogic.Resolve(true, false, true, true, HighlightStyle.Combo) == HighlightEffect.Glow,
			nameof(TavernSpellHighlightingWorks), "matching minions should glow in Combo mode");
		Check(HighlightLogic.Resolve(true, false, false, true, HighlightStyle.Combo) == HighlightEffect.Dim,
			nameof(TavernSpellHighlightingWorks), "non-matching minions should be dimmed in Combo mode");
	}

	private static void BattlegroundsSessionsAreDetected()
	{
		var first = Guid.NewGuid();
		var second = Guid.NewGuid();
		var sut = new BattlegroundsSessionTracker();
		Check(sut.Update(true, false, "match-1", first) == BattlegroundsSessionChange.Started, nameof(BattlegroundsSessionsAreDetected), "the first active update should start a session");
		Check(sut.Update(true, false, "match-1", first) == BattlegroundsSessionChange.None, nameof(BattlegroundsSessionsAreDetected), "the same game should not start twice");
		Check(sut.Update(false, true, "match-1", null) == BattlegroundsSessionChange.None, nameof(BattlegroundsSessionsAreDetected), "a transient menu state should not immediately discard the stable match id");
		Check(sut.Update(true, false, "match-1", second) == BattlegroundsSessionChange.Reconnected, nameof(BattlegroundsSessionsAreDetected), "a changed transient game id with the same server match should be treated as reconnect");
		Check(sut.Update(true, false, "match-1", second) == BattlegroundsSessionChange.None, nameof(BattlegroundsSessionsAreDetected), "the reconnected game should stabilize without another reset");
		Check(sut.Update(false, true, "match-1", null) == BattlegroundsSessionChange.None, nameof(BattlegroundsSessionsAreDetected), "entering the menu should not reset selections by itself");
		Check(sut.Update(true, false, "match-2", Guid.NewGuid()) == BattlegroundsSessionChange.Started, nameof(BattlegroundsSessionsAreDetected), "a changed server match should start a new session");
	}

	private static void ShoppingPhaseSurvivesReconnectReplay()
	{
		var first = Guid.NewGuid();
		var reconnect = Guid.NewGuid();
		var now = new DateTime(2026, 8, 22, 12, 0, 0, DateTimeKind.Utc);
		var sut = new BattlegroundsPhaseTracker();
		Check(!sut.Resolve(true, first, false, true, now), nameof(ShoppingPhaseSurvivesReconnectReplay), "shopping should be detected before reconnect");
		Check(!sut.Resolve(false, null, false, false, now.AddSeconds(1)), nameof(ShoppingPhaseSurvivesReconnectReplay), "the brief disconnect should not invent combat");
		Check(!sut.Resolve(true, reconnect, true, false, now.AddSeconds(2)), nameof(ShoppingPhaseSurvivesReconnectReplay), "a replayed combat flag should not disable the restored shop");
		Check(sut.IsRecovering, nameof(ShoppingPhaseSurvivesReconnectReplay), "phase recovery should remain active while the shopping turn is missing");
		Check(!sut.Resolve(true, reconnect, false, true, now.AddSeconds(45)), nameof(ShoppingPhaseSurvivesReconnectReplay), "the restored shopping marker should complete recovery");
		Check(!sut.IsRecovering, nameof(ShoppingPhaseSurvivesReconnectReplay), "phase recovery should complete after the current shopping turn is restored");
		Check(sut.Resolve(true, reconnect, true, true, now.AddSeconds(50)), nameof(ShoppingPhaseSurvivesReconnectReplay), "a real later combat should still be detected");
	}

	private static void CombatPhaseSurvivesReconnectReplay()
	{
		var first = Guid.NewGuid();
		var reconnect = Guid.NewGuid();
		var now = new DateTime(2026, 8, 22, 12, 0, 0, DateTimeKind.Utc);
		var sut = new BattlegroundsPhaseTracker();
		Check(sut.Resolve(true, first, true, true, now), nameof(CombatPhaseSurvivesReconnectReplay), "combat should be detected before reconnect");
		sut.Resolve(false, null, false, false, now.AddSeconds(1));
		Check(sut.Resolve(true, reconnect, false, false, now.AddSeconds(2)), nameof(CombatPhaseSurvivesReconnectReplay), "the reset combat flag should not enable effects during a combat reconnect");
		Check(!sut.Resolve(true, reconnect, false, true, now.AddSeconds(15)), nameof(CombatPhaseSurvivesReconnectReplay), "the next restored shopping turn should enable selection again");
	}

	private static void NewGameAfterMenuDoesNotUseReconnectPhase()
	{
		var first = Guid.NewGuid();
		var second = Guid.NewGuid();
		var now = new DateTime(2026, 8, 22, 12, 0, 0, DateTimeKind.Utc);
		var sut = new BattlegroundsPhaseTracker();
		sut.Resolve(true, first, true, true, now);
		sut.Resolve(false, null, false, false, now.AddSeconds(1));
		sut.Resolve(false, null, false, false, now.AddSeconds(31));
		Check(!sut.Resolve(true, second, false, false, now.AddSeconds(32)), nameof(NewGameAfterMenuDoesNotUseReconnectPhase), "a later new game should use its own reported phase");
		Check(!sut.IsRecovering, nameof(NewGameAfterMenuDoesNotUseReconnectPhase), "a normal new game should not enter reconnect recovery");
	}

	private static void AtomicWritePreservesExistingFileOnFailure()
	{
		WithTemporaryDirectory(directory =>
		{
			var path = Path.Combine(directory, "settings.xml");
			File.WriteAllText(path, "original", Encoding.UTF8);
			try
			{
				AtomicFile.Write(path, stream =>
				{
					var partial = Encoding.UTF8.GetBytes("partial");
					stream.Write(partial, 0, partial.Length);
					throw new InvalidOperationException("simulated write failure");
				});
				Check(false, nameof(AtomicWritePreservesExistingFileOnFailure), "the simulated failure should escape the atomic writer");
			}
			catch(InvalidOperationException)
			{
				Check(File.ReadAllText(path, Encoding.UTF8) == "original", nameof(AtomicWritePreservesExistingFileOnFailure), "the previous file should remain intact");
				Check(!Directory.EnumerateFiles(directory, "*.tmp").Any(), nameof(AtomicWritePreservesExistingFileOnFailure), "temporary files should be cleaned up");
			}
		});
	}

	private static void LockedSettingsSurviveReload()
	{
		WithTemporaryDirectory(directory =>
		{
			var path = Path.Combine(directory, "settings.xml");
			new PluginSettings { Left = 640, SmoothHighlight = false }.SaveTo(path);
			PluginSettings fallback;
			using(File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
				fallback = PluginSettings.LoadFrom(path);
			fallback.SaveTo(path);
			var loaded = PluginSettings.LoadFrom(path);
			Check(loaded.Left == 640 && !loaded.SmoothHighlight, nameof(LockedSettingsSurviveReload));
		});
	}

	private static void SettingsMigrationEnablesSpellIgnoring()
	{
		WithTemporaryDirectory(directory =>
		{
			var path = Path.Combine(directory, "settings.xml");
			var legacy = new PluginSettings { SettingsVersion = 1500, IgnoreSpells = false };
			using(var stream = File.Create(path))
				new XmlSerializer(typeof(PluginSettings)).Serialize(stream, legacy);
			var migrated = PluginSettings.LoadFrom(path);
			Check(migrated.SettingsVersion == 1800, nameof(SettingsMigrationEnablesSpellIgnoring), "the settings version should be migrated");
			Check(migrated.IgnoreSpells, nameof(SettingsMigrationEnablesSpellIgnoring), "legacy settings should receive the enabled default");
			Check(!migrated.HideHighlightOnHover, nameof(SettingsMigrationEnablesSpellIgnoring), "hover hiding should remain disabled for existing users");
			Check(migrated.SmoothHighlight && migrated.HighlightTransitionMs == 180, nameof(SettingsMigrationEnablesSpellIgnoring), "smooth transitions should default on with 180ms duration");
			using(var stream = File.OpenRead(path))
			{
				var persisted = (PluginSettings)new XmlSerializer(typeof(PluginSettings)).Deserialize(stream);
				Check(persisted.SettingsVersion == 1800 && persisted.IgnoreSpells && !persisted.HideHighlightOnHover && persisted.SmoothHighlight,
					nameof(SettingsMigrationEnablesSpellIgnoring), "the migrated values should be persisted to disk");
			}
		});
	}

	private static void CurrentSettingsPreserveSpellIgnoringChoice()
	{
		WithTemporaryDirectory(directory =>
		{
			var path = Path.Combine(directory, "settings.xml");
			new PluginSettings { SettingsVersion = 1800, IgnoreSpells = false, HideHighlightOnHover = true, SmoothHighlight = false, HighlightTransitionMs = 240 }.SaveTo(path);
			var loaded = PluginSettings.LoadFrom(path);
			Check(!loaded.IgnoreSpells, nameof(CurrentSettingsPreserveSpellIgnoringChoice), "a current user's disabled choice should be preserved");
			Check(loaded.HideHighlightOnHover, nameof(CurrentSettingsPreserveSpellIgnoringChoice), "a current user's hover choice should be preserved");
			Check(!loaded.SmoothHighlight && loaded.HighlightTransitionMs == 240, nameof(CurrentSettingsPreserveSpellIgnoringChoice), "smooth transition settings should be preserved");
		});
	}

	private static void VisibleShopSourceSurvivesReconnectReset()
	{
		Check(ShopCardSourcePolicy.Select(false, 4, 4) == ShopCardSource.None,
			nameof(VisibleShopSourceSurvivesReconnectReset), "unavailable snapshot must reject cached cards");
		Check(ShopCardSourcePolicy.Select(false, 0, 7) == ShopCardSource.None,
			nameof(VisibleShopSourceSurvivesReconnectReset), "unavailable snapshot must wait until HearthMirror is current");
		Check(ShopCardSourcePolicy.Select(true, 7, 7) == ShopCardSource.HearthMirror,
			nameof(VisibleShopSourceSurvivesReconnectReset), "the current visible board should drive highlights when counts match");
		Check(ShopCardSourcePolicy.Select(true, 6, 7) == ShopCardSource.None,
			nameof(VisibleShopSourceSurvivesReconnectReset), "a mismatched live snapshot must wait");
	}

	private static void HighlightLayerStaysHiddenBetweenHoveredCards()
	{
		var now = new DateTime(2026, 8, 22, 12, 0, 0, DateTimeKind.Utc);
		var sut = new HoverSuppressionTracker();
		Check(sut.Update(true, now), nameof(HighlightLayerStaysHiddenBetweenHoveredCards), "hovering a Tavern card should suppress highlighting");
		Check(sut.Update(false, now.AddMilliseconds(50)), nameof(HighlightLayerStaysHiddenBetweenHoveredCards), "a short gap between cards should not flash highlighting");
		Check(sut.Update(true, now.AddMilliseconds(80)), nameof(HighlightLayerStaysHiddenBetweenHoveredCards), "hovering the next card should keep highlighting suppressed");
		Check(sut.Update(false, now.AddMilliseconds(200)), nameof(HighlightLayerStaysHiddenBetweenHoveredCards), "the restore delay should begin after leaving the shop");
		Check(!sut.Update(false, now.AddMilliseconds(321)), nameof(HighlightLayerStaysHiddenBetweenHoveredCards), "highlighting should return after the hover animation has ended");
	}

	private static void HoverHidingDefaultsOff()
	{
		Check(!new PluginSettings().HideHighlightOnHover, nameof(HoverHidingDefaultsOff));
	}

	private static void OverlayClicksMapToSelectionModes()
	{
		Check(OverlayClickPolicy.SelectionFor(MouseButton.Left) == SelectionState.Include,
			test: nameof(OverlayClicksMapToSelectionModes), caseName: "left-click should include a type");
		Check(OverlayClickPolicy.SelectionFor(MouseButton.Right) == SelectionState.Exclude,
			test: nameof(OverlayClicksMapToSelectionModes), caseName: "right-click should exclude a type");
		Check(OverlayClickPolicy.SelectionFor(MouseButton.Middle) == null,
			test: nameof(OverlayClicksMapToSelectionModes), caseName: "other mouse buttons should not change a type");
	}

	private static void AllDoesNotMatchNeutralOnly()
	{
		var selection = new SelectionLogic();
		selection.Toggle(SelectionLogic.NeutralKey, SelectionState.Include);
		Check(!selection.Matches(Array.Empty<string>(), true, false), nameof(AllDoesNotMatchNeutralOnly));
		Check(selection.Matches(Array.Empty<string>(), true, true), nameof(AllDoesNotMatchNeutralOnly), "explicit All override");
		selection.Toggle("BEAST", SelectionState.Include);
		Check(selection.Matches(Array.Empty<string>(), true, false), nameof(AllDoesNotMatchNeutralOnly), "real type included");
		selection.Toggle("DEMON", SelectionState.Exclude);
		Check(!selection.Matches(Array.Empty<string>(), true, false), nameof(AllDoesNotMatchNeutralOnly), "real exclusion wins");
		selection.Reset();
		selection.Toggle(SelectionLogic.NeutralKey, SelectionState.Exclude);
		Check(selection.Matches(Array.Empty<string>(), true, false), nameof(AllDoesNotMatchNeutralOnly), "Neutral exclusion does not exclude All");
	}

	private static void RequiredSnapshotRejectsCachedCards()
	{
		Check(ShopCardSourcePolicy.Select(false, 2, 2) == ShopCardSource.None,
			nameof(RequiredSnapshotRejectsCachedCards), "old same-size snapshot must not survive invalidation");
	}

	private static void SnapshotReadsInvalidateOldCards()
	{
		var now = new DateTime(2026, 9, 6, 12, 0, 0, DateTimeKind.Utc);
		var snapshot = new ShopSnapshot<string>();
		foreach(var failure in new[] { "null", "throw", "empty" })
		{
			snapshot.Read(() => new[] { "BEAST", "DEMON" }, now);
			Check(snapshot.IsCurrent(now), nameof(SnapshotReadsInvalidateOldCards));
			snapshot.Invalidate();
			try
			{
				snapshot.Read(() => failure == "throw" ? throw new InvalidOperationException("synthetic")
					: failure == "null" ? null : Array.Empty<string>(), now);
			}
			catch(InvalidOperationException) { }
			Check(snapshot.Cards.Count == 0, nameof(SnapshotReadsInvalidateOldCards), failure);
			Check(snapshot.IsCurrent(now) == (failure == "empty"), nameof(SnapshotReadsInvalidateOldCards), "valid empty differs from failed read");
			Check(ShopCardSourcePolicy.Select(snapshot.IsCurrent(now), snapshot.Cards.Count, 2) == ShopCardSource.None,
				nameof(SnapshotReadsInvalidateOldCards), "same-size old geometry cannot revive old cards");
			snapshot.Read(() => new[] { "DRAGON", "BEAST" }, now);
			Check(snapshot.Cards[1] == "BEAST", nameof(SnapshotReadsInvalidateOldCards), "new same-size list replaces old order");
			Check(!snapshot.IsCurrent(now.AddSeconds(1)), nameof(SnapshotReadsInvalidateOldCards), "expired read");
			// Also exercise failures without an explicit reconnect invalidation.
			snapshot.Read(() => null, now);
			Check(!snapshot.IsCurrent(now) && snapshot.Cards.Count == 0, nameof(SnapshotReadsInvalidateOldCards), "ordinary failed refresh");
		}
	}

	private static void RecoveryRequiresConfirmedShopping()
	{
		var now = new DateTime(2026, 9, 6, 12, 0, 0, DateTimeKind.Utc);
		var phase = new BattlegroundsPhaseTracker();
		var first = Guid.NewGuid();
		var reconnect = Guid.NewGuid();
		phase.Resolve(true, first, false, true, now);
		Check(phase.CanHighlight, nameof(RecoveryRequiresConfirmedShopping));
		phase.Resolve(false, null, false, false, now.AddSeconds(1));
		Check(!phase.CanHighlight, nameof(RecoveryRequiresConfirmedShopping));
		phase.Resolve(true, reconnect, true, false, now.AddSeconds(2));
		Check(!phase.CanHighlight, nameof(RecoveryRequiresConfirmedShopping), "replay or real combat must not enable effects");
		phase.Resolve(true, reconnect, true, false, now.AddMinutes(2));
		Check(!phase.CanHighlight, nameof(RecoveryRequiresConfirmedShopping), "prolonged recovery");
		phase.Resolve(true, reconnect, false, true, now.AddMinutes(3));
		Check(phase.CanHighlight, nameof(RecoveryRequiresConfirmedShopping), "confirmed shopping restores effects");
		phase.Resolve(true, reconnect, true, true, now.AddMinutes(4));
		Check(!phase.CanHighlight, nameof(RecoveryRequiresConfirmedShopping), "normal combat");
		phase.Reset();
		phase.Resolve(true, Guid.NewGuid(), false, false, now.AddMinutes(5));
		Check(!phase.IsRecovering && !phase.CanHighlight, nameof(RecoveryRequiresConfirmedShopping), "new game does not inherit phase");
	}

	private static void DelayedGameHandleDoesNotEmitSecondStart()
	{
		var sut = new BattlegroundsSessionTracker();
		var match2GameId = Guid.NewGuid();
		Check(sut.Update(true, false, "match-1", Guid.NewGuid()) == BattlegroundsSessionChange.Started,
			nameof(DelayedGameHandleDoesNotEmitSecondStart), "first match starts");
		sut.Update(false, true, "match-1", null);
		var reconnectId = Guid.NewGuid();
		Check(sut.Update(true, false, "", reconnectId) == BattlegroundsSessionChange.Reconnected,
			nameof(DelayedGameHandleDoesNotEmitSecondStart), "a missing handle after menu must not reset selection");
		Check(sut.Update(true, false, "match-1", reconnectId) == BattlegroundsSessionChange.None,
			nameof(DelayedGameHandleDoesNotEmitSecondStart), "the same handle confirms the reconnect");
		sut.Update(false, true, "match-1", null);
		Check(sut.Update(true, false, "", match2GameId) != BattlegroundsSessionChange.Started,
			nameof(DelayedGameHandleDoesNotEmitSecondStart), "wait for the server handle");
		Check(sut.Update(true, false, "match-2", match2GameId) == BattlegroundsSessionChange.Started,
			nameof(DelayedGameHandleDoesNotEmitSecondStart), "a different handle must reset selection");
		Check(sut.Update(true, false, "match-2", match2GameId) == BattlegroundsSessionChange.None,
			nameof(DelayedGameHandleDoesNotEmitSecondStart), "only reset once");
	}

	private static void DelayedGameIdDoesNotEmitFalseReconnect()
	{
		var sut = new BattlegroundsSessionTracker();
		Check(sut.Update(true, false, "match-1", Guid.NewGuid()) == BattlegroundsSessionChange.Started,
			nameof(DelayedGameIdDoesNotEmitFalseReconnect), "first match starts");
		sut.Update(false, true, "match-1", null);
		Check(sut.Update(true, false, "match-2", null) == BattlegroundsSessionChange.Started,
			nameof(DelayedGameIdDoesNotEmitFalseReconnect), "new match starts before GameId arrives");
		Check(sut.Update(true, false, "match-2", Guid.NewGuid()) == BattlegroundsSessionChange.None,
			nameof(DelayedGameIdDoesNotEmitFalseReconnect), "arriving GameId for a new match must not emit Reconnected");
	}

	private static void LongReconnectEntersPhaseRecovery()
	{
		var first = Guid.NewGuid();
		var reconnect = Guid.NewGuid();
		var now = new DateTime(2026, 9, 6, 12, 0, 0, DateTimeKind.Utc);
		var phase = new BattlegroundsPhaseTracker();
		Check(!phase.Resolve(true, first, false, true, now), nameof(LongReconnectEntersPhaseRecovery), "shopping before disconnect");
		phase.Resolve(false, null, false, false, now.AddSeconds(1));
		phase.Resolve(false, null, false, false, now.AddSeconds(45));
		Check(!phase.Resolve(true, reconnect, true, false, now.AddSeconds(46), reconnected: true),
			nameof(LongReconnectEntersPhaseRecovery), "confirmed reconnect after 30s must still preserve last phase during replay");
		Check(phase.IsRecovering && !phase.CanHighlight, nameof(LongReconnectEntersPhaseRecovery), "recovery must stay active until shopping turn is confirmed");
		Check(!phase.Resolve(true, reconnect, false, true, now.AddSeconds(50)), nameof(LongReconnectEntersPhaseRecovery), "restored shopping completes recovery");
		Check(!phase.IsRecovering && phase.CanHighlight, nameof(LongReconnectEntersPhaseRecovery), "confirmed shopping restores highlights");
	}

	private static void NullAndInvalidGlowColorNormalizeToDefault()
	{
		var settings = new PluginSettings { GlowColor = null! };
		settings.Normalize();
		Check(settings.GlowColor == "#FF58D8FF", nameof(NullAndInvalidGlowColorNormalizeToDefault), "null GlowColor must normalize to default");
		settings.GlowColor = "   ";
		settings.Normalize();
		Check(settings.GlowColor == "#FF58D8FF", nameof(NullAndInvalidGlowColorNormalizeToDefault), "whitespace GlowColor must normalize to default");
		settings.GlowColor = "not-a-color";
		settings.Normalize();
		Check(settings.GlowColor == "#FF58D8FF", nameof(NullAndInvalidGlowColorNormalizeToDefault), "invalid GlowColor must normalize to default");
		settings.GlowColor = "#80112233";
		settings.Normalize();
		Check(settings.GlowColor == "#80112233", nameof(NullAndInvalidGlowColorNormalizeToDefault), "valid GlowColor must be preserved");
	}

	private static void NonBetaSuffixDigitsDoNotAffectVersionOrder()
	{
		Check(UpdateChecker.Compare("2.0-web2", "2.0") == 0,
			nameof(NonBetaSuffixDigitsDoNotAffectVersionOrder), "non-beta suffix containing b+digits must not affect version order");
		Check(UpdateChecker.Compare("2.0-beta.2", "2.0-beta.1") > 0,
			nameof(NonBetaSuffixDigitsDoNotAffectVersionOrder), "beta numbers should still order beta versions");
		Check(UpdateChecker.Compare("2.0-beta.2", "2.0") < 0,
			nameof(NonBetaSuffixDigitsDoNotAffectVersionOrder), "beta versions should still compare below stable");
	}

	private static void SelectionPruneRemovesHiddenAndUnavailableTypes()
	{
		var sut = new SelectionLogic();
		sut.Toggle("BEAST", SelectionState.Include);
		sut.Toggle("DEMON", SelectionState.Exclude);
		sut.Toggle(SelectionLogic.NeutralKey, SelectionState.Include);
		Check(sut.Remove(SelectionLogic.NeutralKey), nameof(SelectionPruneRemovesHiddenAndUnavailableTypes), "removing Neutral should report change");
		Check(sut.Get(SelectionLogic.NeutralKey) == SelectionState.None, nameof(SelectionPruneRemovesHiddenAndUnavailableTypes), "Neutral should be cleared");
		Check(sut.RetainOnly(new[] { "BEAST", "MURLOC" }), nameof(SelectionPruneRemovesHiddenAndUnavailableTypes), "pruning unavailable race should report change");
		Check(sut.Get("DEMON") == SelectionState.None && sut.Get("BEAST") == SelectionState.Include,
			nameof(SelectionPruneRemovesHiddenAndUnavailableTypes), "only available races should remain");
	}

	private static void OverlayButtonRequiresMatchingPressAndRelease()
	{
		var button = new OverlayActionButton("Be", "Beast");
		var clicks = 0;
		button.Click += (_, __) => clicks++;
		var mouse = InputManager.Current.PrimaryMouseDevice;

		button.RaiseEvent(new MouseButtonEventArgs(mouse, 0, MouseButton.Left) { RoutedEvent = UIElement.MouseUpEvent });
		Check(clicks == 0, nameof(OverlayButtonRequiresMatchingPressAndRelease), "release without press must not click");

		button.RaiseEvent(new MouseButtonEventArgs(mouse, 0, MouseButton.Left) { RoutedEvent = UIElement.MouseDownEvent });
		button.RaiseEvent(new MouseEventArgs(mouse, 0) { RoutedEvent = UIElement.MouseLeaveEvent });
		button.RaiseEvent(new MouseButtonEventArgs(mouse, 0, MouseButton.Left) { RoutedEvent = UIElement.MouseUpEvent });
		Check(clicks == 0, nameof(OverlayButtonRequiresMatchingPressAndRelease), "leaving before release must cancel click");

		button.RaiseEvent(new MouseButtonEventArgs(mouse, 0, MouseButton.Left) { RoutedEvent = UIElement.MouseDownEvent });
		button.RaiseEvent(new MouseButtonEventArgs(mouse, 0, MouseButton.Right) { RoutedEvent = UIElement.MouseUpEvent });
		Check(clicks == 0, nameof(OverlayButtonRequiresMatchingPressAndRelease), "mismatched mouse button must not click");

		button.RaiseEvent(new MouseButtonEventArgs(mouse, 0, MouseButton.Left) { RoutedEvent = UIElement.MouseDownEvent });
		button.RaiseEvent(new MouseButtonEventArgs(mouse, 0, MouseButton.Left) { RoutedEvent = UIElement.MouseUpEvent });
		Check(clicks == 1, nameof(OverlayButtonRequiresMatchingPressAndRelease), "matching press and release must click");
	}

	private static void SettingsPreviewKeepsOpaqueCardUnderZeroDim()
	{
		var settings = new PluginSettings { HighlightStyle = HighlightStyle.Combo, DimStrength = 0 };
		var saved = 0;
		var window = new SettingsWindow(settings, () => { }, () => { }, () => saved++);
		var previewOther = (Border)typeof(SettingsWindow).GetField("_previewOther", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
		var previewOtherDim = (Border)typeof(SettingsWindow).GetField("_previewOtherDim", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
		var cardColor = ((SolidColorBrush)previewOther.Background).Color;
		var dimColor = ((SolidColorBrush)previewOtherDim.Background).Color;
		Check(cardColor.A == 255, nameof(SettingsPreviewKeepsOpaqueCardUnderZeroDim), "base card preview must remain opaque at 0% dim");
		Check(dimColor.A == 0, nameof(SettingsPreviewKeepsOpaqueCardUnderZeroDim), "dim overlay must be transparent at 0% dim");

		var lineWindow = new SettingsWindow(new PluginSettings { HighlightStyle = HighlightStyle.BottomLine }, () => { }, () => { }, () => { });
		var line = (Border)typeof(SettingsWindow).GetField("_previewLine", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(lineWindow)!;
		var card = (Border)((Canvas)line.Parent).Children[0];
		Check(line.Opacity > 0 && Canvas.GetTop(line) > card.Height && Math.Abs(Canvas.GetLeft(line) * 2 + line.Width - card.Width) < 0.001,
			"Bottom line", "the marker must be centered below the card without overlapping it");
		lineWindow.Close();

		var dimOnlyWindow = new SettingsWindow(new PluginSettings { HighlightStyle = HighlightStyle.DimOthers }, () => { }, () => { }, () => { });
		var previewMatch = (Border)typeof(SettingsWindow).GetField("_previewMatch", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(dimOnlyWindow)!;
		Check(((SolidColorBrush)previewMatch.BorderBrush).Color.A == 255,
			nameof(SettingsPreviewKeepsOpaqueCardUnderZeroDim), "match preview card should retain its neutral border in DimOthers mode");
		dimOnlyWindow.Close();

		var colorText = (TextBox)typeof(SettingsWindow).GetField("_colorText", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
		colorText.Text = "#FFFF0000";
		window.Close();
		Check(settings.GlowColor == "#FFFF0000", nameof(SettingsPreviewKeepsOpaqueCardUnderZeroDim), "closing window must apply typed color");
		Check(saved == 1, nameof(SettingsPreviewKeepsOpaqueCardUnderZeroDim), "closing window must flush save");
	}

	private static void HighlightTransitionRespectsOptIn()
	{
		var visual = new Border { Opacity = 0 };
		var settings = new PluginSettings();
		var completed = 0;
		Check(settings.SmoothHighlight, nameof(HighlightTransitionRespectsOptIn), "smooth highlight should be enabled by default");
		HighlightTransition.SetOpacity(visual, 0, settings, () => completed++);
		Check(!visual.HasAnimatedProperties && completed == 1,
			nameof(HighlightTransitionRespectsOptIn), "no-op transition invokes completion immediately");
		HighlightTransition.SetOpacity(visual, 1, settings, () => completed++);
		Check(visual.HasAnimatedProperties && (double)visual.GetAnimationBaseValue(UIElement.OpacityProperty) == 1 && completed == 1,
			nameof(HighlightTransitionRespectsOptIn), "default animates towards the configured opacity");
		settings.SmoothHighlight = false;
		HighlightTransition.SetOpacity(visual, 0, settings, () => completed++);
		Check(visual.Opacity == 0 && !visual.HasAnimatedProperties && completed == 2,
			nameof(HighlightTransitionRespectsOptIn), "disabling clears an active fade and invokes completion immediately");

		settings.HighlightTransitionMs = 10;
		settings.Normalize();
		Check(settings.HighlightTransitionMs == 50, nameof(HighlightTransitionRespectsOptIn), "transition duration clamps minimum to 50ms");
		settings.HighlightTransitionMs = 900;
		settings.Normalize();
		Check(settings.HighlightTransitionMs == 500, nameof(HighlightTransitionRespectsOptIn), "transition duration clamps maximum to 500ms");
		settings.HighlightTransitionMs = double.NaN;
		settings.Normalize();
		Check(settings.HighlightTransitionMs == 180, nameof(HighlightTransitionRespectsOptIn), "non-finite transition duration resets to default");
	}

	private static void WithTemporaryDirectory(Action<string> test)
	{
		var directory = Path.Combine(Path.GetTempPath(), "HDT-Highlight-Minion-Type.Tests", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(directory);
		try { test(directory); }
		finally { if(Directory.Exists(directory)) Directory.Delete(directory, true); }
	}

	private static void Check(bool value, string test, string? caseName = null)
	{
		if(value)
			return;
		_failures++;
		Console.Error.WriteLine("FAILED: " + test + (caseName == null ? "" : " — " + caseName));
	}
}
