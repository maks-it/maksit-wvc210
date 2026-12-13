# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.3.6] - 2026-12-13

### Changed

- Bump shared MaksIT library dependencies.


## [1.3.5] - 2026-12-09

### Changed

- Single version carrier layout; strip secondary Version stamps and keep Chart/.env placeholders.


## [1.3.4] - 2026-12-09

### Changed

- Single version carrier layout; strip secondary Version stamps and keep Chart/.env placeholders.


## [1.3.3] - 2026-12-08

### Changed

- Sync RepoUtils 2.0 catalog schema (secretProviders, registry catalogs, BGP subnet+hostOctet).


## [1.3.2] - 2026-12-05

### Changed

- Fix AppInfoTests version assertion to follow assembly InformationalVersion.


## [1.3.1] - 2026-12-05

### Changed

- Bump shared desktop deps; patch release.


## [1.3.0] - 2026-09-30

### Added

- Unhandled exceptions open a copyable dialog (version, OS, exception, and stack) and write the same text under `%AppData%/MaksIT/WVC210/logs`. UI-thread, process, and unobserved task failures are covered. A crash before the main window still shows the dialog.

### Changed

- About lists role mailboxes instead of a personal address: info@maks-it.com, privacy@maks-it.com, security@maks-it.com, and support@maks-it.com.
- Synced RepoUtils Platform plugins `CollectCoverage`, `ContainerEngineProbe`, and `DiscoverPackageArtifacts`. Unused Npm plugins are no longer vendored. The Windows setup bundle uses `WixToolset.Util` so the desktop-shortcut search runs as the user.

### Fixed

- Windows setup keeps a desktop shortcut that is already there when the checkbox is left off, and removes a second `.lnk` (including the `(2)` copy) before creating the icon. The shortcut component id is stable for the product, so a major upgrade does not leave two icons. Burn searches HKCU as the user and passes that result in, because a per-machine execute sequence runs as SYSTEM.

## [1.2.1] - 2026-09-01

### Fixed

- Flatpak AppStream version is the same shared release version as zip and MSI (`DotNetReleaseVersion` from the UI csproj / `Directory.Build.props`), so `flatpak info` matches the bundle file name.
- Linux Flatpak GNOME app icon uses X11/XWayland (`UsePlatformDetect` only). Avalonia 12.1.2 native Wayland still hangs on GNOME `xdg_toplevel.configure(0, 0)` (empty glass thumbnail). `--socket=x11` remains required; `--socket=wayland` is unused until that is fixed. Desktop and icons are copied with `share/.` so they land in `/app/share` (not nested `/app/share/share`, which Flatpak does not export).
- AppStream metadata for Flathub lives in `data/` (`com.maks_it.wvc210.metainfo.xml`, desktop file). The from-source Flatpak manifest is `flatpak/com.maks_it.wvc210.yml`. GitHub `.flatpak` sideload stays a separate pack.
- Flatpak application id is lowercase `com.maks_it.wvc210` (GNOME icon lookup). Uninstall the old `com.maks_it.Wvc210` id before installing a new bundle. ASF/RTSP use a product custom plugin `StageLinuxLibVlc` (not FlatpakPack): it copies Debian `libvlc.so.5`, unversioned `libvlc.so`, plugins, `libidn.so.12`, and Debian `libavcodec`/`libavutil` (Freedesktop 24.08 `libavcodec.so.61` is missing `avcodec_get_supported_config`, so MPEG-4 never decoded). Host VLC on the Linux laptop is not visible to Flatpak. Linux MPEG uses `--no-xlib` and media `:vout=vmem`. Debian VLC has no live555, so Linux RTSP plays the camera's ASF URL (same MPEG-4). `--reset-plugins-cache` is not passed - `/app` is read-only and made `libvlc_new` fail.
- **Go**, **Patrol**, and **User home** use camera `preset=move` again. 1.2.0 sent stored X,Y as `position=` click offsets, so patrol did not reach the saved poses.
- AppData still keeps occupancy and last X,Y. On connect, NVRAM is written only when those slots are empty (camera reboot); an intact camera is left alone. **Save** still uses `preset=set`; **Delete** clears that slot and updates the patrol sequence in the same write.

## [1.2.0] - 2026-09-01

### Added

- Live presets and user home are stored in `%AppData%/MaksIT/WVC210/settings.json` (WiX install folder name, not the shipped `appsettings.json`). **Go**, **Patrol**, and **User home** use those X,Y coordinates via `position=`, so they still work after a camera reboot wipes NVRAM. Camera slots are still written on Save as a best-effort cache.

### Changed

- App icon is a faceted PTZ camera in MAKS.IT origami blues (`#006199` primary, `#33A5CF` highlight), not the brand M. Wordmark/black text is not used.
- Windows setup is per-machine: install path `C:\Program Files\MaksIT\WVC210`.
- Synced RepoUtils utils: ContainerRegistry JSON catalog (PascalCase Harbor / InCluster keys).

## [1.1.0] - 2026-08-27

### Added

- Live **Patrol** toggles a loop through occupied presets at the camera `PatrolInterval` (5-60 s, default 8 s). Pad, Go, Home, or Auto-pan stops it.
- Each preset row has **Delete**, enabled when the slot is occupied: `preset=all` name, PTZ `PresetNPosition` coordinates (not blank / `0,0` / `-1,-1`), or a successful **Save** if the camera omits the name.

### Changed

- GitHub release assets are siblings: portable `maksit-wvc210-{version}.zip` (win-x64 only), Windows setup `maksit-wvc210-{version}.exe`, and `maksit-wvc210-{version}.flatpak`. The installer and Flatpak are not packed inside the zip. On Windows the Flatpak bundle is built via WSL Debian.
- About is only in the side nav. Copyright uses the current year (no range).
- Live **Audio** follows camera Operation (simplex listen / talk, half duplex, full duplex) as status text; Operation is set in Setup. Speak and speaker test share one talk CGI for the Live session.

### Fixed

- Live preset **Refresh** no longer throws `MethodAccessException` (compiled binding vs private command method).
- Refresh no longer overlaps the Presets heading on hover.
- Preset **Delete** clears only that slot (load PTZ group, empty `PresetNName` / `PresetNPosition`, write the group back). `preset=del` and a partial `set_group` were wiping every preset.

## [1.0.0] - 2026-08-27

Initial release: desktop operator UI for a single **Cisco WVC210** on the LAN (HTTP CGI), without the vendor ActiveX console.

### Added

- **Avalonia UI (`MaksIT.Wvc210.UI`):** Windows and Linux host with Live / Setup / Status, connection bar, **About** (MaksIT, Maksym Sadovnychyy, version), and AppData settings (`MaksIT.Wvc210`; legacy `Wvc210Control` still loaded).
- **Live view:** stream dropdown - **ASF MPEG-4 + audio in-process** (bundled libVLC, no VLC install; frames drawn on the Avalonia image so click-to-center works without a native overlay), RTSP-TCP, MJPEG (no audio), snapshots. PTZ pad / WASD. **Day/night:** Auto watches live brightness (hysteresis + 2.5s dwell) and switches **black & white** (`VIDEO` `color=5`) when the scene stays dark; Day/Night force color or B/W. WVC210 has no IR lamp or light-sensor CGI. Live **Audio** shows the camera operation (simplex listen / talk, half duplex, full duplex) and its capabilities; Operation is set in Setup. The vendor OCX JPEG mux is not offered.
- **Setup:** camera CGI catalog (device, network, wireless, video, users, audio) without Internet Explorer.
- **Talkback:** G.711 from a local microphone (Windows NAudio / Linux capture) when Speaker out is on and Operation allows talk. **Speaker test** and **Speak** share one talk CGI POST for the Live session (quiet keepalive when idle). Simplex listen disables speak. Simplex talk mutes live listen. Half duplex mutes listen while Speak or speaker CGI is held. Full duplex keeps ASF/RTSP audio up. Later tests only switch beeps on the same socket. Leaving Live closes it.
- **Status:** firmware dump and device summary.
- **Client / Shared:** CGI, streams, G.711 talkback, G.726 listen decode, WaveOut PCM playback on Windows, models, and `appsettings.json` seed defaults.
- **Tests:** unit coverage for PTZ click map, G.711, G.726, audio operation CGI, and Sercomm base64 (no live camera). **xunit.v3** + Microsoft Testing Platform; RepoUtils test engine rewrites README coverage badges.
- Community RepoUtils (`utils/`), Apache 2.0 hygiene, and target **net10.0**.







