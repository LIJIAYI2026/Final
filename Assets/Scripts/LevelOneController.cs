using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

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

    private int currentLuggage;
    private bool levelStarted;
    private bool waitingForInspection;
    private bool inputLocked;
    private bool levelFinished;

    private void Start()
    {
        if (gameplayPanel != null)
            gameplayPanel.SetActive(false);

        if (scanCanvas != null)
            scanCanvas.SetActive(false);

        if (inspectionPanel != null)
            inspectionPanel.SetActive(false);
    }

    public void BeginLevelOne()
    {
        if (levelStarted || !CheckSetup())
            return;

        levelStarted = true;
        currentLuggage = 0;

        if (introDirector != null)
            introDirector.Stop();

        ReturnToScan();
    }

    private bool CheckSetup()
    {
        if (sortingFlow == null || mainCamera == null ||
            scanCameraPoint == null || gameplayPanel == null ||
            scanCanvas == null || inspectionPanel == null ||
            xrayImage == null || clearButton == null || inspectButton == null ||
            levelText == null || progressText == null || feedbackText == null)
        {
            Debug.LogError("GameManager: Check the missing Inspector fields.");
            return false;
        }

        if (luggageImages == null || luggageImages.Length == 0 ||
            sortingFlow.luggageCases == null ||
            sortingFlow.luggageCases.Length != luggageImages.Length)
        {
            Debug.LogError("Luggage Images and Luggage Cases must have the same size.");
            return false;
        }

        for (int i = 0; i < luggageImages.Length; i++)
        {
            if (luggageImages[i] == null)
            {
                Debug.LogError("Missing X-ray image in Element " + i);
                return false;
            }
        }

        return true;
    }

    private void ReturnToScan()
    {
        sortingFlow.ShowScan();
        mainCamera.transform.SetPositionAndRotation(
            scanCameraPoint.position, scanCameraPoint.rotation);

        inspectionPanel.SetActive(false);
        gameplayPanel.SetActive(true);
        scanCanvas.SetActive(true);

        waitingForInspection = false;
        inputLocked = false;

        xrayImage.sprite = luggageImages[currentLuggage];
        levelText.text = "LEVEL 01";
        progressText.text = "LUGGAGE " + (currentLuggage + 1) +
                            "/" + luggageImages.Length;
        feedbackText.text = "Examine the luggage and make your decision.";
        feedbackText.color = Color.white;

        clearButton.gameObject.SetActive(true);
        inspectButton.gameObject.SetActive(true);
        SetButtons(true);
    }

    public void ChooseClear()
    {
        Choose(false);
    }

    public void ChooseInspect()
    {
        Choose(true);
    }

    private void Choose(bool inspect)
    {
        if (!levelStarted || levelFinished || waitingForInspection || inputLocked)
            return;

        StartCoroutine(CheckDecision(inspect));
    }

    private IEnumerator CheckDecision(bool inspect)
    {
        inputLocked = true;
        SetButtons(false);

        bool needsInspection = sortingFlow.NeedsInspection(currentLuggage);
        bool correct = inspect == needsInspection;

        if (correct)
        {
            feedbackText.text = inspect
                ? "Correct. Proceed to inspection."
                : "Correct. Luggage cleared.";
            feedbackText.color = new Color(0.35f, 1f, 0.55f);
        }
        else
        {
            feedbackText.text = inspect
                ? "Incorrect. This luggage can be cleared."
                : "Incorrect. Please examine the luggage again.";
            feedbackText.color = new Color(1f, 0.3f, 0.3f);
        }

        yield return new WaitForSecondsRealtime(feedbackDuration);

        if (!correct)
        {
            inputLocked = false;
            SetButtons(true);
            yield break;
        }

        if (inspect)
        {
            waitingForInspection = true;
            gameplayPanel.SetActive(false);
            scanCanvas.SetActive(false);
            inspectionPanel.SetActive(false);
            sortingFlow.ShowBag(currentLuggage);
        }
        else
        {
            AdvanceLuggage();
        }
    }

    public void CompleteInspection()
    {
        if (!waitingForInspection || levelFinished)
            return;

        waitingForInspection = false;
        AdvanceLuggage();
    }

    private void AdvanceLuggage()
    {
        currentLuggage++;

        if (currentLuggage < luggageImages.Length)
        {
            ReturnToScan();
            return;
        }

        levelFinished = true;
        inputLocked = true;
        gameplayPanel.SetActive(false);
        scanCanvas.SetActive(false);
        inspectionPanel.SetActive(false);
        sortingFlow.ShowSortingButton();
    }

    private void SetButtons(bool enabled)
    {
        clearButton.interactable = enabled;
        inspectButton.interactable = enabled;
    }
}