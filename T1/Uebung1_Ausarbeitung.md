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
| 8 | Zahlen raten: Erweiterung | 1 | Jakob |
| 9 | Lizenzrechner | 2 | Florian |

*Graue Texte in eckigen Klammern sind Platzhalter und werden durch den eigenen Inhalt ersetzt.*

*Die Theorieaufgabe 1 (Zusatzpunkte) wird als eigene Foliendatei abgegeben und ist nicht Teil dieses Dokuments.*

## Aufgabe 2: Datentypen, Operatoren und Ausdrücke (4 Punkte)

Bearbeitet von: Samuel

### a) Datentyp und Ergebnis der Zuweisungen

| **Ausdruck** | **Datentyp** | **Ergebnis** | **Begründung** |
| --- | --- | --- | --- |
| var a = 4.987654321987654321; |  |  |  |
| var b = 3.14159265358f; |  |  |  |
| var c = 3.5m; |  |  |  |
| var d = 0xFeeL; |  |  |  |
| var e = 347u; |  |  |  |
| var f = 314159E-5F; |  |  |  |
| var g = "B\\bEngel\\'"; |  |  |  |
| var h = '\\a'; |  |  |  |

### b) Datentyp und Ergebnis der Ausdrücke

Syntaktisch inkorrekte Ausdrücke werden mit „Fehler!“ gekennzeichnet.

| **Ausdruck** | **Datentyp** | **Ergebnis** | **Begründung** |
| --- | --- | --- | --- |
| 3 != 3 && 4 <= 7 |  |  |  |
| 87 / 4 + 21f |  |  |  |
| "Hallo Welt!"[6] |  |  |  |
| "coder" + 4 + "ever" |  |  |  |
| 987654 * 12345 |  |  |  |
| 424 + "You" |  |  |  |
| 4.0 * 37 % 7 |  |  |  |
| 1 != 0 ? 3.0f : 2.7 |  |  |  |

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

**Konsolen-Output**

> [Konsolen-Output dieses Laufs hier einfügen]

#### Basiszahl 2, Höhe -1

Zuweisungen am Anfang: zahl = 2, grenze = -1

| **Schleife** | **i** | **i <= grenze** | **Zuweisung** | **zahl** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- |
| Erste | 2 | false (2 <= -1) | keine | 2 | keine |
| Zweite | 2 | false (2 <= -1) | keine | 2 | keine |

Beide Schleifen werden nie betreten. Das Programm gibt nur die Überschrift und die Eingabeaufforderungen aus und endet ohne Fehler.

**Konsolen-Output**

> [Konsolen-Output dieses Laufs hier einfügen]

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

**Konsolen-Output**

> [Konsolen-Output dieses Laufs hier einfügen]

#### Basiszahl -4, Höhe 1

Zuweisungen am Anfang: zahl = -4, grenze = 1

| **Schleife** | **i** | **i <= grenze** | **Zuweisung** | **zahl** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- |
| Erste | 2 | false (2 <= 1) | keine | -4 | keine |
| Zweite | 2 | false (2 <= 1) | keine | -4 | keine |

Auch hier laufen beide Schleifen nicht, weil i bei 2 startet und die Höhe kleiner ist.

**Konsolen-Output**

> [Konsolen-Output dieses Laufs hier einfügen]

### b) Notwendigkeit von try und catch

Der try-Block ist notwendig, weil die Benutzereingabe mit Convert.ToInt32 in eine ganze Zahl umgewandelt wird und dabei Fehler auftreten können: Bei einer Eingabe, die keine gültige Zahl ist (z. B. „abc“ oder eine leere Eingabe), wird eine FormatException ausgelöst, bei einer zu großen oder zu kleinen Zahl eine OverflowException. Ohne Fehlerbehandlung würde das Programm an dieser Stelle abstürzen. Der catch-Block fängt die Ausnahme ab, gibt eine verständliche Fehlermeldung aus und sorgt dafür, dass das Programm kontrolliert endet, ohne mit ungültigen Werten weiterzurechnen.

## Aufgabe 6: Countdown (1 Punkt, Live-Demo)

Bearbeitet von: Jakob

### Lösungsidee

*[Lösungsidee in zwei bis drei Sätzen]*

### Source Code

**CountdownService.cs**

> [Inhalt von CountdownService.cs hier einfügen]

**CountdownServiceTests.cs**

> [Inhalt von CountdownServiceTests.cs hier einfügen]

### Testfälle

| **Eingabe** | **Erwartete Ausgabe** | **Tatsächliche Ausgabe** |
| --- | --- | --- |
| 3 | Countdown: 3, 2, 1, dann „Countdown abgelaufen!“ |  |
| 1 | Countdown: 1, dann „Countdown abgelaufen!“ |  |
| 0 | „Ungültiger Countdown“ |  |
| -5 | „Ungültiger Countdown“ |  |

### Konsolen-Output

**Testtreiber**

> [Ausgabe des Testtreibers hier einfügen]

**Eingabe: 3**

> [Konsolen-Output hier einfügen]

**Eingabe: 1**

> [Konsolen-Output hier einfügen]

**Eingabe: 0**

> [Konsolen-Output hier einfügen]

**Eingabe: -5**

> [Konsolen-Output hier einfügen]

### Annahmen

*[Getroffene Annahmen, z. B. zur Ausgabe der Zwischenschritte und zur Art der Eingabe]*

## Aufgabe 7: Zahlen raten (4 Punkte)

Bearbeitet von: Samuel

### Lösungsidee

*[Lösungsidee in zwei bis drei Sätzen]*

### a) Source Code

**Service-Klasse**

> [Source Code hier einfügen]

**Testtreiber**

> [Source Code des Testtreibers hier einfügen]

**Ausgabe des Testtreibers**

> [Ausgabe des Testtreibers hier einfügen]

### b) Testläufe

#### Testlauf 1

*[Überlegung: Was soll dieser Testlauf zeigen?]*

> [Screenshot von Testlauf 1 hier einfügen]

#### Testlauf 2

*[Überlegung: Was soll dieser Testlauf zeigen?]*

> [Screenshot von Testlauf 2 hier einfügen]

### c) Testlauf im Debug-Modus

*[Kurze Beschreibung des Durchlaufs und der gewählten Eingaben]*

| **Schritt** | **min** | **max** | **ratezahl** | **eingabe** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- |
|  |  |  |  |  |  |
|  |  |  |  |  |  |
|  |  |  |  |  |  |
|  |  |  |  |  |  |
|  |  |  |  |  |  |
|  |  |  |  |  |  |

> [Screenshot des Debuggers mit den lokalen Variablen hier einfügen]

### Annahmen

*[Getroffene Annahmen]*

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

*Nach Eingabe der Benutzeranzahl soll **durch** eine **if** **else** Konstruktion die Rabatthöhe bestimmt werden. Anschl**ießend wird der Gesamtpreis mit Lizenzkosten * Benutzeranzahl berechnet und der Rabatt davon abgezogen.*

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

---

**Modernes Programmieren & Testen**

## Übung 1 – Ausarbeitung (zweiter Dokumentteil)

WS 2026 · Abgabe bis 14. Dezember 2026, 23:59

Team: Jakob Moser, Samuel Willi, Florian Gorbach

Übersicht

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
| Initial | Projekt & Architektur | - | Jakob |

Aufgabe 2: Datentypen, Operatoren und Ausdrücke (4 Punkte)

Bearbeitet von: Samuel

a) Datentyp und Ergebnis der Zuweisungen

| **Ausdruck** | **Datentyp** | **Ergebnis** | **Begründung** |
| --- | --- | --- | --- |
| var a = 4.987654321987654321; |  |  |  |
| var b = 3.14159265358f; |  |  |  |
| var c = 3.5m; |  |  |  |
| var d = 0xFeeL; |  |  |  |
| var e = 347u; |  |  |  |
| var f = 314159E-5F; |  |  |  |
| var g = "B\\bEngel\\'"; |  |  |  |
| var h = '\\a'; |  |  |  |

b) Datentyp und Ergebnis der Ausdrücke

Syntaktisch inkorrekte Ausdrücke werden mit „Fehler!“ gekennzeichnet.

| **Ausdruck** | **Datentyp** | **Ergebnis** | **Begründung** |
| --- | --- | --- | --- |
| 3 != 3 && 4 <= 7 |  |  |  |
| 87 / 4 + 21f |  |  |  |
| "Hallo Welt!"[6] |  |  |  |
| "coder" + 4 + "ever" |  |  |  |
| 987654 * 12345 |  |  |  |
| 424 + "You" |  |  |  |
| 4.0 * 37 % 7 |  |  |  |
| 1 != 0 ? 3.0f : 2.7 |  |  |  |

Aufgabe 3: Boolesche Ausdrücke (2 Punkte)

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

Ergebnisse

Syntaktisch inkorrekte Ausdrücke werden mit „Fehler!“ gekennzeichnet.

| **Ausdruck** | **Ergebnis** | **Begründung** |
| --- | --- | --- |
| a != 2 %% c < 4 |  |  |
| a++ - --c == a - ++c |  |  |
| b[2] == b[7] |  |  |
| b >= 10 && !d |  |  |
| a >= "7" && !d |  |  |
| b[1] == "a" |  |  |
| e && d \|\| !f |  |  |
| !d \|\| f && e |  |  |

Aufgabe 4: Code lesen (2 Punkte)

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

Schreibtischtest

| **num** | **num % 2** | **num = num / 2** | **num != 0** | **Ausgabe** |
| --- | --- | --- | --- | --- |
| 103 |  |  |  |  |
|  |  |  |  |  |
|  |  |  |  |  |
|  |  |  |  |  |
|  |  |  |  |  |
|  |  |  |  |  |
|  |  |  |  |  |
|  |  |  |  |  |

Ausgabe des Programms

> [Gesamte Konsolenausgabe hier einfügen]

Aufgabe 5: Code lesen und Schreibtischtest: Turmrechnen (4 Punkte)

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

a) Schreibtischtests

Vor den Schleifen erscheinen bei jedem Lauf die Überschrift und die beiden Eingabeaufforderungen.

Basiszahl 2, Höhe 10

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

Basiszahl 2, Höhe -1

Zuweisungen am Anfang: zahl = 2, grenze = -1

| **Schleife** | **i** | **i <= grenze** | **Zuweisung** | **zahl** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- |
| Erste | 2 | false (2 <= -1) | keine | 2 | keine |
| Zweite | 2 | false (2 <= -1) | keine | 2 | keine |

Beide Schleifen werden nie betreten. Das Programm gibt nur die Überschrift und die Eingabeaufforderungen aus und endet ohne Fehler.

Basiszahl -4, Höhe 2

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

Basiszahl -4, Höhe 1

Zuweisungen am Anfang: zahl = -4, grenze = 1

| **Schleife** | **i** | **i <= grenze** | **Zuweisung** | **zahl** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- |
| Erste | 2 | false (2 <= 1) | keine | -4 | keine |
| Zweite | 2 | false (2 <= 1) | keine | -4 | keine |

Auch hier laufen beide Schleifen nicht, weil i bei 2 startet und die Höhe kleiner ist.

b) Notwendigkeit von try und catch

Der try-catch Block ist notwendig, weil Conver.ToInt32 die Benutzereingabe in eine ganze Zahl umwandelt, dabei können leicht Fehler passieren.

Fehler:

Keine gültige Zahl (abc, oder leere Eingabe): **FormatException**

Zu große oder kleine Zahl **(zahl < -2.147.483.648, zahl > 2.147.483.648)**: **OverflowException**

Ohne Error handling würde das Programm an dieser Stelle abstürzen. Der Catch Block aber fängt die Exception ab, gibt eine Fehlermeldung aus und sorgt dafür, dass das Programm kontrolliert endet, ohne mit ungültigen Werten weiterzurechnen.

Aufgabe 6: Countdown (1 Punkt, Live-Demo)

Bearbeitet von: Jakob

Lösungsidee

Der Startwert wird eingelesen und mit IsValid() geprüft, ob er größer als 0 ist. Ist er gültig, zählt eine do-while-Schleife in Einer schritten herunter und gibt jeden Schritt aus, weil laut Flussdiagramm zuerst abgezogen und erst danach die Bedingung geprüft wird. Bei einem Wert kleiner oder gleich 0 wird stattdessen „Ungültiger Countdown“ ausgegeben.

Source Code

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
            Console.WriteLine("Pleas enter start value for countdown: ");
            return Convert.ToInt32(Console.ReadLine());
        }


        // ---------- Logic Methods ----------
        public bool IsValid (int cntdwn)
        {
            return cntdwn > 0;
        }

        // Actual Countdown logic, seperated because of testing reasons
        public int CountDown(int cntdwn)
        {
            // do while loop
            do
            {
                // Countdown Output + Countdown - 1
                Console.WriteLine("Countdown: " + cntdwn);
                cntdwn -= 1;
                // Loop Condition
            } while (cntdwn > 0);

            // Returns the end value of the countdown loop (should always be 0)
            return cntdwn;
        }

        // Countdown + Validation + User-Input
        public void StartCountdown()
        {
            // User input
            int cntdwn = ReadStartValue();

            // Validation
            if (IsValid(cntdwn))
            {
                // Countdown loop + Countdwon Output per loop
                CountDown(cntdwn);
                Console.WriteLine("Countdown abgelaufen!");
            }
            else
            {
                // If User-Input is invalid
                Console.WriteLine("Ungültiger Countdown");
            }
        }
    }
}
```

**CountdownServiceTests.cs**

```csharp
using System;
using System.IO;
using T1.Services;

namespace T1.Tests
{
    internal class CountdownTests
    {
        public void RunCountdownTests()
        {
            CountdownService countdownService = new CountdownService();

            // Validation Tests
            Console.WriteLine("--- CountdownService Tests ---");
            Console.WriteLine("IsValid(3)   expected: True   received: " + countdownService.IsValid(3));
            Console.WriteLine("IsValid(1)   expected: True   received: " + countdownService.IsValid(1));
            Console.WriteLine("IsValid(0)   expected: False  received: " + countdownService.IsValid(0));
            Console.WriteLine("IsValid(-5)  expected: False  received: " + countdownService.IsValid(-5));

            // Countdown Tests
            Console.WriteLine("CountDown(3)  expected: 0  received: " + countdownService.CountDown(3));
            Console.WriteLine("CountDown(1)  expected: 0  received: " + countdownService.CountDown(1));
            Console.WriteLine("CountDonw(20) expected: 0 received: " + countdownService.CountDown(-5));
        }
    }
}
```

**Testfälle User-Input Validation (IsValid)**

| **Eingabe** | **Erwartete Ausgabe** | **Tatsächliche Ausgabe** |
| --- | --- | --- |
| 3 | True | True |
| 1 | True | True |
| 0 | False | False |
| -5 | False | False |

**Testfälle Counter-Logik (CountDown)**

| **Eingabe** | **Ausgegebene Schritte** | **Erwarteter Rückgabewert** | **Tatsächlicher Rückgabewert** |
| --- | --- | --- | --- |
| 3 | 3, 2, 1 | 0 | 0 |
| 1 | 1 | 0 | 0 |
| 5 | 5, 4, 3, 2, 1 | 0 | 0 |

CountDown wird im Programm nur aufgerufen, wenn IsValid vorher True geliefert hat. Negative Werte und 0 erreichen die Schleife daher nicht und werden über die Testfälle zu IsValid abgedeckt.

Konsolen-Output

**Testtreiber**

```text
--- CountdownService Tests ---

Validation Tests
IsValid(3)    expected: True    received: True
IsValid(1)    expected: True    received: True
IsValid(0)    expected: False   received: False
IsValid(-5)   expected: False   received: False

Test: CountDown(3)
Countdown: 3
Countdown: 2
Countdown: 1
expected: 0   received: 0

Test: CountDown(1)
Countdown: 1
expected: 0   received: 0

Test: CountDown(5)
Countdown: 5
Countdown: 4
Countdown: 3
Countdown: 2
Countdown: 1
expected: 0   received: 0
```

Annahmen

Die Testtreiber implementierung wurde bewusst so getroffen, um unnötige komplizierte verfahren und Methoden die wir in den Vorlesungen noch nicht behandelt haben, zu vermeiden.

Aufgabe 7: Zahlen raten (4 Punkte)

Bearbeitet von: Samuel

Lösungsidee

*[Lösungsidee in zwei bis drei Sätzen]*

a) Source Code

**Service-Klasse**

> [Source Code hier einfügen]

**Testtreiber**

> [Source Code des Testtreibers hier einfügen]

**Ausgabe des Testtreibers**

> [Ausgabe des Testtreibers hier einfügen]

b) Testläufe

Testlauf 1

*[Überlegung: Was soll dieser Testlauf zeigen?]*

> [Screenshot von Testlauf 1 hier einfügen]

Testlauf 2

*[Überlegung: Was soll dieser Testlauf zeigen?]*

> [Screenshot von Testlauf 2 hier einfügen]

c) Testlauf im Debug-Modus

*[Kurze Beschreibung des Durchlaufs und der gewählten Eingaben]*

| **Schritt** | **min** | **max** | **ratezahl** | **eingabe** | **Ausgabe** |
| --- | --- | --- | --- | --- | --- |
|  |  |  |  |  |  |
|  |  |  |  |  |  |
|  |  |  |  |  |  |
|  |  |  |  |  |  |
|  |  |  |  |  |  |
|  |  |  |  |  |  |

> [Screenshot des Debuggers mit den lokalen Variablen hier einfügen]

Annahmen

*[Getroffene Annahmen]*

Aufgabe 8: Zahlen raten: Erweiterung (1 Punkt)

Bearbeitet von: Jakob

Lösungsidee

*[Lösungsidee in zwei bis drei Sätzen zu Versuchszähler und Beenden mit q]*

a) Source Code

**Service-Klasse**

> [Source Code hier einfügen]

**Testtreiber**

> [Source Code des Testtreibers hier einfügen]

**Ausgabe des Testtreibers**

> [Ausgabe des Testtreibers hier einfügen]

b) Testläufe

Testlauf 1

*[Überlegung, z. B. Zahl mit mehreren Versuchen erraten, Anzahl der Versuche wird angezeigt, Beenden mit q]*

> [Screenshot von Testlauf 1 hier einfügen]

Testlauf 2

*[Überlegung, z. B. nach dem Erraten eine andere Eingabe als q, neue Zufallszahl, zweite Runde]*

> [Screenshot von Testlauf 2 hier einfügen]

Annahmen

*[Getroffene Annahmen]*

Aufgabe 9: Lizenzrechner (2 Punkte)

Bearbeitet von: Florian

Lösungsidee

*[Lösungsidee in zwei bis drei Sätzen]*

a) Source Code

**Service-Klasse**

> [Source Code hier einfügen]

**Testtreiber**

> [Source Code des Testtreibers hier einfügen]

b) Testfälle

| **Anzahl User** | **Rabatt in %** | **Rabattbetrag (EUR)** | **Endpreis (EUR)** | **Ergebnis** |
| --- | --- | --- | --- | --- |
| 1 |  |  |  |  |
| 4 |  |  |  |  |
| 5 |  |  |  |  |
| 14 |  |  |  |  |
| 15 |  |  |  |  |

Konsolen-Output

**Testtreiber**

> [Ausgabe des Testtreibers hier einfügen]

**Beispiellauf mit 5 Usern**

> [Konsolen-Output hier einfügen]

Annahmen

*[Getroffene Annahmen]*

Quellen

*[Verwendete Quellen, z. B. die Links aus der Angabe oder die Microsoft-Dokumentation]*
