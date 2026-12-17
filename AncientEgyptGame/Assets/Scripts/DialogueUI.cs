using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    // True while a box is open, during the ending, and on the frame one closes
    // (so the click that closes a box can't also trigger something else)
    public static bool Blocking =>
        Instance != null &&
        (Instance.current != null || Instance.lockedForEnding || Instance.lastCloseFrame == Time.frameCount);

    [Header("Scroll box")]
    public GameObject panel;
    public TMP_Text bodyText;
    public Image picture;
    public GameObject choiceGroup;
    public Button yesButton;
    public Button noButton;

    [Header("Fade to black")]
    public CanvasGroup fade;
    public float fadeDuration = 1.5f;

    [Header("Freeze while a box is open")]
    public Behaviour[] disableWhileOpen;     // player movement + camera look scripts

    private class Request
    {
        public string[] lines;
        public Sprite image;
        public bool hasChoice;
        public Action onYes, onNo, onClosed;
    }

    private readonly Queue<Request> queue = new Queue<Request>();
    private Request current;
    private int page;
    private int openedFrame = -1;
    private int lastCloseFrame = -1;
    private bool lockedForEnding;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
        choiceGroup.SetActive(false);
        fade.alpha = 0f;
        fade.blocksRaycasts = false;
        yesButton.onClick.AddListener(() => End(true));
        noButton.onClick.AddListener(() => End(false));
    }

    // ---------- public API ----------

    public void Show(string[] lines, Sprite image = null, Action onClosed = null)
    {
        Enqueue(new Request { lines = lines, image = image, onClosed = onClosed });
    }

    public void ShowChoice(string[] lines, Action onYes, Action onNo = null)
    {
        Enqueue(new Request { lines = lines, hasChoice = true, onYes = onYes, onNo = onNo });
    }

    // Fade to black, then show text on the black screen. The player stays frozen afterwards.
    public void PlayEnding(string[] lines, Action onFinished = null)
    {
        lockedForEnding = true;
        SetFrozen(true);
        StartCoroutine(EndingRoutine(lines, onFinished));
    }

    // ---------- internals ----------

    private IEnumerator EndingRoutine(string[] lines, Action onFinished)
    {
        for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
        {
            fade.alpha = t / fadeDuration;
            yield return null;
        }
        fade.alpha = 1f;
        Show(lines, null, onFinished);
    }

    private void Enqueue(Request r)
    {
        if (r.lines == null || r.lines.Length == 0) { r.onClosed?.Invoke(); return; }

        queue.Enqueue(r);
        if (current == null) Next();
    }

    private void Next()
    {
        if (queue.Count == 0) { Close(); return; }

        current = queue.Dequeue();
        page = 0;
        openedFrame = Time.frameCount;

        SetFrozen(true);
        panel.SetActive(true);
        picture.gameObject.SetActive(current.image != null);
        picture.sprite = current.image;
        ShowPage();
    }

    private void ShowPage()
    {
        bodyText.text = current.lines[page];

        bool showChoices = current.hasChoice && page == current.lines.Length - 1;
        choiceGroup.SetActive(showChoices);
        if (showChoices)
        {
            Cursor.lockState = CursorLockMode.None;   // buttons need a visible cursor
            Cursor.visible = true;
        }
    }

    private void Update()
    {
        if (current == null || Time.frameCount == openedFrame) return;
        if (current.hasChoice && page == current.lines.Length - 1) return;   // waiting for a button

        bool advance = Mouse.current.leftButton.wasPressedThisFrame
                    || Keyboard.current.eKey.wasPressedThisFrame
                    || Keyboard.current.spaceKey.wasPressedThisFrame;
        if (!advance) return;

        if (page < current.lines.Length - 1) { page++; ShowPage(); }
        else End(null);
    }

    // choice: true = Yes, false = No, null = a normal box was closed
    private void End(bool? choice)
    {
        Request done = current;
        current = null;
        lastCloseFrame = Time.frameCount;
        choiceGroup.SetActive(false);

        if (choice == true) done.onYes?.Invoke();
        else if (choice == false) done.onNo?.Invoke();
        done.onClosed?.Invoke();

        if (current == null) Next();   // show the next queued box, or close
    }

    private void Close()
    {
        panel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (!lockedForEnding) SetFrozen(false);
    }

    private void SetFrozen(bool frozen)
    {
        foreach (Behaviour b in disableWhileOpen)
            if (b != null) b.enabled = !frozen;
    }
}