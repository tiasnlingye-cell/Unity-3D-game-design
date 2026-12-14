namespace Qinghe
{
    public static class Furnishings
    {
        public static void Wing(Geometry g, Floor f, int side)
        {
            // 门内保留横向通道，通往左右房间。
            g.Box(side * 4.2f, 1.47f, -2.55f, 5.4f, 2.94f, .15f, "ece4ce", true);
            g.Box(side * 4.2f, 1.46f, -2.65f, 2.4f, 1.15f, .08f, "77a69f");
            for (int i = -1; i <= 1; i++) g.Box(side * 4.2f + i * .65f, 1.46f, -2.71f, .47f, .78f, .05f, i == 0 ? "ffcf86" : "fffdf2");
            if (f.site == "life")
            {
                for (int j = 0; j < 3; j++)
                {
                    float x = side * (3 + j);
                    g.Box(x, 1.35f, 1, .99f, 2.7f, .9f, "266b77", true);
                    for (int k = 0; k < 5; k++)
                    {
                        g.Box(x, .28f + k * .53f, .54f, .93f, .49f, .05f, k % 2 == 0 ? "e9efec" : "fcce7a");
                        g.Box(x + .32f, .28f + k * .53f, .50f, .12f, .04f, .04f, "475364");
                    }
                }
                g.Desk(side * 4, 4);
            }
            else if (f.site == "library")
            {
                foreach (int row in new[] { 0, 3, 6 })
                {
                    float x = 4 * side;
                    g.Box(x, 1.25f, row, 3.45f, 2.5f, .6f, "805649", true);
                    for (int k = 0; k < 4; k++) for (int i = 0; i < 10; i++)
                            g.Box(x - 1.4f + i * .31f, .38f + .58f * k, row - .32f, .27f, .41f + i % 3 * .04f, .14f,
                                new[] { "dfad64", "6f9f96", "ca7966", "8d9cb3" }[(i + k) % 4]);
                }
            }
            else if (f.site == "office" || f.site == "hub" || f.site == "health")
            {
                if (f.site == "health")
                {
                    g.Box(side * 4, 1.45f, -2.78f, 2.1f, 1.1f, .06f, "ffffff");
                    g.Box(side * 4, 1.45f, -2.83f, .84f, .22f, .03f, "137c75");
                    g.Box(side * 4, 1.45f, -2.84f, .22f, .84f, .03f, "137c75");
                }
                for (int j = 0; j < 3; j++)
                {
                    float x = side * (3 + j);
                    g.Box(x, .38f, .6f, .89f, .7f, .8f, "59828d", true);
                    g.Box(x, .9f, 1, .89f, .7f, .15f, "59828d");
                }
                g.Box(side * 4, 1.22f, 5, 3, 2.44f, .7f, "b8c9c5", true);
                for (int j = 0; j < 5; j++) g.Box(side * 4, .3f + j * .45f, 4.58f, 2.85f, .36f, .1f, "e7eeeb");
                g.Box(side * 2.2f, .85f, 2.9f, 1, 1.7f, 1, "374a53", true);
                g.Box(side * 2.2f, 1.32f, 2.38f, .8f, .64f, .06f, "9bdcd5");
            }
            else if (f.site == "dorm")
            {
                g.Box(4 * side, .4f, 1, 3, .8f, 1.2f, "d38a5d", true);
                g.Box(4 * side, 1, 1.52f, 3, .8f, .27f, "e7a571");
                g.Desk(4 * side, 4);
            }
            else
            {
                for (int j = 0; j < 3; j++)
                {
                    float x = 3.9f * side, z = .1f + j * 2.2f;
                    g.Desk(x, z);
                    g.Box(x, .34f, z - .9f, .62f, .68f, .63f, "986345", true);
                    if (f.site != "west") continue;
                    g.Box(x, 1, z + .1f, .14f, .47f, .1f, "304152");
                    g.Box(x, 1.36f, z + .1f, 1.15f, .7f, .12f, "2f3a4b");
                    g.Box(x, 1.36f, z, .99f, .56f, .06f, "77b0c6");
                }
            }
        }
    }
}
