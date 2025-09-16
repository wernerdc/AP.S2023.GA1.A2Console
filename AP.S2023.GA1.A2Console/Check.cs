namespace AP.S2023.GA1.A2Console
{
    public class Check
    {
        private string date = "";
        private string time = "";
        private int guestID;
        private bool checkedIN;

        public Check()      // parameterlesl constructor for json serializer
        {
            
        }

        public Check(string date, string time, int guestID, bool checkedIN)
        {
            this.date = date;
            this.time = time;
            this.guestID = guestID;
            this.checkedIN = checkedIN;
        }

        public bool isCheckedIN()
        {
            return checkedIN;
        }

        public int getHour()
        {
            int hour = int.Parse(time.Split(":")[0]);
            return hour;
        }


        // json mock data properties for json serializer
        public string jDate { get => date; set => date = value; }
        public string jTime { get => time; set => time = value; }
        public int jGuestId { get => guestID; set => guestID = value; }
        public bool jCheckedIn { get => checkedIN; set => checkedIN = value; }
    }
}
