using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BookShopPanel : MonoBehaviour
{
    [Header("Références UI")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Button boutonOuvrir;
    [SerializeField] private Button boutonFermer;
    [SerializeField] private TMP_Text argentText;

    [Header("Les 6 emplacements du livre")]
    [SerializeField] private Button[] emplacements = new Button[6];
    [SerializeField] private TMP_Text[] textes = new TMP_Text[6];

    [Header("Objets en vente, dans l'ordre des emplacements")]
    [Tooltip("Les emplacements au-delà de cette liste affichent « À venir ».")]
    [SerializeField] private ObjetType[] enVente = { ObjetType.BouleDeCristal, ObjetType.TarotComplet, ObjetType.Courtier };

    [Header("Remboursement (optionnel)")]
    [SerializeField] private Button boutonRembourser;
    [SerializeField] private int montantRembourser = 100;

    [Header("Jeu")]
    [SerializeField] private CartomancienneGame jeu;

    private void Awake()
    {
        if (panelRoot == null)
        {
            panelRoot = gameObject;
        }

        if (boutonOuvrir != null)
        {
            boutonOuvrir.onClick.AddListener(Ouvrir);
        }

        if (boutonFermer != null)
        {
            boutonFermer.onClick.AddListener(Fermer);
        }

        if (boutonRembourser != null)
        {
            boutonRembourser.onClick.AddListener(Rembourser);
        }

        for (int i = 0; i < emplacements.Length; i++)
        {
            if (emplacements[i] == null)
            {
                Debug.LogError("BookShopPanel : l'emplacement n°" + (i + 1) + " n'est pas rempli dans l'Inspector.");
                continue;
            }

            int index = i;
            emplacements[i].onClick.AddListener(() => Acheter(index));
        }

        panelRoot.SetActive(false);
    }

    public void Ouvrir()
    {
        if (jeu != null && jeu.PartieFinie)
        {
            return;
        }

        Rafraichir();
        panelRoot.SetActive(true);
    }

    public void Fermer()
    {
        panelRoot.SetActive(false);
    }

    private void Rafraichir()
    {
        for (int i = 0; i < emplacements.Length; i++)
        {
            if (emplacements[i] == null)
            {
                continue;
            }

            TMP_Text texte = i < textes.Length ? textes[i] : null;

            if (i < enVente.Length)
            {
                ObjetType objet = enVente[i];
                emplacements[i].interactable = RunState.PeutAcheter(objet);

                if (texte != null)
                {
                    texte.text = "<b>" + ObjetsEtBonus.NomObjet(objet) + "</b>\n"
                        + RunState.PrixObjet(objet) + " pièces\n"
                        + "<size=75%>" + ObjetsEtBonus.DescriptionObjet(objet) + "</size>";
                }
            }
            else
            {
                emplacements[i].interactable = false;

                if (texte != null)
                {
                    texte.text = "À venir";
                }
            }
        }

        if (argentText != null)
        {
            argentText.text = "Argent : " + RunState.argent
                + "   ·   Bagues : " + RunState.objets.Count + "/" + RunState.emplacementsMax
                + "   ·   Dette : " + RunState.dette;
        }

        if (boutonRembourser != null)
        {
            boutonRembourser.interactable = RunState.argent > 0 && RunState.dette > 0;
        }
    }

    private void Acheter(int index)
    {
        if (index >= enVente.Length)
        {
            return;
        }

        if (RunState.Acheter(enVente[index]))
        {
            jeu.RafraichirAffichage();
            Rafraichir();
        }
    }

    private void Rembourser()
    {
        RunState.Rembourser(montantRembourser);
        jeu.RafraichirAffichage();
        Rafraichir();

        if (RunState.dette <= 0)
        {
            Fermer();
            jeu.VerifierDette();
        }
    }
}