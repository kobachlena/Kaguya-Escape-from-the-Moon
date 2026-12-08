using UnityEngine;
using System.Collections;

public class StarGlow : MonoBehaviour
{
    [SerializeField] private Vector3 minStarScale = new  Vector3(90f, 90f, 90f);
    [SerializeField] private Vector3 maxStarScale = new  Vector3(120f, 120f, 120f);
    [SerializeField] private float rotationSpeed = 1f;
    [Min(0.01f)][SerializeField] private float glowDuration = 0.5f;

    void OnEnable()
    {
        StartCoroutine(Glow());
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }

    void Update()
    {
        //transform.Rotate(0f, 0f, rotationSpeed * Time.unscaledDeltaTime);
    }

    IEnumerator Size(Vector3 minScale, Vector3 maxScale)
    {
        float duration = Mathf.Max(0.01f, glowDuration);
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            transform.localScale = Vector3.Lerp(minScale, maxScale, elapsedTime / duration);
            yield return null;
        }
        transform.localScale = maxScale;
    }
    
    IEnumerator Glow()
    {
        while (true)
        {
            yield return Size(minStarScale, maxStarScale);
            yield return Size(maxStarScale, minStarScale);
        }
    }


   
}
