using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Qinghe;

void Require(bool test, string name) { if (!test) throw new Exception(name); }
var floors = FloorPlan.Rooms;
var profiles = new ProfileStore(Path.Combine("Check", "obj", "accounts"));
profiles.Write("小许A", "one");
profiles.Write("小许a", "two");
profiles.Write("小许A", "three");
Require(profiles.Read("小许A") == "three" && profiles.Read("小许a") == "two", "separate profiles");
Require(!ProfileStore.Allowed("../bad"), "bad nickname");
var home = FloorPlan.Find(Dormitory.Home);
Require(home != null && Schedule.All.All(h => Schedule.Open(home.hours, h)), "home available");
var furniture = Interior.Build(home, null).parts;
Require(furniture.Count(p => p.h == 2.5f && p.solid) == 16, "four loft beds");
Require(furniture.All(p => !p.solid || Math.Abs(p.x) > p.w / 2 + .33f || Math.Abs(p.z + 4) > p.d / 2 + .33f), "spawn clear");
var campus = Grounds.Build().parts;
foreach (var site in CampusPlan.Sites)
    Require(campus.All(p => !p.solid || Math.Abs(p.x - site.x) > p.w / 2 + .33f || Math.Abs(p.z - site.z + 3) > p.d / 2 + .33f), "entrance clear");
Require(Contacts.Reply(0, new Progress()).Contains("李老师"), "guide knows goal");
Require(floors.Select(f => f.Id).Distinct().Count() == floors.Length, "duplicate rooms");
var game = new Session(null);
foreach (var story in Stories.All) foreach (var step in story.steps)
    {
        game.data.selected = Array.IndexOf(Stories.All, story);
        var room = floors.Single(f => f.person == step.person);
        game.ChangeTime(Faculty.Find(step.person).hours.First());
        Require(game.Enter(room) && game.Present.id == step.person, "unreachable");
        Require(game.Finish(step) && !game.Finish(step), "advance once");
    }
Require(new Session(new Progress { steps = new[] { 1, 1, 0 } }).data.steps[1] == 1, "migration");
game.ChangeTime(19);
Require(game.Room == null && !game.Enter(FloorPlan.Find("office1")), "closed");
Require(game.Enter(FloorPlan.Find("east2")) && game.Present == null, "away");
Require(new Session(new Progress { hour = 3 }).data.hour == 9, "restore");
for (int i = 0; i < Stories.All.Length; i++)
{
    var q = Stories.All[i];
    var p = new Progress { selected = i };
    foreach (var step in q.steps)
    {
        var tip = Handbook.All[i].tips[p.steps[i]];
        Require(tip.hours.Length > 0 && FloorPlan.Find(tip.room).person == step.person, "guide mapping");
        foreach (int hour in Schedule.All)
        {
            p.hour = hour;
            Require(Handbook.Answer(p).Contains("现在就能去") == tip.hours.Contains(hour), "guide time");
        }
        p.steps[i]++;
    }
    Require(Handbook.Answer(p).Contains(q.end), "guide finish");
}
Require(Catalog.Articles.Length == 102 && Catalog.Articles.All(a => a.url.StartsWith("https://") || a.url.StartsWith("http://")), "102 articles");
Require(Stories.All.Length == 20 && Catalog.Tests.Length == 40, "training data");
foreach (int size in new[] { 3, 12 })
{
    var prior = new Progress { steps = new int[size], selected = 1 }; prior.steps[1] = 1;
    Require(prior.Valid() && prior.steps.Length == 20 && prior.steps[1] == 1, "legacy " + size);
}
Require(Catalog.Tests.GroupBy(t => t.section).Count() == 4 && Catalog.Tests.GroupBy(t => t.section).All(g => g.Select(t => t.id).Distinct().Count() == 5), "chapter coverage");
Require(Catalog.Articles.All(a => !string.IsNullOrWhiteSpace(a.answer) && !string.IsNullOrEmpty(a.@checked) && (string.IsNullOrEmpty(a.caseId) || Stories.All.Any(q => q.id == a.caseId))), "linked articles");
var training = new Progress();
training.steps[0] = 1; training.Swap(); Require(training.steps[0] == 0 && training.mode == "training", "isolated training");
training.day = 3; training.Swap(); Require(training.steps[0] == 1 && training.day == 0, "restore free progress");
using (var fixtures = JsonDocument.Parse(File.ReadAllText("Check/questions.json")))
{
    foreach (var test in fixtures.RootElement.EnumerateArray())
    {
        var input = test.GetProperty("q").GetString();
        Require(Lookup.Search(input).FirstOrDefault()?.id == test.GetProperty("id").GetString(), input);
    }
}
Require(!Lookup.Search("怎么修理月球").Any(), "unknown topic");
var model = new
{
    handbook = Handbook.All.Select(e => new { e.category, e.keywords, tips = e.tips.Select(t => new { t.site, t.room, advice = Schedule.All.Select(t.Advice) }) }),
    sites = CampusPlan.Sites,
    friends = Contacts.All,
    articles = Catalog.Articles,
    tests = Catalog.Tests,
    school = Catalog.School.name,
    home = Dormitory.Home,
    floors,
    people = Faculty.People,
    stories = Stories.All,
    hours = Schedule.All,
    campus = Grounds.Build().parts,
    life = Schedule.All.ToDictionary(h => h, h => CampusLife.At(h).parts),
    rooms = floors.ToDictionary(f => f.Id, f => Interior.Build(f, null).parts),
    actors = Faculty.People.ToDictionary(p => p.id, p => { var g = new Geometry(); g.Human(p); return g.parts; })
};
var json = JsonSerializer.Serialize(model, new JsonSerializerOptions { IncludeFields = true });
File.WriteAllText("Web/data.js", "const campusData=" + json + ";");
Directory.CreateDirectory("Mobile");
File.Copy("Web/ui/orange.svg", "Mobile/orange.svg", true);
File.Copy("Web/guide/library.js", "Mobile/library.js", true);
File.WriteAllText("Mobile/content.js", "const campusData=" + JsonSerializer.Serialize(new { model.articles, model.tests, model.stories, model.people, model.sites, model.floors, model.handbook }, new JsonSerializerOptions { IncludeFields = true }) + ";");
foreach (var file in Directory.EnumerateFiles("Content", "*.json", SearchOption.AllDirectories))
{
    var dest = Path.Combine("Desktop/Assets/Resources", file);
    Directory.CreateDirectory(Path.GetDirectoryName(dest));
    File.Copy(file, dest, true);
}
Console.WriteLine("PASS: all conversations, time gates, restoration, preview export.");
