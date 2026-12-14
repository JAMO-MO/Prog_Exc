**Modernes Programmieren & Testen**

# Übung 1 – Ausarbeitung

WS 2026 · Abgabe bis 14. Dezember 2026, 23:59

Team: Jakob Moser, Samuel Gorbach, Florian Gorbach

### Übersicht

| **Aufgabe** | **Thema** | **Punkte** | **Bearbeitet von** |
| --- | --- | --- | --- |
| 2 | Datentypen, Operatoren und Ausdrücke | 4 | Samuel |
| 3 | Boolesche Ausdrücke | 2 | Florian |
| 4 | Code lesen | 2 | Florian |
| 5 | Code lesen und Schreibtischtest: Turmrechnen | 4 | Jakob |
| 6 | Countdown (Live-Demo) | 1 | Jakob |
| 7 | Zahlen raten: Implementierung, Testläufe und Debuggen | 4 | Samuel |
| 8 | Zahlen raten: Erweiterung | 1 | Samuel |
| 9 | Lizenzrechner | 2 | Florian |

*Die Theorieaufgabe 1 (Zusatzpunkte) wird als eigene Foliendatei abgegeben und ist nicht Teil dieses Dokuments.*

## Aufgabe 2: Datentypen, Operatoren und Ausdrücke (4 Punkte)

Bearbeitet von: Samuel

C# leitet bei einer Deklaration mit `var` den statischen Typ aus dem Ausdruck rechts vom Gleichheitszeichen ab. Der [DatatypeService](T1/Services/DatatypeService.cs) gibt den .NET-Typ über `GetType()` und den Wert über die Konsole aus. Zum Starten im Projektroot `dotnet run --project T1/T1.csproj` ausführen und im Menü `2` eingeben.

### a) Datentyp und Ergebnis der Zuweisungen

| **Ausdruck** | **Datentyp** | **Ergebnis** | **Begründung** |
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

| **Variable** | **Ausdruck** | **Datentyp** | **Ergebnis** | **Begründung** |
| --- | --- | --- | --- | --- |
| `ba` | `3 != 3 && 4 <= 7` | `bool` (`System.Boolean`) | `False` | `3 != 3` ergibt `false`. Durch die Kurzschlussauswertung von `&&` wird `4 <= 7` übersprungen. |
| `bb` | `87 / 4 + 21f` | `float` (`System.Single`) | `42` | `87 / 4` ist eine Ganzzahldivision und ergibt `21`. Bei der Addition mit `21f` wird das erste Ergebnis zu `float` konvertiert. |
| `bc` | `"Hallo Welt!"[6]` | `char` (`System.Char`) | `W` | Der Stringindex beginnt bei 0. Das Leerzeichen steht an Index 5, das `W` an Index 6. |
| `bd` | `"coder" + 4 + "ever"` | `string` (`System.String`) | `coder4ever` | Die Verkettung läuft von links nach rechts. Die Zahl `4` wird dabei als Text eingefügt. |
| `be` | `987654 * 12345` | `int` (`System.Int32`) als Typ der Multiplikation | **Fehler!** | Beide Literale haben den Typ `int`. Das zur Kompilierzeit berechnete Produkt 12.192.588.630 überschreitet `int.MaxValue` (2.147.483.647) und führt zu einem Compilerfehler (CS0220). Die Zeile ist im Programm auskommentiert. |
| `bf` | `424 + "You"` | `string` (`System.String`) | `424You` | Bei `+` mit einem String als Operand wird der andere Operand als Text angefügt. Hier steht `424` links von `You`. |
| `bg` | `4.0 * 37 % 7` | `double` (`System.Double`) | `1` | `*` und `%` haben denselben Vorrang und werden von links nach rechts ausgewertet. Wegen `4.0` wird mit `double` gerechnet. Das Produkt ist 148, und bei der Division durch 7 bleibt der Rest 1. |
| `bh` | `1 != 0 ? 3.0f : 2.7` | `double` (`System.Double`) | `3` | Die Bedingung ist wahr und wählt `3.0f`. Der Ergebnistyp des bedingten Ausdrucks ist `double`, da `float` implizit zu `double` konvertiert werden kann und der andere Zweig bereits `double` ist. |

### Konsolen-Output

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

### Source Code

**DatatypeService.cs**

```csharp
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace T1.Services
{
    internal class DatatypeService
    {
        public void startDatatype()
        {
            var a = 4.987654321987654321;
            var b = 3.14159265358f;
            var c = 3.5m;
            var d = 0xFeeL;
            var e = 347u;
            var f = 314159E-5F;
            var g = "B\bEngel\'";
            var h = '\a';

            printVariable(a, nameof(a));
            printVariable(b, nameof(b));
            printVariable(c, nameof(c));
            printVariable(d, nameof(d));
            printVariable(e, nameof(e));
            printVariable(f, nameof(f));
            printVariable(g, nameof(g));
            printVariable(h, nameof(h));

            var ba = 3 != 3 && 4 <= 7;
            var bb = 87 / 4 + 21f;
            var bc = "Hallo Welt!"[6];
            var bd = "coder" + 4 + "ever";
            //var be = 987654 * 12345;
            var bf = 424 + "You";
            var bg = 4.0 * 37 % 7;
            var bh = 1 != 0 ? 3.0f : 2.7;

            printVariable(ba, nameof(ba));
            printVariable(bb, nameof(bb));
            printVariable(bc, nameof(bc));
            printVariable(bd, nameof(bd));
            //printVariable(be, nameof(be));
            printVariable(bf, nameof(bf));
            printVariable(bg, nameof(bg));
            printVariable(bh, nameof(bh));

        }

        private void printVariable(Object o, String c)
        {
            Console.WriteLine();
            Console.WriteLine("--- Variable " + c + " ---");
            Console.WriteLine("Datentyp: " + o.GetType());
            Console.WriteLine("Ergebnis: " + o);
        }
    }
}
```

## Aufgabe 3: Boolesche Ausdrücke (2 Punkte)

Bearbeitet von: Florian

**Initialbelegung der Variablen**

```csharp
int a = 9;
string b = "Hallo Welt";
int c = 3;
bool d = false;
bool e = true;
bool f = false;
```

### Ergebnisse

Syntaktisch inkorrekte Ausdrücke werden mit „Fehler!“ gekennzeichnet.

| **Ausdruck** | **Ergebnis** | **Begründung** |
| --- | --- | --- |
| a != 2 %% c < 4 | Fehler! | %% ist kein gültiger C#-Operator. |
| a++ - --c == a - ++c | True | Links: 9 − 2 = 7; rechts nach den Änderungen: 10 − 3 = 7. |
| b[2] == b[7] | False | b[2] ist 'l', b[7] ist 'e'. |
| b >= 10 && !d | Fehler! | string und int können hier nicht mit >= verglichen werden. |
| a >= "7" && !d | Fehler! | int und string können hier nicht mit >= verglichen werden. |
| b[1] == "a" | Fehler! | b[1] ist char; "a" ist string. Die Typen passen nicht zusammen. |
| e && d \|\| !f | True | && wird vor \|\| ausgewertet: (true && false) \|\| true. |
| !d \|\| f && e | True | && wird vor \|\| ausgewertet: true \|\| (false && true). |

## Aufgabe 4: Code lesen (2 Punkte)

Bearbeitet von: Florian

**Gegebener Code**

```csharp
int num = 103;
Console.Write("Result = ");
do
{
    Console.WriteLine("{0}", num % 2);
    num = num / 2;
} while (num != 0);
```

### Schreibtischtest

| **num** | **num % 2** | **num = num / 2** | **num != 0** | **Ausgabe** |
| --- | --- | --- | --- | --- |
| 103 | 1 | 51 | true | 1 |
| 51 | 1 | 25 | true | 1 |
| 25 | 1 | 12 | true | 1 |
| 12 | 0 | 6 | true | 0 |
| 6 | 0 | 3 | true | 0 |
| 3 | 1 | 1 | true | 1 |
| 1 | 1 | 0 | false | 1 |

Nach dem siebten Durchlauf ist num = 0. Die Bedingung num != 0 ist damit false und die Schleife endet.

### Ausgabe des Programms

```text
Result = 1
1
1
0
0
1
1
```

## Aufgabe 5: Code lesen und Schreibtischtest: Turmrechnen (4 Punkte)

Bearbeitet von: Jakob

**Gegebener Code**

```csharp
Console.WriteLine(" ---- Turmrechnen ----- ");
try
{
    Console.Write("Bitte geben Sie die Basiszahl ein: ");
    int zahl = Convert.ToInt32(Console.ReadLine());
    Console.Write("Bitte geben Sie die Höhe ein: ");
    int grenze = Convert.ToInt32(Console.ReadLine());
    for (int i = 2; i <= grenze; i++)
    {
        Console.WriteLine($" {zahl} * {i} = {zahl *= i} ");
    }
    for (int i = 2; i <= grenze; i++)
    {
        Console.WriteLine($" {zahl} / {i} = {zahl /= i} ");
    }
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
}
```

### a) Schreibtischtests

Vor den Schleifen erscheinen bei jedem Lauf die Überschrift und die beiden Eingabeaufforderungen.

#### Basiszahl 2, Höhe 10

Zuweisungen am Anfang: zahl = 2, grenze = 10

**Erste Schleife (Multiplikation)**

| **i** | **i <= grenze** | **zahl vorher** | **Zuweisung** | **zahl nachher** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- |
| 2 | true | 2 | zahl *= 2 | 4 | 2 * 2 = 4 |
| 3 | true | 4 | zahl *= 3 | 12 | 4 * 3 = 12 |
| 4 | true | 12 | zahl *= 4 | 48 | 12 * 4 = 48 |
| 5 | true | 48 | zahl *= 5 | 240 | 48 * 5 = 240 |
| 6 | true | 240 | zahl *= 6 | 1440 | 240 * 6 = 1440 |
| 7 | true | 1440 | zahl *= 7 | 10080 | 1440 * 7 = 10080 |
| 8 | true | 10080 | zahl *= 8 | 80640 | 10080 * 8 = 80640 |
| 9 | true | 80640 | zahl *= 9 | 725760 | 80640 * 9 = 725760 |
| 10 | true | 725760 | zahl *= 10 | 7257600 | 725760 * 10 = 7257600 |
| 11 | false | 7257600 | Schleife endet | 7257600 | keine |

**Zweite Schleife (Division)**

| **i** | **i <= grenze** | **zahl vorher** | **Zuweisung** | **zahl nachher** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- |
| 2 | true | 7257600 | zahl /= 2 | 3628800 | 7257600 / 2 = 3628800 |
| 3 | true | 3628800 | zahl /= 3 | 1209600 | 3628800 / 3 = 1209600 |
| 4 | true | 1209600 | zahl /= 4 | 302400 | 1209600 / 4 = 302400 |
| 5 | true | 302400 | zahl /= 5 | 60480 | 302400 / 5 = 60480 |
| 6 | true | 60480 | zahl /= 6 | 10080 | 60480 / 6 = 10080 |
| 7 | true | 10080 | zahl /= 7 | 1440 | 10080 / 7 = 1440 |
| 8 | true | 1440 | zahl /= 8 | 180 | 1440 / 8 = 180 |
| 9 | true | 180 | zahl /= 9 | 20 | 180 / 9 = 20 |
| 10 | true | 20 | zahl /= 10 | 2 | 20 / 10 = 2 |
| 11 | false | 2 | Schleife endet | 2 | keine |

Am Ende steht wieder die Basiszahl 2, weil die zweite Schleife jede Multiplikation der ersten rückgängig macht.

#### Basiszahl 2, Höhe -1

Zuweisungen am Anfang: zahl = 2, grenze = -1

| **Schleife** | **i** | **i <= grenze** | **Zuweisung** | **zahl** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- |
| Erste | 2 | false (2 <= -1) | keine | 2 | keine |
| Zweite | 2 | false (2 <= -1) | keine | 2 | keine |

Beide Schleifen werden nie betreten. Das Programm gibt nur die Überschrift und die Eingabeaufforderungen aus und endet ohne Fehler.

#### Basiszahl -4, Höhe 2

Zuweisungen am Anfang: zahl = -4, grenze = 2

**Erste Schleife (Multiplikation)**

| **i** | **i <= grenze** | **zahl vorher** | **Zuweisung** | **zahl nachher** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- |
| 2 | true | -4 | zahl *= 2 | -8 | -4 * 2 = -8 |
| 3 | false | -8 | Schleife endet | -8 | keine |

**Zweite Schleife (Division)**

| **i** | **i <= grenze** | **zahl vorher** | **Zuweisung** | **zahl nachher** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- |
| 2 | true | -8 | zahl /= 2 | -4 | -8 / 2 = -4 |
| 3 | false | -4 | Schleife endet | -4 | keine |

#### Basiszahl -4, Höhe 1

Zuweisungen am Anfang: zahl = -4, grenze = 1

| **Schleife** | **i** | **i <= grenze** | **Zuweisung** | **zahl** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- |
| Erste | 2 | false (2 <= 1) | keine | -4 | keine |
| Zweite | 2 | false (2 <= 1) | keine | -4 | keine |

Auch hier laufen beide Schleifen nicht, weil i bei 2 startet und die Höhe kleiner ist.

### b) Notwendigkeit von try und catch

Der try-catch Block ist notwendig, weil Convert.ToInt32 die Benutzereingabe in eine ganze Zahl umwandelt, dabei können leicht Fehler passieren.

Fehler:

Keine gültige Zahl (abc, oder leere Eingabe): **FormatException**

Zu große oder kleine Zahl **(zahl < -2.147.483.648, zahl > 2.147.483.647)**: **OverflowException**

Ohne Error handling würde das Programm an dieser Stelle abstürzen. Der Catch Block aber fängt die Exception ab, gibt eine Fehlermeldung aus und sorgt dafür, dass das Programm kontrolliert endet, ohne mit ungültigen Werten weiterzurechnen.

## Aufgabe 6: Countdown (1 Punkt, Live-Demo)

Bearbeitet von: Jakob

### Lösungsidee

Der Startwert wird eingelesen und mit IsValid() geprüft, ob er größer als 0 ist. Ist er gültig, zählt eine do-while-Schleife in Einerschritten herunter und gibt jeden Schritt aus, weil laut Flussdiagramm zuerst abgezogen und erst danach die Bedingung geprüft wird. Nach der Schleife werden der Endwert 0 und „Countdown finished!“ ausgegeben. Bei einem Wert kleiner oder gleich 0 wird stattdessen „Invalid Countdown!“ ausgegeben.

### Source Code

**CountdownService.cs**

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace T1.Services
{

    internal class CountdownService
    {
        // ---------- User Input Metods ----------
        public int ReadStartValue()
        {
            Console.WriteLine("Enter start value for contdown: ");
            return Convert.ToInt32(Console.ReadLine());
        }


        // ---------- Logic Methods ----------
        public bool IsValid(int cntdown)
        {
            return cntdown > 0;
        }

        public void StartCountdown()
        {
            int cntdwn = ReadStartValue();

            if (IsValid(cntdwn))
            {
                do
                {
                    Console.WriteLine("Countdown: " + cntdwn);
                    cntdwn -= 1;
                } while (cntdwn > 0);

                Console.WriteLine("Countdown: " + cntdwn);
                Console.WriteLine("Countdown finished!");
            }
            else
            {
                Console.WriteLine("Invalid Countdown!");
            }
        }
    }
}
```

### Testfälle

| **Eingabe** | **Erwartete Ausgabe** | **Tatsächliche Ausgabe** |
| --- | --- | --- |
| 10 | Countdown: 10 bis Countdown: 0, danach „Countdown finished!“ | wie erwartet |
| -5 | „Invalid Countdown!“ | wie erwartet |

### Konsolen-Output

**Testlauf 1: gültiger Startwert (Eingabe 10)**

```text
--- Select a project ---
Task [2] Datatypes, Operators and Expressions
Task [6] Countdown
Task [7] and [8] NumberGuesser
Task [9] LicenceCalculator
Enter project name or number: 6
Enter start value for contdown:
10
Countdown: 10
Countdown: 9
Countdown: 8
Countdown: 7
Countdown: 6
Countdown: 5
Countdown: 4
Countdown: 3
Countdown: 2
Countdown: 1
Countdown: 0
Countdown finished!
```

**Testlauf 2: ungültiger Startwert (Eingabe -5)**

```text
--- Select a project ---
Task [2] Datatypes, Operators and Expressions
Task [6] Countdown
Task [7] and [8] NumberGuesser
Task [9] LicenceCalculator
Enter project name or number: 6
Enter start value for contdown:
-5
Invalid Countdown!
```

### Annahmen

- Die Meldungen werden auf Englisch ausgegeben: „Invalid Countdown!“ entspricht „Ungültiger Countdown“ aus dem Flussdiagramm, „Countdown finished!“ entspricht „Countdown abgelaufen!“.
- Abweichend vom Flussdiagramm wird der Wert von cntdwn bei jedem Schritt ausgegeben, einschließlich des Endwerts 0. Die Angabe erlaubt das ausdrücklich.
- Es wird eine ganze Zahl eingegeben. Andere Eingaben (z. B. Text) werden nicht abgefangen.
- Das Programm wurde manuell mit den dokumentierten Eingaben getestet. Auf einen automatisierten Testtreiber wurde verzichtet.

## Aufgabe 7: Zahlen raten (4 Punkte)

Bearbeitet von: Samuel

### Lösungsidee

Das Programm liest eine Untergrenze und eine Obergrenze ein und zieht daraus eine Zufallszahl. Solange der Tipp von der gesuchten Zahl abweicht, zeigt das Programm an, ob er zu klein oder zu groß ist, und fragt erneut nach. Bei einem Treffer gibt es die Erfolgsmeldung aus und beendet die Runde.

### a) Source Code

Das Spiel ist in der Klasse NumberGuesserService umgesetzt. `dotnet run --project T1/T1.csproj` startet das Menü, die Eingabe `7` oder `numberguesser` öffnet das Spiel. Die Klasse enthält bereits die Erweiterung aus Aufgabe 8 (Versuchszähler und Beenden mit `q`), weil beide Aufgaben in einer gemeinsamen Lösung umgesetzt sind.

**NumberGuesserService.cs**

```csharp
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq.Expressions;
using System.Reflection.Metadata;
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
            int eingabe = requestNumber("geratene");
            while (true)
            {
                int counter = 1;
                int ratezahl = Random.Shared.Next(min, max++);
                while (eingabe != ratezahl)
                {
                    counter++;
                    if (eingabe < ratezahl)
                    {
                        Console.WriteLine("zu klein");
                    }
                    else
                    {
                        Console.WriteLine("zu groß");
                    }
                    eingabe = requestNumber("geratene");
                }
                Console.WriteLine("Richtiiiiig!!!");
                Console.WriteLine("du hast " + counter + " Versuche gebraucht.");
                Console.WriteLine("Gib eine neue Zahl ein oder drück \"q\", um das Spiel zu beenden.");
                var s = Console.ReadLine();
                if (s == "q")
                {
                    break;
                }
                else if (int.TryParse(s, out eingabe))
                { }
                else
                {
                    Console.WriteLine("ungültige Eingabe. Tschüdldü");
                    break;
                }
            }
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

`Random.Shared.Next(min, max++)` erhält den aktuellen Wert von `max` als exklusive Obergrenze. Bei `min < max` liegt die gezogene Zahl in der ersten Runde daher zwischen `min` und `max - 1`. Durch den Postinkrementoperator wird `max` anschließend um 1 erhöht, sodass die Obergrenze mit jeder weiteren Runde um 1 wächst.

### b) Testläufe

#### Testlauf 1 – Zu große Tipps und Treffer an der Untergrenze

Der Bereich ist 1 bis 50. Die Tipps 25, 12, 10, 5 und 2 sind jeweils zu groß, der sechste Tipp 1 ist richtig. Der Lauf zeigt den Hinweis „zu groß“ bei jedem Fehlversuch, dass auch die Untergrenze selbst gezogen werden kann, und die Ausgabe der Versuchsanzahl 6.

![Aufgezeichnete Konsolenausgabe des ersten Testlaufs](docs/aufgabe-7/testlauf-1.png)

#### Testlauf 2 – Beide Hinweise

Der Ausschnitt beginnt beim ersten Tipp. Die Tipps 25 und 5 sind zu groß, der Tipp 1 ist zu klein, der vierte Tipp 2 ist richtig. Der Lauf zeigt beide Hinweise („zu groß“ und „zu klein“) und die Ausgabe der Versuchsanzahl 4.

![Aufgezeichnete Konsolenausgabe des zweiten Testlaufs](docs/aufgabe-7/testlauf-2.png)

### c) Testlauf im Debug-Modus

Die Tabelle zeigt die schrittweise Zuweisung der lokalen Variablen für den Ablauf aus Testlauf 1 (min = 1, max = 50, gezogene Zahl 1).

| **Schritt** | **min** | **max** | **ratezahl** | **eingabe** | **counter** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- | --- |
| Eingabe von min | 1 | – | – | – | – | gib die min Nummer an. |
| Eingabe von max | 1 | 50 | – | – | – | gib die max Nummer an. |
| Eingabe des ersten Tipps | 1 | 50 | – | 25 | – | gib die geratene Nummer an. |
| Start der Runde | 1 | 51 | 1 | 25 | 1 | – |
| 1. Durchlauf (25 != 1) | 1 | 51 | 1 | 12 | 2 | zu groß |
| 2. Durchlauf (12 != 1) | 1 | 51 | 1 | 10 | 3 | zu groß |
| 3. Durchlauf (10 != 1) | 1 | 51 | 1 | 5 | 4 | zu groß |
| 4. Durchlauf (5 != 1) | 1 | 51 | 1 | 2 | 5 | zu groß |
| 5. Durchlauf (2 != 1) | 1 | 51 | 1 | 1 | 6 | zu groß |
| Schleife endet (1 == 1) | 1 | 51 | 1 | 1 | 6 | Richtiiiiig!!! du hast 6 Versuche gebraucht. |

In jedem Durchlauf wird zuerst counter erhöht, dann der Hinweis ausgegeben und danach der nächste Tipp in eingabe eingelesen. Der Wert von max ist nach dem Ziehen der Zufallszahl 51, weil der Postinkrementoperator erst nach der Übergabe an Random.Shared.Next wirkt.

> [Screenshot des Debuggers mit den lokalen Variablen hier einfügen]

### Annahmen

- Die Untergrenze ist höchstens so groß wie die Obergrenze. Bei vertauschten Grenzen bricht Random.Next mit einer Ausnahme ab.
- Ungültige Eingaben bei den Zahlenabfragen werden abgefangen und erneut abgefragt.
- Die Hinweise beziehen sich auf den Tipp: „zu klein“ bedeutet, dass die zu ratende Zahl größer ist, „zu groß“ bedeutet, dass sie kleiner ist.
- Das Programm wurde manuell mit den dokumentierten Testläufen getestet. Auf einen automatisierten Testtreiber wurde verzichtet.

## Aufgabe 8: Zahlen raten: Erweiterung (1 Punkt)

Bearbeitet von: Samuel

### Lösungsidee

Ein Zähler startet in jeder Runde bei 1 und wird bei jedem falschen Tipp um 1 erhöht, sodass nach dem Treffer die Anzahl der benötigten Versuche ausgegeben werden kann. Die Spielrunde liegt in einer äußeren Endlosschleife: Nach dem Treffer beendet die Eingabe q das Spiel mit break, eine eingegebene Zahl startet eine neue Runde mit neuer Zufallszahl und zählt als deren erster Tipp.

### a) Source Code

Die Erweiterung ist nicht als getrennte Kopie, sondern direkt in NumberGuesserService umgesetzt. Der vollständige Code steht bei Aufgabe 7 a). Der folgende Ausschnitt aus StartNumberGuesser zeigt die äußere Schleife mit dem Versuchszähler und der Abfrage nach dem Treffer.

```csharp
while (true)
{
    int counter = 1;
    int ratezahl = Random.Shared.Next(min, max++);
    while (eingabe != ratezahl)
    {
        counter++;
        if (eingabe < ratezahl)
        {
            Console.WriteLine("zu klein");
        }
        else
        {
            Console.WriteLine("zu groß");
        }
        eingabe = requestNumber("geratene");
    }
    Console.WriteLine("Richtiiiiig!!!");
    Console.WriteLine("du hast " + counter + " Versuche gebraucht.");
    Console.WriteLine("Gib eine neue Zahl ein oder drück \"q\", um das Spiel zu beenden.");
    var s = Console.ReadLine();
    if (s == "q")
    {
        break;
    }
    else if (int.TryParse(s, out eingabe))
    { }
    else
    {
        Console.WriteLine("ungültige Eingabe. Tschüdldü");
        break;
    }
}
```

### b) Testläufe

#### Testlauf 1 – Beenden mit q

Nach dem Erraten wird q eingegeben. Erwartet wird, dass die Anzahl der Versuche ausgegeben wird und das Programm ohne weitere Abfrage endet.

> [Screenshot von Testlauf 1 hier einfügen]

#### Testlauf 2 – Neue Runde

Nach dem Erraten wird statt q eine Zahl eingegeben. Erwartet wird eine neue Runde mit neuer Zufallszahl, in der die eingegebene Zahl als erster Tipp zählt und der Zähler wieder bei 1 beginnt.

> [Screenshot von Testlauf 2 hier einfügen]

### Annahmen

- Aufgabe 7 und Aufgabe 8 sind in einer gemeinsamen Klasse umgesetzt und werden über denselben Menüpunkt gestartet.
- Abweichend von der Angabe startet nur eine eingegebene Zahl eine neue Runde. Jede andere Eingabe außer q beendet das Spiel mit der Meldung „ungültige Eingabe. Tschüdldü“.
- Die Obergrenze des Zahlenbereichs wächst mit jeder weiteren Runde um 1 (siehe Aufgabe 7 a).

## Aufgabe 9: Lizenzrechner (2 Punkte)

Bearbeitet von: Florian

### Lösungsidee

Nach Eingabe der Benutzeranzahl soll durch eine if else Konstruktion die Rabatthöhe bestimmt werden. Anschließend wird der Gesamtpreis mit Lizenzkosten \* Benutzeranzahl berechnet und der Rabatt davon abgezogen.

### a) Source Code

**LicenceCalculatorService.cs**

```csharp
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace T1.Services
{
    internal class LicenceCalculatorService
    {
        public void StartLicenceCalculator()
        {
            int userCount = 0;
            const decimal licencePrice = 4.99M;
            decimal fullPrice = 0;
            decimal discountPercent = 0;
            decimal discountSum = 0;
            decimal endPrice = 0;

            Console.WriteLine("Enter amount of Users: ");
            userCount = Convert.ToInt32(Console.ReadLine());

            fullPrice = userCount * licencePrice;

            if(userCount > 14)
            {
                discountPercent = 10;
            }
            else if (userCount > 4)
            {
                discountPercent = 5;
            }
            else
            {
                discountPercent = 0;
            }
            discountSum = (fullPrice / 100) * discountPercent;
            endPrice = fullPrice - discountSum;
            Console.WriteLine("--LicenceCalculator--");
            Console.WriteLine("User Count: " + userCount);
            Console.WriteLine("By Having " + userCount +" Users, you are granted a discount of " + discountPercent +"%");
            Console.WriteLine("Discount amount: " + discountSum.ToString("F2") + " EUR");
            Console.WriteLine("The costs of the licences will be: "+ endPrice.ToString("F2") +" EUR");
        }
    }
}
```

### b) Testfälle

Die Tabelle zeigt die erwarteten Ausgaben für die Grenzwerte der Rabattstufen.

| **Anzahl User** | **Rabatt in %** | **Rabattbetrag (EUR)** | **Endpreis (EUR)** |
| --- | --- | --- | --- |
| 1 | 0 | 0,00 | 4,99 |
| 4 | 0 | 0,00 | 19,96 |
| 5 | 5 | 1,25 | 23,70 |
| 14 | 5 | 3,49 | 66,37 |
| 15 | 10 | 7,49 | 67,37 |

### Konsolen-Output

**Beispiellauf mit 5 Usern**

```text
--- Select a project ---
Task [2] Datatypes, Operators and Expressions
Task [6] Countdown
Task [7] and [8] NumberGuesser
Task [9] LicenceCalculator
Enter project name or number: 9
Enter amount of Users:
5
--LicenceCalculator--
User Count: 5
By Having 5 Users, you are granted a discount of 5%
Discount amount: 1,25 EUR
The costs of the licences will be: 23,70 EUR
```

### Annahmen

- Es wird eine positive ganze Zahl eingegeben. Andere Eingaben werden nicht abgefangen.
- Die Rabattstufen sind: bis 4 User kein Rabatt, 5 bis 14 User 5 %, ab 15 User 10 %.
- Die Ausgaben erfolgen auf Englisch. Das Dezimaltrennzeichen richtet sich nach der Systemsprache, hier ein Komma.
- Das Programm wurde manuell getestet. Auf einen automatisierten Testtreiber wurde verzichtet.

## Anhang: Program.cs

Program.cs zeigt das Menü und startet die gewählte Aufgabe. Gestartet wird das Programm im Projektroot mit `dotnet run --project T1/T1.csproj`.

```csharp
using T1.Services;
using T1.Tests;

// ---------- Service Instances ----------
CountdownService countdownService = new CountdownService();
NumberGuesserService numberGuesserService = new NumberGuesserService();
LicenceCalculatorService licenceService = new LicenceCalculatorService();
DatatypeService datatypeService = new DatatypeService();

// ---------- Test Instances ----------

// ---------- Quick Menu ----------
Console.WriteLine("--- Select a project ---");
Console.WriteLine("Task [2] Datatypes, Operators and Expressions");
Console.WriteLine("Task [6] Countdown");
Console.WriteLine("Task [7] and [8] NumberGuesser");
Console.WriteLine("Task [9] LicenceCalculator");
Console.Write("Enter project name or number: ");
string project = (Console.ReadLine() ?? "").Trim().ToLower();

switch (project)
{
    case "2":
        datatypeService.startDatatype();
        break;
    case "countdown":
    case "6": 
        countdownService.StartCountdown(); 
        break;
    case "numberguesser": 
    case "7":
        numberGuesserService.StartNumberGuesser(); 
        break;
    case "licencecalculator":
    case "9":
        licenceService.StartLicenceCalculator(); 
        break;
    default: 
        Console.WriteLine("Invalid project name."); 
        break;
}
```