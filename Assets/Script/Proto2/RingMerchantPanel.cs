using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class RingMerchantPanel : MonoBehaviour
{
    [Header("Textes")]
    [SerializeField] private TMP_Text bilanText;
    [SerializeField] private TMP_Text argentText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private TMP_Text inventaireText;

    [Header("Bagues")]
    [SerializeField] private Button[] boutonsBagues = new Button[3];
    [SerializeField] private TMP_Text[] textesBagues = new TMP_Text[3];

    [Header("Remboursement")]
    [SerializeField] private Button boutonRembourserPeu;
    [SerializeField] private int montantRembourserPeu = 100;
    [SerializeField] private Button boutonRembourserTout;

    [Header("Suite")]
    [SerializeField] private Button boutonJourSuivant;
    [Tooltip("Le nom exact de la scène du jeu.")]
    [SerializeField] private string sceneJeu = "Proto2";

    private readonly ObjetType[] bagues = { ObjetType.BouleDeCristal, ObjetType.TarotComplet, ObjetType.Courtier };

    private void Start()
    {
        for (int i = 0; i < boutonsBagues.Length; i++)
        {
            int index = i;
            boutonsBagues[i].onClick.AddListener(() => Acheter(index));
        }

        boutonRembourserPeu.onClick.AddListener(() => Rembourser(montantRembourserPeu));
        boutonRembourserTout.onClick.AddListener(() => Rembourser(RunState.argent));
        boutonJourSuivant.onClick.AddListener(JourSuivant);

        if (dialogueText != null)
        {
            dialogueText.text = "Des bagues, ma belle ? Elles portent chance… à condition d'avoir de quoi les payer.";
        }

        if (!RunState.enCours)
        {
            SceneManager.LoadScene(sceneJeu);
            return;
        }

        Rafraichir();
    }

    private void Rafraichir()
    {
        bilanText.text = RunState.bilanDuJour;
        argentText.text = "Argent : " + RunState.argent + "   ·   Dette : " + RunState.dette
            + "\nÉchéance de demain soir : " + RunState.echeance;

        for (int i = 0; i < boutonsBagues.Length; i++)
        {
            ObjetType bague = bagues[i];
            textesBagues[i].text = "<b>" + ObjetsEtBonus.NomObjet(bague) + "</b>  " + RunState.PrixObjet(bague) + " pièces\n"
                + ObjetsEtBonus.DescriptionObjet(bague);
            boutonsBagues[i].interactable = RunState.PeutAcheter(bague);
        }

        string inventaire = "Tes bagues (" + RunState.objets.Count + "/" + RunState.emplacementsMax + ") : ";
        if (RunState.objets.Count == 0)
        {
            inventaire += "aucune";
        }
        else
        {
            for (int i = 0; i < RunState.objets.Count; i++)
            {
                inventaire += (i > 0 ? ", " : "") + ObjetsEtBonus.NomObjet(RunState.objets[i]);
            }
        }
        inventaireText.text = inventaire;

        boutonRembourserPeu.interactable = RunState.argent > 0;
        boutonRembourserTout.interactable = RunState.argent > 0;
    }

    private void Acheter(int index)
    {
        if (RunState.Acheter(bagues[index]))
        {
            Rafraichir();
        }
    }

    private void Rembourser(int montant)
    {
        RunState.Rembourser(montant);

        if (RunState.dette <= 0)
        {
            RunState.victoireEnAttente = true;
            SceneManager.LoadScene(sceneJeu);
            return;
        }

        Rafraichir();
    }

    private void JourSuivant()
    {
        RunState.jour++;
        RunState.clientDuJour = 0;
        SceneManager.LoadScene(sceneJeu);
    }
}