using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
namespace Qinghe
{
    public sealed partial class CampusUI
    {
        string studyTitle, feedback, lastSpeech;
        int hintCount;
        readonly HashSet<string> selectedItems = new HashSet<string>();
        Exercise[] questions;
        int question;
        bool answered;
        void Study(string title)
        {
            studyTitle = title; feedback = ""; selectedItems.Clear(); entriesScroll = Vector2.zero;
            Set(Mode.Study);
        }
        void Wrong(string id, string reason)
        {
            Data.errors++; feedback = reason;
            Data.review = Data.review.Concat(new[] { id }).Distinct().ToArray(); LocalSave.Write(Data);
        }
        void Quiz(IEnumerable<Exercise> pool)
        {
            questions = pool.OrderBy(t => UnityEngine.Random.value).Take(3).ToArray();
            if (questions.Length == 0) return;
            question = 0; answered = false; Study("小测");
        }
        static string CardBody(int i)
        {
            var q = Stories.All[i]; var tips = Handbook.All[i].tips;
            return q.title + " · 约 " + tips.Length * 3 + " 分钟\n材料　" + string.Join("、", q.materials) + "\n节点　" + q.deadline + "\n" +
            string.Join("\n", tips.Select(t => t.location + " · " + Schedule.Times(t.hours) + "\n" + t.action)) + "\n提醒　" + (q.practice?.Length > 2 ? q.practice[2] : q.steps[0].pause) + "\n" + q.end + "\n游戏改编，以本校当年通知为准。";
        }
        void StudyPanel()
        {
            float x = width / 2 - 420, y = height / 2 - 325;
            Card(x - 24, y, 888, 650);
            var i = Data.selected; var q = Stories.All[i];
            Label(x, y + 15, 680, 50, studyTitle + " · " + (Data.mode == "training" ? "办事训练" : "自由探索"), 24);
            if (Btn(x + 690, y + 15, 150, "返回 Esc")) { Set(Mode.Walk); return; }
            y += 85;
            if (studyTitle == "设置与存档") { Options(x, y); return; }
            if (studyTitle == "选窗口")
            {
                Label(x, y, 840, 100, q.title + "\n" + q.message);
                var role = session.Present.role; int row = 0;
                foreach (var name in Faculty.People.Select(p => p.role).Distinct().Where(r => r != role).Take(2).Concat(new[] { role }).OrderBy(r => r))
                {
                    if (Btn(x, y + 120 + row++ * 66, 840, name))
                    {
                        if (name == role) Study("核对材料"); else Wrong(q.id, "窗口不匹配。想想这件事归谁管，再选一次。");
                    }
                }
            }
            else if (studyTitle == "核对材料")
            {
                int j = 0; foreach (var m in q.materials.Concat(new[] { "社团招新海报", "无关课程笔记" }).OrderBy(t => t))
                {
                    if (Btn(x + j % 2 * 420, y + j / 2 * 65, 410, (selectedItems.Contains(m) ? "● " : "○ ") + m) && !selectedItems.Remove(m)) selectedItems.Add(m);
                    j++;
                }
                if (Btn(x, y + 335, 840, "提交核对"))
                {
                    if (selectedItems.SetEquals(q.materials)) BeginTalk(i);
                    else Wrong(q.id, "请只准备这些材料 · " + string.Join("、", q.materials));
                }
            }
            else if (studyTitle == "办事卡")
            {
                string body = CardBody(i);
                entriesScroll = GUI.BeginScrollView(new Rect(x, y, 840, 345), entriesScroll, new Rect(0, 0, 800, 480));
                Label(0, 0, 800, 470, body, 18); GUI.EndScrollView();
                if (Btn(x, y + 358, 200, Data.saved.Contains(q.id) ? "取消收藏" : "收藏")) Favorite(q.id);
                if (Btn(x + 210, y + 358, 200, "参考资料")) Application.OpenURL(q.url);
                if (Btn(x + 420, y + 358, 200, "学习总结")) Study("学习总结");
                if (Btn(x + 630, y + 358, 200, "下一步")) OpenGuide(1);
                var section = Catalog.Tests.First(t => t.id == q.id).section;
                if (Catalog.Tests.Where(t => t.section == section).All(t => Data.Current(Array.FindIndex(Stories.All, s => s.id == t.id)) == null) && Btn(x, y + 420, 830, section + "篇完成 · 三题复盘")) Quiz(Catalog.Tests.Where(t => t.section == section));
            }
            else if (studyTitle == "小测")
            {
                var test = questions[question];
                Label(x, y, 840, 110, (question + 1) + " / " + questions.Length + "　" + test.question);
                int row = 0;
                foreach (var answer in new[] { test.right, test.wrong }.OrderBy(t => t)) if (!answered && Btn(x, y + 120 + row++ * 78, 840, answer, 72))
                    {
                        if (answer == test.right) { answered = true; Data.review = Data.review.Where(id => id != test.id).ToArray(); LocalSave.Write(Data); feedback = "答对了。" + test.why; }
                        else Wrong(test.id, "再想想。" + test.why);
                    }
                if (answered && Btn(x, y + 300, 840, question + 1 == questions.Length ? "完成复盘" : "下一题"))
                {
                    answered = false; feedback = ""; if (++question >= questions.Length) OpenGuide(6);
                }
            }
            else if (studyTitle == "时间规划")
            {
                Label(x, y, 840, 110, "王老师只在下午三点接待，卡中心上午九点和下午三点开放。每件事需要一个时段。");
                if (Btn(x, y + 150, 840, "上午办卡，下午交材料")) { Data.conflict = true; Jump(15); }
                if (Btn(x, y + 220, 840, "下午同时办理")) Wrong(q.id, "两个窗口需要错开。");
            }
            else
            {
                var done = Stories.All.Where((s, n) => Data.Current(n) == null).ToArray();
                Label(x, y, 840, 180, (done.Length == 20 ? "全部完成！" : "") + "第 " + (Data.day + 1) + " 天 · 完成 " + done.Length + "/20 · 错选 " + Data.errors + " 次\n掌握主题　" + string.Join("、", done.Select(s => s.category).Distinct()));
                if (Btn(x, y + 370, 840, "查看当前办事卡")) Study("办事卡"); if (Btn(x, y + 190, 840, "查看收藏与复习")) OpenGuide(6);
                if (Btn(x, y + 250, 840, "导出匿名统计")) Transfer("统计");
                if (!Data.conflict && Btn(x, y + 310, 840, "时间规划练习")) Study("时间规划");
            }
            Label(x, y + 472, 840, 75, feedback, 17);
        }
    }
}
