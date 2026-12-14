using System;
using System.Linq;
namespace Qinghe
{
    public sealed class Tip
    {
        public string site, room, location, action;
        public int[] hours;
        public Tip(Conversation step, string action)
        {
            var p = Faculty.Find(step.person);
            var f = FloorPlan.Rooms.Single(r => r.person == p.id);
            var building = CampusPlan.Find(f.site);
            site = f.site; room = f.Id;
            location = building.name + " · " + f.level + "F · " + f.room + " · " + p.name;
            this.action = action;
            hours = Schedule.All.Where(h => p.hours.Contains(h) && f.hours.Contains(h) && building.hours.Contains(h)).ToArray();
        }
        public string Advice(int hour)
        {
            if (hours.Length == 0) return "当前没有可用时段，请检查值班安排。";
            string when = hours.Contains(hour) ? "现在就能去。" : "现在办不了，按 Tab 切到 " + (hours.Max() < hour ? "次日 " : "") + (hours.Where(h => h > hour).DefaultIfEmpty(hours[0]).First()) + ":00。";
            return when + "可办理：" + Schedule.Times(hours) + "\n" + location + "\n" + action;
        }
    }

    public sealed class Entry
    {
        public string category, keywords;
        public Tip[] tips;
        public Entry(string category, string tags, string id, params string[] actions)
        {
            var q = Stories.All.Single(s => s.id == id);
            if (q.steps.Length != actions.Length) throw new InvalidOperationException(q.title + " 缺少指引");
            this.category = category;
            tips = q.steps.Select((step, i) => new Tip(step, actions[i])).ToArray();
            keywords = category + " " + tags + " " + q.title + " " + q.message + " " + q.end + " " +
                string.Join(" ", tips.Select(t => t.location + " " + t.action));
        }
    }

    public static class Handbook
    {
        public static readonly Entry[] All = Stories.All.Select(q => new Entry(q.category, q.tags, q.id, q.instructions)).ToArray();
        public static string Answer(Progress p)
        {
            int i = p.selected;
            return p.Current(i) == null ? "已完成。" + Stories.All[i].end : All[i].tips[p.steps[i]].Advice(p.hour);
        }
        public static bool Matches(string query, string words)
        {
            query = query.Trim();
            return query.Length == 0 || words.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                words.Split(' ').Any(t => t.Length >= 2 && !new[] { "老师", "申请", "丢失", "找不到", "预约", "请假" }.Contains(t) && query.Contains(t));
        }
    }
}
