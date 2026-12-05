public enum ObjetType
{
    BouleDeCristal,
    TarotComplet,
    Courtier
}

public enum BonusType
{
    BonneEtoile,
    OeilArmee,
    OeilReligion,
    OeilPeuple,
    Salaire,
    Negociatrice,
    Repit
}

public static class ObjetsEtBonus
{
    public static string NomObjet(ObjetType objet)
    {
        switch (objet)
        {
            case ObjetType.BouleDeCristal: return "Bague de cristal";
            case ObjetType.TarotComplet: return "Bague du tarot complet";
            default: return "Bague du courtier";
        }
    }

    public static string DescriptionObjet(ObjetType objet)
    {
        switch (objet)
        {
            case ObjetType.BouleDeCristal: return "À utiliser sur un client : révèle le sens des effets de ses cartes et le malus caché d'une bourse. Disparaît après usage.";
            case ObjetType.TarotComplet: return "Permanent : 4 cartes proposées au lieu de 3.";
            default: return "Permanent : les pots-de-vin rapportent 25 % de plus.";
        }
    }

    public static string NomBonus(BonusType bonus)
    {
        switch (bonus)
        {
            case BonusType.BonneEtoile: return "Bonne étoile";
            case BonusType.OeilArmee: return "Œil de la caserne";
            case BonusType.OeilReligion: return "Œil du temple";
            case BonusType.OeilPeuple: return "Œil de la rue";
            case BonusType.Salaire: return "Clientèle fidèle";
            case BonusType.Negociatrice: return "Négociatrice";
            default: return "Répit";
        }
    }

    public static string DescriptionBonus(BonusType bonus)
    {
        switch (bonus)
        {
            case BonusType.BonneEtoile: return "Une des cartes proposées est toujours celle qui rééquilibre le mieux le royaume.";
            case BonusType.OeilArmee: return "Tu vois toujours dans quel sens bouge la jauge de l'armée.";
            case BonusType.OeilReligion: return "Tu vois toujours dans quel sens bouge la jauge de la religion.";
            case BonusType.OeilPeuple: return "Tu vois toujours dans quel sens bouge la jauge du peuple.";
            case BonusType.Salaire: return "Chaque client te paie 3 pièces de plus.";
            case BonusType.Negociatrice: return "Les pots-de-vin rapportent 15 % de plus.";
            default: return "La jauge la plus en danger revient de 30 points vers le milieu.";
        }
    }

    public static bool BonusUnique(BonusType bonus)
    {
        return bonus == BonusType.BonneEtoile
            || bonus == BonusType.OeilArmee
            || bonus == BonusType.OeilReligion
            || bonus == BonusType.OeilPeuple;
    }
}

