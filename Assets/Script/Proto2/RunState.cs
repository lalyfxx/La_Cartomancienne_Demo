using System.Collections.Generic;

public static class RunState
{
    public static bool enCours;
    public static bool victoireEnAttente;

    public static int armee;
    public static int religion;
    public static int peuple;

    public static int argent;
    public static int dette;
    public static int echeance;
    public static int augmentationEcheance;

    public static int jour;
    public static int clientDuJour;
    public static int cartesJouees;
    public static string bilanDuJour = "";

    public static int prixCristal;
    public static int prixTarot;
    public static int prixCourtier;
    public static int emplacementsMax;

    public static readonly List<ObjetType> objets = new List<ObjetType>();
    public static readonly List<string> questionsRecentes = new List<string>();

    public static bool bonneEtoile;
    public static readonly bool[] oeil = new bool[3];
    public static int salaireBonus;
    public static float multiplicateurBourses = 1f;
    public static readonly List<BonusType> bonusPris = new List<BonusType>();

    public static void Nouvelle(int valeurDepart, int detteDepart, int echeanceDepart, int augmentation,
        int cristal, int tarot, int courtier, int emplacements)
    {
        enCours = true;
        victoireEnAttente = false;

        armee = valeurDepart;
        religion = valeurDepart;
        peuple = valeurDepart;

        argent = 0;
        dette = detteDepart;
        echeance = echeanceDepart;
        augmentationEcheance = augmentation;

        jour = 1;
        clientDuJour = 0;
        cartesJouees = 0;
        bilanDuJour = "";

        prixCristal = cristal;
        prixTarot = tarot;
        prixCourtier = courtier;
        emplacementsMax = emplacements;

        objets.Clear();
        questionsRecentes.Clear();

        bonneEtoile = false;
        oeil[0] = false;
        oeil[1] = false;
        oeil[2] = false;
        salaireBonus = 0;
        multiplicateurBourses = 1f;
        bonusPris.Clear();
    }

    public static int PrixObjet(ObjetType objet)
    {
        switch (objet)
        {
            case ObjetType.BouleDeCristal: return prixCristal;
            case ObjetType.TarotComplet: return prixTarot;
            default: return prixCourtier;
        }
    }

    public static bool PeutAcheter(ObjetType objet)
    {
        if (objets.Count >= emplacementsMax || argent < PrixObjet(objet))
        {
            return false;
        }

        return objet == ObjetType.BouleDeCristal || !objets.Contains(objet);
    }

    public static bool Acheter(ObjetType objet)
    {
        if (!PeutAcheter(objet))
        {
            return false;
        }

        argent -= PrixObjet(objet);
        objets.Add(objet);
        return true;
    }

    public static int Rembourser(int montant)
    {
        int paye = montant;
        if (paye > argent)
        {
            paye = argent;
        }
        if (paye > dette)
        {
            paye = dette;
        }

        argent -= paye;
        dette -= paye;
        return paye;
    }
}