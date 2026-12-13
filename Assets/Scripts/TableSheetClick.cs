using UnityEngine;
using UnityEngine.EventSystems;

public class TableSheetClick : MonoBehaviour, IPointerClickHandler
{


    [SerializeField] private PartyGuideBook guideBook;
    [SerializeField] private GameObject bigUI;
    [SerializeField] private int targetPageIndex = -1;

    private void Start()
    {
        if (bigUI != null)
        {
            bigUI.SetActive(true);
        }
        else if (guideBook != null)
        {
            guideBook.gameObject.SetActive(true);
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        OpenTargetPage();
    }

    private void OnMouseDown()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        OpenTargetPage();
    }

    private void OpenTargetPage()
    {
        if (guideBook == null) return;

        if (targetPageIndex >= 0)
        {
            guideBook.SetPage(targetPageIndex);
            guideBook.OpenBook();
        }
        else
        {
            guideBook.OpenBookOnLastPage();
        }
    }
}
