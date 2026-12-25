// Written with Claude; edited by Ramin: glowing ring at the delivery point
using UnityEngine;

namespace UnfitExpress.World
{
    /// <summary>The glowing ring on a doorstep. It breathes while a parcel is due and goes dim once delivered.</summary>
    public sealed class ZoneBeacon : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer[] glowRenderers;
        [SerializeField] private Light glowLight;
        [SerializeField] private Color activeColor = new Color(1f, 0.353f, 0.122f);
        [SerializeField] private Color completedColor = new Color(0.45f, 0.25f, 0.18f, 0.5f);
        [SerializeField] private float intensity = 1.6f;
        [SerializeField] private float lightIntensity = 2.5f;
        [SerializeField] private float pulseSpeed = 1.8f;

        private MaterialPropertyBlock block;
        private bool completed;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
        }

        private void Update()
        {
            float pulse = Mathf.Lerp(0.75f, 1.15f, (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f);
            Color color = completed ? completedColor : activeColor * (intensity * pulse);
            color.a = completed ? completedColor.a : 1f;

            foreach (Renderer glowRenderer in glowRenderers)
            {
                glowRenderer.GetPropertyBlock(block);
                block.SetColor(BaseColorId, color);
                glowRenderer.SetPropertyBlock(block);
            }

            if (glowLight != null)
            {
                glowLight.enabled = !completed;
                glowLight.intensity = lightIntensity * pulse;
            }
        }

        public void SetCompleted(bool value)
        {
            completed = value;
        }
    }
}
