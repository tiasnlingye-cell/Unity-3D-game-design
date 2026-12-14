using System;
using System.Linq;
namespace Qinghe
{
    public static class Schedule
    {
        public static readonly int[] All = { 9, 12, 15, 19 };
        public static readonly int[] Work = { 9, 15 };
        public static bool Open(int[] slots, int hour) => Array.IndexOf(slots, hour) >= 0;
        public static string Away(string id, int hour) => hour == 12 ? "正在午休" : hour == 19 ? "已下班" : id == "li" ? "正在授课" : id == "wang" ? "在走访宿舍" : "暂未到岗";
        public static string Bulletin(int hour) => hour == 9 ? "李老师上午在一号楼 201 答疑。" : hour == 12 ? "午休中，行政楼 15 点重新开放。" : hour == 15 ? "王老师正在行政楼 301 接待同学，机房也开放了。" : "二号楼今晚有林学姐答疑。";
        public static int Next(Floor f, int hour)
        {
            var p = Faculty.Find(f.person);
            return All.Where(h => f.hours.Contains(h) && CampusPlan.Find(f.site).hours.Contains(h) && (p == null || p.hours.Contains(h))).OrderBy(h => h < hour ? 24 + h : h).FirstOrDefault();
        }
        public static string Action(int h, int now) => "切到 " + (h < now ? "次日 " : "") + h + ":00";
        public static string Times(int[] slots) => string.Join(":00、", slots) + ":00" + (slots.Contains(9) && slots.Contains(15) && !slots.Contains(12) ? "（午休关闭）" : "");
    }
}
