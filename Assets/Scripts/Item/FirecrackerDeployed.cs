// Contributor: Dev Patel

using System.Collections;
using UnityEngine;

public class FirecrackerDeployed : MonoBehaviour
{
    [SerializeField] private float fuseSeconds = 1.25f;
    [SerializeField] private float scareRadius = 7f;
    [SerializeField] private float scareDuration = 4f;
    [SerializeField] private float scareDelayAfterExplosion = 0.1f;
    [Header("Feedback")]
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] [Range(0f, 1f)] private float explosionVolume = 0.9f;
    [SerializeField] private float visualDuration = 0.2f;
    [SerializeField] private float visualMaxScale = 2.5f;
    [SerializeField] private Color visualColor = new Color(1f, 0.45f, 0.1f, 0.85f);
    [SerializeField] private bool destroyAfterExplosion = true;

    private bool hasExploded;
    private Vector3 explosionPosition;

    private void Start()
    {
        Invoke(nameof(Explode), fuseSeconds);
    }

    private void Explode()
    {
        if (hasExploded)
        {
            return;
        }

        hasExploded = true;
        explosionPosition = transform.position;
        CreateExplosionVisual();
        PlayExplosionSound();
        StartCoroutine(ApplyScareAfterDelay());

        if (destroyAfterExplosion)
        {
            Destroy(gameObject, Mathf.Max(visualDuration, scareDelayAfterExplosion) + 0.05f);
        }
    }

    private IEnumerator ApplyScareAfterDelay()
    {
        if (scareDelayAfterExplosion > 0f)
        {
            yield return new WaitForSeconds(scareDelayAfterExplosion);
        }

        BullyAI[] bullies = FindObjectsByType<BullyAI>(FindObjectsSortMode.None);
        foreach (BullyAI bully in bullies)
        {
            if (bully == null)
            {
                continue;
            }

            Vector3 bullyPosition = bully.transform.position;
            bullyPosition.y = explosionPosition.y;

            if (Vector3.Distance(explosionPosition, bullyPosition) <= scareRadius)
            {
                bully.ScareFrom(explosionPosition, scareDuration);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(hasExploded ? explosionPosition : transform.position, scareRadius);
    }

    private void CreateExplosionVisual()
    {
        GameObject explosionVisual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        explosionVisual.name = "FirecrackerExplosionVisual";
        explosionVisual.transform.position = transform.position;
        explosionVisual.transform.localScale = Vector3.one * 0.1f;

        Collider visualCollider = explosionVisual.GetComponent<Collider>();
        if (visualCollider != null)
        {
            Destroy(visualCollider);
        }

        Renderer renderer = explosionVisual.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.material = CreateExplosionMaterial();
            renderer.material.color = visualColor;
        }

        ExplosionVisual visual = explosionVisual.AddComponent<ExplosionVisual>();
        visual.Initialize(visualDuration, visualMaxScale, visualColor, renderer);
    }

    private void PlayExplosionSound()
    {
        if (explosionSound == null)
        {
            return;
        }

        AudioSource.PlayClipAtPoint(explosionSound, transform.position, explosionVolume);
    }

    private Material CreateExplosionMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null)
        {
            shader = Shader.Find("Unlit/Color");
        }

        if (shader == null)
        {
            shader = Shader.Find("Sprites/Default");
        }

        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        return new Material(shader);
    }

    private class ExplosionVisual : MonoBehaviour
    {
        private float duration;
        private float maxScale;
        private Color startColor;
        private Renderer cachedRenderer;

        public void Initialize(float visualDuration, float visualScale, Color color, Renderer renderer)
        {
            duration = Mathf.Max(0.01f, visualDuration);
            maxScale = Mathf.Max(0.1f, visualScale);
            startColor = color;
            cachedRenderer = renderer;
            StartCoroutine(Animate());
        }

        private IEnumerator Animate()
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float scale = Mathf.Lerp(0.1f, maxScale, t);
                transform.localScale = Vector3.one * scale;

                if (cachedRenderer != null)
                {
                    Color color = startColor;
                    color.a = Mathf.Lerp(startColor.a, 0f, t);
                    cachedRenderer.material.color = color;
                }

                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
