namespace Qinghe
{
    public static class CampusLife
    {
        public static Geometry At(int hour)
        {
            var g = new Geometry();
            for (int i = 0; i < (hour == 19 ? 3 : 8); i++)
            {
                var student = new Geometry();
                student.Human(new Person("student", "", "", new[] { "b25245", "649687", "446b92", "cf9648" }[i % 4], Schedule.All, ""));
                foreach (var p in student.parts)
                {
                    p.x += (i % 2 == 0 ? 1 : -1) * (hour == 12 ? 9 + i * 1.75f : 2 + i % 3 * .7f);
                    p.z += hour == 12 ? 6 + i % 3 : hour == 19 ? -18 + i : hour == 9 ? i * 3 + 1 : 26 - i * 3;
                    p.solid = false;
                    g.parts.Add(p);
                }
            }
            return g;
        }
    }
}
