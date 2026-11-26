using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CartomancienneGame : MonoBehaviour
{
    [Header("Jauges (0 à 200, départ 100)")]
    [SerializeField] private int valeurDepart = 100;
    [SerializeField] private int valeurMax = 200;
    [SerializeField] private int seuilAlerteBas = 30;
    [SerializeField] private int seuilAlerteHaut = 170;
    [SerializeField] private GaugeBar jaugeArmee;
    [SerializeField] private GaugeBar jaugeReligion;
    [SerializeField] private GaugeBar jaugePeuple;

    [Header("Argent et dette")]
    [SerializeField] private int dette = 10000;
    [SerializeField] private int salaire = 5;
    [Tooltip("Somme à payer à la fin de chaque jour.")]
    [SerializeField] private int echeance = 150;
    [Tooltip("De combien l'échéance augmente chaque jour (0 = toujours la même).")]
    [SerializeField] private int augmentationEcheance = 0;
    [SerializeField] private TMP_Text argentText;

    [Header("Journée")]
    [SerializeField] private int clientsParJour = 10;
    [SerializeField] private TMP_Text jourText;
    [Tooltip("Le nom exact de la scène du shop.")]
    [SerializeField] private string sceneShop = "Shop";

    [Header("Cartes")]
    [SerializeField] private int cartesProposees = 3;
    [SerializeField] private AnswerCardView cardPrefab;
    [SerializeField] private Transform zoneCartes;
    [SerializeField] private AnswerSlot emplacement;
    [SerializeField] private Button boutonSceller;
    [Tooltip("Illustrations dans l'ordre : Soleil, Force, Jugement, Pendu, Mort (optionnel).")]
    [SerializeField] private Sprite[] illustrations = new Sprite[5];

    [Header("Client")]
    [SerializeField] private TMP_Text nomClientText;
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private TMP_Text reponseText;
    [SerializeField] private TMP_Text alerteText;
    [Tooltip("Une question ne revient pas avant ce nombre de cartes.")]
    [SerializeField] private int antiRepetition = 20;

    [Header("Bonus et bagues")]
    [SerializeField] private int intervalleBonus = 10;
    [SerializeField] private BoostPanel panneauBonus;
    [SerializeField] private InventoryPanel inventaire;
    [SerializeField] private int prixCristal = 250;
    [SerializeField] private int prixTarot = 400;
    [SerializeField] private int prixCourtier = 1200;
    [SerializeField] private int emplacementsMax = 2;

    [Header("Fin de partie")]
    [SerializeField] private GameObject ecranFin;
    [SerializeField] private TMP_Text finTitreText;
    [SerializeField] private TMP_Text finTexteText;

    private Theme themeActuel;
    private Question questionActuelle;
    private bool clientPresent;
    private bool cristalActif;
    private int indexBourse = -1;

    private bool bonusEnAttente;
    private bool finDeJourEnAttente;
    private bool partieFinie;

    private void Start()
    {
        if (!RunState.enCours)
        {
            RunState.Nouvelle(valeurDepart, dette, echeance, augmentationEcheance,
                prixCristal, prixTarot, prixCourtier, emplacementsMax);
        }

        jaugeArmee.Initialiser(valeurMax);
        jaugeReligion.Initialiser(valeurMax);
        jaugePeuple.Initialiser(valeurMax);

        emplacement.OnCardChanged += CarteChangee;
        boutonSceller.onClick.AddListener(Sceller);
        ecranFin.SetActive(false);

        if (alerteText != null)
        {
            alerteText.text = Alertes();
        }

        RafraichirAffichage();

        if (RunState.victoireEnAttente)
        {
            Victoire();
            return;
        }

        NouveauClient();
    }

    private void OnDestroy()
    {
        if (emplacement != null)
        {
            emplacement.OnCardChanged -= CarteChangee;
        }
    }

    private void ProchaineEtape()
    {
        if (partieFinie)
        {
            return;
        }

        if (bonusEnAttente)
        {
            bonusEnAttente = false;
            OuvrirBonus();
            return;
        }

        if (finDeJourEnAttente)
        {
            finDeJourEnAttente = false;
            SceneManager.LoadScene(sceneShop);
            return;
        }

        NouveauClient();
    }

    private void NouveauClient()
    {
        ChoisirQuestion();

        clientPresent = true;
        cristalActif = false;
        indexBourse = questionActuelle.potDeVin != null ? questionActuelle.potDeVin.reponseVisee : -1;

        nomClientText.text = questionActuelle.personnage;
        questionText.text = questionActuelle.texte;
        reponseText.text = "";
        boutonSceller.interactable = false;

        ViderCartes();

        foreach (int index in ChoisirCartes())
        {
            AnswerCardView carte = Instantiate(cardPrefab, zoneCartes);
            Sprite image = index < illustrations.Length ? illustrations[index] : null;
            carte.Setup(index, image, index == indexBourse, zoneCartes, MontrerApercu, CacherApercu);
        }

        RafraichirAffichage();
    }

    private void ChoisirQuestion()
    {
        List<string> recentes = RunState.questionsRecentes;

        for (int essai = 0; essai < 100; essai++)
        {
            int t = Random.Range(0, GameDatabase.Themes.Count);
            Theme theme = GameDatabase.Themes[t];
            int q = Random.Range(0, theme.questions.Length);
            string cle = t + "-" + q;

            if (recentes.Contains(cle) && essai < 99)
            {
                continue;
            }

            themeActuel = theme;
            questionActuelle = theme.questions[q];

            recentes.Add(cle);
            while (recentes.Count > antiRepetition)
            {
                recentes.RemoveAt(0);
            }
            return;
        }
    }

    private List<int> ChoisirCartes()
    {
        int nombre = Mathf.Clamp(cartesProposees + (RunState.objets.Contains(ObjetType.TarotComplet) ? 1 : 0), 1, 5);
        List<int> choisies = new List<int>();

        if (indexBourse >= 0)
        {
            choisies.Add(indexBourse);
        }

        if (RunState.bonneEtoile)
        {
            int meilleure = MeilleureReponse();
            if (!choisies.Contains(meilleure))
            {
                choisies.Add(meilleure);
            }
        }

        List<int> reste = new List<int> { 0, 1, 2, 3, 4 };
        while (choisies.Count < nombre && reste.Count > 0)
        {
            int i = Random.Range(0, reste.Count);
            if (!choisies.Contains(reste[i]))
            {
                choisies.Add(reste[i]);
            }
            reste.RemoveAt(i);
        }

        choisies.Sort();
        return choisies;
    }

    private int MeilleureReponse()
    {
        int meilleure = 0;
        int meilleurScore = int.MaxValue;

        for (int i = 0; i < themeActuel.reponses.Length; i++)
        {
            Reponse r = themeActuel.reponses[i];
            int score = Mathf.Abs(RunState.armee + r.armee - valeurDepart)
                + Mathf.Abs(RunState.religion + r.religion - valeurDepart)
                + Mathf.Abs(RunState.peuple + r.peuple - valeurDepart);

            if (score < meilleurScore)
            {
                meilleurScore = score;
                meilleure = i;
            }
        }

        return meilleure;
    }

    private void MontrerApercu(int index)
    {
        if (!clientPresent)
        {
            return;
        }

        Reponse r = themeActuel.reponses[index];
        int a = r.armee;
        int re = r.religion;
        int p = r.peuple;

        bool estBourse = index == indexBourse;
        if (estBourse && cristalActif)
        {
            a += questionActuelle.potDeVin.malusArmee;
            re += questionActuelle.potDeVin.malusReligion;
            p += questionActuelle.potDeVin.malusPeuple;
        }

        jaugeArmee.MontrerApercu(a, cristalActif || RunState.oeil[(int)Jauge.Armee]);
        jaugeReligion.MontrerApercu(re, cristalActif || RunState.oeil[(int)Jauge.Religion]);
        jaugePeuple.MontrerApercu(p, cristalActif || RunState.oeil[(int)Jauge.Peuple]);

        string texte = "<b>" + GameDatabase.NomsCartes[index] + "</b> · " + r.texte;
        if (estBourse)
        {
            texte += "\n<i>Bourse : +" + GainBourse() + " pièces</i>";
            if (cristalActif)
            {
                texte += "\n<i>La boule de cristal te montre : " + questionActuelle.potDeVin.consequence + "</i>";
            }
        }

        reponseText.text = texte;
    }

    private void CacherApercu()
    {
        if (emplacement.CurrentCard != null)
        {
            MontrerApercu(emplacement.CurrentCard.IndexReponse);
            return;
        }

        jaugeArmee.CacherApercu();
        jaugeReligion.CacherApercu();
        jaugePeuple.CacherApercu();

        if (reponseText != null)
        {
            reponseText.text = "";
        }
    }

    private void CarteChangee(AnswerCardView carte)
    {
        boutonSceller.interactable = carte != null;
    }

    private int GainBourse()
    {
        if (questionActuelle.potDeVin == null)
        {
            return 0;
        }

        float multiplicateur = RunState.multiplicateurBourses + (RunState.objets.Contains(ObjetType.Courtier) ? 0.25f : 0f);
        return Mathf.RoundToInt(questionActuelle.potDeVin.gain * multiplicateur);
    }

    private void Sceller()
    {
        AnswerCardView carte = emplacement.CurrentCard;
        if (carte == null || !clientPresent)
        {
            return;
        }

        int index = carte.IndexReponse;
        Reponse r = themeActuel.reponses[index];

        RunState.armee += r.armee;
        RunState.religion += r.religion;
        RunState.peuple += r.peuple;

        string message = "";

        if (index == indexBourse)
        {
            PotDeVin pot = questionActuelle.potDeVin;
            int gain = GainBourse();
            RunState.argent += gain;
            RunState.armee += pot.malusArmee;
            RunState.religion += pot.malusReligion;
            RunState.peuple += pot.malusPeuple;
            message = "Bourse acceptée : +" + gain + " pièces.\n";
        }

        RunState.argent += salaire + RunState.salaireBonus;
        RunState.cartesJouees++;
        RunState.clientDuJour++;

        ViderClient();
        RafraichirAffichage();

        if (VerifierJauges())
        {
            return;
        }

        if (alerteText != null)
        {
            alerteText.text = message + Alertes();
        }

        if (RunState.cartesJouees % intervalleBonus == 0)
        {
            bonusEnAttente = true;
        }

        if (RunState.clientDuJour >= clientsParJour)
        {
            if (!FinDeJournee())
            {
                return;
            }
        }

        ProchaineEtape();
    }

    private bool FinDeJournee()
    {
        int aPayer = Mathf.Min(RunState.echeance, RunState.dette);

        if (RunState.argent < aPayer)
        {
            AfficherFin("Faillite",
                "Le soir venu, votre bourse ne suffit pas à payer l'échéance : il manque " + (aPayer - RunState.argent) + " pièces. "
                + "Le Bureau des Dettes n'attend pas. Vos cartes sont saisies et votre échoppe mise sous scellés.");
            return false;
        }

        RunState.argent -= aPayer;
        RunState.dette -= aPayer;

        RunState.bilanDuJour = "<b>Fin du jour " + RunState.jour + "</b>\n"
            + "Échéance payée : " + aPayer + " pièces.\n"
            + "Dette restante : " + RunState.dette + " pièces.";

        RunState.echeance += RunState.augmentationEcheance;
        RafraichirAffichage();

        if (RunState.dette <= 0)
        {
            Victoire();
            return false;
        }

        finDeJourEnAttente = true;
        return true;
    }

    private void ViderClient()
    {
        clientPresent = false;
        ViderCartes();
        jaugeArmee.CacherApercu();
        jaugeReligion.CacherApercu();
        jaugePeuple.CacherApercu();

        if (reponseText != null)
        {
            reponseText.text = "";
        }
    }

    private void ViderCartes()
    {
        for (int i = zoneCartes.childCount - 1; i >= 0; i--)
        {
            Destroy(zoneCartes.GetChild(i).gameObject);
        }

        if (emplacement.CurrentCard != null)
        {
            Destroy(emplacement.CurrentCard.gameObject);
            emplacement.Clear();
        }
    }

    private string Alertes()
    {
        string texte = "";
        texte += Alerte(Jauge.Armee, RunState.armee);
        texte += Alerte(Jauge.Religion, RunState.religion);
        texte += Alerte(Jauge.Peuple, RunState.peuple);
        return texte;
    }

    private string Alerte(Jauge jauge, int valeur)
    {
        if (valeur < seuilAlerteBas)
        {
            return GameDatabase.TrouverFin(jauge, false).alerte + "\n";
        }

        if (valeur > seuilAlerteHaut)
        {
            return GameDatabase.TrouverFin(jauge, true).alerte + "\n";
        }

        return "";
    }

    private bool VerifierJauges()
    {
        return TesterJauge(Jauge.Armee, RunState.armee)
            || TesterJauge(Jauge.Religion, RunState.religion)
            || TesterJauge(Jauge.Peuple, RunState.peuple);
    }

    private bool TesterJauge(Jauge jauge, int valeur)
    {
        if (valeur > 0 && valeur < valeurMax)
        {
            return false;
        }

        Fin fin = GameDatabase.TrouverFin(jauge, valeur >= valeurMax);
        AfficherFin(fin.titre, fin.texte + "\n\n" + fin.sort);
        return true;
    }

    private void Victoire()
    {
        int etat = 0;
        int[] jauges = { RunState.armee, RunState.religion, RunState.peuple };

        foreach (int valeur in jauges)
        {
            if (valeur < seuilAlerteBas || valeur > seuilAlerteHaut)
            {
                etat = 2;
            }
            else if ((valeur < 60 || valeur > 140) && etat < 1)
            {
                etat = 1;
            }
        }

        string texte = "Un coursier vous remet le papier tant attendu, tamponné par le Bureau des Dettes : « Dette soldée. » Vous pouvez poser votre poste, et vos cartes.\n\n"
            + "<b>" + GameDatabase.TitresEpilogue[etat] + "</b>\n" + GameDatabase.TextesEpilogue[etat];

        AfficherFin("Quittance", texte);
    }

    private void AfficherFin(string titre, string texte)
    {
        partieFinie = true;
        RunState.enCours = false;
        ViderClient();
        ecranFin.SetActive(true);
        finTitreText.text = titre;
        finTexteText.text = texte + "\n\nJours tenus : " + RunState.jour + "   ·   Clients reçus : " + RunState.cartesJouees;
    }

    private void OuvrirBonus()
    {
        List<BonusType> disponibles = new List<BonusType>();
        foreach (BonusType bonus in System.Enum.GetValues(typeof(BonusType)))
        {
            if (!(ObjetsEtBonus.BonusUnique(bonus) && RunState.bonusPris.Contains(bonus)))
            {
                disponibles.Add(bonus);
            }
        }

        List<BonusType> choix = new List<BonusType>();
        while (choix.Count < 3 && disponibles.Count > 0)
        {
            int i = Random.Range(0, disponibles.Count);
            choix.Add(disponibles[i]);
            disponibles.RemoveAt(i);
        }

        ViderClient();
        panneauBonus.Ouvrir(choix, AppliquerBonus);
    }

    private void AppliquerBonus(BonusType bonus)
    {
        RunState.bonusPris.Add(bonus);

        switch (bonus)
        {
            case BonusType.BonneEtoile:
                RunState.bonneEtoile = true;
                break;
            case BonusType.OeilArmee:
                RunState.oeil[(int)Jauge.Armee] = true;
                break;
            case BonusType.OeilReligion:
                RunState.oeil[(int)Jauge.Religion] = true;
                break;
            case BonusType.OeilPeuple:
                RunState.oeil[(int)Jauge.Peuple] = true;
                break;
            case BonusType.Salaire:
                RunState.salaireBonus += 3;
                break;
            case BonusType.Negociatrice:
                RunState.multiplicateurBourses += 0.15f;
                break;
            case BonusType.Repit:
                Repit();
                break;
        }

        RafraichirAffichage();
        ProchaineEtape();
    }

    private void Repit()
    {
        int ecartA = Mathf.Abs(RunState.armee - valeurDepart);
        int ecartR = Mathf.Abs(RunState.religion - valeurDepart);
        int ecartP = Mathf.Abs(RunState.peuple - valeurDepart);

        if (ecartA >= ecartR && ecartA >= ecartP)
        {
            RunState.armee = VersLeMilieu(RunState.armee);
        }
        else if (ecartR >= ecartP)
        {
            RunState.religion = VersLeMilieu(RunState.religion);
        }
        else
        {
            RunState.peuple = VersLeMilieu(RunState.peuple);
        }
    }

    private int VersLeMilieu(int valeur)
    {
        if (valeur > valeurDepart)
        {
            return Mathf.Max(valeurDepart, valeur - 30);
        }

        return Mathf.Min(valeurDepart, valeur + 30);
    }

    public void UtiliserObjet(int emplacementIndex)
    {
        if (emplacementIndex >= RunState.objets.Count || !clientPresent || cristalActif)
        {
            return;
        }

        if (RunState.objets[emplacementIndex] != ObjetType.BouleDeCristal)
        {
            return;
        }

        RunState.objets.RemoveAt(emplacementIndex);
        cristalActif = true;
        RafraichirAffichage();

        if (emplacement.CurrentCard != null)
        {
            MontrerApercu(emplacement.CurrentCard.IndexReponse);
        }
        else if (reponseText != null)
        {
            reponseText.text = "La boule de cristal s'éclaire : survole une carte pour voir son vrai effet.";
        }
    }

    private void RafraichirAffichage()
    {
        jaugeArmee.SetValeur(Mathf.Clamp(RunState.armee, 0, valeurMax));
        jaugeReligion.SetValeur(Mathf.Clamp(RunState.religion, 0, valeurMax));
        jaugePeuple.SetValeur(Mathf.Clamp(RunState.peuple, 0, valeurMax));

        if (argentText != null)
        {
            argentText.text = RunState.argent.ToString();
        }

        if (jourText != null)
        {
            int manque = Mathf.Max(0, Mathf.Min(RunState.echeance, RunState.dette) - RunState.argent);
            jourText.text = "Jour " + RunState.jour + " · Client " + Mathf.Min(RunState.clientDuJour + 1, clientsParJour) + "/" + clientsParJour
                + "\nÉchéance ce soir : " + Mathf.Min(RunState.echeance, RunState.dette)
                + (manque > 0 ? " (il manque " + manque + ")" : "")
                + "\nDette : " + RunState.dette;
        }

        if (inventaire != null)
        {
            inventaire.Rafraichir(RunState.objets, clientPresent && !cristalActif);
        }
    }

    public void Recommencer()
    {
        RunState.enCours = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}