using UnityEngine;
namespace Qinghe
{
    public sealed class CampusSound : MonoBehaviour
    {
        AudioSource speaker;
        AudioClip bell, click, step, bird;
        float lastFoot, lastBird;
        AudioClip Tone(string label, float pitch, float seconds)
        {
            int length = (int)(seconds * 16000); var clip = AudioClip.Create(label, length, 1, 16000, false);
            var buffer = new float[length]; for (int i = 0; i < length; i++) { float t = i / 16000f; buffer[i] = Mathf.Sin(2 * Mathf.PI * t * pitch) * Mathf.Sin(Mathf.PI * i / length); }
            clip.SetData(buffer, 0); return clip;
        }
        public void Tap() { speaker.PlayOneShot(click, .28f); }
        public void Walk(bool moving, bool outdoors)
        {
            if (moving && Time.time - lastFoot > .41f) { lastFoot = Time.time; speaker.PlayOneShot(step, .4f); }
            if (outdoors && Time.time - lastBird > 9) { lastBird = Time.time; speaker.PlayOneShot(bird, .14f); }
        }
        void Awake()
        {
            gameObject.AddComponent<AudioListener>();
            speaker = gameObject.AddComponent<AudioSource>();
            speaker.volume = .09f; click = Tone("UI", 620, .055f); step = Tone("Step", 88, .1f); bird = Tone("Bird", 1460, .15f);
            bell = AudioClip.Create("Campus signal", 32000, 1, 16000, false);
            var samples = new float[32000];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / 16000f;
                float f = t < .6f ? 659 : 523;
                if (t >= .6f) t -= .6f;
                samples[i] = Mathf.Sin(2 * Mathf.PI * f * t) * Mathf.Exp(-6 * t) * Mathf.Min(1, t * 45);
            }
            bell.SetData(samples, 0);
        }
        public void Ring() { speaker.PlayOneShot(bell); }
        void OnDestroy() { foreach (var clip in new[] { bell, step, bird, click }) if (clip != null) Destroy(clip); }
    }
}
