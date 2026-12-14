using UnityEngine;
namespace Qinghe
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        void Start()
        {
            var session = new Session(null);
            var world = gameObject.AddComponent<WorldView>();
            var player = gameObject.AddComponent<Walker>();
            player.Init();
            gameObject.AddComponent<CampusUI>().Init(session, world, player);
        }
    }
}
