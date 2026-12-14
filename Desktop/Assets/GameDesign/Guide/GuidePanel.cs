using UnityEngine;
using System.Linq;
namespace Qinghe
{
    public sealed partial class CampusUI
    {
        int page, category;
        Vector2 entriesScroll;
        string query = "";
        float appeared;
        bool focusQuery;
        readonly string[] functions = { "下一步怎么做", "校园手册", "搜索任务", "聊一聊", "找谁办理", "收藏与复习" };
        void OpenGuide(int next)
        {
            Set(Mode.GuideWheel);
            entriesScroll = Vector2.zero;
            page = next; opened = null; showDone = false;
            category = 0;
            query = "";
            focusQuery = page >= 3;
            if (page == 0) appeared = Time.unscaledTime;
        }
        void GuideKeys()
        {
            if (page >= 2 && page <= 4) return;
            if (Pressed(KeyCode.H)) Set(Mode.Walk);
            else if (page == 0) for (int i = 1; i <= 6; i++)
                    if (Input.GetKeyDown(KeyCode.Alpha0 + i) || Input.GetKeyDown(KeyCode.Keypad0 + i)) OpenGuide(i);
        }
        void GuidePanel()
        {
            float cx = width / 2, cy = height / 2, x = cx - 400, y = cy - 320;
            Card(x, y, 800, 640);
            if (Btn(x + 641, y + 20, 132, "返回 Esc")) { Set(Mode.Walk); return; }
            if (page == 0)
            {
                Label(x + 160, y + 30, 480, 50, "果冻橙子", 27);
                if (cloud == null) cloud = DrawCloud();
                GUI.DrawTexture(new Rect(cx - 94, cy - 70, 188, 140), cloud);
                float age = (Time.unscaledTime - appeared) / .85f;
                if (Data.motion && age < 1)
                {
                    var old = text.normal.textColor;
                    text.normal.textColor = new Color(1, .83f, .4f, 1 - age);
                    for (int i = 0; i < 32; i++)
                    {
                        float a = i * Mathf.PI / 16 + age * .5f, r = 55 + age * (140 + i % 4 * 34);
                        Label(cx + Mathf.Cos(a) * r - 16, cy + Mathf.Sin(a) * r - 16, 32, 32, i % 2 == 0 ? "●" : "✦", 14 + i % 3 * 5);
                    }
                    text.normal.textColor = old;
                }
                for (int i = 0; i < 6; i++)
                {
                    float a = i * Mathf.PI / 3;
                    if (Btn(cx + Mathf.Sin(a) * 247 - 100, cy - Mathf.Cos(a) * 180 - 28, 200, (i + 1) + "   " + functions[i], 56))
                    {
                        OpenGuide(i + 1); return;
                    }
                }
                Label(x, y + 551, 800, 60, "我来啦！按 1–6 或点击，想先问什么？");
                return;
            }
            if (Btn(x + 22, y + 20, 136, "返回轮盘")) { OpenGuide(0); return; }
            Label(x + 166, y + 20, 466, 46, "果冻橙子  /  " + functions[page - 1], 23);
            if (page == 1)
            {
                Guide(x + 40, y + 92, Stories.All[Data.selected].title + "  ·  " + Data.hour + ":00");
                Label(x + 40, y + 195, 720, 176, Handbook.Answer(Data));
                if (Data.Current(Data.selected) != null)
                {
                    var tip = Handbook.All[Data.selected].tips[Data.steps[Data.selected]];
                    bool here = session.Room?.Id == tip.room, same = session.Room?.site == tip.site;
                    if (Btn(x + 54, y + 405, 330, here ? "继续探索" : same ? "查看目标楼层" : "前往" + CampusPlan.Find(tip.site).name + "门口"))
                    {
                        if (here) Set(Mode.Walk);
                        else if (same) { Set(Mode.Floors); shown = FloorPlan.Find(tip.room); }
                        else TravelTo(CampusPlan.Find(tip.site));
                        return;
                    }
                    int hour = NextTaskHour(); if (hour != 0 && hour != Data.hour && Btn(x + 415, y + 405, 330, Schedule.Action(hour, Data.hour))) Jump(hour);
                }
                var source = Stories.All[Data.selected];
                if (source.url != null && Btn(x + 150, y + 462, 500, "参考 · " + source.source + "（以本校通知为准）", 40)) Application.OpenURL(source.url);
                if (Btn(x + 240, y + 512, 320, "查看手册")) OpenGuide(2);
                return;
            }
            Library(x + 40, y + 85);
        }
    }
}
