using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FloatingText : MonoBehaviour
{
    private Text textComponent;
    private TextMesh textMesh;
    private float duration = 0.9f;
    private float floatSpeed = 1.2f;

    public void Initialize(string text, Color color, Vector3 worldPosition)
    {
        transform.position = worldPosition + new Vector3(Random.Range(-0.2f, 0.2f), 0.5f, 0);
        
        // Texto flutuante em espaco de mundo
        textMesh = gameObject.AddComponent<TextMesh>();
        textMesh.text = text;
        textMesh.fontSize = 24;
        textMesh.characterSize = 0.08f;
        textMesh.alignment = TextAlignment.Center;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.color = color;
        
        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mr != null)
        {
            mr.sortingOrder = 100;
        }

        StartCoroutine(AnimateText());
    }

    private IEnumerator AnimateText()
    {
        float elapsed = 0f;
        Vector3 startPos = transform.position;
        Color startColor = textMesh != null ? textMesh.color : Color.white;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            transform.position = startPos + Vector3.up * (floatSpeed * t);

            if (textMesh != null)
            {
                Color c = startColor;
                c.a = Mathf.Lerp(1f, 0f, t);
                textMesh.color = c;
            }

            yield return null;
        }

        Destroy(gameObject);
    }

    public static void Spawn(string text, Vector3 worldPos, Color color)
    {
        GameObject go = new GameObject("FloatingText");
        FloatingText ft = go.AddComponent<FloatingText>();
        ft.Initialize(text, color, worldPos);
    }
}

