using System;
using System.Linq;
using UnityEngine;
namespace Qinghe
{
    public sealed partial class CampusUI
    {
        Article opened;
        bool showDone;
        void Favorite(string id)
        {
            Data.saved = Data.saved.Contains(id) ? Data.saved.Where(v => v != id).ToArray() : Data.saved.Concat(new[] { id }).ToArray();
            LocalSave.Write(Data);
        }
        void Library(float x, float y)
        {
            bool archive = mode == Mode.Login;
            if (opened != null)
            {
                var a = opened;
                Label(x, y, 720, 85, a.q, 22);
                Label(x, y + 90, 720, 175, "先找 " + a.desk + "\n" + a.answer);
                Label(x, y + 270, 720, 48, "核对日期 " + a.@checked + " · 以本校当年通知为准", 16);
                if (Btn(x, y + 340, 220, "参考资料")) Application.OpenURL(a.url);
                if (Btn(x + 240, y + 340, 220, Data.saved.Contains(a.id) ? "取消收藏" : "收藏")) Favorite(a.id);
                if (Btn(x + 480, y + 340, 220, "返回列表")) opened = null;
                int n = Array.FindIndex(Stories.All, s => s.id == a.caseId);
                if (archive && n >= 0 && Btn(x, y + 410, 700, "办事卡 · " + Stories.All[n].title)) archiveCard = n;
                if (!archive && n >= 0 && Btn(x, y + 410, 700, "追踪 · " + Stories.All[n].title)) { Data.selected = n; LocalSave.Write(Data); OpenGuide(1); }
                return;
            }
            var all = Enumerable.Range(0, Stories.All.Length);
            var categories = new[] { "全部" }.Concat(Stories.All.Select(s => s.category)).Concat(Catalog.Articles.Select(a => a.section)).Distinct().ToArray();
            if (page <= 4)
            {
                GUI.SetNextControlName("askCloud");
                var next = GUI.TextField(new Rect(x, y, 510, 48), query, 64, field);
                if (next != query) { query = next; entriesScroll = Vector2.zero; }
                if (focusQuery) { GUI.FocusControl("askCloud"); focusQuery = false; }
                if (Btn(x + 520, y, 200, "分类 · " + categories[category])) { category = (category + 1) % categories.Length; entriesScroll = Vector2.zero; }
                if (Btn(x, y + 58, 340, "已完成 " + all.Count(i => Data.Current(i) == null) + "/20 · " + (showDone ? "收起" : "展开"))) showDone = !showDone;
                if (Data.recent.Length > 0 && Btn(x + 350, y + 58, 365, "最近 · " + Data.recent[0])) query = Data.recent[0];
                else if (Data.recent.Length == 0) Label(x + 350, y + 58, 365, 46, "试试「军训服」「饭卡丢了」", 16);
            }
            else if (page == 6)
            {
                if (Btn(x, y, 230, "学习总结")) Study("学习总结");
                if (Btn(x + 240, y, 230, "反向题")) Quiz(Catalog.Tests.Where(t => t.question.Contains("找错")));
                if (Btn(x + 480, y, 230, "错题 · " + Data.review.Length) && Data.review.Length > 0) Quiz(Catalog.Tests.Where(t => Data.review.Contains(t.id)));
                int j = 0; foreach (var section in new[] { "入学", "学习", "生活", "发展" }) if (Btn(x + 180 * j++, y + 55, 170, section + "篇")) Quiz(Catalog.Tests.Where(t => t.section == section));
            }
            else if (Btn(x, y, 710, "窗口小测")) Quiz(Catalog.Tests.Where(t => t.question.Contains("第一步")));
            string key = query.Trim().TrimEnd('？', '?');
            if (page == 4)
            {
                string reply = new[] { "下一步", "我该什么时候去", "什么时候去", "下一步怎么做", "几点去" }.Contains(key) ? Handbook.Answer(Data) :
                new[] { "你好", "你喜欢什么" }.Contains(key) ? "我喜欢吃果冻橙！" : new[] { "怎么回寝室", "怎么回宿舍" }.Contains(key) ? "按 M 选择学生公寓，按 E 进入 3F 的 301。" : null;
                if (reply != null) { Label(x, y + 140, 720, 220, reply); return; }
            }
            bool Match(string c) => category == 0 || categories[category] == c;
            var articles = Lookup.Search(query).Where(a => Match(a.section) && (page != 5 || a.id.StartsWith("K")) && (page != 6 || Data.saved.Contains(a.id))).ToArray();
            var cases = all.Where(i => page == 4 && query.Length > 0 && articles.Length > 0 ? articles[0].caseId == Stories.All[i].id : page == 6 ? Data.saved.Contains(Stories.All[i].id) : page != 5 && Match(Stories.All[i].category) && (showDone || query != "" || Data.Current(i) != null) && (Handbook.Matches(query, Handbook.All[i].keywords) || articles.Any(a => a.caseId == Stories.All[i].id))).ToArray();
            if (cases.Length + articles.Length == 0) { Label(x, y + 130, 720, 130, page == 6 ? "收藏问答或办事卡后，可以在此回看。" : "没找到相关内容，试试「成绩」「挂失」「室友」，或咨询学生事务大厅。"); if (!archive && page != 6 && Btn(x, y + 290, 710, "查找窗口")) OpenGuide(5); return; }
            float start = 120;
            if (page == 4 && articles.Length > 0 && key != "") { Label(x, y + 110, 720, 118, articles[0].desk + " · " + articles[0].answer, 17); start = 240; }
            entriesScroll = GUI.BeginScrollView(new Rect(x, y + start, 720, 530 - start), entriesScroll, new Rect(0, 0, 685, (cases.Length + articles.Length) * 60));
            int picked = -1, row = 0;
            foreach (int i in cases) if (Btn(0, row++ * 60, 680, (i == Data.selected ? "● " : "") + Stories.All[i].category + " · " + Stories.All[i].title + (archive ? " · 办事卡" : Data.Current(i) == null ? " · 已完成" : " · 追踪"))) picked = i;
            foreach (var a in articles) if (Btn(0, row++ * 60, 680, a.id + " · " + a.q, 56)) opened = a;
            GUI.EndScrollView();
            if (archive) { archiveCard = picked; return; }
            if (picked >= 0 || opened != null)
            {
                if (query.Trim() != "") Data.recent = new[] { query }.Concat(Data.recent).Distinct().Take(6).ToArray();
                if (picked >= 0) Data.selected = picked;
                LocalSave.Write(Data);
                if (picked >= 0) { if (page == 6 || Data.Current(picked) == null) Study("办事卡"); else OpenGuide(1); }
            }
        }
    }
}
