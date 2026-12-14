using System;
using System.Linq;
namespace Qinghe
{
    [Serializable]
    public class Record
    {
        public int day;

        public string[] visited = new[] { "dorm" };
        public string[] review = Array.Empty<string>(); public int errors; public bool conflict;
        public string DateLabel => "第" + (day / 7 + 1) + "周 周" + "一二三四五六日"[day % 7];
        public int hour = 9, selected;
        public int[] steps = new int[Stories.All.Length];
        public bool Normalize(string[] old, string[] current)
        {
            if (day < 0 || day > 1000000 || errors < 0 || !Schedule.Open(Schedule.All, hour) || steps == null || steps.Length != old.Length || selected < 0 || selected >= old.Length || old.Distinct().Count() != old.Length || old.Any(id => !current.Contains(id))) return false;
            var saved = steps;
            selected = Array.IndexOf(current, old[selected]);
            steps = Array.ConvertAll(current, id => { int i = Array.IndexOf(old, id); return i < 0 ? 0 : saved[i]; });
            visited = visited ?? new[] { "dorm" }; review = review ?? Array.Empty<string>();
            return review.All(current.Contains) && steps.Select((v, i) => v >= 0 && v <= Stories.All[i].steps.Length).All(b => b);
        }
    }
    [Serializable]
    public sealed class Progress : Record
    {
        public string[] ids; public int version = 2;
        public string mode = "free";
        public Record other;
        public bool explore, sound;
        public string[] saved = Array.Empty<string>(), recent = Array.Empty<string>();
        public bool motion = true;
        public bool plaza;
        public string[] replies = new string[3];
        public bool Valid()
        {
            var current = Stories.All.Select(s => s.id).ToArray();
            if (steps == null) return false;
            var old = ids == null || ids.Length == 0 ? current.Take(steps.Length).ToArray() : ids;
            if (!Normalize(old, current)) return false;
            if (other?.steps?.Length > 0 && !other.Normalize(old, current)) return false;
            if (other?.steps == null || other.steps.Length == 0) other = new Record { selected = Math.Max(0, Array.IndexOf(current, "drill")) };
            ids = current; version = 2;
            if (string.IsNullOrEmpty(mode)) mode = "free";
            saved = saved ?? Array.Empty<string>(); recent = recent ?? Array.Empty<string>();
            return mode == "training" || mode == "free";
        }

        public void Swap()
        {
            if (!Valid()) throw new InvalidOperationException();
            (steps, other.steps) = (other.steps, steps); (visited, other.visited) = (other.visited, visited);
            (review, other.review) = (other.review, review); (selected, other.selected) = (other.selected, selected);
            (day, other.day) = (other.day, day); (hour, other.hour) = (other.hour, hour);
            (errors, other.errors) = (other.errors, errors); (conflict, other.conflict) = (other.conflict, conflict);
            mode = mode == "free" ? "training" : "free";
        }
        public Conversation Current(int i)
        {
            var list = Stories.All[i].steps;
            return steps[i] < list.Length ? list[steps[i]] : null;
        }

        public string Hint()
        {
            var q = Current(selected);
            if (q == null) return Stories.All[selected].end;
            var f = Array.Find(FloorPlan.Rooms, r => r.person == q.person);
            var p = Faculty.Find(q.person);
            return CampusPlan.Find(f.site).name + "  /  " + f.room + "\n" + p.name + "   " + Schedule.Times(p.hours);
        }
    }
}
