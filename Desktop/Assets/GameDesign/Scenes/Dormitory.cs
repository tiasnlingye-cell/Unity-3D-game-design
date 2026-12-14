namespace Qinghe
{
    public static class Dormitory
    {
        public const string Home = "dorm3";
        public static void Furnish(Geometry g)
        {
            g.Box(0, 1.45f, -6.8f, 2, 2.9f, .22f, "845e4e");
            g.Box(0, .012f, 0, 4.3f, .024f, 6, "83b1ad");
            g.Box(0, 2.2f, 6.8f, 7, 2.5f, .13f, "a1dbe9");
            for (int x = -3; x <= 3; x += 2) g.Box(x, 2.2f, 6.68f, .1f, 2.55f, .1f, "fff9ed");
            foreach (int side in new[] { -1, 1 })
            {
                g.Box(3.65f * side, 2, 6.54f, 1.8f, 3.7f, .25f, "6d8f99");
                g.Box(5.3f * side, 1.45f, -5.9f, 2.5f, 2.9f, 1.28f, "a9754b", true);
                for (int i = 0; i < 2; i++) g.Box((4.69f + i * 1.22f) * side, 1.45f, -5.24f, 1.17f, 2.72f, .08f, "edc990");
                foreach (int row in new[] { -1, 1 })
                    Loft(g, side * 4.8f, row * 2.52f, side == row ? "79acbf" : "e7a981");
            }
            g.Desk(0, 5.7f);
            g.Box(0, 1.25f, 5.95f, 1.15f, .76f, .12f, "263e4d");
            g.Box(0, 1.25f, 5.88f, 1.03f, .64f, .05f, "79bbbd");
            g.Box(0, .91f, 5.92f, .12f, .3f, .08f, "465360");
            g.Box(-.78f, .97f, 5.66f, .24f, .24f, .24f, "ff972f", false, true);
            g.Box(-.72f, 1.1f, 5.66f, .14f, .05f, .1f, "699147", false, true);
        }

        static void Loft(Geometry g, float x, float z, string color)
        {
            float aisle = x > 0 ? -1 : 1;
            foreach (int i in new[] { -1, 1 })
                foreach (int j in new[] { -1, 1 }) g.Box(x + i, 1.25f, z + j * 1.88f, .11f, 2.5f, .11f, "547078", true);
            g.Box(x, 2.06f, z, 2.14f, .18f, 3.9f, "b97b56");
            g.Box(x, 2.24f, z, 2, .2f, 3.74f, "fff7df");
            g.Box(x, 2.41f, z - .47f, 2, .21f, 2.7f, color);
            g.Box(x, 2.44f, z + 1.31f, 1.48f, .27f, .77f, "fff9f5", false, true);
            g.Box(x + aisle, 2.58f, z + .36f, .09f, .1f, 3.04f, "547078");
            for (int i = 1; i <= 6; i++) g.Box(x + aisle, i * .31f, z - 1.5f, .15f, .1f, .79f, "547078", true);
            g.Desk(x, z + .9f);
            g.Box(x, .45f, z, .7f, .9f, .66f, color, true);
            g.Box(x, 1.05f, z - .29f, .7f, .62f, .11f, color);
            for (int i = 0; i < 5; i++) g.Box(x - .8f + i * .15f, 1.09f, z + 1, .12f, .6f, .36f, i % 2 == 0 ? "d48065" : "718589");
        }
    }
}
