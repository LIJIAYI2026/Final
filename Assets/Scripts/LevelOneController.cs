using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Playables;
using TMPro;

public class LevelOneController : MonoBehaviour
{
    [Header("Camera")]
    public StartSortingButton sortingFlow;
    public Camera mainCamera;
    public Transform scanCameraPoint;
    public PlayableDirector introDirector;

    [Header("Panels")]
    public GameObject gameplayPanel;
    public GameObject scanCanvas;
    public GameObject inspectionPanel;

    [Header("X-ray Images")]
    public Image xrayImage;
    public Sprite[] luggageImages;

    [Header("Buttons")]
    public Button clearButton;
    public Button inspectButton;

    [Header("Text")]
    public TMP_Text levelText;
    public TMP_Text progressText;
    public TMP_Text feedbackText;
    public TMP_Text inspectionText;

    [Header("Settings")]
    public float feedbackDuration = 0.8f;

    private readonly bool[] requiresInspection =
    {
        true,
        false,
        true
    };

    private int currentLuggage = 0;

    private bool levelStarted = false;
    private bool waitingForInspection = false;
    private bool inputLocked = false;
    private bool levelFinished = false;

    private void Start()
    {
        gameplayPanel.SetActive(false);
        scanCanvas.SetActive(false);
        inspectionPanel.SetActive(false);
    }

    public void BeginLevelOne()
    {
        if (levelStarted)
            return;

        if (mainCamera == null ||
            scanCameraPoint == null ||
            gameplayPanel == null ||
            scanCanvas == null ||
            inspectionPanel == null ||
            xrayImage == null ||
            clearButton == null ||
            inspectButton == null ||
            levelText == null ||
            progressText == null ||
            feedbackText == null ||
            inspectionText == null)
        {
            Debug.LogError(
                "LevelOneController: Missing Inspector references."
            );

            return;
        }

        if (luggageImages == null ||
            luggageImages.Length != 3)
        {
            Debug.LogError(
                "Please assign exactly 3 X-ray images."
            );

            return;
        }

        for (int i = 0; i < luggageImages.Length; i++)
        {
            if (luggageImages[i] == null)
            {
                Debug.LogError(
                    "Missing X-ray image: " + i
                );

                return;
            }
        }

        levelStarted = true;
        levelFinished = false;
        waitingForInspection = false;
        inputLocked = false;

        currentLuggage = 0;

        if (introDirector != null)
            introDirector.Stop();

        ReturnToScan();

        Debug.Log("Level 01 started.");
    }

    private void ReturnToScan()
    {
        sortingFlow.ShowScan();
        mainCamera.transform.SetPositionAndRotation(
            scanCameraPoint.position,
            scanCameraPoint.rotation
        );

        inspectionPanel.SetActive(false);
        gameplayPanel.SetActive(true);
        scanCanvas.SetActive(true);

        ShowCurrentLuggage();
    }

    private void ShowCurrentLuggage()
    {
        if (currentLuggage >= luggageImages.Length)
        {
            FinishLevel();
            return;
        }

        waitingForInspection = false;
        inputLocked = false;

        xrayImage.sprite =
            luggageImages[currentLuggage];

        levelText.text = "LEVEL 01";

        progressText.text =
            "LUGGAGE " +
            (currentLuggage + 1) +
            "/3";

        feedbackText.text =
            "Examine the luggage and make your decision.";

        feedbackText.color = Color.white;

        clearButton.gameObject.SetActive(true);
        inspectButton.gameObject.SetActive(true);

        SetButtons(true);
    }

    public void ChooseClear()
    {
        if (!CanChoose())
            return;

        if (requiresInspection[currentLuggage])
        {
            StartCoroutine(
                WrongChoice(
                    "Incorrect. Please examine the luggage again."
                )
            );
        }
        else
        {
            StartCoroutine(ClearCorrectly());
        }
    }

    public void ChooseInspect()
    {
        if (!CanChoose())
            return;

        if (!requiresInspection[currentLuggage])
        {
            StartCoroutine(
                WrongChoice(
                    "Incorrect. This luggage can be cleared."
                )
            );
        }
        else
        {
            StartCoroutine(InspectCorrectly());
        }
    }

    private bool CanChoose()
    {
        return levelStarted &&
               !levelFinished &&
               !waitingForInspection &&
               !inputLocked;
    }

    private IEnumerator WrongChoice(string message)
    {
        inputLocked = true;
        SetButtons(false);

        feedbackText.text = message;

        feedbackText.color =
            new Color(1f, 0.3f, 0.3f);

        yield return new WaitForSecondsRealtime(
            feedbackDuration
        );

        inputLocked = false;
        SetButtons(true);
    }

    private IEnumerator ClearCorrectly()
    {
        inputLocked = true;
        SetButtons(false);

        feedbackText.text =
            "Correct. Luggage cleared.";

        feedbackText.color =
            new Color(0.35f, 1f, 0.55f);

        yield return new WaitForSecondsRealtime(
            feedbackDuration
        );

        AdvanceLuggage();
    }

    private IEnumerator InspectCorrectly()
    {
        inputLocked = true;
        SetButtons(false);

        feedbackText.text =
            "Correct. Proceed to inspection.";

        feedbackText.color =
            new Color(0.35f, 1f, 0.55f);

        yield return new WaitForSecondsRealtime(
            feedbackDuration
        );

        BeginInspection();
    }

    private void BeginInspection()
    {
        waitingForInspection = true;

        gameplayPanel.SetActive(false);
        scanCanvas.SetActive(false);

        inspectionPanel.SetActive(false);
        sortingFlow.ShowBag(currentLuggage);

        inspectionText.text =
            "INSPECTION STAGE\n\nLuggage " +
            (currentLuggage + 1) +
            "\n\nInspection gameplay coming later.";

        Debug.Log(
            "Inspecting luggage " +
            (currentLuggage + 1)
        );
    }

    public void CompleteInspection()
    {
        if (!waitingForInspection ||
            levelFinished)
            return;

        waitingForInspection = false;

        AdvanceLuggage();
    }

    private void AdvanceLuggage()
    {
        currentLuggage++;

        if (currentLuggage >= luggageImages.Length)
        {
            FinishLevel();
            return;
        }

        ReturnToScan();
    }

    private void SetButtons(bool enabled)
    {
        clearButton.interactable = enabled;
        inspectButton.interactable = enabled;
    }

    private void FinishLevel()
    {
        levelFinished = true;
        inputLocked = true;
        waitingForInspection = false;

        mainCamera.transform.SetPositionAndRotation(
            scanCameraPoint.position,
            scanCameraPoint.rotation
        );

        inspectionPanel.SetActive(false);
        scanCanvas.SetActive(false);

        gameplayPanel.SetActive(true);

        clearButton.gameObject.SetActive(false);
        inspectButton.gameObject.SetActive(false);

        progressText.text = "LUGGAGE 3/3";

        feedbackText.text =
            "LEVEL 01 COMPLETE";

        feedbackText.color =
            new Color(0.35f, 1f, 0.55f);

        Debug.Log("Level 01 completed.");
    }
}
