# Kassensystem für ein Café (VB.NET, Oracle)

**Projektseite mit Prototyp zum Ausprobieren:** https://tbayrem.github.io/kassensystem-cafe-vbnet/

Desktop-Kassensystem für ein Café mit Verkäufer-Anmeldung, Produktverwaltung, Verkauf am Touchscreen, Rechnungsdruck und Umsatzstatistiken. Entstanden als Teamprojekt im Modul *Bases de données et développement* der Licence in Wirtschaftsinformatik (ISG Tunis, 2. Studienjahr, 2014) gemeinsam mit Mohamed Najjar.

*English: Point-of-sale desktop application for a coffee shop built with VB.NET Windows Forms and an Oracle database: seller login, product management, touch-friendly sales screen with a virtual keyboard, invoice printing and sales statistics.*

## Funktionen

| Bereich | Umsetzung |
|---|---|
| Anmeldung | Benutzername und Passwort je Verkäufer, Admin mit erweiterten Rechten, Bildschirmtastatur für Touch-Kassen |
| Stammdaten | Verkäufer und Produkte anlegen, ändern, löschen und auflisten (Kategorien Hot Drinks, Ice Drinks, Smoothies, Pastries) |
| Verkauf | Produktkacheln mit Bild, Preis und Bestand, Warenkorb als Tabelle, Summe Verkaufs- und Einkaufspreis |
| Lager | Bestand wird beim Verkauf abgebucht, Warnhinweis ab 10 Stück oder weniger |
| Rechnung | Rechnung mit Nummer, Datum und Summen als RDLC-Bericht |
| Statistik | Umsatz je Verkäufer, Verkäufe je Monat, Gewinn je Monat und je Jahr als Diagramme (ReportViewer) |

## Aufbau

- `src/Projet_Final/` – Windows-Forms-Projekt (Visual Studio 2013, .NET Framework)
- `DataSet_coffe.xsd` – typisierte DataSets und TableAdapter für die Tabellen `VENDEUR`, `PRODUIT`, `VENTE`, `FACTURE`
- `*.rdlc` – Berichte für Rechnung und Statistiken
- `docs/` – Projektseite mit Browser-Prototyp; `docs/original/` enthält den französischen Bericht zur Bedienoberfläche

## Starten

1. Oracle XE mit den vier Tabellen anlegen
2. In `App.config` Benutzer und Passwort der Datenbank eintragen (Platzhalter `DEIN_BENUTZER`, `DEIN_PASSWORT`)
3. Produktbilder in einen Ordner `img` neben die `.exe` legen (`<Produkt-ID>.jpg`); die Originalbilder sind nicht im Repository
4. `Projet_Final.sln` in Visual Studio öffnen und starten

## Rückblick

Das Projekt war mein erster vollständiger Durchlauf von Datenbankentwurf bis Oberfläche. Heute würde ich einiges anders machen:

- Passwörter nur als Hash speichern und die Anmeldung über eine Abfrage statt über eine Schleife über alle Verkäufer prüfen
- Verkauf, Bestandsbuchung und Rechnung in **einer** Datenbanktransaktion schreiben
- Geschäftslogik aus den Formularen in eigene Klassen auslagern, damit sie testbar wird

## Bereinigung 2026

- Projekt aus dem ZIP-Archiv entpackt, kompilierte Dateien (`bin`, `obj`, `.suo`) entfernt
- Zugangsdaten der Datenbank und lokale Pfade durch Platzhalter ersetzt
- Fremdes Logo und Produktfotos entfernt
- README, Projektseite und Prototyp ergänzt
