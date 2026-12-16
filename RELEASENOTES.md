# Release Notes
## Updating old client
From release 4.1.0 the app updates itself: an open clock loads a new release within seconds after the server is updated.

With an older version, or if the update does not come through, you may get the message **Invalid Client** and need to update it.
The reason is that the version that has been cached by your browser is not longer valid.
To fix it, do one of the following:
- If you run it in a browser you need to do a *hard reload*, 
often holding SHIFT down while refreshing the site.
- If you have installed a previous version on your desktop or homescreen, 
you need to uninstall it and then do a *hard reload* in your web browser to clear the apps old cached data in your browser.
- If you have added the app to the homescreen on iPad or iPhone, 
you must delete website data in order to upgrade. 
You can do this is available under *Safari's Advanced settings*. 

## Keep settings over time
For integrity reasons, some browsers clears its local storage when the browser is closed.
If you want to keep your clock settings, you need to change your browsers integrity settings.

In your brower settings, create an exception for clearing data on exit for the web site *https:[]()//fastclock.azurewebsites.net*.
This will keep your clock settings including your username and selected clock name.

## Supported platforms
Fastclock is built on .NET 11 and supports the platforms that Microsoft supports for .NET 11.
The servers for Linux are for now built on .NET 10, see release 4.1.2.

**Clock app** (phones, tablets and computers):
- A current web browser: Chrome, Edge, Firefox or Safari, on Android, iOS, iPadOS, Windows, macOS or Linux.

**Fastclock server for local meetings:**

| Computer | Operating system | Zip |
|---|---|---|
| Windows PC | Windows 11, or Windows 10 versions that Microsoft still supports | `fastclock-win-x64.zip` |
| Windows on ARM | Windows 11 | `fastclock-win-arm64.zip` |
| Raspberry Pi 3, 4 or 5 | Raspberry Pi OS 64-bit, Debian 13 or Ubuntu 22.04 or newer | `fastclock-linux-arm64.zip` |
| Raspberry Pi 2 or newer | Raspberry Pi OS 32-bit, Debian 13 or Ubuntu 22.04 or newer | `fastclock-linux-arm.zip` |
| Mac with Intel processor | macOS 15 or newer | `fastclock-osx-x64.zip` |

Raspberry Pi Zero, Pi 1 and other ARMv6 devices cannot run .NET.
Run `getconf LONG_BIT` on a Raspberry Pi to see if the operating system is 64 or 32 bits:
the kernel can be 64 bits also when the operating system is 32 bits.

## Releases
### Release 4.1.2
Release date: 2026-12-16

Fixes:
- **The server on Raspberry Pi** did not start up properly from release 3.9.0, while 3.8.1 worked. The servers for Linux are built on .NET 10 again, as 3.8.1 was. All other servers and the app in the cloud stay on .NET 11.

Download and upgrade:
- **Fastclock in the cloud** at <https://fastclock.azurewebsites.net> needs no download. It already runs 4.1.2, and open clocks update themselves.
- **Fastclock server for local meetings**: download the zip for your computer from the assets below, see *Supported platforms* above.
  To upgrade, stop the server, keep a copy of your *appsettings.json*, unzip the new version and copy your *appsettings.json* back. 4.1.2 has no new settings since 4.0.0.
- **NuGet package** `Tellurian.Trains.MeetingApp.Contracts` 4.1.2 is on nuget.org, unchanged except for the version.

### Release 4.1.1
Release date: 2026-12-06

Fixes:
- **Clearer texts for session numbers** in all languages. The setting is now called *Show days as*, and the drop-down *Starting session*. French uses *séance*, Finnish *ajo* and Czech *sezení*, as in their other texts.
- **The page for an old app version is translated** into all languages, and tells that the app updates itself.

API and Open API:
- **The NuGet package's read-me** describes `ClockEventsFollower` and how session numbers and weekdays are sent.

Maintenance:
- More tests: session numbers and weekdays through the HTTP API, `ClockEventsFollower` against a running server, and the clock's day text.

Download and upgrade:
- **Fastclock in the cloud** at <https://fastclock.azurewebsites.net> needs no download. It already runs 4.1.1.
  A clock that is open on 4.1.0 updates itself to 4.1.1 within seconds. A clock on 4.0.2 or older needs one manual update: do a *hard reload* in the browser, often SHIFT + reload, or close and open the installed app.
- **Fastclock server for local meetings**, for when there is no Internet in the hall. Download the zip for the computer that runs the server, from the assets below:

  | Computer | Zip |
  |---|---|
  | Windows PC | `fastclock-win-x64.zip` |
  | Windows on ARM | `fastclock-win-arm64.zip` |
  | Raspberry Pi with 64-bit OS | `fastclock-linux-arm64.zip` |
  | Raspberry Pi with 32-bit OS | `fastclock-linux-arm.zip` |
  | Mac with Intel processor | `fastclock-osx-x64.zip` |

  The server is self-contained, so .NET does not need to be installed.
- **To install the local server:**
  1. Unzip it into a folder of its own.
  2. In *appsettings.json*, uncomment the `Urls` and `DisableHttps` settings. Port 5000 can be changed there.
  3. Start `Tellurian.Trains.MeetingApp.Server.exe` on Windows, or `./Tellurian.Trains.MeetingApp.Server` on Raspberry Pi and Mac.
  4. On phones and tablets in the same network, open `http://<the server's IP address>:5000`. Devices can also find the server by itself (mDNS, service type `_fastclock._tcp`).
- **To upgrade a local server**, do it between sessions, because clocks live in the server's memory and a restart begins them again from the settings in *appsettings.json*:
  1. Stop the server and keep a copy of your *appsettings.json*.
  2. Unzip the new version over the old folder, or into a new folder.
  3. Copy your *appsettings.json* back: 4.1.1 has no new settings since 4.0.0. When upgrading from 3.x, start from the new file and copy your changes into it, because 4.0.0 added `ServiceDiscovery`.
  4. Start the server again. Open clocks on 4.1.0 update themselves; older ones need one hard reload.
- **Clock Integration Service** 4.0 or newer works with this release.
- **NuGet package** `Tellurian.Trains.MeetingApp.Contracts` 4.1.1 is on nuget.org. The OpenAPI document `fastclock-openapi.json` is among the assets below.

### Release 4.1.0
Release date: 2026-12-06

Features:
- **The app updates itself.** When a new release is deployed, an open clock notices the new server version and loads the new release within seconds. A hard reload or clearing browser data is no longer needed.
  This works from 4.1.0 onwards: a client still running 4.0.2 or older gets 4.1.0 the usual way, at its next visit or reload.
- **Session numbers instead of weekdays.** A new clock setting, *Days as*, chooses between weekdays and session numbers. With session numbers, the day drop-down offers Session 1 to 14, and the clock shows *Session 3* where it otherwise shows the weekday. The session number goes up by one at midnight, like a weekday.

API and Open API:
- **Clock settings** have two new fields: `dayMode` ("0" weekdays, "1" session numbers) and `startSession` ("1" to "14"). Clients that do not send them get weekdays, as before.
- **A game time has either a session number or a weekday, never both.** `session` is now only set when the clock counts session numbers, and `weekday` is then empty (`NoDay`). With weekdays, `session` is 0. Before, `session` also counted the days from the start weekday.
- **`ClockEventsFollower`** in the NuGet package follows a clock's event stream and connects again whenever the connection is lost, waiting longer after each failure. The built-in client uses it.

Maintenance:
- The clock's event stream and the rest of the API always go to the network and are never handled by the offline cache.

Download and upgrade:
- **Fastclock in the cloud** at <https://fastclock.azurewebsites.net> needs no download. It already runs 4.1.0.
  A clock that is open on 4.0.2 or older still needs one manual update to get 4.1.0: do a *hard reload* in the browser, often SHIFT + reload, or close and open the installed app. From 4.1.0 on, the app updates itself after each new release.
- **Fastclock server for local meetings**, for when there is no Internet in the hall. Download the zip for the computer that runs the server, from the assets below:

  | Computer | Zip |
  |---|---|
  | Windows PC | `fastclock-win-x64.zip` |
  | Windows on ARM | `fastclock-win-arm64.zip` |
  | Raspberry Pi with 64-bit OS | `fastclock-linux-arm64.zip` |
  | Raspberry Pi with 32-bit OS | `fastclock-linux-arm.zip` |
  | Mac with Intel processor | `fastclock-osx-x64.zip` |

  The server is self-contained, so .NET does not need to be installed.
- **To install the local server:**
  1. Unzip it into a folder of its own.
  2. In *appsettings.json*, uncomment the `Urls` and `DisableHttps` settings. Port 5000 can be changed there.
  3. Start `Tellurian.Trains.MeetingApp.Server.exe` on Windows, or `./Tellurian.Trains.MeetingApp.Server` on Raspberry Pi and Mac.
  4. On phones and tablets in the same network, open `http://<the server's IP address>:5000`. Devices can also find the server by itself (mDNS, service type `_fastclock._tcp`).
- **To upgrade a local server**, do it between sessions, because clocks live in the server's memory and a restart begins them again from the settings in *appsettings.json*:
  1. Stop the server and keep a copy of your *appsettings.json*.
  2. Unzip the new version over the old folder, or into a new folder.
  3. Copy your *appsettings.json* back: 4.1.0 has no new settings since 4.0.0. When upgrading from 3.x, start from the new file and copy your changes into it, because 4.0.0 added `ServiceDiscovery`.
  4. Start the server again. Open clocks update themselves when they are on 4.1.0, otherwise they need one hard reload.
- **Clock Integration Service** 4.0 or newer works with this release.
- **NuGet package** `Tellurian.Trains.MeetingApp.Contracts` 4.1.0 is on nuget.org. The OpenAPI document `fastclock-openapi.json` is among the assets below.

### Release 4.0.2
Release date: 2026-12-06

Fixes:
- **Generated passwords** for new clocks can contain every letter; J and W were missing.

Maintenance:
- Code and tests brought up to date with current .NET practice, and deployments now verify the exact version that was released.

### Release 4.0.1
Release date: 2026-12-06

Fixes:
- **Creating a clock** no longer reports that the clock name is already taken when the clock was in fact created.
- **Clock state** is always read and changed as a whole, so a clock is never seen half-way through being started, stopped or changed.

API and Open API:
- **Creating a clock** with `POST /api/clocks/create` returns *201 Created* with the clock settings, as documented, instead of *409 Conflict*.

### Release 4.0.0
Release date: 2026-12-05

Features:
- **Instant updates**: the clock no longer asks the server for the time every two seconds. The server sends each change as it happens (Server Sent Events), so all clocks change minute at the same moment, and starting, stopping and messages show at once.
- **Precise fast minutes**: the server measures real time continuously, so every fast minute has the same length (for example 10.9 seconds at speed 5.5), instead of alternating between 10 and 11 seconds.
- **Second hand** works like a station clock: it sweeps the 60 seconds and waits half a second at 12 for the next minute.
- **Reconnects automatically** when the connection is lost, and at once when a phone app returns from the background.
- **Local servers can be found automatically** on the network by devices that support mDNS (service type `_fastclock._tcp`). This is on by default for local servers and can be turned off in *appsettings.json* (`ServiceDiscovery`). It is never on in the Azure web app.

Fixes:
- **Client version** sent by clients of earlier Contract packages is now recorded, and a request without client version no longer clears a known version.
- **Break** is cleared when the clock is started again after a break.
- **Server version** is reported as the release version.
- **Generated passwords** for new clocks use a secure random source, and can contain every character of the set.
- **Analogue clock** adapts its size when the window is resized or the phone is turned.

API and Open API:
- **Breaking:** the NuGet package *Tellurian.Trains.MeetingApp.Contracts* targets .NET 11 only; .NET Standard 2.1 and .NET 10 are no longer supported.
- **New event stream** `GET /api/clocks/{clock}/events` with the events `connected`, `configuration`, `state`, `time`, `message` and `heartbeat`. The Open API document describes the stream and has a JSON schema for each event.
- **New in the NuGet package:** `SecondHand` gives the timing of a station clock second hand. `IClockEventsClient` (registered with `AddClockEventsClient()`) reads the event stream, the event records describe the data, and `ClockStatusBuilder` builds a `ClockStatus` from the events for clients moving from polling.
- **JSON serialization** in the NuGet package is source generated, so it works with trimming and native AOT.
- **Breaking:** the services in the NuGet package are used through interfaces and registered with extension methods: `IClocksService` (`AddClocksService()`, also registering `IClockService` and `IClockAdministratorService`) and `IContentService` (`AddContentService()`). All their methods take an optional `CancellationToken`. `ErrorMessage.Messages` is an `IReadOnlyList<string>`, and the `HttpResponseMessage` extensions are in `HttpResponseMessageExtensions`.
- **Polling** with `GET /api/clocks/{clock}/Time` works as before for existing clients, and also accepts the client version as `clientVersion`, the documented name.

### Release 3.9.0
Release date: 2026-11-25

Features:
- **Passing midnight** is now supported. In fast time, the weekday advances at midnight, and Sunday is followed by Monday.
- **QR code** on the clock is only shown before the session starts. Use the QR code page to share the clock after start.
- **Upgrade to .NET 11**.

Fixes:
- **Breaks** now stop the clock at the break time. Before, a break never stopped the clock when a weekday was set, and stopped it immediately when no weekday was set.
- **Pause time** after midnight no longer pauses the clock immediately. A pause time up to 12 hours ago still pauses the clock immediately.
- **Pause over midnight** has the correct duration, and the forecasted real end time includes pauses also when the session ends after midnight.
- **Setting the time** to a time after midnight continues the session on the next day.
- **Reset button** in clock administration is only shown after the clock has been started.
- **Language selection** no longer fails if the browser cannot store or read the selected language.

API and Open API:
- **Open API** document now follows *Open API 3.1* and includes descriptions of all data types in the API contract.
- **Open API document** is attached to each GitHub release as *fastclock-openapi.json*, for generating clients in other languages.
- **API contract package** *Tellurian.Trains.MeetingApp.Contracts* version 3.9.0 supports .NET Standard 2.1, .NET 10 and .NET 11, and includes XML documentation and debug symbols.

Downloads:
- **Server apps** for running the clock locally are available for each release on GitHub for Windows (x64, Arm64), Linux (Arm, Arm64) and macOS (x64).
### Release 3.8.1
Release date: 2026-10-28
- **Component update** to latest versions.
### Release 3.8.0
Release date: 2025-11-21
- **Open API** updated to latest version 3.1.
- **Component update** to latest versions.
- **Upgrade to .NET 10**.
- ### Release 3.7.6
Release date: 2025-10-19
- **CORS** added to make calls to API from any source. Thanks to Detlef Born for the suggestion.
- **Seconds hand** speed improved.
- **Colours** of clock status moved to the circulare edge of the clock.
- **Component update** to latest versions.
### Release 3.7.5
Release date 2025-09-24
- **Finnish** translation improvements in progress.
### Release 3.7.4
Release date 2025-09-10
- **Component update** to latest versions.
### Release 3.7.3
Release date 2025-06-24
- **SIMD** disabled for better browser compatibility.
### Release 3.7.2
Release date 2025-03-31
- **Delay message** now also says *keep driving until you catch up*.
- **Analogue seconds hand** now adapts to device performance.
- **Analouge seconds hand** now stops at 59 seconds wating for next minute.
- **Seconds hand** can only be selected in settings when analouge time is selected.
- **Digital time color** somewhat improved frt better contrast.
### Release 3.7.1
Release date 2025-03-18
- **Seconds hand** can now be used, configurable in settings.
- **Checkboxes** in dark mode now visible.
- **Bug fix** of application error when http requests failed when application is offline.
### Release 3.7.0
Release date 2024-12-06
- **Upgrade** to run on .NET 9.
### Release 3.6.3
Release date 2024-09-10
- **QR-code** can now be reached through the menu, easier to share the clock.
- **Security update** to latest versions of Microsoft packages.
- **Bug fix** of translation of *coffe break*.
### Release 3.6.2
Release date 2024-09-10
- **Security update** to latest versions of Microsoft packages.
### Release 3.6.1
Release date 2024-02-21
- **Bug fix** of runtime error in JSON deserialization.
- **Fast break time** can now be set in *clock admin* form. Clock will stop when fast time is this time.
- **Appsettings** can now be used to change default clock name and other settings when running clock server locally.
- **Log messages** standardised.
- **Sound feature** removed because it relied on Powershell for playback.
### Release 3.6.0
Release date 2024-01-11
- **Upgrade to .NET 8** with latest versions of Microsoft packages.
- **QR Code** now links directly to the clock name, and stores the clock name in the user's settings.
### Release 3.5.0
Release date 2023-10-27
- **QR Code** with link to app now displays on clock-page until clock is started or until another message is displayed..
This is a breaking API change.
- **Security update** to latest versions of Microsoft packages.
### Release 3.4.1
Release date 2023-07-17
- **Security update** to latest versions of Microsoft packages.
### Release 3.4.0
Release date 2023-07-14
- **Pause reason** *Done for today* added. This is a breaking API change.
- **Pause reasons changed**: *Coffe* changed to *CoffeBreak*, *Closing* changed to *HallIsClosing*. This is a breaking API change.
- **Pause reasons** *Hall is closing* and *Done for today* now displays **Stops at ...** instead for **Pause at...**.
- **Clock URL** now shows when clock has not started and no other message should be displayed.
- **Bug fix** of *Start* button not visible after pause when showing real time.
### Release 3.3.0
Release date 2023-06-14
- **Slovak** translation added. This is a preliminary translation that need to be checked and improved.
- **App name changed** to *Fast Clock* with appropriate translations to all supported languages (issue #55).
- **User connecting** to clock server now logged (issue #50).
- **Bug fix** of menu icon displacement by having a shorter app name and less margins (issue #53).
- **Bug fix** of digital time truncated in small displays (issue #49).
- **Bug fix** of app failed to load in local installations (issue #54). HSTS and requirements for HTTPS can now be disabled.
- **Firewall workaround** introduced in release 3.2.10 is removed because it requires a *service worker* and HTTPS, that doesn't work locally.
- **WIKI** updated.
### Release 3.2.24
Release date 2023-06-06
- **Bug fix** of resetting not removing the *stopped reason* message.
### Release 3.2.23
Release date 2023-05-20
- **Loading progress** of application added.
### Release 3.2.22
Release date 2023-04-27
- **User name** can be set at start: *https:[]()//fastclock.azurewebsites.net/user/myusername*.
  The user name will be stored in local storage.
### Release 3.2.21
Release date 2023-04-16
- **Analouge Clock** has improved display with adapting size to various conditions. Thanks to Detlef Born for reporting this.
- **Component update** to latest versions.
### Release 3.2.10
Release date 2023-03-22
- **Firewall workaround** for cases when running the client app over a corporate network that detects false positives downloading the app.
- **Settings instructions** updated.
- **Component update** to latest Microsoft patches.
### Version 3.2.9
Release date 2023-02-17
- **French translation** completed missing parts.
- **Norwegian translation** completed missing *nynorsk* parts.
- **Added stop reasons** *Vehicle shortage* plus meals.
- **Time size** automatically adjust after message length.
- **Component update** to latest versions.
### Version 3.2.8
Release date 2022-12-01
- **App Language** can now be selected at the start page. It overrides your browser preference.
- **Bug fix** of showing *Unknown* as user name.
- **Bug fix** of issue #51 pause time counts also if pause starts after end game time.
- **Update** to .NET 7.0.
### Version 3.2.7
Release date 2022-09-26
- **Message display** improved display so messages are visible also when time is maximised.
- **Documentation** page added. This page contains links all other documentation and the WIKI.
### Version 3.2.6
Release date 2022-09-22
- **Bug fix** of users registering for clock.
- **Logging** improved, which is useful when running clock locally.
### Version 3.2.5
Release date 2022-09-20
- **Bug fix** of day changed after showing real time.
### Version 3.2.4
Release date 2022-07-18
- **Clock user list** fixed.
### Version 3.2.3
Release date 2022-07-17
- **Security update** with latest patches from Microsoft.
### Version 3.2.2
Release date 2022-03-27
- **Appsettings.json** removed obsolete settings. This apply for local installation.
- **Index.html** has relevant information at app startup, not just *Loading...*.
### Version 3.2.1
Release date 2022-03-12
- **Bug fix** of missing translations causing app to crash.
- **Clock name** can be specified in the URL. Example: *https:[]()//fastclock.azurewebsites.net/clock/myclockname*.
- **Display of messages** improved to make room for two lines.
### Version 3.2.0
Release date 2022-03-08
- **Update interval** now defaults to 2 seconds (previous 1 second), and will increase to max 2 minutes if repeaded errors occurs when requesting time.
This is to save compute and bandwidth resources. 
- **Second hand** removed from analogue clock. 
It is problematic to make it run in a predicable way when update interval is more than 1 second.
### Version 3.1.2
Release date 2022-01-31
- **Bug fix** of settings page **Save**-button, whih did'nt save under some circumstances.
- **New clock** button is now visible only if the user has given a *Username* under **Settings**.
- **Support for MR-Clock** clients is dropped. 
This support does not work in the cloud-server version anyway, and has only been used for testing purposes in local installation. 
Because the clock-app client runs on all web browsers supporting webassembly, the need for supporting MR-Clock clients is also depricated.

### Version 3.1.1
Release date 2021-11-13
- **Analogue clock** second hand now moves more smoothly. Thanks to Michael Bunka for the idea.
- **App performance** improved by Ahead-of-time compilation to web assenbly.

### Version 3.1.0
Release date 2021-11-09 - Maintenance release
- **Analogue clock** now sychronizes the second hand faster when displaying it again after inactivity.
- **Upgrade to RTM release of .NET 6**
- **Code cleanup** as a consequence of upgrading to .NET 6 RTM.
### Version 3.0.0
Release date 2021-10-26
- **Analogue clock** displaying a typical *Raiway Clock* inclucing animating ticking of seconds. Select *Analogue* in **Settings**.
- **Hungarian translation** completed.
- **French translation** added. The app now supports **13** European languages.
- **Available clocks check** in *Settings* and *Administration* pages. These now resets to the *Demo* clock if the registered clock is no longer available.
- **Vehicle breakdown** added as new *stop reason*.
- **API changes** with new way to create and update clocks settings. This only affects administrators of clocks.
- **Bug fix** of unintentionally creating clocks with random administrator password.
- **Open API documentation** corrected with additional response codes.
- **Upgrade to Microsoft .NET 6.0**.
### Version 2.6.8
Release date 2021-10-02
- **Lighter blue** colour for showing real time givs better contrast in dark theme.
- **Restart**-button is changed to **Reset**. 
- **Bug fix** of unhandled error getting language sprecific texts from unavailable server.
### Version 2.6.7
Release date 2021-09-25
- **Fix of restart button** so it appears once the clock is elapsed.
- **Italian translation** has few wordings corrected.
### Version 2.6.6
Release date 2021-06-17
- **Service release** with updated .NET components to latest security patch.
### Version 2.6.5
Release date 2021-06-08
- **Bug fixes** in clock administration page. You can now create a new clock without being administrator of the *Demo clock*.
- **Local installation** is now modified after testing to build a local clock server running .NET 5.0.
- **Bug fix** of setting clock to real-time mode.
- **Bug fix** of displaying OpenAPI documentation at */openapi*.
### Version 2.6.4
Release date 2021-03-16
- **German translation** improved. Thanks to Franz Hennies.
### Version 2.6.3
Release date 2021-02-23
- **Bug fix** of submitting invalid data in *Clock Administration* page (thanks to Peter Alsén)
### Version 2.6.2
Release date 2021-02-14
- **Redesign** of *Clock Admin* page.
- **Bug fix** of vertical scrolling.
- **Bug fix** of not able to update clock settings.
### Version 2.6.1
Release date 2021-02-12
- **User interface improvements** with better message feedback on user actions.
- **Layout fixes** of dark theme and clock time display.
- **Upgrade** to latest fixes of .NET 5.0.
### Version 2.6.0
Release date 2020-12-24
- **Open API** metadata endpoint changed from "*/swagger/v2/swagger.json*" to "*/openapi/v2/openapi.json*". This is a breaking change.
- **API error messages** improved and standardized. At any error, the API returns an error message with a detailed description of what went wrong and some help to solve it.
- **Translations** supplemented for missing items. All supported langauges are now full translated using *Google Translate* and *Apertium*.
Help improve them! See [current issues](https://github.com/tellurianinteractive/Tellurian.Trains.ModuleMeetingApp/issues).
### Version 2.5.7
Release date 2020-12-21
- **Added Italian** translations that may be improved.
- **Added Finnish** translations that may be improved.
- **Localization improvements** by moving texts in *Settings* page to *markdown* for easier translation. 
### Version 2.5.6
Release date 2020-12-18
- **Bug fix** of *clock name* not showning up in clock users list (issue #25).
- **Bug fix** of *Settings* button not showning upp for new user in start page (issue #26).
- **Bug fix** of Open API/Swagger endpont (issue #27)
- **Bug fix** of missing vertical scroll (issue #28).
### Version 2.5.5
Release date 2020-12-17
- **New start page** that contains a *Quick Start* guide, which is more relevant to most users.
- **Added Czech** translations, which may need to be improved and supplemented.
- **Localization improvements** by moving all language specific blocks of text content in *Index* and *About* pages
to *markdown* files, located server side and served via API. This makes it easier to translate these text blocks.
- **Easier to create new clock** by a new button on the *Clock Administration* page. 
Now you don't have to be administrator of the *Demo*-clock to create a new one any longer.
- **Settings** is a more appropriate new name for the *Register* page.
- **Tooltip** added to buttons in the *Clock Administration* page that clarifies usage.
### Version 2.5.4
Release date 2020-12-14
- **Major refactoring** and cleaning up code for preparation to new functionality in near future.
- **Improved translation** to Norweigan *nynorsk*, the other official Norwegian language besides *bokmål*.
- **Updated Wiki** where all documentation except README and RELEASENOTES is moved to 
the [Wiki](https://github.com/tellurianinteractive/Tellurian.Trains.ModuleMeetingApp/wiki).
### Version 2.5.3
Release date 2020-12-10
- **Bug fix** where registered passwords where registered as new clocks!
- **Security fix in API** where getting the settings for a clock now also requires *administrator password*. This is a breaking change!
Otherwise the *administrator password* was available without having the passsword.
### Version 2.5.2
Release date 2020-12-09
- **Clock time** font changed, hopefully improve reading on longer distances.
- **German** translations improved by *Michael Bunka*. Thanks!
- **Message text** maximum length increased from 50 to 60 charatcters.
- **API clarification** regarding *password* usage.
- **Chromium on Raspberry Pi OS** is verified running the Clock App.
### Version 2.5.1
Release date 2020-11-25
- **Larger clock time** can now be achieved, suitable when displaying on a screen that has no user interaction.
- **Fixed**: Decimals in game duration.
### Version 2.5.0
Release date 2020-11-20
- **Upgraded to .NET 5.** No functional changes.
### Version 2.4.2
Release date 2020-09-15
- **Translations adjusted**
### Version 2.4.1
Release date 2020-08-22
- **Only admin can start the clock** first time and after a pause. 
This is a fix server side that does not affect the client application 2.4.0.
### Version 2.4.0
Release date 2020-08-04. This is a breaking change!
- **API change** where the *apiKey* is is no longer required because a user is now must provide a password to change a clock. 
This change requires client version 2.4.0 or later.
### Version 2.3.3
Release date: 2020-06-24 afternoon
- **Inactive clocks** are automatically removed 48 hours after last used.
- **Inactive clock users** are automatically removed after 30 minutes.
- **Username must be unique**, but same username is permitted from several clients on the same IP-address.
### Version 2.3.2
Release date: 2020-06-24 morning
- **Bug fix**: The administrator can now change clock password.
- **Bug fix**: The real time now shows correct weekday.
- **User password** can now be set by the administrator to protect anyone from stop and start the clock. 
Any user can still see any clock, so all users don't have to register. The user register either the user password or the administrator password.
### Version 2.3.1
Release date: 2020-06-23
- **Improved user interface** in start page and users page.
### Version 2.3.0
Release date: 2020-06-23
- **Reworked API** to better adhere to web api conventions. The old clients are incompatible with this 
[new API](https://github.com/tellurianinteractive/Tellurian.Trains.ModuleMeetingApp/wiki/API-Guidelines).
- **Extended API documentation** with all available methods and included which HTTP verb to use. 
- **Clock users** are now collected per clock instance and is available in the API.
### Version 2.2.4
Release date: 2020-06-22
- **Changed client and server compatibility** to only depend on major and minor version numbers.
- **Bug fix** of not able to update clock settings.
### Version 2.2.3
Release date: 2020-06-21
- **API-documentation added** at /swagger.
- **Input validation** in Clock Aministration page.
- **Bug fix** in Clock Polling Server.
### Version 2.2.2
Release date: 2020-06-20
- **Background colour**: Whole page now fills with correct background colour.
- **Drop down boxes** now shows with correct styles on iPhone and iPad.
- **Theme improvements** for both *light* and *dark* themes.
- **Translations** of pause reason adjusted.
### Version 2.2.1
Release date: 2020-06-19
- **Usage improvements** in registration and administration.
- **Refined theme display** and added missing translation.
### Version 2.2.0 
Release date: 2020-06-18
- **Option to select a *dark theme***. This saves battery on mobile devices. The theme takes effect after reloading the app.
- **Client version control**. Only the lastest client version will work. Otherwise you will get a prompt to update.
- **Improved and extended translations**. Some labels are changed to better reflect the measning of a field.
- **Administrator manual** english only. You find it [here](https://github.com/tellurianinteractive/Tellurian.Trains.ModuleMeetingApp/wiki/Administrators-Manual).
- **Separate local installation manual**. You find it [here](https://github.com/tellurianinteractive/Tellurian.Trains.ModuleMeetingApp/wiki/Local-Installation).
- **Default clock changed to Demo clock**. Dont use the Demo clock for real meetings, always create a separate named clock.
- **Demo clock's password cannot be changed**. It is always *password*.
### Version 2.1.6
Release date: 2020-06-16
Improvements for the cloud version.
- **Now runs *Central European Standard Time***. This means that the real time is correct for most European countries.
- **Better information when a non-existing clock name is referred**.
- **Clocks password now only visible for the administrator!**
### Version 2.1.5
Release date: 2020-06-13
- **Support for multiple clocks in cloud version**. Any number of clocks can now run in parallel.
### Version 2.1.4
Release date: 2020-06-06
- **Extended API with time for break**
- **Added paus information under clocks *show more*** so everyone can see when a pause will occur.
### Version 2.1.3
Release date: 2020-06-05
1. **Updated README** with guides how to install and run the clock locally.
2. **Updated API documentation** 
3. **Added coffe pause** as a reason to pause the game. A nice Swedish tradition.
4. **Added Derailment** as a reason to stop the clock. Is intended for situations when it takes some time to get all wagons on track again.
5. **Limit who can restart clock**. Only administrator or the user that stopped the clock can resume game time again.
### Version 2.1.2
Release date: 2020-06-02:
1. **Minor corrections** of documentation.
### Version 2.1.1
Release date: 2020-06-02
1. **Sound files configurable**. They can now be set in *appsettings.json*. This only works when runninn locally.
1. **Added translations** to Norweigan(nynorsk), Dutch and Polish.
### Version 2.1.0
Release date: 2020-05-28
1. **Corrected side meny with**. Pull request from [Frank Geerlings](https://github.com/frankgeerlings).
2. **Corrected spelling**. Pull request from [Frank Geerlings](https://github.com/frankgeerlings).
3. **Reworked API** and added API-keys that is required to modify clock status.
### Version 2.0.2
Release date: 2020-05-26
1. **Corrections and refinements**.
### Version 2.0.0
Release date: 2020-05-24
Initial release. 
1. **Porting code from the experimental version** and upgrading to the official release of Blazor 3.2.0.
2. **Made code open source** as promised during development of the experimental version.
