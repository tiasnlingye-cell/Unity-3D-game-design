using System.Collections.Generic;
namespace Qinghe
{
    public sealed class Part
    {
        public float x, y, z, w, h, d;
        public string color;
        public bool solid, round;
    }

    // y 是模型中心高度，z 正方向朝向钟楼。
    public sealed class Geometry
    {
        public readonly List<Part> parts = new List<Part>();
        public void Box(float x, float y, float z, float w, float h, float d, string color, bool solid = false, bool round = false)
        {
            parts.Add(new Part { x = x, y = y, z = z, w = w, h = h, d = d, color = color, solid = solid, round = round });
        }

        public void Tree(float x, float z, bool pink)
        {
            Box(x, 1.55f, z, .43f, 3.1f, .43f, "745548", true);
            Box(x, 3.6f, z, 4.6f, 3.3f, 4.2f, pink ? "f3a2b4" : "63aa71", false, true);
            Box(x - 1, 4.5f, z, 3.2f, 2.4f, 3.6f, pink ? "ffcfda" : "8dc96c", false, true);
            Box(x + 1.4f, 3.8f, z - .6f, 2.6f, 2.8f, 3, pink ? "ffbdca" : "78bd78", false, true);
        }

        public void Desk(float x, float z)
        {
            Box(x, .72f, z, 2, .12f, .85f, "bf8758", true);
            foreach (int i in new[] { -1, 1 }) Box(x + i * .83f, .34f, z, .1f, .7f, .76f, "485867");
            Box(x - .45f, .81f, z, .45f, .05f, .35f, "fffde6");
            Box(x + .55f, .84f, z, .42f, .1f, .36f, "497989");
        }

        public void Human(Person p)
        {
            foreach (int i in new[] { -1, 1 })
            {
                Box(i * .115f, .36f, 0, .19f, .7f, .24f, "344359");
                Box(i * .115f, .07f, -.04f, .21f, .14f, .34f, "343342");
                Box(i * .334f, 1.06f, 0, .14f, .55f, .21f, p.shirt);
                Box(i * .334f, .74f, 0, .13f, .16f, .18f, "ffd6b7");
            }
            Box(0, 1, 0, .53f, .67f, .31f, p.shirt, true);
            Box(0, 1.28f, -.16f, .2f, .1f, .02f, "fff9ee");
            Box(.08f, 1.12f, -.17f, .31f, .122f, .02f, "fffff1");
            Box(0, 1.57f, 0, .53f, .47f, .42f, "ffddbc");
            Box(0, 1.82f, 0, .57f, .13f, .46f, "403342");
            Box(-.225f, 1.71f, -.02f, .11f, .17f, .44f, "403342");
            if (p.id != "li") Box(0, 1.56f, .2f, .58f, .59f, .19f, "403342");
        }
    }
}
