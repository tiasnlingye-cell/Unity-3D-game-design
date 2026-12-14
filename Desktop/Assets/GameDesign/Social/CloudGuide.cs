using UnityEngine;
namespace Qinghe
{
    public sealed partial class CampusUI
    {
        Texture2D cloud;
        void Guide(float x, float y, string words)
        {
            if (cloud == null) cloud = DrawCloud();
            GUI.DrawTexture(new Rect(x, y, 118, 88), cloud);
            Label(x + 128, y, 570, 86, "果冻橙子\n" + words, 18);
        }
        static Texture2D DrawCloud()
        {
            var t = new Texture2D(180, 134, TextureFormat.RGBA32, false);
            t.SetPixels(new Color[180 * 134]);
            void Oval(int x, int y, int a, int b, Color c, float slope = 0)
            {
                for (int i = -a; i <= a; i++) for (int j = -b; j <= b; j++)
                        if (i * i * b * b + j * j * a * a <= a * a * b * b)
                            t.SetPixel(x + i, y + j + Mathf.RoundToInt(i * slope), c);
            }
            var leaf = new Color(.28f, .72f, .4f);
            Oval(71, 110, 21, 9, leaf, -.44f); Oval(107, 115, 20, 9, leaf, .43f);
            Oval(90, 50, 58, 44, Color.white);
            Oval(44, 38, 38, 31, Color.white); Oval(136, 38, 38, 31, Color.white);
            Oval(90, 60, 46, 46, Color.white);
            foreach (int i in new[] { -1, 1 })
            {
                Oval(90 + i * 22, 51, 5, 8, Color.black);
                Oval(90 + i * 40, 39, 9, 5, new Color(1, .7f, .58f));
            }
            Oval(90, 39, 8, 6, Color.black); Oval(90, 42, 9, 5, Color.white);
            Oval(145, 22, 21, 21, new Color(1, .58f, .07f)); Oval(154, 42, 10, 5, leaf, .3f);
            t.Apply();
            return t;
        }
    }
}
