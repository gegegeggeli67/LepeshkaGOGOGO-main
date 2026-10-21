using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class MenuButtonFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private Image targetImage;
    private Color normalColor;
    private Color hoverColor;
    private Color pressedColor;
    private Vector3 normalScale;
    private bool hovering;
    private bool pressed;

    public void Configure(Image image, Color idle, Color hover, Color down)
    {
        targetImage = image;
        normalColor = idle;
        hoverColor = hover;
        pressedColor = down;
        normalScale = transform.localScale;
        if (targetImage != null)
            targetImage.color = normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
        pressed = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pressed = false;
    }

    private void Update()
    {
        float strength = 1f - Mathf.Exp(-16f * Time.unscaledDeltaTime);
        float scale = pressed ? 0.97f : hovering ? 1.025f : 1f;
        transform.localScale = Vector3.Lerp(transform.localScale, normalScale * scale, strength);

        if (targetImage != null)
        {
            Color target = pressed ? pressedColor : hovering ? hoverColor : normalColor;
            targetImage.color = Color.Lerp(targetImage.color, target, strength);
        }
    }
}
