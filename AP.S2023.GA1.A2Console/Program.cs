using System.Text;
using System.Text.Json;

namespace AP.S2023.GA1.A2Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("AP2 GA1 - Sommer 2023 - Aufgabe 2 \n");
            Console.ForegroundColor = ConsoleColor.Gray;

            CheckList checkList = new CheckList(LoadSampleDataFromMockJson());

            KeyValueList maxPerHour = getMaxOccupancyPerHour(checkList);
            PrintToConsole(maxPerHour);

            Console.WriteLine("\n\nPress [ENTER] to exit...");
            Console.ReadLine();
        }

        // Aufgabe 2.
        public static KeyValueList getMaxOccupancyPerHour(CheckList list)
        {
            KeyValueList result = new KeyValueList();
            int count = 0;
            
            for (int h = 0; h < 24; h++)
            {
                int checkOut = 0;
                for (int i = 0; i < list.size(); i++)
                {
                    Check c = list.get(i);
                    if (c.getHour() == h)
                    {
                        if (c.isCheckedIN())
                        {
                            count++;
                        }
                        else
                        {
                            checkOut++;
                        }
                    }
                }

                result.put(h, count);
                count -= checkOut;
            }

            return result;
        }

        // display results -----------------------------------------------------
        private static void PrintToConsole(KeyValueList maxPerHour)
        {
            Console.WriteLine($" Hour  MaxCount");
            Console.WriteLine($"----------------");
            foreach (var hour in maxPerHour.keyValuePairs)
            {
                Console.WriteLine($"  {hour.Key:D2}    {hour.Value,6}");
            }
        }

        // load mock data -------------------------------------------------------
        private static List<Check> LoadSampleDataFromMockJson()
        {
            string jsonFile = File.ReadAllText("CheckMockData.json");
            return JsonSerializer.Deserialize<List<Check>>(jsonFile)!;
        }
    }
}
