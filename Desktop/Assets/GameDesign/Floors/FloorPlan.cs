namespace Qinghe
{
    [System.Serializable]
    public sealed class Floor
    {
        public string site, room, person;
        public int level;
        public int[] hours;
        public string Id => site + level;
        public Floor() { }
        public Floor(string site, int level, string room, string person = null, int[] hours = null)
        {
            this.site = site; this.level = level; this.room = room;
            this.person = person; this.hours = hours ?? Schedule.All;
        }
    }

    public static class FloorPlan
    {
        public static Floor[] Rooms => Catalog.School.floors;
        public static Floor Find(string id) => System.Array.Find(Rooms, f => f.Id == id);
    }
}
