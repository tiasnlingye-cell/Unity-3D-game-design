namespace Qinghe
{
    public static class Grounds
    {
        public static Geometry Build()
        {
            var g = new Geometry();
            g.Box(0, -.12f, 5, 150, .2f, 150, "90c67a");
            g.Box(0, 0, 2, 10, .04f, 60, "ebd6bf");
            foreach (int z in new[] { 9, -19, 26, -4 })
                g.Box(0, .01f, z, 59, .04f, 10, "ebd6bf");
            foreach (var s in CampusPlan.Sites) Building(g, s);
            foreach (int i in new[] { -1, 1 })
            {
                g.Box(i * 35, 1, 5, .25f, 2, 72, "ebdece", true);
                g.Box(0, 1, 6 + i * 36, 70, 2, .25f, "ebdece", true);
                for (int z = -25; z < 39; z += 5) g.Tree(i * 32, z, false);
                foreach (int z in new[] { -12, -6, 0, 16, 22, 28 })
                {
                    g.Tree(i * 7, z, true);
                    g.Box(i * 7, .27f, z, 2.5f, .55f, 2.5f, "f4e0c7", true);
                    g.Box(i * 7, .56f, z, 2.2f, .1f, 2.2f, "6aaa6a");
                }
                foreach (int z in new[] { -15, 3, 14, 25 })
                {
                    g.Box(i * 4.9f, 1.55f, z, .12f, 3.1f, .12f, "3a555f", true);
                    g.Box(i * 4.9f, 3.2f, z, .51f, .56f, .51f, "fff8d5");
                    g.Box(i * 4.9f, 3.52f, z, .66f, .1f, .66f, "40646a");
                }
                for (int j = 0; j < 6; j++)
                {
                    g.Box(i * (j * 10 + 3), -2, 57 + j % 2 * 5, 26, 18 + j % 3 * 6, 24, "7fb6a2", false, true);
                    g.Box(i * (j * 9 + 1), 16 + j % 3 * 2, 50, 13, 2, 5, "fffdf5", false, true);
                }
                for (int z = -23; z < 32; z += 3) g.Box(i * 3.8f, .024f, z, .1f, .01f, 2.4f, "fcf0dd");
            }
            // 操场
            g.Box(19, .01f, -.5f, 19, .03f, 8, "cc8268");
            for (int j = 0; j < 4; j++) g.Box(19, .04f, -3 + j * 1.7f, 18, .02f, .06f, "fffdf6");
            return g;
        }

        static void Building(Geometry g, Site s)
        {
            float x = s.x, z = s.z;
            g.Box(x, 5, z + 4, 16, 10, 8, "fff1d8", true);
            for (int j = 0; j < 3; j++)
            {
                float y = 1.65f + j * 3.22f;
                g.Box(x, y + 1.43f, z - .13f, 16.3f, .26f, .44f, s.roof);
                for (int i = -3; i <= 3; i++)
                {
                    if (i == 0 && j == 0) continue;
                    g.Box(x + i * 2.18f, y, z - .05f, 1.68f, 1.92f, .2f, "fdfdf3");
                    g.Box(x + i * 2.18f, y, z - .16f, 1.51f, 1.73f, .06f, "6897b0");
                    g.Box(x + i * 2.18f, y, z - .2f, .07f, 1.75f, .05f, "deeff1");
                    g.Box(x + i * 2.18f, y + .48f, z - .2f, 1.55f, .07f, .05f, "deeff1");
                }
            }
            g.Box(x, 10.15f, z + 4, 17, .45f, 9, s.roof);
            g.Box(x, 10.55f, z + 4, 15, .4f, 7.5f, s.roof);
            g.Box(x, 1.42f, z - .1f, 2.35f, 2.84f, .28f, "345261", true);
            g.Box(x, 1.42f, z - .26f, .07f, 2.84f, .06f, "fdf2db");
            g.Box(x, 3.12f, z - .84f, 4.8f, .56f, 2, s.roof);
            g.Box(x, .012f, z - 2, 5, .06f, 4, "f2dfc9");
            foreach (int sign in new[] { -1, 1 })
                g.Box(x + sign * 2, 1.5f, z - 1.48f, .28f, 3, .28f, "fff5dc", true);
            if (s.id != "office") return;
            g.Box(x, 11.4f, z + 1, 4, 4.5f, 4, "f6dfbb");
            g.Box(x, 13.8f, z + 1, 4.7f, .44f, 4.7f, s.roof);
            g.Box(x, 11.8f, z - 1.05f, 2.5f, 2.5f, .2f, "fffdf5", false, true);
            g.Box(x, 12.23f, z - 1.2f, .12f, .9f, .08f, "36566a");
            g.Box(x - .32f, 11.8f, z - 1.2f, .72f, .12f, .08f, "36566a");
        }
    }
}
