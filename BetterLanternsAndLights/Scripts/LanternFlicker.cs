using UnityEngine;
using static BetterLanternsAndLights.Configs;

namespace BetterLanternsAndLights
{
    internal class LanternFlicker : MonoBehaviour
    {
        private bool isStreetLight = false;
        internal bool IsFlickering { get; private set; } = false;

        private Light light;
        private Renderer paperRenderer;
        private Material paperMaterial;

        private Material paperOnMat;
        private Material paperOffMat;
        private Color baseEmission;

        private float slowTime;
        private float fastTime;

        private float minIntensity = 1f;
        internal float maxIntensity = 1.5f;

        private float minEmission = 0.5f;
        private float maxEmission = 0.8f;

        private float minWindSpeed = 20f;
        private float maxWindSpeed = 40f;

        private float minFlickerSpeed = 0.5f;
        private float maxFlickerSpeed = 2f;

        private float minFastSpeed = 6f;
        private float maxFastSpeed = 15f;

        private float minFastAmount = 0.2f;
        private float maxFastAmount = 0.5f;

        internal float lightIntensity;
        internal bool isInside = false;

        private void Awake()
        {
            Renderer paperRenderer = null;
            light = GetComponentInChildren<Light>();

            if (light != null)
            {
                maxIntensity = light.intensity;
                minIntensity = light.intensity - 0.5f;
            }

            var shipItemLight = GetComponent<ShipItemLight>();
            if (shipItemLight != null)
            {
                paperRenderer = shipItemLight.GetPrivateField<Renderer>("paperRenderer");
                paperOffMat = shipItemLight.GetPrivateField<Material>("paperOffMat");
                paperOnMat = paperRenderer?.sharedMaterial;
            }

            var islandStreetlight = GetComponent<IslandStreetlight>();
            if (islandStreetlight != null)
            {
                paperRenderer = islandStreetlight.GetPrivateField<Renderer>("renderer");
                paperOffMat = islandStreetlight.GetPrivateField<Material>("offMat");
                paperOnMat = paperRenderer?.sharedMaterial;

                isStreetLight = true;
            }

            if (paperRenderer != null)
                paperMaterial = paperRenderer.material;

            if (paperOnMat != null)
                baseEmission = paperOnMat.GetColor("_EmissionColor");

            // Give each lantern its own flicker pattern.
            slowTime = Random.value * 100f;
            fastTime = Random.value * 100f;
        }

        private void OnEnable()
        {
            LanternFlickerManager.Register(this);
        }

        private void OnDisable()
        {
            IsFlickering = false;
            LanternFlickerManager.Unregister(this);
        }

        internal void SetFlicker(bool enable)
        {
            if (!gameObject.activeInHierarchy)
                return;

            IsFlickering = enable && enableLanternFlicker.Value;
        }

        internal void UpdateFlicker(float deltaTime, float windAmount)
        {
            if (!IsFlickering || !enableLanternFlicker.Value)
                return;

            if (light == null)
                return;

            // Wind has no effect indoors or on streetlights.
            if (isInside || isStreetLight)
                windAmount = 0f;

            // Calculate flicker speeds.
            var slowSpeed = Mathf.Lerp(minFlickerSpeed, maxFlickerSpeed, windAmount);
            var fastSpeed = Mathf.Lerp(minFastSpeed, maxFastSpeed, windAmount);
            slowTime += deltaTime * slowSpeed;
            fastTime += deltaTime * fastSpeed;

            // Generate independent slow and fast flickering.
            var slow = Mathf.PerlinNoise(slowTime, 0f);
            var fast = Mathf.PerlinNoise(fastTime, 100f);
            var fastAmount = Mathf.Lerp(minFastAmount, maxFastAmount, windAmount);
            var slowAmount = 1f - fastAmount;

            var flicker = Mathf.Clamp01(slow * slowAmount + fast * fastAmount);

            // Update light intensity.
            lightIntensity = Mathf.Lerp(minIntensity, maxIntensity, flicker);
            light.intensity = lightIntensity;

            if (paperOffMat == null)
                return;

            var materialAmount = Mathf.Lerp(0.9f, 1.0f, flicker);
            paperMaterial.Lerp(paperOffMat, paperOnMat, materialAmount);

            var emissionStrength = Mathf.Lerp(minEmission, maxEmission, flicker);
            paperMaterial.SetColor("_EmissionColor", baseEmission * emissionStrength);
        }
    }
}
