using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BoostPanel : MonoBehaviour
{
    [Header("Références UI")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Button[] boutons = new Button[3];
    [SerializeField] private TMP_Text[] textes = new TMP_Text[3];

    private readonly List<BonusType> propositions = new List<BonusType>();
    private Action<BonusType> onChoix;

    private void Awake()
    {
        for (int i = 0; i < boutons.Length; i++)
        {
            int index = i;
            boutons[i].onClick.AddListener(() => Choisir(index));
        }

        panelRoot.SetActive(false);
    }

    public void Ouvrir(List<BonusType> choix, Action<BonusType> callback)
    {
        propositions.Clear();
        propositions.AddRange(choix);
        onChoix = callback;

        for (int i = 0; i < boutons.Length; i++)
        {
            bool visible = i < propositions.Count;
            boutons[i].gameObject.SetActive(visible);

            if (visible)
            {
                textes[i].text = "<b>" + ObjetsEtBonus.NomBonus(propositions[i]) + "</b>\n"
                    + ObjetsEtBonus.DescriptionBonus(propositions[i]);
            }
        }

        panelRoot.SetActive(true);
    }

    private void Choisir(int index)
    {
        if (index >= propositions.Count)
        {
            return;
        }

        panelRoot.SetActive(false);
        onChoix?.Invoke(propositions[index]);
    }
}