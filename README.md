# Modernes Programmieren und Testen – Übung 1

## Aufgabe 2 – Datentypen, Operatoren und Ausdrücke

Bearbeitet von Samuel

C# leitet bei einer Deklaration mit `var` den statischen Typ aus dem Ausdruck rechts vom Gleichheitszeichen ab. Der [DatatypeService](T1/Services/DatatypeService.cs) gibt den .NET-Typ über `GetType()` und den Wert über die Konsole aus. Zum Starten im Projektroot `dotnet run --project T1/T1.csproj` ausführen und im Menü `2` eingeben.

### a) Datentyp und Ergebnis der Zuweisungen

| Ausdruck | Datentyp | Ergebnis | Begründung |
| --- | --- | --- | --- |
| `var a = 4.987654321987654321;` | `double` (`System.Double`) | `4,987654321987654` | Ein Gleitkommaliteral ohne Suffix hat den Typ `double` mit 64 bit. Der Wert wird auf die verfügbare binäre Genauigkeit gerundet. |
| `var b = 3.14159265358f;` | `float` (`System.Single`) | `3,1415927` | Das Suffix `f` legt `float` mit 32 bit fest. Dessen geringere Genauigkeit führt zur gezeigten gerundeten Ausgabe. |
| `var c = 3.5m;` | `decimal` (`System.Decimal`) | `3,5` | Das Suffix `m` legt `decimal` fest. Der Wert 3,5 ist in diesem Typ exakt darstellbar. |
| `var d = 0xFeeL;` | `long` (`System.Int64`) | `4078` | `0x` kennzeichnet ein Hexadezimalliteral und `L` legt hier `long` fest. `0xFEE` entspricht 15 × 16² + 14 × 16 + 14 = 4078. |
| `var e = 347u;` | `uint` (`System.UInt32`) | `347` | Das Suffix `u` kennzeichnet ein vorzeichenloses Ganzzahlliteral. Da 347 in `uint` passt, wird dieser Typ verwendet. |
| `var f = 314159E-5F;` | `float` (`System.Single`) | `3,14159` | `E-5` steht für die Multiplikation mit 10⁻⁵. Das Suffix `F` legt `float` fest. |
| `var g = "B\bEngel\'";` | `string` (`System.String`) | `Engel'` (sichtbare Ausgabe) | Die doppelten Anführungszeichen kennzeichnen einen String. `\b` enthält ein Rückschrittzeichen. In der gezeigten Konsole setzt es den Cursor auf das `B` zurück, das durch das `E` überschrieben wird. `\'` ergibt ein Apostroph. |
| `var h = '\a';` | `char` (`System.Char`) | `\a` (U+0007, kein sichtbares Zeichen) | Die einfachen Anführungszeichen kennzeichnen ein Zeichenliteral. `\a` steht für das akustische Signalzeichen, das die Konsole gegebenenfalls als Signal ausgibt. |

### b) Datentyp und Ergebnis der Ausdrücke

| Variable | Ausdruck | Datentyp | Ergebnis | Begründung |
| --- | --- | --- | --- | --- |
| `ba` | `3 != 3 && 4 <= 7` | `bool` (`System.Boolean`) | `False` | `3 != 3` ergibt `false`. Durch die Kurzschlussauswertung von `&&` wird `4 <= 7` übersprungen. |
| `bb` | `87 / 4 + 21f` | `float` (`System.Single`) | `42` | `87 / 4` ist eine Ganzzahldivision und ergibt `21`. Bei der Addition mit `21f` wird das erste Ergebnis zu `float` konvertiert. |
| `bc` | `"Hallo Welt!"[6]` | `char` (`System.Char`) | `W` | Der Stringindex beginnt bei 0. Das Leerzeichen steht an Index 5, das `W` an Index 6. |
| `bd` | `"coder" + 4 + "ever"` | `string` (`System.String`) | `coder4ever` | Die Verkettung läuft von links nach rechts. Die Zahl `4` wird dabei als Text eingefügt. |
| `be` | `987654 * 12345` | `int` (`System.Int32`) als Typ der Multiplikation | **Fehler!** | Beide Literale haben den Typ `int`. Das zur Kompilierzeit berechnete Produkt 12.192.588.630 überschreitet `int.MaxValue` (2.147.483.647) und führt zu einem Compilerfehler (CS0220). Die Zeile ist im Programm auskommentiert. |
| `bf` | `424 + "You"` | `string` (`System.String`) | `424You` | Bei `+` mit einem String als Operand wird der andere Operand als Text angefügt. Hier steht `424` links von `You`. |
| `bg` | `4.0 * 37 % 7` | `double` (`System.Double`) | `1` | `*` und `%` haben denselben Vorrang und werden von links nach rechts ausgewertet. Wegen `4.0` wird mit `double` gerechnet. Das Produkt ist 148, und bei der Division durch 7 bleibt der Rest 1. |
| `bh` | `1 != 0 ? 3.0f : 2.7` | `double` (`System.Double`) | `3` | Die Bedingung ist wahr und wählt `3.0f`. Der Ergebnistyp des bedingten Ausdrucks ist `double`, da `float` implizit zu `double` konvertiert werden kann und der andere Zweig bereits `double` ist. |

### Konsolenausgabe

```text
--- Variable a ---
Datentyp: System.Double
Ergebnis: 4,987654321987654

--- Variable b ---
Datentyp: System.Single
Ergebnis: 3,1415927

--- Variable c ---
Datentyp: System.Decimal
Ergebnis: 3,5

--- Variable d ---
Datentyp: System.Int64
Ergebnis: 4078

--- Variable e ---
Datentyp: System.UInt32
Ergebnis: 347

--- Variable f ---
Datentyp: System.Single
Ergebnis: 3,14159

--- Variable g ---
Datentyp: System.String
Ergebnis: Engel'

--- Variable h ---
Datentyp: System.Char
Ergebnis:

--- Variable ba ---
Datentyp: System.Boolean
Ergebnis: False

--- Variable bb ---
Datentyp: System.Single
Ergebnis: 42

--- Variable bc ---
Datentyp: System.Char
Ergebnis: W

--- Variable bd ---
Datentyp: System.String
Ergebnis: coder4ever

--- Variable bf ---
Datentyp: System.String
Ergebnis: 424You

--- Variable bg ---
Datentyp: System.Double
Ergebnis: 1

--- Variable bh ---
Datentyp: System.Double
Ergebnis: 3
```

## Aufgabe 7 – Zahlen raten (4 Punkte)

Bearbeitet von Samuel

### Lösungsidee

Das Programm liest eine Untergrenze und eine Obergrenze ein und zieht daraus eine Zufallszahl. Solange der Tipp von der gesuchten Zahl abweicht, zeigt das Programm an, ob er zu klein oder zu groß ist, und fragt erneut nach. Bei einem Treffer gibt es die Erfolgsmeldung aus und beendet die Runde.

### a) Implementierung

Die Ausarbeitung bezieht sich auf Commit `7b29839` auf `feat/aufgabe-7`. In diesem Stand startet `dotnet run --project T1/T1.csproj` das Menü. Die Eingabe `numberguesser` öffnet das Spiel.

```csharp
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Security.Cryptography;
using System.Text;

namespace T1.Services
{
    internal class NumberGuesserService
    {
        public void StartNumberGuesser()
        {
            int min = requestNumber("min");
            int max = requestNumber("max");
            int ratezahl = Random.Shared.Next(min, max++);
            int eingabe = requestNumber("geratene");
            while (eingabe != ratezahl)
            {
                if(eingabe < ratezahl)
                {
                    Console.WriteLine("zu klein");
                } else
                {
                    Console.WriteLine("zu groß");
                }
                eingabe = requestNumber("geratene");
            }
            Console.WriteLine("Richtiiiiig!!!");
        }

        private int requestNumber(string input)
        {
            Console.WriteLine("gib die " + input + " Nummer an.");
            try
            {
                return Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Gib eine Gültige Nummer an.");
                return requestNumber(input);
            }
        }
    }
}
```

`Random.Shared.Next(min, max++)` erhält den ursprünglichen Wert von `max` als exklusive Obergrenze. Bei `min < max` kann die gezogene Zahl daher zwischen `min` und `max - 1` liegen. Lokal wird `max` durch den Postinkrementoperator anschließend um 1 erhöht. Die Testläufe verwenden aufeinanderfolgende Grenzen, damit jeweils genau eine Zahl gezogen werden kann. Die Implementierung setzt voraus, dass die Untergrenze höchstens so groß ist wie die Obergrenze. Bei vertauschten Grenzen bricht `Random.Next` mit einer Ausnahme ab.

### b) Testläufe



#### Testlauf 1 – Hinweise und Spielende


![Aufgezeichnete Konsolenausgabe des ersten Testlaufs](docs/aufgabe-7/testlauf-1.png)

#### Testlauf 2 – Ungültige Eingabe und negative Zahl


![Aufgezeichnete Konsolenausgabe des zweiten Testlaufs](docs/aufgabe-7/testlauf-2.png)

