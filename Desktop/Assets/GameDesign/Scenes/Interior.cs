namespace Qinghe
{
    public static class Interior
    {
        public static Geometry Build(Floor floor, Person present)
        {
            var g = new Geometry();
            g.Box(0, -.1f, 0, 14, .2f, 14, "debf92");
            g.Box(0, 4, 0, 14, .2f, 14, "fffdf5");
            foreach (int i in new[] { -1, 1 })
            {
                g.Box(7 * i, 2, 0, .25f, 4, 14, "f6eddb", true);
                g.Box(0, 2, 7 * i, 14, 4, .25f, "fff7e4", true);
                g.Box(0, .62f, 6.85f * i, 14, 1.25f, .1f, "8bb7ac");
                g.Box(3 * i, 3.83f, 0, .5f, .12f, 6, "ffffff");
                for (int j = -1; j < 2; j++)
                {
                    g.Box(6.8f * i, 2.24f, j * 4, .12f, 2.2f, 3.4f, "9dd3df");
                    g.Box(6.7f * i, 2.24f, j * 4, .11f, 2.25f, .1f, "ffffff");
                }
                if (floor.Id == Dormitory.Home) continue;
                Furnishings.Wing(g, floor, i);
            }
            if (floor.Id == Dormitory.Home)
            {
                Dormitory.Furnish(g);
                return g;
            }
            g.Box(0, 2.1f, 6.73f, 7, 1.9f, .14f, "326058");
            g.Box(0, 1.1f, 6.6f, 7.3f, .12f, .31f, "f4dec3");
            g.Box(0, 1.45f, -6.8f, 2, 2.9f, .22f, "845e4e");
            if (floor.person != null)
            {
                g.Desk(0, -.68f);
                if (present != null) g.Human(present);
            }
            else
            {
                for (int z = -3; z <= 3; z += 3) g.Desk(0, z);
            }
            return g;
        }
    }
}
