using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

[RequireComponent(typeof(CanvasGroup))]
public class AnswerCardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("Références (enfants du prefab)")]
    [SerializeField] private TMP_Text nomText;
    [SerializeField] private TMP_Text sensText;
    [SerializeField] private Image illustration;
    [SerializeField] private GameObject iconeBourse;

    public int IndexReponse { get; private set; }
    public AnswerSlot CurrentSlot { get; set; }

    private CanvasGroup canvasGroup;
    private Canvas rootCanvas;
    private Transform handParent;
    private bool isDragging;
    private Action<int> onSurvol;
    private Action onFinSurvol;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Setup(int indexReponse, Sprite image, bool avecBourse, Transform hand,
        Action<int> survol, Action finSurvol)
    {
        IndexReponse = indexReponse;
        handParent = hand;
        onSurvol = survol;
        onFinSurvol = finSurvol;
        rootCanvas = GetComponentInParent<Canvas>().rootCanvas;

        if (nomText != null)
        {
            nomText.text = GameDatabase.NomsCartes[indexReponse];
        }

        if (sensText != null)
        {
            sensText.text = GameDatabase.SensCartes[indexReponse];
        }

        if (illustration != null && image != null)
        {
            illustration.sprite = image;
        }

        if (iconeBourse != null)
        {
            iconeBourse.SetActive(avecBourse);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isDragging)
        {
            onSurvol?.Invoke(IndexReponse);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isDragging && CurrentSlot == null)
        {
            onFinSurvol?.Invoke();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        onSurvol?.Invoke(IndexReponse);

        if (CurrentSlot != null)
        {
            CurrentSlot.Clear();
            CurrentSlot = null;
        }

        transform.SetParent(rootCanvas.transform, true);
        transform.SetAsLastSibling();
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        canvasGroup.blocksRaycasts = true;

        if (CurrentSlot == null)
        {
            transform.SetParent(handParent, false);
            onFinSurvol?.Invoke();
        }
    }
}