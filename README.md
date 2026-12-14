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

*Graue Texte in eckigen Klammern sind Platzhalter und werden durch den eigenen Inhalt ersetzt.*

*Die Theorieaufgabe 1 (Zusatzpunkte) wird als eigene Foliendatei abgegeben und ist nicht Teil dieses Dokuments.*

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
| 1 | 1 | 0 | true | 1 |
| 0 | 0 | 0 | false | - |

### Ausgabe des Programms

```text
Result = 
1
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

Der try-catch Block ist notwendig, weil Conver.ToInt32 die Benutzereingabe in eine ganze Zahl umwandelt, dabei können leicht Fehler passieren.

Fehler:

Keine gültige Zahl (abc, oder leere Eingabe): **FormatException**

Zu große oder kleine Zahl **(zahl < -2.147.483.648, zahl > 2.147.483.648)**: **OverflowException**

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
[1] Countdown
[2] NumberGuesser
[3] LicenceCalculator
Enter project name or number: 1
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
[1] Countdown
[2] NumberGuesser
[3] LicenceCalculator
Enter project name or number: 1
Enter start value for contdown:
-5
Invalid Countdown!
```

### Annahmen

- Die Meldungen werden auf Englisch ausgegeben: „Invalid Countdown!“ entspricht „Ungültiger Countdown“ aus dem Flussdiagramm, „Countdown finished!“ entspricht „Countdown abgelaufen!“.
- Abweichend vom Flussdiagramm wird der Wert von cntdwn bei jedem Schritt ausgegeben, einschließlich des Endwerts 0. Die Angabe erlaubt das ausdrücklich.
- Es wird eine ganze Zahl eingegeben. Andere Eingaben (z. B. Text) werden nicht abgefangen.
- Das Programm wurde manuell mit den dokumentierten Eingaben getestet. Auf einen automatisierten Testtreiber wurde verzichtet.

## Aufgabe 7 – Zahlen raten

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

## Aufgabe 8: Zahlen raten: Erweiterung (1 Punkt)

Bearbeitet von: Jakob

### Lösungsidee

*[Lösungsidee in zwei bis drei Sätzen zu Versuchszähler und Beenden mit q]*

### a) Source Code

**Service-Klasse**

> [Source Code hier einfügen]

**Testtreiber**

> [Source Code des Testtreibers hier einfügen]

**Ausgabe des Testtreibers**

> [Ausgabe des Testtreibers hier einfügen]

### b) Testläufe

#### Testlauf 1

*[Überlegung, z. B. Zahl mit mehreren Versuchen erraten, Anzahl der Versuche wird angezeigt, Beenden mit q]*

> [Screenshot von Testlauf 1 hier einfügen]

#### Testlauf 2

*[Überlegung, z. B. nach dem Erraten eine andere Eingabe als q, neue Zufallszahl, zweite Runde]*

> [Screenshot von Testlauf 2 hier einfügen]

### Annahmen

*[Getroffene Annahmen]*

## Aufgabe 9: Lizenzrechner (2 Punkte)

Bearbeitet von: Florian

### Lösungsidee

Nach Eingabe der Benutzeranzahl soll durch eine if else Konstruktion die Rabatthöhe bestimmt werden. Anschließend wird der Gesamtpreis mit Lizenzkosten \* Benutzeranzahl berechnet und der Rabatt davon abgezogen.

### a) Source Code

**Service-Klasse**

```csharp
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
```

**Testtreiber**

> [Source Code des Testtreibers hier einfügen]

### b) Testfälle

| **Anzahl User** | **Rabatt in %** | **Rabattbetrag (EUR)** | **Endpreis (EUR)** | **Ergebnis** |
| --- | --- | --- | --- | --- |
| 1 | 0 | 0 | 4,99 |  |
| 4 | 0 | 0 | 19,96 |  |
| 5 | 5 | 1,25 | 23,70 |  |
| 14 | 5 | 3,49 | 66,37 |  |
| 15 | 10 | 7,49 | 67,37 |  |

### Konsolen-Output

**Testtreiber**

> [Ausgabe des Testtreibers hier einfügen]

**Beispiellauf mit 5 Usern**

```text
--- Select a project --- 
[1] Countdown 
[2] NumberGuesser 
[3] NumberGuesserExtended 
[4] LicenceCalculator 
Enter project name or number: 4 
Enter amount of Users:
5
 --LicenceCalculator-- 
User Count: 5 
By Having 5 Users, you are granted a discount of 5% 
Discount amount: 1,25 EUR 
The costs of the licences will be: 23,70 EUR
```

### Annahmen

*[Getroffene Annahmen]*

## Quellen

*[Verwendete Quellen, z. B. die Links aus der Angabe oder die Microsoft-Dokumentation]*