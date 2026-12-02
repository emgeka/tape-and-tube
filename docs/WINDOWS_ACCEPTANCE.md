# Windows-Abnahme für Etappe 5

## Vergleichstabelle für künftige Testberichte

Für jeden Testlauf den Tape-&-Tube-Build, die verwendete Windows-Version und die NTSCRT-Referenzversion festhalten. Bei einem direkten Vergleich dasselbe Quellmaterial und vergleichbare Einstellungen verwenden. Als Beleg die Messung, Sicht- oder Bedienprüfung beziehungsweise die versionsgebundene Dokumentation angeben. Eine fehlende Entsprechung oder einen offenen Vergleich in der jeweiligen Zeile kenntlich machen.

| Aufgabe | Tape & Tube | NTSCRT | Beleg | Vorteil oder offener Punkt |
| --- | --- | --- | --- | --- |

Bestätigte Unterschiede in den [Releasevergleich](WINDOWS_RELEASE_COMPARISON.md) übernehmen.

## Vergleich mit NTSCRT 0.30.2 vom 02.12.2026

Das offizielle Windows-ZIP von [NTSCRT 0.30.2](https://github.com/finnmckenty/NTSCRT/releases/tag/v0.30.2) wurde anhand der Release-Prüfsumme verifiziert. Tape & Tube `20261130-123227-715` und NTSCRT verwendeten den 640 × 360-Tanzclip und dieselbe `Clean CRT.json`. Die früheren Bedien- und Tonprüfungen bleiben als Vergleich mit 0.30.1 dokumentiert.

| Aufgabe | Tape & Tube `20261130-123227-715` | NTSCRT 0.30.2 für Windows | Beleg | Vorteil oder offener Punkt |
| --- | --- | --- | --- | --- |
| Gemeinsames CRT-Preset ausgeben | Referenzexport mit 144 H.264-Bildern bei 24 Bildern/s und 640 × 360. | Der Wiederholungstest lieferte dieselbe Bildanzahl, Bildrate und Auflösung. | Vollständige Dekodierung beider Dateien mit FFprobe. | Der gemeinsame Exportablauf bleibt bestätigt. |
| Voraussetzung für den Windows-Start vergleichen | Der 0.1.0-Installer stoppte auf der frischen VM wegen fehlendem Visual C++ und Legacy-DirectX. Die mitgelieferte librashader-DLL importiert diese Laufzeitbibliotheken. | Das portable `ntscrt-cli.exe` öffnete den Testclip und erzeugte ein gültiges PNG mit 270 × 480 Pixeln auf derselben VM, während beide Laufzeiten weiterhin fehlten. | `initial-test-transcript.txt` und `ntscrt-0.30.2-clean-transcript.txt` unter `artifacts/windows-acceptance/clean-vm/`. [NTSCRT-Releasehinweise](https://github.com/finnmckenty/NTSCRT/releases/tag/v0.30.2) | Der geringere Startaufwand für NTSCRT ist für den Kommandozeilenlauf bestätigt. |
| Fehlerbehandlung der Grafik prüfen | Das 0.1.0-Paket verwendet weiter den gepinnten Effektkern aus 0.30.1. | 0.30.2 prüft Grafikgeräte mit einem Testbild, begrenzt hängende Frames und kann die Vorschau bei Geräteverlust neu starten. | [Änderungen von 0.30.1 zu 0.30.2](https://github.com/finnmckenty/NTSCRT/compare/v0.30.1...v0.30.2). | Die neuen Fehlerfälle wurden hier nicht praktisch nachgestellt. |

## Vergleichstest mit NTSCRT vom 30.11.2026

Getestet unter Windows 11 26H2 (Build 26300.10075) mit Tape & Tube `20261130-123227-715` und dem offiziellen Windows-Paket von [NTSCRT 0.30.1](https://github.com/finnmckenty/NTSCRT/releases/tag/v0.30.1). Dessen ZIP-Prüfsumme stimmt mit dem Releasewert überein. Als Quelle diente in beiden Apps derselbe stumme Sechs-Sekunden-Ausschnitt des [gewählten Tanzclips](https://mixkit.co/free-stock-video/silhouettes-of-two-dancers-under-smoke-and-colored-lights-33901/), einmal mit 640 × 360 und einmal als daraus erzeugte 9:16-Fassung mit 540 × 960. Beide Fassungen haben 144 Bilder bei 24 Bildern/s.

| Aufgabe | Tape & Tube | NTSCRT 0.30.1 | Beleg | Vorteil oder offener Punkt |
| --- | --- | --- | --- | --- |
| Dasselbe CRT-Preset exportieren | Original-Preset **Clean CRT** geladen und als H.264-MP4 mit 640 × 360 ausgegeben. | Dieselbe JSON-Datei geladen und als H.264-MP4 mit 640 × 360 ausgegeben. | Beide Kommandozeilenexporte sind vollständig dekodierbar. Je 144 Bilder bei 24 Bildern/s, rund sechs Sekunden. | Gemeinsamer Arbeitsablauf bestätigt. Bildgleichheit und Geschwindigkeit waren keine Prüfkriterien. |
| Einen Look wählen und anpassen | **Baird-Televisor · 30 Zeilen** direkt aus „Looks“ in Expert gewählt. In „Effekte“ anschließend **Fernsehfilm · Kineskop (16 mm)** hinzugefügt. Die Vorschau zeigte beide aktiven Stufen und das veränderte Bild. | **Clean CRT** geladen, den Glitch-Effekt per Option ausgeschaltet und den angepassten Look auf die 9:16-Fassung angewandt. | Sichtprüfung in Tape & Tube. NTSCRT meldete `glitch: off` und lieferte alle 144 Bilder. | Beide Apps erlauben Look-Anpassungen. Die kombinierbaren historischen Bildschirm- und Filmstufen wurden in Tape & Tube praktisch geprüft. |
| Eigenen Look dauerhaft importieren | „Meine Looks“ und der Import sind in Basic und Expert erreichbar. Ein importierter Look blieb nach erneutem Öffnen der App verfügbar und behielt beim Anwenden Beschnitt und Ausgabegröße des aktuellen Clips. | NTSCRT dokumentiert das Speichern und Laden von Look-JSONs. Eine dauerhafte Aufnahme in eine persönliche Bibliothek blieb im Vergleich offen. | Sichtprüfung der beiden Tape-&-Tube-Reiter und Integrationsbericht des Testbuilds. [NTSCRT-Preset-Dokumentation](https://github.com/finnmckenty/NTSCRT/blob/v0.30.1/README.md#presets) | Der dauerhafte Tape-&-Tube-Import ist bestätigt. |
| 9:16 in Quellauflösung ausgeben | „Wie Quelle“ übernahm 540 × 960 automatisch. Der App-Export lieferte 144 Bilder in diesen Maßen. | Die lange Kante auf 960 gesetzt. Der Export hatte ebenfalls 540 × 960 und 144 Bilder. | Ausgabedialog und dekodierte Dateien. | Der Vorteil ist die automatische Übernahme der Abmessungen. Derselbe Hochkant-Export ist in beiden Apps möglich. |
| Vorher und Nachher in einem Video speichern | „Vergleichsvideo exportieren“ schrieb ein MP4 mit Original links und Kinetoskop rechts. Das gesamte Video hat 540 × 960 und 144 Bilder. | Der geprüfte Windows-Stand dokumentiert den verschiebbaren Vergleich in der Vorschau. Sein Exportdialog bietet den bearbeiteten Clip. [NTSCRT-Dokumentation](https://github.com/finnmckenty/NTSCRT/blob/v0.30.1/README.md#exporting) | Sichtprüfung bei Sekunde 3 und vollständige Dekodierung. In beiden Bildhälften gab es null Frames mit mindestens 98 % Pixeln unter dem Helligkeitsschwellenwert 32. | Der Export beider Ansichten in eine Datei ist bestätigt. Für die Präsentation passen beide Hochkantbilder besser auf eine breitere Ausgabefläche. |

Die Testdateien liegen lokal unter `artifacts/windows-acceptance/20261130-123227-715-comparison/`. Die Quelle für diesen Durchgang hat keine Tonspur. Tonprofile und Synchronität gehören zur separaten Abnahme mit einer Quelle mit Ton. Die Installer-Abnahme steht noch aus.

## Tonvergleich mit NTSCRT vom 30.11.2026

Tape & Tube `20261130-123227-715` und [NTSCRT 0.30.1 für Windows](https://github.com/finnmckenty/NTSCRT/releases/tag/v0.30.1) liefen unter Windows 11 26H2. Beide Programme verwendeten dieselbe lokale Sechs-Sekunden-Quelle mit Stereo-Ton, abgeleitet aus Sekunde 14 bis 20 des bereitgestellten Hochkant-Testclips. Der Ausgangsclip und alle Exporte hatten 180 Bilder bei 30 Bildern/s. Die Testdateien verwenden lokales Material. Die Tanzclips bleiben die öffentlichen Bildbeispiele.

| Aufgabe | Tape & Tube | NTSCRT 0.30.1 | Beleg | Vorteil oder offener Punkt |
| --- | --- | --- | --- | --- |
| Quellton übernehmen | Stereo, 6,000 s im Export. | Stereo, 6,037 s im Export. | Beide Dateien vollständig dekodiert. An drei Stellen ein gleichbleibender Versatz von 0 ms bei Tape & Tube und rund +21,3 ms bei NTSCRT gegenüber dieser Testquelle. | Der Messwert gilt für diesen Clip und die geprüften Exporte. |
| TV-Lautsprecher, VHS-Mono und Filmton ausgeben | Alle drei Dateien enthalten Mono-Ton. Der Tieftonanteil unter 180 Hz relativ zum Sprachband 500–2100 Hz beträgt −6,2 dB beim TV-Profil, +2,4 dB bei VHS-Mono und −0,3 dB bei Filmton. | Getesteter MP4-Export mit Stereo-Quellton. | FFmpeg-dekodierte Audiodaten und Spektralmessung. Quellton zum Vergleich +2,7 dB. | In diesem Clip ist das TV-Profil am deutlichsten vom Quellton abgesetzt. Filmton liegt zwischen TV und VHS-Mono. |
| Synchronität mit aktiver Tonbearbeitung prüfen | Abweichung an den drei Messpunkten höchstens 0,083 ms. | Für den Vergleich steht der oben geprüfte Stereo-Export zur Verfügung. | Kreuzkorrelation im Band 500–2100 Hz bei 1,0, 2,5 und 4,5 s. Messauflösung rund 0,083 ms. | Die Tonprofile behielten beim getesteten Export die Zeitleiste der Quelle bei. |

Lokale Messwerte und Dateien: `artifacts/windows-acceptance/20261130-123227-715-audio/`. Das geprüfte Material liefert eine technische Funktionskontrolle. Die Unterschiede in der Wahrnehmung hängen vom Tonmaterial ab.

## Installer-Kandidat 0.1.0

Am 30.11.2026 als lokaler Releasekandidat unter `artifacts/releases/20261130-124919-524/` gebaut. Die Programmdatei meldet Version 0.1.0. Die SHA-256-Prüfsumme des Setups stimmt mit dem Installer-Manifest überein. Die Abnahme dieses unveränderten Installers auf einer frischen Windows-Installation wurde am 02.12.2026 abgeschlossen.

Für die Abnahme wurde am 30.11.2026 eine separate Windows-11-Pro-VM aus dem vorhandenen x64-Installationsmedium (Build 26300.9457, de-DE) angelegt. Sie verwendet einen eigenen Datenträger. Der bestehende Testgast bleibt erhalten. Der unveränderte 0.1.0-Installer und die lokalen Testdateien stehen der neuen VM über eine schreibgeschützte Freigabe zur Verfügung.

Am 02.12.2026 bestätigte der erste Durchlauf unter Windows 11 26H2 (26300.9457), dass Visual C++, Legacy-DirectX und FFmpeg fehlten. Das Setup erkannte beide fehlenden Pflichtkomponenten und brach den unbeaufsichtigten Installationsversuch ab. Der SHA-256-Wert des in der VM benutzten Setups entspricht dem Releasekandidaten. Prüfbericht: `artifacts/windows-acceptance/clean-vm/initial-test-transcript.txt`.

| Aufgabe | Tape & Tube 0.1.0 | NTSCRT 0.30.1 | Beleg | Vorteil oder offener Punkt |
| --- | --- | --- | --- | --- |
| Windows-Auslieferung vorbereiten | Installierbare EXE mit passendem Quellarchiv und Prüfsummendatei erstellt. | Windows-ZIP zum Entpacken und direkten Start. | Setup- und Release-Manifest. [NTSCRT-Windows-Release](https://github.com/finnmckenty/NTSCRT/releases/tag/v0.30.1) | Der Kandidat wurde anschließend auf einem frischen Windows geprüft. |
| Paket in getrenntem Verzeichnis starten | Mit FFmpeg 9.0.2 bestanden die isolierten Effekt-, Video-, Export-, Ausgabe-, Sprach- und Updateprüfungen. Der Test bestätigte auch eigene Komponentenpfade. | Das veröffentlichte Windows-ZIP wurde im obigen Vergleichstest benutzt. | `package-validation.json` im Releasekandidaten. | Der portable Paketlauf ist verifiziert. Die Installer-Abnahme ist separat. |
| Externen FFmpeg-Build prüfen | Der kurze Testclip mit früh endender Tonspur blieb mit der lokal vorhandenen FFmpeg-Entwicklungsversion `N-128251-g6d1bfd7609` im Export hängen. Das ließ sich mit dem vorigen Tape-&-Tube-Build ebenfalls reproduzieren. Mit dem im Setup angebotenen FFmpeg 9.0.2 schrieb der Kandidat alle 12 Bilder. | Diese Kombination wurde nicht erneut in NTSCRT geprüft. | Erster Pakettest und gezielte Kontrollläufe. | FFmpeg 9.0.2 ist der geprüfte Kandidat für die Installer-Abnahme. Die Ursache des Hängers mit der Entwicklungsversion ist offen. |

| Frischer Windows-Start, 02.12.2026 | Tape & Tube 0.1.0 | NTSCRT 0.30.2 | Beleg |
| --- | --- | --- | --- |
| Fehlende Laufzeiten prüfen | Native Prüfung meldet fehlendes Visual C++ und Legacy-DirectX. Das Setup stoppt vor der Installation. Auch FFmpeg fehlt im Ausgangszustand. | NTSCRT 0.30.2 rendert auf derselben frischen VM ein gültiges Testbild über die Kommandozeile. | Prüfberichte der Windows-11-VM und [NTSCRT-Windows-Release](https://github.com/finnmckenty/NTSCRT/releases/tag/v0.30.2). |
| Laufzeiten nachinstallieren und Video-Werkzeuge einrichten | Der Nutzer bestätigte die Microsoft-Installationsschritte. Danach meldete die Komponentenerkennung beide Laufzeiten als vorhanden. Setup lud FFmpeg 9.0.2 über die Download-Auswahl, prüfte die SHA-256-Summe und installierte `ffmpeg.exe` und `ffprobe.exe`. | Die portable Windows-Ausgabe bringt ihre Videoanbindung mit und benötigt kein Visual C++ Redistributable. | `setup-ffmpeg.log` protokolliert Prüfmaske `0`, verifizierten Download und erfolgreiche Installation. [NTSCRT-Windows-Release](https://github.com/finnmckenty/NTSCRT/releases/tag/v0.30.2) |
| Installierte App starten und mit Ton exportieren | Die Startmenü-Verknüpfung startete die installierte App. Die installierte Kommandozeile exportierte den Hochkant-Testclip mit 540 × 960, 180 Bildern und sechs Sekunden Stereo-Ton. Bild und Ton starteten bei null. An drei Messpunkten stimmte die exportierte Tonspur im Zeitraster von rund 0,083 ms mit der Quelle überein. | NTSCRT 0.30.2 exportierte den gemeinsamen CRT-Testclip auf dem Entwicklungsrechner und ein Einzelbild in der frischen VM. Der vollständige Export des Hochkantclips mit den NTSCRT-Standardeinstellungen überschritt das Zeitlimit in der VM. Die Abläufe hatten unterschiedliche Effekteinstellungen. | `installer-result.json`, `av-measurements.json` und `ntscrt-0.30.2-export-transcript.txt`. Messpunkte bei 1,0, 2,5 und 4,5 s. |
| Testinstallation entfernen | Der Deinstallationslauf entfernte Programm, mitinstalliertes FFmpeg, Startmenü-Verknüpfung und Windows-Deinstallationseintrag. | Das Windows-ZIP liefert keinen Deinstallationsassistenten mit. | `uninstall.log` und Prüfung der Dateien, Verknüpfung und Registrierung nach dem Test. |

Private Abnahmeprotokolle und Testdateien liegen unter `artifacts/windows-acceptance/clean-vm/final-evidence/`. Der Installer und die zum Release gehörenden Archive wurden für den Durchlauf unverändert verwendet.

## Praxistest vom 30.11.2026

Im unveränderten Entwicklungsbuild `20261130-104120-257` lief ein vollständiger Durchgang mit dem vorhandenen Hochkant-Ausschnitt aus Sekunde 14 bis 18. **Basic → Britisches Röhrenfernsehen · 405 Zeilen** wurde in **Expert → Filmaufnahme** um **Kineskop (16 mm)** ergänzt. Mit **Tonbearbeitung**, **Wie Bildlook** und der Vorschau **Nebeneinander** wurde aus der App ein Vergleichsvideo mit einer Gesamtfläche von 1920 × 1080 exportiert.

- Das lokale H.264-MP4 enthält alle 119 Bilder bei 30 Bildern/s und eine hörbare Mono-AAC-Spur. Bild und Ton beginnen bei null und haben jeweils 3,967 Sekunden Dauer. Der Tonvergleich an drei Stellen ergab nach Abzug des Quellversatzes eine Abweichung unter 0,5 ms im Messraster von 0,25 ms.
- Beide Bildhälften ließen sich vollständig dekodieren. Keine Hälfte enthielt ein Bild mit mindestens 98 Prozent nahezu schwarzen Pixeln. Das Hochkant-Original steht links, das abgefilmte 405-Zeilen-Bild rechts.
- Bei der getesteten Fenstergröße war für **Filmaufnahme** ein Scrollen bis weiter unten in der Expert-Liste nötig. Der Vorher-nachher-Export zeigt die unterschiedlichen Bildformate mit schwarzen Rändern.
- Lokale Dateien liegen in `artifacts/windows-acceptance/20261130-104120-257/`. Der Test verwendete den vorhandenen Build.

Folgetest im Entwicklungsbuild `20261130-105319-785`. Die Schaltfläche **Filmaufnahme** oben in **Expert → Effekte** scrollt zur bestehenden Auswahl und setzt den Tastaturfokus dorthin. In der App geprüft: Die Auswahl ist nach einem Klick sichtbar, bleibt auf dem vorherigen Wert und lässt sich per Tastatur öffnen. 236 Integrationsprüfungen bestanden. [WPF-Navigation im Scrollbereich](https://github.com/dotnet/dotnet-api-docs/blob/main/xml/System.Windows/FrameworkElement.xml)

Im Entwicklungsbuild `20261130-120109-497` mit dem Basic/Expert-Umschalter gebündelt. Die zusätzliche Schaltfläche **Filmaufnahme** oben in **Expert → Effekte** wurde entfernt. Die Auswahl in der Effektliste ist weiterhin vorhanden. Der Umschalter zeigt den aktiven Modus und wechselt ihn per Klick. Beide Modi wurden nach einem Neustart korrekt wiederhergestellt. Die laufende Wiedergabe mit Ton, die Bildposition, der Look und ein geöffneter Ausgabereiter blieben beim Umschalten erhalten. 239 Integrations- und 121 Sprachprüfungen bestanden.

## Prüfungen mit realem Material

Für die frühere Abnahme vom 24.11.2026 wurden die Testbuilds `20261124-085522-688` und `20261123-153413-457` verwendet. Ausgangspunkt waren der bereits bereitgestellte Hochkantclip und das CRTsim-Preset aus der früheren Fehleranalyse. Das Material und die daraus erzeugten Dateien bleiben lokal.

Der Referenzclip läuft 24,797 Sekunden und enthält 744 H.264-Bilder und eine AAC-Tonspur. Die Quelldatei speichert 1920 × 1080 Pixel mit einer 90°-Drehinformation. Der Export wird mit 960 × 1707 Pixeln angefordert. MP4 ergänzt eine Pixelzeile für gerade Kodiermaße.

| Fall | Ergebnis |
| --- | --- |
| Alter CRTsim-Fehlerfall mit gespeichertem Preset, `animate_artifacts=0` | **Bestanden unter Windows auf dem Hauptrechner.** Der lokale CLI-Export ließ sich vollständig dekodieren. Die Datei enthält 744 Bilder bei 960 × 1708 Pixeln und 24,797 s Video. Gemessen wurden null Bilder mit mindestens 98 % nahezu schwarzen Pixeln. Zwischen Sekunde 14 und 18 lag der größte Sprung der mittleren Bildhelligkeit zwischen zwei Frames bei rund 4 von 255 Stufen. |
| Derselbe Fall mit `animate_artifacts=1` | **Bestanden.** Alle 744 Bilder bei 960 × 1708 Pixeln ließen sich dekodieren. Null nahezu schwarze Bilder nach demselben Kriterium. Der größte Sprung der mittleren Bildhelligkeit zwischen Sekunde 14 und 18 lag ebenfalls bei rund 4 von 255 Stufen. Die AAC-Nutzdaten und die Audiozeitstempel stimmen mit dem ersten Export überein. |
| Tonversatz mit dem gespeicherten Preset | **Bestanden.** Bei Sekunde 2, 10, 16 und 22 ergab der Vergleich mit der Quelltonspur keinen Versatz im Messraster von 0,25 ms. Bild und Ton enden innerhalb von 1 ms. |
| VCR, TV-Empfang und Screen Loop mit dem Referenzmaterial | **Lokale Funktionsprüfung bestanden.** VCR und TV-Empfang erzeugten drei PNGs aus dem Video bei 0, 0,5 und etwa 1 s. Ein Standbild aus dem Clip ergab mit Screen Loop ein dekodierbares GIF mit zwölf Bildern bei 240 × 427 Pixeln. |

Die Helligkeitsmessung erfasst ganze Bilder. Die frühere Störung lässt sich damit objektiv eingrenzen. Kurze örtlich begrenzte Schwankungen und die Wiedergabe in VirtualBox bleiben Gegenstand der Sichtprüfung.

## Sichtprüfung des Testbuilds

| Ablauf | Erwartetes Ergebnis |
| --- | --- |
| Hochkantclip in der App öffnen, CRTsim-Preset laden, vor Sekunde 16 pausieren und danach weiterlaufen lassen. Kurzen Kontroll-Export abspielen. | Hochkantlage stimmt. Bild und Ton laufen synchron. Um Sekunde 16 fehlen weder einzelne Bilder noch längere Bildabschnitte. |
| Beim pausierten Clip zwischen MiniDV und VCR/TV-Empfang wechseln, anschließend vor- und zurückspringen. | Die Änderung erscheint am aktuellen Frame. Die vorbereiteten Vorschauframes zeigen beim Fortsetzen den aktuellen Look. |
| Bei geöffnetem Material die Sprache wechseln und Beschriftungen, Listen und Tooltips etwa für TV-Empfang und Screen Loop ansehen. **Ausgabe** neben den Speichertasten bei kleiner Fenstergröße öffnen. | Die aktuellen Effektwerte bleiben erhalten. Die Effekttexte wechseln mit. Die Ausgabeeinstellungen bleiben erreichbar und die Formathilfe nennt PNG, MP4 (H.264 oder HEVC) und GIF. |
| Screen Loop für ein eigenes Standbild aktivieren und die beiden Griffe bewegen. Danach einen kurzen Export öffnen. | Fluchtpunkt und Bewegungsziel reagieren in der Vorschau. Der Export übernimmt den gewählten Bewegungsverlauf. |
| Einen animierten NTSCRT-Look importieren, Anfang und Ende vergleichen und einen kurzen Export ansehen. | Der Look bleibt importiert. Die sichtbaren Übergänge treten an den erwarteten Positionen auf. |

Am 24.11.2026 hat der Nutzer den Test mit dem Hochkantclip und dem CRTsim-Preset sowie den Effektwechsel bei pausierter Vorschau im Build `20261123-153413-457` als erfolgreich bestätigt.

Die Sichtprüfung mit `20261124-085522-688` bestätigte den Wechsel von der Systemsprache zu Französisch bei geöffnetem Material. Vorschau und Griffpositionen blieben erhalten. Der Tooltip am Regler für die Signalstärke erschien auf Französisch. Die obere Schaltfläche **Sortie** öffnete die Ausgabeeinstellungen auch bei Mindestbreite.

Auf einem Standbild aus dem Referenzvideo ließen sich beide Screen-Loop-Griffe bewegen. Der Export folgte dem gewählten Verlauf. Der animierte NTSCRT-Look **5 second blips** ließ sich importieren und zwischen Anfang und Ende vergleichen. Beide über die App exportierten MP4-Dateien ließen sich vollständig dekodieren. Jede Datei umfasst 150 H.264-Bilder mit 320 × 568 Pixeln und einer Laufzeit von fünf Sekunden. Eine Stichprobe von sechs Bildern pro Datei zeigte den erwarteten Bewegungsverlauf beziehungsweise die wechselnden Störungen. Die Testdateien liegen lokal unter `artifacts/windows-acceptance/20261124-085522-688`.

Zum Abschluss die konkrete Installer-Fassung in einer frischen Windows-11-VM installieren. Dabei die Auswahl für FFmpeg, die Erkennung der übrigen Laufzeitkomponenten, den Start von Tape & Tube und einen kurzen Export mit Ton prüfen. Die bisherige VM-Abnahme der Beta.2 gilt für deren Installer.

Am 24.11.2026 wurde der lokale Windows-Installer für **0.1.0-beta.3** unter `artifacts/releases/20261124-090708-170` gebaut. Die Prüfsummen für Installer und Begleitarchive stimmen. Das zugehörige Paket bestand mit dem im Setup vorgesehenen FFmpeg-Paar 9.0.2 insgesamt 239 Prüfungen in einem getrennten Verzeichnis, darunter der Export mit zeitversetztem Originalton. Mit dem lokal über PATH gefundenen FFmpeg-Nightly `N-128251-g6d1bfd7609-20261031` überschritt derselbe Exporttest die Wartezeit von drei Minuten. Die Ursache ist offen.

Der Nutzer bestätigte die manuelle Installation dieses Kandidaten in der Windows-VM. Dabei fielen englische Texte in der Übersicht und der erst während der Installation beginnende FFmpeg-Download auf. Die überarbeitete Fassung zeigt die Übersicht in der gewählten Setupsprache und bereitet FFmpeg auf der Komponentenseite vor. Ein erneuter VM-Test soll den geänderten Ablauf prüfen.

Auf dem Hauptrechner erschien die deutsche Übersicht im Setup. Mit ausgewähltem FFmpeg-Download führte **Weiter** durch den Download und die Prüfsummenprüfung, bevor das Setup die nächste Seite anzeigte. Beim Zurückgehen zeigte die Komponentenseite **Geprüft und zum Kopieren bereit**. Der Test wurde vor der Installation beendet.

Der neue Beta.3-Kandidat mit dem App-Icon und der dazu passenden Setup-Startseite liegt unter `artifacts/releases/20261124-093128-460`. Die Prüfsumme des Installers stimmt. Das zugehörige Windows-Paket bestand erneut 239 Prüfungen mit FFmpeg 9.0.2.

Beim anschließenden App-Test in der Windows-VM meldete der Nutzer, dass der für den gemeinsamen Renderer ausgewählte Grafikadapter keine Compute-Shader unterstützt. Der Befund betrifft die Renderinitialisierung. Die grafikunabhängige Prüfung des Installers und FFmpegs bleibt über einen einfachen Export ohne Effekte möglich. Auf dem Hauptrechner ließ sich mit dem Paket aus demselben Installer ein dreisekündiger Ausschnitt des Referenzclips mit dem früheren CRTsim-Preset vollständig als H.264/AAC exportieren und dekodieren.

Der Nutzer bestätigte am 24.11.2026 den MP4-Kontrolltest mit einem Clip mit Ton und ausgeschalteten Effekten in der Windows-11-VM. Der gemeinsame Renderer bleibt mit dem dort ausgewählten virtuellen Grafikadapter wegen fehlender Compute-Shader offen. Für die Beta-Hinweise die bestätigte VM-Funktion und die Grafikanforderung für die erweiterten Effekte aufführen.

## Prüfung vor dem nächsten Beta-Installer

Die folgenden Befunde stammen aus der ersten Durchsicht des Entwicklungsstands vom 23.11.2026. Der aktuelle Stand der Übersetzungen und Ausgabeoptionen folgt darunter.

- **Übersetzungen.** Der Test des vorhandenen Builds besteht alle 96 Prüfungen. Im Quellkatalog sind 262 Texte je Sprache vorhanden. Alle 13 Tooltip-Ressourcen des Hauptfensters sind in den zehn Sprachen abgedeckt. Außerhalb dieses Prüfbereichs liegen 43 englische Hilfetexte zu VCR und TV-Empfang (30 Regler, acht Band- und fünf Gerätezustände) sowie 23 zu Screen Loop. Diese Texte werden direkt aus den Katalogen übernommen. Auch NTSC-Regler samt Auswahlwerten und Schalterhilfen sowie 32 Digitalvideo-Parameter und deren Auswahlwerte umgehen die Übersetzung. Die Sprachumschaltung aktualisiert bisher vor allem XAML-Ressourcen und baut die Effektfelder nicht neu auf. Eigene englische Fehlermeldungen gelangen über `ex.Message` in die Statusleiste. Bei der Korrektur sollten Übersetzungen anhand stabiler IDs beim Anzeigen der Regler angewendet und im geöffneten Fenster nach Sprachwechsel geprüft werden. Eigennamen, technische Bezeichnungen und Preset-Dateinamen bleiben als solche erkennbar.
- **Bedienung.** Laden und Speichern sind gemeinsam oben erreichbar. Die Exportoptionen liegen im Ausgabetab, das Format wird beim Speichern gewählt. Ein direkter Weg von den oberen Speichertasten zu den Optionen würde Größe und Qualität leichter auffindbar machen. Die Hilfe im Ausgabetab nennt weiterhin nur PNG und MP4. Der Bildexport bietet PNG, der Videoexport bietet H.264, HEVC und animiertes GIF. Quellbeschnitt, interne Verkleinerung, CRT-Skalierung und Scanline-Raster erfüllen unterschiedliche Aufgaben. Die Zuordnung lässt sich durch klare Gruppen für Quelle, Effektverarbeitung und Ausgabe sowie eine unmittelbar sichtbare Zielgröße erklären. Für die Vorschau bietet sich eine gemeinsame Auswahl für Ausgabe, Original und Vergleich an. Die beiden derzeitigen Schalter schließen sich gegenseitig aus. Screen Loop sollte Digitalvideo als vorübergehend ausgesetzt kennzeichnen, wobei der gewählte Zustand sichtbar bleibt. Mindestfenstergröße, hohe Windows-Skalierung und längere Übersetzungen sind visuell noch zu prüfen.
- **Verarbeitung.** Bei Rücksprüngen beginnt der gemeinsame Kern seinen Verlauf bei Frame 0 erneut. Der FFmpeg-Decoder startet bei Bedarf ebenfalls neu und überspringt bis zur Zielposition per Filter. Der schnelle Zwischenstand beim pausierten Effektwechsel verbessert die Reaktion, die genaue Berechnung bleibt danach erforderlich. Ein Profil mit einem späten Sprung in einem längeren Clip sollte getrennt Decodierung und Rekonstruktion messen. Effekte mit zeitlicher Abhängigkeit brauchen ihre Vorgeschichte. Der Worker verarbeitet pro Frame außerdem volle Rohbildpuffer über Prozessgrenzen und kopiert sie beim Farbkanaltausch. Die unveränderte Renderkonfiguration wird pro Frame erneut aufgebaut und verglichen. Bei skalierenden Ausgabelayouts werden die unveränderten Filtergewichte pro Frame neu angelegt. Diese Arbeit ist im Code sichtbar. Ihr Anteil an der Laufzeit ist noch nicht gemessen.

Für die nächste Abnahme bieten sich zuerst die sichtbaren Übersetzungslücken und die Orientierung im Ausgabebereich an. Leistungsmessungen lassen sich mit dem vorhandenen Build vorbereiten. Änderungen am zeitabhängigen Renderpfad brauchen erneut den Exportvergleich mit CRTsim sowie eine Prüfung mit animierten Looks.

Seit der Überarbeitung vom 24.11.2026 führt **Ausgabe** von der Medienleiste direkt zu den Ausgabeeinstellungen. Die Formathilfe nennt die tatsächlich angebotenen Formate. Die 331 unterschiedlichen Beschriftungen, Auswahlwerte und Hilfetexte der mitgelieferten NTSC-, Digitalvideo-, Analog- und Screen-Loop-Kataloge liegen in allen zehn Sprachen vor. Englisch verwendet die Originaltexte. Der Sprachtest prüft die Kataloge sowie die Live-Aktualisierung eines Effekt-Schalters mit Tooltip beim Sprachwechsel. Fremde Shadertexte und technische Fehlerdetails können weiterhin in der Originalsprache erscheinen.

Im aktuellen Testbuild sind 118 Sprachprüfungen, 43 Ausgabeprüfungen und 193 Integrationsprüfungen bestanden. Die Integrationstests verwenden Testmaterial und decken Screen Loop sowie importierte NTSCRT-Looks ab.

## Verbleibende Automatisierung

- **Bestanden am 24.11.2026** mit Windows-Testbuild `20261124-135732-823` und FFmpeg 9.0.2. Die 17 CLI-Prüfungen decken unter anderem PNG-Einzelbilder und Serien, H.264/HEVC mit AAC und GIF ab. Der MCP-Test bestätigt Initialisierung, Werkzeugliste, beschnittenes PNG, wiederholten HEVC-Export, Überschreibschutz und Abbruch.
- Fortschritt und geschätzte Restzeit über CLI sowie Statusabfragen über MCP gewinnen Priorität, wenn längere Aufträge im verwendeten Client unklar bleiben oder abbrechen.
- **Für einen späteren Ausbau vormerken:** ein eigener MCP-Vorschauaufruf, Look-Liste und Speichern von Looks über CLI und MCP. PNG-Vorschau, Preset-Dateien und der Effektkatalog decken den grundlegenden Workflow bereits ab. Importierte NTSCRT-Looks folgen weiterhin dem vereinbarten schreibgeschützten Ablauf.

Der Funktionsabgleich bezieht sich auf die Windows-Referenz NTSCRT 0.28.1. ProRes und der separate Viewport-Export aus der allgemeinen NTSCRT-Dokumentation gehören in dieser Referenz nicht zum Windows-Speicherdialog. [Windows-Abgleich](NTSCRT_COMPARISON.md#verbleibende-windows-lücken-am-23112026)

## Beta.4-Kandidat vom 24.11.2026

Installer und passendes Quellpaket liegen unter `artifacts/releases/20261124-145413-788`. Alle drei lokalen SHA-256-Prüfsummen stimmen. Das portable Paket bestand 268 Prüfungen in einem getrennten Verzeichnis mit FFmpeg 9.0.2. Die Prüfung erfasst unter anderem die Exportformate, die 49 Original-Presets sowie die mitgeführten NTSCRT-Dateien im Quellpaket.

Der Installationstest auf dem Entwicklungsrechner bestand mit vorhandenem FFmpeg 9.0.2. 1.032 installierte Dateien und das beigefügte Quellpaket stimmen mit den Kandidatendateien überein. Erneute Installation und Deinstallation ließen eigene Dateien bestehen. Die gespeicherte FFmpeg-Auswahl wurde übernommen und ein absichtlich fehlendes ausgewähltes Werkzeug wurde gemeldet. Die installierte App bestand 16 Effekt-, 17 Video- und 45 Exportprüfungen. Nach dem Test waren Programmdatei und Deinstallationseintrag entfernt. Der Test umfasste die Installation mit vorhandenen Laufzeitkomponenten und ohne FFmpeg-Download.

Ein zweiter Test mit demselben Installer bestätigte den optionalen Download von FFmpeg 9.0.2 und dessen SHA-256-Prüfung. Installation, erneute Installation, Video-/Exportprüfungen und Deinstallation waren erfolgreich. Beide Tests liefen mit vorhandenen Microsoft-Laufzeitkomponenten. Die Ergebnisse stehen in `installer-validation-existing.json` und `installer-validation-download.json` im Kandidatenordner. Die für GitHub vorgesehenen Dateien sind lokal unter `artifacts/github/v0.1.0-beta.4` zusammengestellt.

## Lokale Paketabnahme vom 26.11.2026

Der Entwicklungsstand mit Vergleichsexport, Vorschauton und korrigiertem Effektwechsel wurde unter `artifacts/releases/20261126-093903-237` als lokaler Entwurf gepackt. Der Entwurf trägt die bestehende Versionskennung 0.1.0-beta.4. Alle drei SHA-256-Prüfsummen stimmen. Das portable Paket bestand in einem separaten Verzeichnis 302 Prüfungen mit FFmpeg 9.0.2, darunter 79 Exportprüfungen und 121 Sprachprüfungen. Eine vorhandene Windows-Installation wurde für die Prüfung nicht angetastet. Der Installationslauf auf einem frischen System steht für diesen Entwurf aus.

Ein separater Größenvergleich mit gleichem Setup-Rezept ergab 66.711.594 Byte mit gebündelter Laufzeit und 22.064.385 Byte mit externer .NET-Laufzeit. Die App der Messfassung bestand 16 Effektprüfungen mit der bereits installierten x64-Desktoplaufzeit 10.0.15. Die .NET-Prüfseite des schlanken Installers und die Nachinstallation einer fehlenden Laufzeit stehen aus. Die Messdatei ist für den Größenvergleich vorgesehen.

## Beta.5-Kandidat vom 26.11.2026

Der lokale Windows-x64-Installer mit gebündelter .NET-Laufzeit und NTSCRT 0.29.2 liegt mit portablem Paket und passendem Quellpaket unter `artifacts/releases/20261126-101828-991`. Alle drei SHA-256-Prüfsummen stimmen. Das isoliert gestartete portable Paket bestand 303 Prüfungen mit FFmpeg 9.0.2, darunter Vergleichsexport mit Ton und CRT Aperture ohne interne Verkleinerung. Die separat ausgeführten Setup-Hilfsprogramme erkannten die vorhandenen Microsoft-Laufzeiten und akzeptierten das FFmpeg-9.0.2-Paar. Ein Ordner ohne Medienwerkzeuge wurde abgelehnt.

Der Nutzer hat den Kandidaten am 26.11.2026 in der vorhandenen Windows-11-VM installiert, die App gestartet und den Hochkantclip als Video ausgegeben. Der Export mit „Wie Vorschau“ hatte 960 × 1708 Pixel. Die anschließende Deinstallation wurde vom Nutzer bestätigt.

Eine erneute Prüfung des entpackten Beta.5-Pakets mit separat bereitgestellten Testdaten bestand alle 216 Integrationsprüfungen. Der Vorschauton startete beim Basic-Look-Wechsel mit dem neu dargestellten Bild, und die Wiedergabe lief mit aktivem Audiotakt weiter. Der Exporttest prüfte für das Nebeneinander-MP4 beide Bildhälften, die gewählte Gesamtgröße und den erhaltenen Tonversatz der Quelle. Im jüngsten passenden Hochkant-Export im Austauschordner ließen sich alle 744 Bilder dekodieren. Kein Bild bestand zu mindestens 98 Prozent aus nahezu schwarzen Pixeln. Zwischen Sekunde 14 und 20 betrug der größte Sprung der mittleren Bildhelligkeit 5,73 auf einer Skala von 0 bis 255.

Am 26.11.2026 bestätigte der Nutzer den Setup-Durchlauf auf frisch eingerichtetem Windows 11 mit Installation aller benötigten Komponenten (Visual C++, DirectX und FFmpeg). Die App startete anschließend und öffnete den Hochkantclip. Beim Look „VHS auf Röhre“ meldete der Verarbeitungskern fehlende Compute-Shader. VirtualBox meldete für die laufende VM VBoxSVGA mit eingeschalteter 3D-Beschleunigung und installierten Gasterweiterungen. Die Effektprüfungen des Beta.5-Pakets liefen auf dem Entwicklungsrechner.

Der geprüfte Installer und das passende Quellpaket wurden am 26.11.2026 als [öffentliche Vorabversion](https://github.com/emgeka/tape-and-tube/releases/tag/v0.1.0-beta.5) veröffentlicht. Alle drei öffentlichen Downloads wurden anonym geladen und per SHA-256 geprüft.
