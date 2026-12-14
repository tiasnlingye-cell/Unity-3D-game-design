namespace Qinghe
{
    public sealed class Friend
    {
        public string name, role, greeting, question, answer;
        public Friend(string name, string role, string greeting, string question, string answer)
        {
            this.name = name; this.role = role; this.greeting = greeting;
            this.question = question; this.answer = answer;
        }
    }
    public static class Contacts
    {
        public static readonly Friend[] All = {
            new Friend("果冻橙子","云朵向导","我叫果冻橙子，最喜欢吃果冻橙！迷路了就按 M，我帮你找路。","下一步去哪儿？","打开地图，先到楼门口，再按 E 选楼层。"),
            new Friend("小许","301 室友","我把果冻橙放窗边桌上了，给小云朵留一个。","怎么回寝室？","按 M 选学生公寓，在门口按 E，右下角选 3F。我们住 301！"),
            new Friend("林学姐","学生助理","选课和教务的事都可以来问我。","办事前要准备什么？","带好学生证，记下课程号和问题。行政楼 9 点、15 点开放，别白跑。")
        };
        public static string Reply(int i, Progress p) => i == 0 ? Handbook.Answer(p) : All[i].answer;
    }
}
