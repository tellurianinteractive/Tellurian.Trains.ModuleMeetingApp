# Neuigkeiten: Fastclock 4.0 und Clock Integration Service 4.0

**Die Modellzeit kommt jetzt in Echtzeit. Fastclock und Clock Integration Service erscheinen beide in Version 4.0 und gehören zusammen: Der Server schickt jede Änderung sofort an alle Uhren, statt dass jede Uhr alle zwei Sekunden nachfragt.**

## Fastclock 4.0

### Was du sofort merkst
- **Alle Uhren springen gleichzeitig.** Jede Änderung kommt sofort bei allen Uhren an: die neue Minute, Start und Stopp, Pausen und Nachrichten. Bisher fragte jede Uhr alle zwei Sekunden nach und lag dadurch bis zu zwei Sekunden zurück.
- **Die Verbindung kommt von selbst zurück**, wenn sie abbricht, und sofort, wenn du die App auf dem Handy aus dem Hintergrund holst.
- **Einen lokalen Server finden Geräte jetzt automatisch** im WLAN der Halle (mDNS, Diensttyp `_fastclock._tcp`). Das ist bei lokalen Servern eingeschaltet und lässt sich in *appsettings.json* abschalten. In der Cloud-Uhr ist es nie aktiv.

### Für Entwickler
- **Neuer Ereignis-Stream** `GET /api/clocks/{clock}/events` mit Server-Sent Events: `connected`, `configuration`, `state`, `time`, `message` und `heartbeat`. Jede Verbindung beginnt mit dem vollständigen Zustand der Uhr. Danach kommen nur noch die Ereignisse, deren Daten sich ändern.
- **Das OpenAPI-Dokument** `fastclock-openapi.json` beschreibt den Stream und enthält für jedes Ereignis ein JSON-Schema. So lassen sich Clients in jeder Sprache erzeugen. Du findest es bei jedem [GitHub-Release](https://github.com/tellurianinteractive/Tellurian.Trains.ModuleMeetingApp/releases).
- **Bestehende Clients funktionieren weiter:** Die Abfrage mit `GET /api/clocks/{clock}/Time` und alle übrigen Endpunkte bleiben unverändert.

## Clock Integration Service 4.0

Der Clock Integration Service verbindet die Fastclock mit Uhren, Anzeigen und Systemen in der Halle, zum Beispiel mit Nebenuhren über Impulse oder mit einem FREMO-ZN-Server. Seine Hauptversion folgt jetzt der Fastclock: **Version 4.0 braucht Fastclock 4.0 oder neuer**, sowohl beim lokalen Server als auch bei der Cloud-Uhr.

### Neu
- **Änderungen kommen sofort an.** Der Dienst hält eine Verbindung zur Fastclock offen und empfängt jede Änderung als Server-Sent Event, statt alle zwei Sekunden nachzufragen. Bricht die Verbindung ab, verbindet er sich nach `ReconnectDelaySeconds` (Standard 5) neu.
- **Neue ServerSentEventsSink:** Sie sendet die Ereignisse der Uhr per UDP ins lokale Netz. So können Apps im selben WLAN der Uhr folgen, ohne sich mit dem Server zu verbinden.
- **Analoge Uhren holen immer die Modellzeit auf**, auch während die Uhr steht, zum Beispiel nachdem sie für eine neue Session zurückgesetzt wurde.
- **Die ZNServerSink sendet nur noch Modellzeit**, nie Echtzeit.
- **Start- und Stoppanzeigen** wie die Lampe am RPi Relay Board kommen einmal pro Änderung. Auch eine Spielpause, Pausen und der Echtzeitmodus gelten als gestoppt.

Bestehende *appsettings.json*-Dateien funktionieren weiter. `PollIntervalSeconds` wird nicht mehr verwendet und darf stehen bleiben.

## Bald: Die App aktualisiert sich selbst

Mit Fastclock 4.1.0 aktualisiert sich die App nach einem neuen Release von selbst: 
Eine offene Uhr lädt die neue Version innerhalb von Sekunden nach dem Update des Servers. 
Ein Neuladen von Hand oder das Löschen von Browserdaten ist dann nicht mehr nötig.

## Herunterladen
- **Fastclock in der Cloud:** <https://fastclock.azurewebsites.net>
- **Fastclock-Server für lokale Treffen**, Windows, Linux, Raspberry Pi und macOS: [Releases](https://github.com/tellurianinteractive/Tellurian.Trains.ModuleMeetingApp/releases)
- **Clock Integration Service**, Windows, Linux und Raspberry Pi: [Releases](https://github.com/tellurianinteractive/Tellurian.Trains.ClockPulseService/releases)

Alle Änderungen im Detail findest du in den Release Notes der beiden Projekte.
