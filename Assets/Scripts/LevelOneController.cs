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

    public void ChooseClear()
    {
        Choose(false);
    }

    public void ChooseInspect()
    {
        Choose(true);
    }

    private void Choose(bool choseInspect)
    {
        if (levelStarted && !inputLocked)
            StartCoroutine(CheckDecision(choseInspect));
    }

    private IEnumerator CheckDecision(bool choseInspect)
    {
        inputLocked = true;
        SetButtons(false);

        bool needsInspection = sortingFlow.NeedsInspection(currentLuggage);
        bool correct = choseInspect == needsInspection;

        string correctMessage = "Correct. Luggage cleared.";
        string wrongMessage = "Incorrect. Please examine the luggage again.";

        if (choseInspect)
        {
            correctMessage = "Correct. Proceed to inspection.";
            wrongMessage = "Incorrect. This luggage can be cleared.";
        }

        if (correct)
        {
            feedbackText.text = correctMessage;
            feedbackText.color = new Color(0.35f, 1f, 0.55f);
        }
        else
        {
            feedbackText.text = wrongMessage;
            feedbackText.color = new Color(1f, 0.3f, 0.3f);
        }

        yield return new WaitForSecondsRealtime(feedbackDuration);

        if (!correct)
        {
            inputLocked = false;
            SetButtons(true);
            yield break;
        }

        if (choseInspect)
        {
            waitingForInspection = true;
            HidePanels();
            sortingFlow.ShowBag(currentLuggage);
        }
        else
        {
            AdvanceLuggage();
        }
    }

    public void CompleteInspection()
    {
        if (!waitingForInspection)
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

        inputLocked = true;
        HidePanels();
        sortingFlow.ShowSortingButton();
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

        int luggageNumber = currentLuggage + 1;
        xrayImage.sprite = luggageImages[currentLuggage];
        levelText.text = "LEVEL 01";
        progressText.text = "LUGGAGE " + luggageNumber + "/" + luggageImages.Length;
        feedbackText.text = "Examine the luggage and make your decision.";
        feedbackText.color = Color.white;

        clearButton.gameObject.SetActive(true);
        inspectButton.gameObject.SetActive(true);
        SetButtons(true);
    }

    private void HidePanels()
    {
        gameplayPanel.SetActive(false);
        scanCanvas.SetActive(false);
        inspectionPanel.SetActive(false);
    }

    private void SetButtons(bool canClick)
    {
        clearButton.interactable = canClick;
        inspectButton.interactable = canClick;
    }

    private bool CheckSetup()
    {
        UnityEngine.Object[] requiredFields =
        {
            sortingFlow, mainCamera, scanCameraPoint,
            gameplayPanel, scanCanvas, inspectionPanel,
            xrayImage, clearButton, inspectButton,
            levelText, progressText, feedbackText
        };

        foreach (UnityEngine.Object field in requiredFields)
        {
            if (field == null)
            {
                Debug.LogError("GameManager: Check the missing Inspector fields.");
                return false;
            }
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
}