using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using TMPro;

public class AirportIntroController : MonoBehaviour
{
    [Header("Timeline")]
    public PlayableDirector introDirector;

    [Header("Camera")]
    public Camera mainCamera;

    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject airportIntroPanel;
    public GameObject introContent;

    [Header("Text")]
    public TMP_Text stageTitle;
    public TMP_Text subtitleText;
    public TMP_Text nextButtonText;

    [Header("Buttons")]
    public Button nextButton;
    public Button previousButton;
    public Button skipIntroButton;

    [Header("Optional Gameplay UI")]
    public GameObject tutorialButton;

    private double[] arrivalTimes = { 0, 4, 10 };
    private double[] stopTimes = { 0, 6, 11 };

    private string[] titles =
    {
        "Scan & Identify",
        "Open & Inspect",
        "Sort & Classify"
    };

    private string[] descriptions =
    {
        "Examine the X-ray images and use the clues to identify suspicious luggage.",

        "Open the selected luggage and carefully inspect the items inside.",

        "Classify the items into Allowed, Declare and Prohibited according to UK customs regulations."
    };

    private int currentStage = 0;
    private bool introActive = false;
    private bool waiting = false;
    private bool contentShown = false;

    private void Start()
    {
        introDirector.Stop();

        introDirector.timeUpdateMode =
            DirectorUpdateMode.Manual;

        introDirector.extrapolationMode =
            DirectorWrapMode.Hold;

        mainMenuPanel.SetActive(true);
        airportIntroPanel.SetActive(false);

        if (tutorialButton != null)
            tutorialButton.SetActive(false);
    }

    public void BeginIntro()
    {
        if (introActive)
            return;

        double duration = introDirector.duration;

        Debug.Log("Timeline actual duration: " + duration);

        if (duration < 10)
        {
            Debug.LogError(
                "Timeline is shorter than 10 seconds: " + duration
            );
            return;
        }

        stopTimes[2] = duration;

        currentStage = 0;
        introActive = true;
        waiting = true;
        contentShown = false;

        mainMenuPanel.SetActive(false);
        airportIntroPanel.SetActive(true);

        introDirector.Stop();
        introDirector.time = 0;
        introDirector.Play();
        introDirector.Evaluate();

        skipIntroButton.gameObject.SetActive(true);
        skipIntroButton.interactable = true;

        ShowContent();
    }

    private void Update()
    {
        if (!introActive || waiting)
            return;

        double nextTime = System.Math.Min(
            introDirector.time + Time.deltaTime,
            stopTimes[currentStage]
        );

        introDirector.time = nextTime;
        introDirector.Evaluate();

        if (!contentShown &&
            nextTime >= arrivalTimes[currentStage])
        {
            ShowContent();
        }

        if (nextTime >= stopTimes[currentStage])
        {
            waiting = true;
        }
    }

    private void ShowContent()
    {
        stageTitle.text = titles[currentStage];

        subtitleText.text =
            descriptions[currentStage];

        introContent.SetActive(true);

        nextButton.gameObject.SetActive(true);

        previousButton.gameObject.SetActive(
            currentStage > 0
        );

        nextButtonText.text =
            currentStage == 2 ? "Start Game" : "Next";

        nextButton.interactable = true;
        previousButton.interactable = true;
        skipIntroButton.interactable = true;

        contentShown = true;
    }

    private void HideContent()
    {
        introContent.SetActive(false);

        nextButton.gameObject.SetActive(false);
        previousButton.gameObject.SetActive(false);

        contentShown = false;
    }

    public void NextStage()
    {
        if (!introActive || !contentShown)
            return;

        introDirector.time = stopTimes[currentStage];
        introDirector.Evaluate();

        if (currentStage == 2)
        {
            FinishIntro();
            return;
        }

        currentStage++;

        waiting = false;

        HideContent();
    }

    public void PreviousStage()
    {
        if (!introActive ||
            !contentShown ||
            currentStage == 0)
        {
            return;
        }

        currentStage--;

        introDirector.time =
            stopTimes[currentStage];

        introDirector.Evaluate();

        waiting = true;

        ShowContent();
    }

    public void SkipIntro()
    {
        if (introActive)
            FinishIntro();
    }

    private void FinishIntro()
    {
        introActive = false;
        waiting = false;
        contentShown = false;

        introDirector.Pause();

        airportIntroPanel.SetActive(false);

        if (tutorialButton != null)
            tutorialButton.SetActive(true);

        Debug.Log("Airport introduction completed.");
    }
}