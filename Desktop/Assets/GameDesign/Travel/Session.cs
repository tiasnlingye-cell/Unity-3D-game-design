namespace Qinghe
{
    public sealed class Session
    {
        public readonly Progress data;
        public Floor Room { get; private set; }
        public Person Present
        {
            get
            {
                var p = Faculty.Find(Room?.person);
                return p != null && Schedule.Open(p.hours, data.hour) ? p : null;
            }
        }
        public Session(Progress saved) { data = saved != null && saved.Valid() ? saved : new Progress(); }

        public bool CanVisit(Floor f) => f != null && Schedule.Open(CampusPlan.Find(f.site).hours, data.hour)
                                              && Schedule.Open(f.hours, data.hour);
        public bool Enter(Floor f)
        {
            if (!CanVisit(f)) return false;
            Room = f;
            return true;
        }
        public void Leave() { Room = null; }
        public void ChangeTime(int h)
        {
            if (!Schedule.Open(Schedule.All, h)) return;
            if (h < data.hour) data.day++;
            data.hour = h;
            if (!CanVisit(Room)) Leave();
        }

        public int ActiveStory()
        {
            var p = Present;
            if (p == null) return -1;
            if (data.Current(data.selected)?.person == p.id) return data.selected;
            for (int i = 0; i < data.steps.Length; i++)
                if (data.Current(i)?.person == p.id) return i;
            return -1;
        }
        public bool Finish(Conversation line)
        {
            int i = ActiveStory();
            if (i < 0 || line != data.Current(i)) return false;
            data.selected = i;
            data.steps[i]++;
            return true;
        }
    }
}
