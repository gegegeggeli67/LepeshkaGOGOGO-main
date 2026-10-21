using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public sealed class SeedItem : MonoBehaviour
{
    [SerializeField, Min(0f)] private float bobHeight = 0.12f;
    [SerializeField, Min(0f)] private float bobSpeed = 2f;
    [SerializeField, Min(0f)] private float spinSpeed = 100f;

    private Vector3 startPosition;
    private Renderer itemRenderer;

    private void Awake()
    {
        startPosition = transform.localPosition;
        SphereCollider trigger = GetComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 0.8f;
        itemRenderer = GetComponent<Renderer>();
        if (itemRenderer != null)
        {
            itemRenderer.material.color = new Color(0.88f, 0.58f, 0.2f);
        }
        try
        {
            gameObject.tag = "coin";
        }
        catch (UnityException)
        {
            Debug.LogError("Тег coin отсутствует. Проверьте Project Settings > Tags and Layers.", this);
        }
    }

    private void Update()
    {
        transform.localPosition = startPosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.Self);
    }
}
