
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

    [Header("Tutorial Title")]
    public GameObject tutorialTitle;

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

    [Header("Gameplay Controller")]
    public LevelOneController levelOneController;

    private double[] arrivalTimes =
    {
        0, 4, 10
    };

    private double[] stopTimes =
    {
        0, 6, 11
    };

    private string[] titles =
    {
        "Scan & Identify",
        "Open & Inspect",
        "Sort & Classify"
    };

    private string[] descriptions =
    {
        "Examine the X-ray images and use the clues to identify suspicious luggage.",

        "Open and inspect the luggage. Press SPACE to shake it.",

        "Classify the items into Allowed, Declare and Prohibited according to UK customs regulations."
    };

    private int currentStage = 0;

    private double timelineTime = 0;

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

        if (tutorialTitle != null)
            tutorialTitle.SetActive(false);

        if (tutorialButton != null)
            tutorialButton.SetActive(false);
    }

    public void BeginIntro()
    {
        if (introActive)
            return;

        double duration = introDirector.duration;

        if (duration < 10)
        {
            Debug.LogError(
                "Timeline is shorter than 10 seconds."
            );

            return;
        }

        stopTimes[2] = duration;

        currentStage = 0;
        timelineTime = 0;

        introActive = true;
        waiting = true;
        contentShown = false;

        mainMenuPanel.SetActive(false);
        airportIntroPanel.SetActive(true);

        if (tutorialTitle != null)
            tutorialTitle.SetActive(true);

        introDirector.Stop();
        introDirector.Play();

        EvaluateTimeline(0);

        skipIntroButton.gameObject.SetActive(true);
        skipIntroButton.interactable = true;

        ShowContent();
    }

    private void Update()
    {
        if (!introActive || waiting)
            return;

        timelineTime = System.Math.Min(
            timelineTime + Time.unscaledDeltaTime,
            stopTimes[currentStage]
        );

        EvaluateTimeline(timelineTime);

        if (!contentShown &&
            timelineTime >= arrivalTimes[currentStage])
        {
            ShowContent();
        }

        if (timelineTime >= stopTimes[currentStage])
        {
            waiting = true;
        }
    }

    private void EvaluateTimeline(double time)
    {
        timelineTime = time;
        introDirector.time = time;
        introDirector.Evaluate();
    }

    private void ShowContent()
    {
        stageTitle.text =
            titles[currentStage];

        subtitleText.text =
            descriptions[currentStage];

        introContent.SetActive(true);

        nextButton.gameObject.SetActive(true);

        previousButton.gameObject.SetActive(
            currentStage > 0
        );

        nextButtonText.text =
            currentStage == 2
            ? "Start Game"
            : "Next";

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

        EvaluateTimeline(
            stopTimes[currentStage]
        );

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

        EvaluateTimeline(
            stopTimes[currentStage]
        );

        waiting = true;

        ShowContent();
    }

    public void SkipIntro()
    {
        if (!introActive)
            return;

        HideTutorialTitle();

        FinishIntro();
    }

    public void HideTutorialTitle()
    {
        if (tutorialTitle != null)
            tutorialTitle.SetActive(false);
    }

    private void FinishIntro()
    {
        if (levelOneController == null)
        {
            Debug.LogError(
                "Level One Controller is not assigned."
            );

            return;
        }

        introActive = false;
        waiting = false;
        contentShown = false;

        introDirector.Stop();

        airportIntroPanel.SetActive(false);
        mainMenuPanel.SetActive(false);

        HideTutorialTitle();
        levelOneController.BeginLevelOne();

        if (tutorialButton != null)
            tutorialButton.SetActive(true);

        Debug.Log(
            "Airport introduction completed."
        );
    }
}
