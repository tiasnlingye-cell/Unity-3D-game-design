namespace Qinghe
{
    [System.Serializable]
    public sealed class Site
    {
        public string id, name, roof;
        public float x, z;
        public int[] hours;
        public Site() { }
        public Site(string id, string name, float x, float z, string roof, int[] hours)
        {
            this.id = id; this.name = name; this.x = x; this.z = z;
            this.roof = roof; this.hours = hours;
        }
    }

    public static class CampusPlan
    {
        public static Site[] Sites => Catalog.School.sites;
        public static Site Find(string id) => System.Array.Find(Sites, s => s.id == id);
    }
}
