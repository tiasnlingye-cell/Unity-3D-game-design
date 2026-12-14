using UnityEngine;
namespace Qinghe
{
    public sealed partial class CampusUI
    {
        Floor shown;
        Geometry diagram;
        Floor lastDrawing;
        static void Fill(float x, float y, float w, float h, string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color paint);
            GUI.color = paint;
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        bool Locked(Site s) => (Data.mode == "training" || Data.explore) && System.Array.IndexOf(Data.visited, s.id) < 0;
        void TravelTo(Site s)
        {
            if (Locked(s))
            {
                speech = "首次步行解锁。到" + s.name + "门口按 E 即可。按 F 可先离开室内，训练模式需先步行。";
                Set(Mode.Notice); return;
            }
            session.Leave(); Refresh(s);
        }
        void Atlas(float x, float y)
        {
            Label(x, y, 800, 38, "校园地图     /     选择建筑传送到门口", 23);
            float top = y + 50;
            Fill(x, top, 800, 343, "82ac8c");
            Fill(x + 353, top, 94, 343, "f0d9b4");
            foreach (int z in new[] { 9, -19, 26, -4 }) Fill(x + 80, top + (5 - z) * 4 + 151, 640, 42, "f0d9b4");
            Fill(x + 522, top + 179, 156, 29, "c67957");
            Label(x + 522, top + 179, 156, 29, "操场", 16);
            Label(x + 690, top + 10, 90, 32, "北 ↑");
            var task = Data.Current(Data.selected);
            foreach (var s in CampusPlan.Sites)
            {
                bool target = task != null && System.Array.Exists(FloorPlan.Rooms, r => r.site == s.id && r.person == task.person);
                string status = Schedule.Open(s.hours, Data.hour) ? "开放" : "闭馆";
                if (Locked(s)) status = "步行解锁";
                if (Btn(x + 312 + s.x * 10, top + 146 + (2 - s.z) * 4, 176, (target ? "任务 · " : "") + s.name + "\n" + status, 50))
                {
                    TravelTo(s);
                    return;
                }
            }
            float px = session.Room == null ? player.transform.position.x : nearby.x;
            float pz = session.Room == null ? player.transform.position.z : nearby.z - 3;
            Fill(x + 392 + px * 10, top + 164 + (5 - pz) * 4, 16, 16, "fffefa");
            Fill(x + 395 + px * 10, top + 167 + (5 - pz) * 4, 10, 10, "2186d0");
            string route = "蓝点是你的位置。到了门口按 " + Binding(KeyCode.E) + "，右下角可以挑楼层。";
            if (task != null)
            {
                var dest = CampusPlan.Find(System.Array.Find(FloorPlan.Rooms, r => r.person == task.person).site);
                float distance = Mathf.Abs(px) + Mathf.Abs(dest.z - 3 - pz) + Mathf.Abs(dest.x);
                if (Mathf.Abs(px - dest.x) < 2 && Mathf.Abs(dest.z - 3 - pz) < 2) distance = 0;
                route = dest.name + " · 沿主路往" + (dest.z - 3 > pz ? "北" : "南") + "，约 " + Mathf.CeilToInt(distance / 4) + " 秒（不计绕行）。按 " + Binding(KeyCode.E) + " 看楼层。";
            }
            Guide(x + 25, y + 403, route);
        }
        void Floors(float x, float y)
        {
            Label(x, y, 720, 46, nearby.name + "    /    " + shown.level + "F    楼层导览", 24);
            if (lastDrawing != shown)
            {
                lastDrawing = shown;
                diagram = Interior.Build(shown, null);
            }
            float top = y + 63;
            Fill(x - 32, top - 4, 414, 414, "639688");
            Fill(x - 28, top, 406, 406, "f2e4bf");
            foreach (var p in diagram.parts)
            {
                if (!p.solid || p.w >= 14 || p.d >= 14) continue;
                Fill(x + 175 + (p.x - p.w / 2) * 29, top + 203 - (p.z + p.d / 2) * 29, p.w * 29, p.d * 29, p.color);
            }
            void Zone(float u, float v, string title)
            {
                Card(x + u - 51, top + v - 16, 102, 32);
                Label(x + u - 51, top + v - 16, 102, 32, title, 15);
            }
            var teacher = Faculty.Find(shown.person);
            if (shown.Id == Dormitory.Home)
            {
                foreach (int i in new[] { -1, 1 })
                    foreach (int j in new[] { -1, 1 }) Zone(175 + i * 137, 203 + j * 74, "床铺");
                Zone(175, 44, "窗边书桌");
            }
            else
            {
                Zone(59, 141, "窗边座位"); Zone(291, 141, "窗边座位");
            }
            Zone(175, 203, teacher?.name ?? "活动区");
            Zone(175, 372, "↑ 入口");
            float right = x + 400;
            Label(right, top, 332, 48, shown.room, 22);
            var times = System.Array.FindAll(shown.hours, h => Schedule.Open(nearby.hours, h));
            Label(right, top + 50, 332, 55, "开放  " + Schedule.Times(times), 16);
            bool ok = session.CanVisit(shown);
            if (teacher != null) Label(right, top + 108, 332, 62, teacher.name +
                (ok && Schedule.Open(teacher.hours, Data.hour) ? " · 在岗" : " · 不在岗") + "\n" + Schedule.Times(teacher.hours));
            int next = Schedule.Next(shown, Data.hour);
            if (next != 0 && next != Data.hour && Btn(right, top + 295, 330, Schedule.Action(next, Data.hour), 39))
            {
                var destination = shown; var building = nearby; Jump(next); nearby = building; Set(Mode.Floors); shown = destination; return;
            }
            if (ok && next == Data.hour && Btn(right, top + 184, 330, ok ? "进入 " + shown.room : "暂未开放") && session.Enter(shown))
            {
                Refresh(nearby); return;
            }
            if (session.Room != null && Btn(right, top + 245, 330, "离开大楼")) { ExitBuilding(); return; }
            var levels = System.Array.FindAll(FloorPlan.Rooms, r => r.site == nearby.id);
            for (int i = 0; i < levels.Length; i++)
            {
                var f = levels[i];
                if (Btn(right + 330 - (levels.Length - i) * 94, top + 350, 88, (f == shown ? "● " : "") + f.level + "F")) shown = f;
            }
        }
    }
}
