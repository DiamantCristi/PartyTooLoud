using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartyGuideBook : MonoBehaviour
{
    [Serializable]
    public class GuidePage
    {
        public string pageTitle;
        public GameObject uiPagePanel;
        public GameObject tableSheetObject;
    }

    [SerializeField] private GameObject bigBookOverlay;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button prevButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private bool allowEscapeToClose = true;
    [SerializeField] private CarApearingandMoving carGameManager;

    [SerializeField] private List<GameObject> extraButtonsToToggle = new List<GameObject>();
    [SerializeField] private bool openOnStart = false;
    [SerializeField] private List<GuidePage> pages = new List<GuidePage>();

    private int currentPageIndex = 0;
    private bool isOpen = false;

    private void Start()
    {
        if (nextButton != null)
        {
            nextButton.onClick.RemoveListener(NextPage);
            nextButton.onClick.AddListener(NextPage);
        }

        if (prevButton != null)
        {
            prevButton.onClick.RemoveListener(PreviousPage);
            prevButton.onClick.AddListener(PreviousPage);
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(CloseBook);
            closeButton.onClick.AddListener(CloseBook);
        }

        for (int i = 0; i < pages.Count; i++)
        {
            if (pages[i].uiPagePanel != null) pages[i].uiPagePanel.SetActive(false);
            if (pages[i].tableSheetObject != null) pages[i].tableSheetObject.SetActive(false);
        }

        currentPageIndex = 0;
        isOpen = openOnStart;
        ApplyBookState();
    }

    private void Update()
    {
        if (isOpen && allowEscapeToClose && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseBook();
        }
    }

    public void OpenBook()
    {
        if (carGameManager != null && carGameManager.IsGameEnded)
        {
            return;
        }

        isOpen = true;
        ApplyBookState();
    }

    public void OpenBookOnLastPage()
    {
        if (carGameManager != null && carGameManager.IsGameEnded)
        {
            return;
        }

        if (pages.Count > 0)
        {
            currentPageIndex = pages.Count - 1;
        }

        isOpen = true;
        ApplyBookState();
    }

    public void CloseBook()
    {
        isOpen = false;
        ApplyBookState();
    }

    public void NextPage()
    {
        if (pages.Count == 0) return;
        if (currentPageIndex < pages.Count - 1)
        {
            SetPage(currentPageIndex + 1);
        }
    }

    public void PreviousPage()
    {
        if (pages.Count == 0) return;
        if (currentPageIndex > 0)
        {
            SetPage(currentPageIndex - 1);
        }
    }

    public void SetPage(int index)
    {
        if (pages.Count == 0) return;
        currentPageIndex = Mathf.Clamp(index, 0, pages.Count - 1);
        RefreshPagesAndTableObjects();
    }

    private void ApplyBookState()
    {
        if (bigBookOverlay != null)
        {
            bigBookOverlay.SetActive(isOpen);
        }

        SetExtraButtonsActive(isOpen);
        RefreshPagesAndTableObjects();
    }

    private void SetExtraButtonsActive(bool active)
    {
        for (int i = 0; i < extraButtonsToToggle.Count; i++)
        {
            if (extraButtonsToToggle[i] != null)
            {
                extraButtonsToToggle[i].SetActive(active);
            }
        }
    }

    private void RefreshPagesAndTableObjects()
    {
        for (int i = 0; i < pages.Count; i++)
        {
            GuidePage page = pages[i];
            if (page == null) continue;

            bool shouldShowUi = isOpen && (i == currentPageIndex);
            bool shouldShowTable = !isOpen && (i == currentPageIndex);

            // Daca acelasi GameObject este pus la ambele, arata-l cand e fie UI activ, fie Table activ
            if (page.uiPagePanel != null && page.uiPagePanel == page.tableSheetObject)
            {
                page.uiPagePanel.SetActive(shouldShowUi || shouldShowTable);
            }
            else
            {
                if (page.uiPagePanel != null)
                {
                    page.uiPagePanel.SetActive(shouldShowUi);
                }

                if (page.tableSheetObject != null)
                {
                    page.tableSheetObject.SetActive(shouldShowTable);
                }
            }
        }

        if (prevButton != null) prevButton.interactable = currentPageIndex > 0;
        if (nextButton != null) nextButton.interactable = currentPageIndex < pages.Count - 1;

        if (isOpen && pages.Count > 0)
        {
            string activeName = pages[currentPageIndex].uiPagePanel != null
                ? pages[currentPageIndex].uiPagePanel.name
                : "NULL";
        }
    }
}