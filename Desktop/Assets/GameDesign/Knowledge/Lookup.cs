using System;
using System.Linq;
using System.Collections.Generic;
namespace Qinghe
{
    public static class Lookup
    {
        public static IEnumerable<Article> Search(string text)
        {
            var q = string.Concat(text.ToLowerInvariant().Where(c => !" ？?!，。".Contains(c)));
            if (q == "") return Catalog.Articles;
            int Score(Article a)
            {
                var title = a.q.ToLowerInvariant();
                int rank = title.Contains(q) ? 20 : 0;
                foreach (var tag in a.tags.ToLowerInvariant().Split(' '))
                {
                    if (tag.Length < 2) continue;
                    rank += tag == q ? 50 : q.Contains(tag) ? tag.Length * 4 : q.Length >= 2 && tag.Contains(q) ? 2 : 0;
                }
                if (rank == 0 && q.Length >= 4)
                {
                    var count = Enumerable.Range(0, q.Length - 1).Select(i => q.Substring(i, 2)).Distinct().Count(w => title.Contains(w) && !"怎么 什么 办理 如何 申请 时候 哪里 补办 在哪 找谁".Contains(w));
                    if (count >= 2) rank = count;
                }
                return rank;
            }
            return Catalog.Articles.Select(a => new { a, s = Score(a) }).Where(r => r.s > 0).OrderByDescending(r => r.s).Select(r => r.a);
        }
    }
}
