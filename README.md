# HDT Highlight Minion Type

[**Русская версия**](README.ru.md)

> [!IMPORTANT]
> **Hearthstone Deck Tracker (HDT) ended official plugin support on November 30, 2026.**
>
> Because HDT 1.61+ no longer loads plugins on its own, this plugin now works together with **[HDT-Plugin-Loader](https://github.com/numbereleven-a/HDT-Plugin-Loader)** (portable launcher for Windows x64, no admin rights required).
>
> [Download HDT-Plugin-Loader](https://github.com/numbereleven-a/HDT-Plugin-Loader/releases/latest) · [Read HearthSim's official announcement](https://help.hearthsim.net/en/articles/18470784-what-s-changing-about-plugins-in-hdt)

HDT Highlight Minion Type is a plugin for [Hearthstone Deck Tracker](https://github.com/HearthSim/Hearthstone-Deck-Tracker) that highlights Battlegrounds minions of selected types in Bob's Tavern during the shopping phase.

The plugin helps you quickly find matching minions without highlighting your hand or warband. It is intended for the Windows version of HDT.

## Screenshots

### In game

![Minion type controls](docs/screenshots/overlay-controls.png)

![Combo highlighting in Bob's Tavern](docs/screenshots/highlight-combo.png)

![Glow highlighting in Bob's Tavern](docs/screenshots/highlight-glow.png)

### Settings

![Plugin settings and highlight preview](docs/screenshots/options.png)

## Features

* Shows the minion types available in the current Battlegrounds lobby
* Highlights only cards shown in Bob's Tavern, never your hand or warband
* Includes types with left-click and excludes them with right-click
* Supports multiple simultaneous selections
* Handles dual-type, All-type and typeless minions
* Provides Glow/Border, Dim others, Combo and Bottom line styles
* Includes separate opacity controls for the border, highlight and dimming
* Provides smooth highlight transitions with configurable duration (enabled by default)
* Shows a live preview of the selected highlight style
* Supports overlay opacity, scale, positioning and position locking
* Can remain visible or hide during combat while card highlighting stays disabled
* Ignores Tavern spells by default so they remain visually unchanged
* Can optionally hide highlighting while a Tavern card is hovered
* Preserves type selections and highlighting across in-game reconnects
* Saves settings between HDT sessions
* Includes a manual update check in the settings window
* Works locally without telemetry, analytics or gameplay data uploads

## How to use

Left-click a type button to include that minion type. Right-click it to exclude the type. Exclusions have priority when a minion has more than one type.

Select several type buttons to highlight any matching minion. Use the `↺` button on the overlay to clear every selection.

The overlay reads only Bob's Tavern during the shopping phase. It does not highlight cards on your warband or in your hand, and highlighting is always disabled during combat.

## Limitations

HDT Highlight Minion Type supports **Battlegrounds only**.

The available minion types and card positions depend on data exposed by the installed HDT version. If HDT cannot provide matching shop geometry, the plugin skips highlighting instead of drawing over an uncertain card.

## Configuration

Open:

`PLUGINS -> Highlight Minion Type -> Options` (or `PLUGINS -> Manage Plugins... -> Highlight Minion Type -> Options`)

Available settings include:

* Overlay opacity and scale
* Overlay position reset and position locking
* Overlay visibility during combat
* Highlight style and glow color
* Border opacity
* Highlight opacity
* Dim strength
* Smooth highlight transitions and transition duration
* All-type minion behavior
* Neutral button visibility
* Tavern spell effects
* Highlight visibility while hovering Tavern cards

Use the `↻` button beside the installed version to check for a newer GitHub release. The check only runs when the button is pressed and does not download or install files automatically.

## Installation (HDT 1.61+)

Because official plugin support was removed from Hearthstone Deck Tracker on November 30, 2026, install and run this plugin together with **[HDT-Plugin-Loader](https://github.com/numbereleven-a/HDT-Plugin-Loader)**:

1. Download the latest release from:
   https://github.com/numbereleven-a/HDT-Highlight-Minion-Type/releases/latest
2. If you are updating from version 1.1 or earlier, remove the old `HDTHighlightMinionType.dll`. Extract `HighlightMinionType.dll` into `%appdata%\HearthstoneDeckTracker\Plugins` (create the `Plugins` folder if it does not exist).
3. Download and extract **[HDT-Plugin-Loader](https://github.com/numbereleven-a/HDT-Plugin-Loader/releases/latest)** into any convenient folder.
4. Launch HDT via `HDT-Plugin-Loader.exe` and configure the plugin from the **`PLUGINS`** menu in HDT's top bar.

If the plugin does not appear, right-click `HighlightMinionType.dll`, open `Properties`, and click `Unblock`.

## License

HDT Highlight Minion Type is available under the [MIT License](LICENSE).

## Download

[![GitHub Latest](https://img.shields.io/github/v/release/numbereleven-a/HDT-Highlight-Minion-Type)](https://github.com/numbereleven-a/HDT-Highlight-Minion-Type/releases/latest)
[![GitHub Downloads](https://img.shields.io/github/downloads/numbereleven-a/HDT-Highlight-Minion-Type/total)](https://github.com/numbereleven-a/HDT-Highlight-Minion-Type/releases)

## ☕ Support development

If you find this project useful, you can support its continued development.

- **Boosty** — [boosty.to/numbereleven](https://boosty.to/numbereleven)
- **Telegram Wallet** — USDT on the TON network

![TON wallet QR code](.github/assets/TON.png)

~~~
UQCPR4mSZ_FgQ54Ng-0pHg8ZuBA3OtPQFccw9CKCyFGWBPFU
~~~

Thank you for your support!
