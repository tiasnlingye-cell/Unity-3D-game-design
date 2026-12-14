using System.Collections.Generic;
using UnityEngine;
namespace Qinghe
{
    public sealed class WorldView : MonoBehaviour
    {
        GameObject root;
        Light sun;
        readonly Dictionary<string, Material> palette = new Dictionary<string, Material>();

        readonly Dictionary<string, GameObject> cache = new Dictionary<string, GameObject>();
        GameObject actor;
        Session current;
        Camera cameraView;
        public float Switched { get; private set; }
        public Vector3 Anchor(Vector3 local) => actor == null ? local : actor.transform.TransformPoint(local);
        void Populate(GameObject parent, Geometry shape)
        {
            foreach (var p in shape.parts)
            {
                var obj = GameObject.CreatePrimitive(p.round ? PrimitiveType.Sphere : PrimitiveType.Cube);
                obj.transform.SetParent(parent.transform, false);
                obj.transform.localPosition = new Vector3(p.x, p.y, p.z);
                obj.transform.localScale = new Vector3(p.w, p.h, p.d);
                obj.GetComponent<Collider>().enabled = p.solid;
                var renderer = obj.GetComponent<Renderer>();
                if (!palette.TryGetValue(p.color, out var mat))
                {
                    mat = new Material(renderer.sharedMaterial);
                    ColorUtility.TryParseHtmlString("#" + p.color, out var color);
                    mat.color = color;
                    if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0);
                    palette.Add(p.color, mat);
                }
                renderer.sharedMaterial = mat;
            }
        }
        void LateUpdate()
        {
            if (actor == null) return;
            bool animate = current.data.motion;
            var v = cameraView.transform.position;
            float turn = animate ? Mathf.Clamp(Mathf.Atan2(-v.x, -v.z) * Mathf.Rad2Deg, -36, 36) : 0;
            actor.transform.localRotation = Quaternion.Euler(0, turn, 0);
            actor.transform.localPosition = Vector3.up * (animate ? .009f * Mathf.Sin(2.5f * Time.time) : 0);
        }
        public void Build(Session session, Camera eye)
        {
            Switched = Time.unscaledTime; current = session; cameraView = eye;
            if (root != null) root.SetActive(false);
            if (actor != null) actor.SetActive(false); actor = null;
            var f = session.Room;
            string key = f?.Id ?? "campus" + session.data.hour;
            if (!cache.TryGetValue(key, out root))
            {
                root = new GameObject(f?.room ?? "青禾大学"); cache.Add(key, root);
                var shape = f == null ? Grounds.Build() : Interior.Build(f, null);
                if (f == null) shape.parts.AddRange(CampusLife.At(session.data.hour).parts);
                Populate(root, shape);
            }
            root.SetActive(true);
            var p = session.Present;
            if (p != null)
            {
                string id = "npc-" + p.id;
                if (!cache.TryGetValue(id, out actor))
                {
                    actor = new GameObject(p.name); cache.Add(id, actor);
                    var body = new Geometry(); body.Human(p); Populate(actor, body);
                }
                actor.SetActive(true);
            }
            if (sun == null)
            {
                sun = new GameObject("Sun").AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.shadows = LightShadows.Soft;
            }
            var night = session.data.hour == 19 && f == null;
            sun.transform.rotation = Quaternion.Euler(session.data.hour == 12 ? 75 : 42, 36, 0);
            sun.intensity = night ? .35f : .93f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = night ? new Color(.38f, .43f, .6f) : new Color(.86f, .86f, .88f);
            eye.backgroundColor = night ? new Color(.12f, .18f, .36f) : new Color(.52f, .8f, .98f);
        }
        void OnDestroy() { if (sun != null) Destroy(sun.gameObject); foreach (var go in cache.Values) Destroy(go); foreach (var mat in palette.Values) Destroy(mat); }
    }
}
