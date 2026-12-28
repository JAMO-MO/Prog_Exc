using T2.Services;

// durch KI erstellt
namespace T2.Tests
{
    internal class StringSeparationTest
    {
        public bool Run()
        {
            var service = new StringSeparationService();
            var testCases = new (string Description, string Input, char Separator, string[] Expected)[]
            {
                ("Beispiel 1: Duplikate und abschließendes Semikolon",
                    "Test1;Test2;Test3;Test4;test1;test2;Test5;Test4;", ';',
                    ["Test1", "Test2", "Test3", "Test4", "Test5"]),
                ("Beispiel 2: Leerzeichen und unterschiedliche Schreibweise von The",
                    "The quick brown fox jumps over the lazy dog", ' ',
                    ["The", "quick", "brown", "fox", "jumps", "over", "lazy", "dog"]),
                ("Randfall 1: Leere Felder am Anfang, in der Mitte und am Ende",
                    ",Rot,,Blau,", ',', ["Rot", "Blau"]),
                ("Randfall 2: Leere Eingabe ergibt ein leeres Array",
                    "", ';', []),
                ("Randfall 3: Ohne Trennzeichen bleibt der einzige Datenpunkt erhalten",
                    "Ein Wert", '|', ["Ein Wert"]),
                ("Randfall 4: Bei ausschließlich Duplikaten bleibt die erste Schreibweise",
                    "bLaU|blau|BLAU", '|', ["bLaU"])
            };

            int passedCount = 0;
            foreach (var testCase in testCases)
            {
                string[] actual = service.Separate(testCase.Input, testCase.Separator);
                bool passed = actual.SequenceEqual(testCase.Expected, StringComparer.Ordinal);
                if (passed)
                {
                    passedCount++;
                }

                string separator = testCase.Separator == ' ' ? "Leerzeichen" : $"'{testCase.Separator}'";
                Console.WriteLine(testCase.Description);
                Console.WriteLine($"  Eingabe:  \"{testCase.Input}\"  |  Trennzeichen: {separator}");
                Console.WriteLine($"  Erwartet: [{string.Join(", ", testCase.Expected)}]");
                Console.WriteLine($"  Erhalten: [{string.Join(", ", actual)}]");
                Console.WriteLine(passed ? "  BESTANDEN" : "  FEHLGESCHLAGEN");
                Console.WriteLine();
            }

            Console.WriteLine($"{passedCount} von {testCases.Length} Testfällen bestanden.");
            return passedCount == testCases.Length;
        }
    }
}
