namespace AP.S2023.GA1.A2Console
{
    public class CheckList
    {
        private List<Check> _list;

        public CheckList(List<Check> list)
        {
            _list = list;
        }

        public Check get(int index)
        {
            return _list[index];
        }

        public int size()
        {
            return _list.Count;
        }
    }
}
