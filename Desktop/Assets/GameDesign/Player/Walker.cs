using UnityEngine;
namespace Qinghe
{
    public sealed class Walker : MonoBehaviour
    {
        public Camera Eye { get; private set; }
        CharacterController body;
        public float sensitivity = 2; public bool smooth = true; float yaw, pitch, bump, viewPitch;
        public void Init()
        {
            body = gameObject.AddComponent<CharacterController>();
            body.height = 1.76f; body.radius = .32f; body.center = Vector3.up * .88f;
            body.stepOffset = .08f; body.skinWidth = .025f;
            Eye = new GameObject("FirstPerson").AddComponent<Camera>();
            Eye.transform.SetParent(transform, false);
            Eye.transform.localPosition = Vector3.up * 1.55f;
            Eye.clearFlags = CameraClearFlags.SolidColor;
            Eye.nearClipPlane = .035f;
            Eye.fieldOfView = 68;
            Eye.tag = "MainCamera";
        }
        public void Place(float x, float z)
        {
            body.enabled = false;
            transform.position = new Vector3(x, 0, z);
            body.enabled = true;
            yaw = pitch = viewPitch = 0;
            transform.rotation = Quaternion.identity;
        }
        public void Walk(bool look)
        {
            if (look)
            {
                yaw += Input.GetAxisRaw("Mouse X") * sensitivity;
                pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * sensitivity, -74, 74);
                var target = Quaternion.Euler(0, yaw, 0); transform.rotation = smooth ? Quaternion.Slerp(transform.rotation, target, 1 - Mathf.Exp(-40 * Time.deltaTime)) : target;
            }
            var v = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
            float speed = Input.GetKey(KeyCode.LeftShift) ? 7 : 4;
            body.Move(transform.TransformDirection(Vector3.ClampMagnitude(v, 1)) * speed * Mathf.Min(.05f, Time.deltaTime));
        }
        public void Flinch() { bump = .32f; }
        public void Frame(bool talking)
        {
            bump = Mathf.Max(0, bump - Time.unscaledDeltaTime);
            float lean = Mathf.Sin(bump * 42) * bump * 2.8f;
            if (talking)
            {
                Eye.transform.position = new Vector3(0, 1.52f, -1.64f);
                Eye.transform.rotation = Quaternion.Euler(8, 0, lean);
            }
            else
            {
                Eye.transform.localPosition = Vector3.up * 1.55f;
                viewPitch = smooth ? Mathf.Lerp(viewPitch, pitch, 1 - Mathf.Exp(-40 * Time.deltaTime)) : pitch; Eye.transform.localRotation = Quaternion.Euler(viewPitch, 0, 0);
            }
        }
        public float Distance(float x, float z) => Vector3.Distance(transform.position, new Vector3(x, 0, z));
    }
}
