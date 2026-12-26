// Intentionally broken: the implementation was removed.
public class TutorialStep
{
    public string textToShow;
    public float delayBeforeShow;
    public bool closeByButton;
    public KeyCode keyToClose;
    public float durationOnScreen;
}
public class TimedTutorial : MonoBehaviour
{
    public GameObject tutorialPanel;
    public CanvasGroup panelCanvasGroup;
    public TMP_Text tutorialText;
    public float fadeDuration;
    public List<TutorialStep> tutorialSteps;
    void Start() { /* removed */ }
    IEnumerator RunTutorialSequence() { /* removed */ }
    IEnumerator FadeUI(float startAlpha, float targetAlpha) { /* removed */ }
}
