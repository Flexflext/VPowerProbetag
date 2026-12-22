# Fahrzeugstammdaten

Vor dem Start in der Datei "VPowerProbetag/appsettings.json" unter "ConnectionStrings" den Wert "DefaultConnection" auf die eigene SQL-Server-Datenbank setzen. Voreingestellt ist LocalDB.

Danach das Projekt "VPowerProbetag" starten. Die Datenbank wird automatisch angelegt.

Anmelden mit dem Login "admin" und dem Passwort "test".

## Seeding

Die Einstellung "Enabled" unter "Seeding" legt den Benutzer "admin" sowie die Rollen und Rechte an. Beim ersten Start muss der Wert auf "true" stehen.

Die Einstellung "RecreateOnStartup" unter "Seeding" löscht die Datenbank bei jedem Start und legt sie neu an, wenn der Wert auf "true" steht (nur in der Umgebung "Development"). Um Daten zu behalten, auf "false" stellen.

## API-Key für das Auslesen des Fahrzeugscheins

Das Auslesen läuft über den Dienst "Fahrzeugschein24", der pro Monat nur eine begrenzte Anzahl an Auslesungen erlaubt. Das Limit des hinterlegten API-Keys ist für diesen Monat erreicht. Funktioniert das Auslesen nicht, muss der Key eventuell durch einen eigenen ersetzt werden.

Dazu in der Datei "VPowerProbetag/appsettings.json" unter "VehicleScan" den Wert "ApiKey" ändern und die App neu starten. Alle anderen Funktionen laufen auch ohne gültigen Key, die Fahrzeugdaten können dann von Hand eingetragen werden.

## Fahrzeugschein mit dem Handy fotografieren

Beim Anlegen eines Fahrzeugs auf "Mit Handy fotografieren" klicken und den QR-Code mit dem Handy scannen. Das Foto erscheint danach im Dialog am PC.

Lokal muss die App dafür mit dem Startprofil "http-handy" gestartet werden, und PC und Handy müssen im selben Netzwerk sein. Fragt die Windows-Firewall nach, den Zugriff für private Netzwerke erlauben. Die App ist mit diesem Profil für alle Geräte im Netzwerk erreichbar.
