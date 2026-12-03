using System.Collections.Generic;
using UnityEngine;

namespace BetterLanternsAndLights
{
    internal class LanternFlickerManager : MonoBehaviour
    {
        private static readonly List<LanternFlicker> lanterns = new List<LanternFlicker>();

        private static float windAmount;
        private static float windCheckTimer;

        internal static void Register(LanternFlicker lantern)
        {
            if (!lanterns.Contains(lantern))
                lanterns.Add(lantern);
        }

        internal static void Unregister(LanternFlicker lantern)
        {
            lanterns.Remove(lantern);
        }

        private void Update()
        {
            // Wind doesn't need to be checked every frame.
            windCheckTimer += Time.deltaTime;

            if (windCheckTimer >= 0.1f)
            {
                windCheckTimer = 0f;

                float windSpeed = Wind.currentWind.magnitude;

                windAmount = Mathf.InverseLerp(20f, 40f, windSpeed);
            }

            float deltaTime = Time.deltaTime;

            for (int i = lanterns.Count - 1; i >= 0; i--)
            {
                var lantern = lanterns[i];

                if (lantern == null)
                {
                    lanterns.RemoveAt(i);
                    continue;
                }

                lantern.UpdateFlicker(deltaTime, windAmount);
            }
        }
    }
}
