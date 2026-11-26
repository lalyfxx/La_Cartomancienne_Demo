using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryPanel : MonoBehaviour
{
    [Header("Références UI")]
    [SerializeField] private Button[] emplacements = new Button[2];
    [SerializeField] private TMP_Text[] textes = new TMP_Text[2];

    [Header("Jeu")]
    [SerializeField] private CartomancienneGame jeu;

    private void Awake()
    {
        for (int i = 0; i < emplacements.Length; i++)
        {
            int index = i;
            emplacements[i].onClick.AddListener(() => jeu.UtiliserObjet(index));
        }
    }

    public void Rafraichir(List<ObjetType> objets, bool clientPresent)
    {
        for (int i = 0; i < emplacements.Length; i++)
        {
            if (i < objets.Count)
            {
                ObjetType objet = objets[i];
                bool utilisable = objet == ObjetType.BouleDeCristal && clientPresent;

                textes[i].text = ObjetsEtBonus.NomObjet(objet) + (utilisable ? "\n(clique pour l'utiliser)" : "");
                emplacements[i].interactable = utilisable;
            }
            else
            {
                textes[i].text = "Emplacement libre";
                emplacements[i].interactable = false;
            }
        }
    }
}