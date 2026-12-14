using UnityEngine;
namespace Qinghe
{
    public sealed partial class CampusUI
    {
        void Journal(float x, float y)
        {
            Label(x, y, 796, 46, "新生手记 · " + Data.DateLabel + " · " + System.Array.FindAll(Stories.All, s => Data.Current(System.Array.IndexOf(Stories.All, s)) == null).Length + "/20", 25);
            if (Btn(x, y + 56, 796, Stories.All[Data.selected].title + "    /    点击查看全部任务")) OpenGuide(2);
            Label(x, y + 105, 796, 100, Stories.All[Data.selected].message + "\n" + Data.Hint(), 18);
            for (int i = 0; i < Schedule.All.Length; i++)
            {
                int h = Schedule.All[i];
                if (!Btn(x + 199 * i, y + 220, 189, (h < Data.hour ? "次日 " : "") + h + ":00")) continue;
                var old = session.Room;
                session.ChangeTime(h);
                LocalSave.Write(Data);
                if (old == null) { world.Build(session, player.Eye); Set(Mode.Walk); }
                else Refresh(nearby);
                if (Data.sound) GetComponent<CampusSound>().Ring();
                Notify("校园广播", Schedule.Bulletin(h));
                return;
            }
            Label(x, y + 268, 796, 50, Schedule.Bulletin(Data.hour), 16);
            if (Btn(x, y + 327, 180, Data.mode == "free" ? "切到办事训练" : "回到自由探索")) { Data.Swap(); Restart(Data); return; }
            if (Btn(x + 190, y + 327, 180, "办事卡")) Study("办事卡");
            if (Btn(x + 380, y + 327, 190, "收藏与复习")) OpenGuide(6);
            if (Btn(x + 580, y + 327, 210, "设置与存档")) Study("设置与存档");
            if (Btn(x + 290, y + 463, 207, "校铃 " + (Data.sound ? "开" : "关"), 38)) { Data.sound = !Data.sound; LocalSave.Write(Data); if (Data.sound) GetComponent<CampusSound>().Ring(); }
            if (Data.mode == "training") { if (Btn(x, y + 463, 270, "时间规划练习", 38)) Study("时间规划"); } else if (Btn(x, y + 463, 270, "首次步行解锁 · " + (Data.explore ? "开" : "关"), 38)) { Data.explore = !Data.explore; LocalSave.Write(Data); }
            if (session.Room?.Id == Dormitory.Home && Btn(x + 515, y + 463, 270, "睡到明早", 38)) { Data.day++; Data.hour = 9; LocalSave.Write(Data); Refresh(nearby); }
            if (Btn(x, y + 410, 240, "校园地图")) Set(Mode.Map);
            if (Btn(x + 270, y + 410, 246, "镜头晃动  " + (Data.motion ? "开" : "关"))) { Data.motion = !Data.motion; LocalSave.Write(Data); }
            if (Btn(x + 535, y + 410, 248, "出生点  " + (Data.plaza ? "校园广场" : "寝室 301"))) { Data.plaza = !Data.plaza; LocalSave.Write(Data); }
        }
    }
}
