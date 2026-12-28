// durch KI erstellt
namespace T2.Services
{
    internal class StringSeparationService
    {
        public string[] Separate(string input, char separator)
        {
            string[] result = Array.Empty<string>(); // Array.Empty<string>() hätte ich vermutlich anders gelöst

            foreach (string dataPoint in input.Split(separator, StringSplitOptions.RemoveEmptyEntries)) // foreach() mit dem Methodenaufruf in der Klammer macht den Code kompakt
            {
                if (Array.Exists(result, existing => // die => notation haben wir nicht gelernt
                    string.Equals(existing, dataPoint, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                Array.Resize(ref result, result.Length + 1); // ref ist für mich neu
                result[^1] = dataPoint; // ^1 ist für mich ebenso neu
            }

            return result;
        }
    }
}
