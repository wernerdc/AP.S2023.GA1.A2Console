namespace AP.S2023.GA1.A2Console
{
    public class KeyValueList
    {
        public Dictionary<int, int> keyValuePairs = new Dictionary<int, int>();

        public void put(int hour, int count)
        {
            keyValuePairs[hour] = count;
        }
    }
}
