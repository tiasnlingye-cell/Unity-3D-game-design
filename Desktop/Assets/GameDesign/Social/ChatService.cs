using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Qinghe
{
    [Serializable]
    public class Mail
    {
        public long id;
        public string sender, recipient, body;
    }
    [Serializable]
    public class Roster
    {
        public string name, token, error;
        public string[] friends, incoming, pending;
        public Mail[] messages;
    }
    [Serializable]
    public class Payload
    {
        public string name, password, token, peer, body;
    }
    public sealed class ChatService : IDisposable
    {
        readonly HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
        readonly string url = Environment.GetEnvironmentVariable("QINGHE_CHAT_URL") ?? "http://127.0.0.1:17326";
        public async Task<Roster> Post(string op, Payload payload)
        {
            var uri = new Uri(url.TrimEnd('/') + "/api/" + op);
            if (!uri.IsLoopback && uri.Scheme != "https") throw new InvalidOperationException("远程服务请使用 HTTPS。");
            using (var content = new StringContent(JsonUtility.ToJson(payload), Encoding.UTF8, "application/json"))
            using (var response = await client.PostAsync(uri, content))
            {
                response.EnsureSuccessStatusCode();
                return JsonUtility.FromJson<Roster>(await response.Content.ReadAsStringAsync());
            }
        }
        public void Dispose() => client.Dispose();
    }
}
