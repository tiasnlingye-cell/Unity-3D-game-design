namespace Qinghe
{
    [System.Serializable]
    public sealed class Person
    {
        public string id, name, role, shirt, smallTalk;
        public int[] hours;
        public Person() { }
        public Person(string id, string name, string role, string shirt, int[] hours, string smallTalk)
        {
            this.id = id; this.name = name; this.role = role; this.shirt = shirt;
            this.hours = hours; this.smallTalk = smallTalk;
        }
    }

    public static class Faculty
    {
        public static Person[] People => Catalog.School.people;
        public static Person Find(string id) => System.Array.Find(People, p => p.id == id);
    }
}
