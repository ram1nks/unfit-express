using UnityEngine;

namespace UnfitExpress.World
{
    public sealed class ZoneBeacon : MonoBehaviour
    {
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer[] glowRenderers;
        [SerializeField] private GameObject beam;
        [SerializeField] private Color activeColor = new Color(0.1f, 1f, 0.35f);
        [SerializeField] private Color completedColor = new Color(0.12f, 0.3f, 0.15f);
        [SerializeField] private float intensity = 3f;
        [SerializeField] private float pulseSpeed = 2.5f;

        private MaterialPropertyBlock block;
        private bool completed;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
        }

        private void Update()
        {
            float pulse = completed ? 0.25f : Mathf.Lerp(0.6f, 1.2f, (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f);
            Color baseColor = completed ? completedColor : activeColor;
            Apply(baseColor, baseColor * intensity * pulse);
        }

        public void SetCompleted(bool value)
        {
            completed = value;
            if (beam != null)
            {
                beam.SetActive(!value);
            }
        }

        private void Apply(Color baseColor, Color emission)
        {
            foreach (Renderer glowRenderer in glowRenderers)
            {
                glowRenderer.GetPropertyBlock(block);
                block.SetColor(BaseColorId, baseColor);
                block.SetColor(EmissionColorId, emission);
                glowRenderer.SetPropertyBlock(block);
            }
        }
    }
}
