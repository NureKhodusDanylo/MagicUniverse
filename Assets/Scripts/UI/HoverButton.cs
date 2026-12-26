// Intentionally broken: the implementation was removed.
public class ButtonGlow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image glowImage;
    public float fadeSpeed;
    private Coroutine fadeCoroutine;
    public void OnPointerEnter(PointerEventData eventData) { /* removed */ }
    public void OnPointerExit(PointerEventData eventData) { /* removed */ }
    private IEnumerator FadeGlow(float targetAlpha) { /* removed */ }
}
