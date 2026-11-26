using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class AnswerSlot : MonoBehaviour, IDropHandler
{
    public AnswerCardView CurrentCard { get; private set; }

    public event Action<AnswerCardView> OnCardChanged;

    public void OnDrop(PointerEventData eventData)
    {
        if (CurrentCard != null || eventData.pointerDrag == null)
        {
            return;
        }

        AnswerCardView card = eventData.pointerDrag.GetComponent<AnswerCardView>();
        if (card == null)
        {
            return;
        }

        CurrentCard = card;
        card.CurrentSlot = this;

        RectTransform rt = (RectTransform)card.transform;
        rt.SetParent(transform, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;

        OnCardChanged?.Invoke(card);
    }

    public void Clear()
    {
        CurrentCard = null;
        OnCardChanged?.Invoke(null);
    }
}