// durch KI erstellt
namespace T2.Services
{
    internal class StringSeparationService
    {
        public string[] Separate(string input, char separator)
        {
            string[] result = Array.Empty<string>();

            foreach (string dataPoint in input.Split(separator, StringSplitOptions.RemoveEmptyEntries))
            {
                if (Array.Exists(result, existing =>
                    string.Equals(existing, dataPoint, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                Array.Resize(ref result, result.Length + 1);
                result[^1] = dataPoint;
            }

            return result;
        }
    }
}
