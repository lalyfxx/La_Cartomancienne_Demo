using System.Collections.Generic;

public enum Jauge { Armee, Religion, Peuple }

public class Reponse
{
    public string texte;
    public int armee;
    public int religion;
    public int peuple;

    public Reponse(string texte, int armee, int religion, int peuple)
    {
        this.texte = texte;
        this.armee = armee;
        this.religion = religion;
        this.peuple = peuple;
    }
}

public class PotDeVin
{
    public string palier;
    public int reponseVisee;
    public int gain;
    public int malusArmee;
    public int malusReligion;
    public int malusPeuple;
    public string consequence;

    public PotDeVin(string palier, int reponseVisee, int gain, int malusArmee, int malusReligion, int malusPeuple, string consequence)
    {
        this.palier = palier;
        this.reponseVisee = reponseVisee;
        this.gain = gain;
        this.malusArmee = malusArmee;
        this.malusReligion = malusReligion;
        this.malusPeuple = malusPeuple;
        this.consequence = consequence;
    }
}

public class Question
{
    public string personnage;
    public string texte;
    public PotDeVin potDeVin;

    public Question(string personnage, string texte, PotDeVin potDeVin = null)
    {
        this.personnage = personnage;
        this.texte = texte;
        this.potDeVin = potDeVin;
    }
}

public class Theme
{
    public string nom;
    public Jauge jauge;
    public string mesure;
    public Question[] questions;
    public Reponse[] reponses;

    public Theme(string nom, Jauge jauge, string mesure, Question[] questions, Reponse[] reponses)
    {
        this.nom = nom;
        this.jauge = jauge;
        this.mesure = mesure;
        this.questions = questions;
        this.reponses = reponses;
    }
}

public class Fin
{
    public Jauge jauge;
    public bool parLeHaut;
    public string titre;
    public string texte;
    public string sort;
    public string alerte;

    public Fin(Jauge jauge, bool parLeHaut, string titre, string texte, string sort, string alerte)
    {
        this.jauge = jauge;
        this.parLeHaut = parLeHaut;
        this.titre = titre;
        this.texte = texte;
        this.sort = sort;
        this.alerte = alerte;
    }
}

public static class GameDatabase
{
    public static readonly string[] NomsCartes = { "Le Soleil", "La Force", "Le Jugement", "Le Pendu", "La Mort" };
    public static readonly string[] SensCartes = { "Oui", "Oui, mais…", "Entre-deux", "Non, mais…", "Non" };

    public static readonly List<Theme> Themes = new List<Theme>
    {
        new Theme("Frontière menacée", Jauge.Armee, "OUI = riposter par les armes",
            new Question[]
            {
                new Question("Général", "Cartomancienne, l’ennemi masse ses troupes de l’autre côté du fleuve. Mes éclaireurs jurent qu’il attaquera avant la fin du mois. Que disent vos cartes ?"),
                new Question("Jeune sentinelle", "J’ai vu des feux sur toute la crête, des centaines ! Les camarades disent que la guerre arrive… Dites-moi ce qu’il faut faire, je vous en supplie !"),
                new Question("Diplomate", "L’ambassadeur voisin refuse de nous recevoir depuis trois jours et ses garnisons se renforcent. Menace réelle ou simple intimidation ? Éclairez le Conseil."),
                new Question("Armurier", "Mes forges tournent au ralenti depuis des mois, et la guerre, voyez-vous, est bonne pour le fer. Cette bourse est un témoignage de ma gratitude… envers qui saura lire l’avenir dans le bon sens.", new PotDeVin("Gros", 0, 2000, -30, -10, -30, "Armes défectueuses et fortunes de guerre : l’armée est mal équipée, le peuple s’appauvrit, les temples financent la guerre.")),
                new Question("Veuve de soldat", "Mon mari est mort à la dernière guerre. On murmure qu’une autre se prépare… Dites-moi ce que les cartes réservent à mon fils."),
            },
            new Reponse[]
            {
                new Reponse("Mobilisation générale : frappons avant qu’ils ne frappent.", 20, 5, -20),
                new Reponse("Renforçons la frontière, mais que les temples paient les garnisons.", 10, -10, 0),
                new Reponse("Envoyons un émissaire avec des présents : gagnons du temps.", -5, 0, 10),
                new Reponse("Aucun soldat de plus, mais que tout le royaume prie pour la paix.", -10, 15, 0),
                new Reponse("Retirons les troupes : ne provoquons pas l’ennemi.", -20, -5, 15),
            }),
        new Theme("Soldes impayées", Jauge.Armee, "OUI = payer la solde",
            new Question[]
            {
                new Question("Sergent", "Mes hommes n’ont pas vu une pièce depuis quatre mois. Certains vendent leurs armes pour manger. Dites-moi ce que décident les cartes avant que ça tourne mal."),
                new Question("Intendant", "Le coffre de la garnison est vide et les soldats murmurent dans les casernes. Le Maréchal attend votre avis. Que dit le tirage ?"),
                new Question("Soldat en colère", "On risque notre peau pour l’État et l’État nous oublie ! Si rien ne change, on n’obéira plus aux ordres. Voyez dans vos cartes ce qu’il adviendra de nous."),
                new Question("Officier trésorier", "Je tiens la caisse des soldes, vous comprenez… Un geste de votre part me rendrait très généreux, et très discret. Cette bourse n’est qu’un début. Que voient vos cartes ?", new PotDeVin("Moyen", 2, 800, -20, 0, -10, "La caisse des soldes est écrémée : l’armée est payée en retard et le peuple paie la différence.")),
                new Question("Aumônier", "Les soldats prient moins et pillent davantage. Un homme qui a faim ne croit plus à rien. Que me conseillent les cartes ?"),
            },
            new Reponse[]
            {
                new Reponse("Payez toute la solde, sur-le-champ, quoi qu’il en coûte.", 20, 0, -15),
                new Reponse("Payez la solde, mais saisissez l’or des temples pour la financer.", 10, -10, 0),
                new Reponse("Payons en nature : terres et butin promis après la prochaine guerre.", 5, 5, -5),
                new Reponse("Pas d’argent, mais des médailles et la bénédiction du clergé pour chaque homme.", -10, 10, 0),
                new Reponse("Rien ne sera payé : la discipline se rétablit par le fouet.", -20, 5, 15),
            }),
        new Theme("Recrutement forcé", Jauge.Armee, "OUI = enrôlement forcé",
            new Question[]
            {
                new Question("Recruteur", "Les rangs fondent : il me manque trois cents hommes pour garder les murs. Je ne peux plus attendre. Que disent les cartes ?"),
                new Question("Père de famille", "Les recruteurs sont passés au village ce matin. Ils regardaient mes fils comme du bétail… Que va-t-il arriver à ma famille ? Parlez, je vous en prie."),
                new Question("Vieux général", "Notre armée compte plus de tambours que de fusils, et plus de généraux que de soldats. Combien de temps tiendrons-nous ainsi ? Interrogez les cartes."),
                new Question("Notable", "Mon fils est de santé fragile, et un homme de ma condition ne saurait… enfin, vous me comprenez. Cette bourse dira ma reconnaissance si les cartes lui sont favorables.", new PotDeVin("Moyen", 1, 800, -10, -10, -10, "Les fils des riches échappent à l’armée : elle manque d’hommes, le clergé dénonce le scandale, le peuple s’indigne.")),
                new Question("Jeune volontaire", "Je rêve de l’uniforme depuis tout petit, mais ma mère pleure chaque nuit. Que racontent les cartes sur mon destin ?"),
            },
            new Reponse[]
            {
                new Reponse("Enrôlement forcé : un homme par famille, sans exception.", 20, -5, -20),
                new Reponse("Enrôlons, mais épargnons les fils uniques et les laboureurs.", 10, 0, -5),
                new Reponse("Engageons des mercenaires étrangers, payés par le Trésor.", 5, -10, 5),
                new Reponse("Pas de conscription, mais que les prêtres exhortent les jeunes à s’engager.", -5, 10, 0),
                new Reponse("Aucun enrôlement : les champs ont besoin de bras, l’armée se débrouillera.", -20, 0, 20),
            }),
        new Theme("Hérésie et sectes", Jauge.Religion, "OUI = purger la secte",
            new Question[]
            {
                new Question("Grand inquisiteur", "Un prophète sans nom prêche dans les faubourgs : il dit que nos dogmes sont des mensonges. Déjà mille fidèles l’écoutent. Que disent les cartes ?"),
                new Question("Vieille dévote", "J’ai vu, de mes yeux vu, des gens qui ne prient plus les saints et se réunissent dans des caves, la nuit. Dites-moi ce que disent les cartes, je n’en dors plus."),
                new Question("Jeune moine", "J’ai lu leurs textes, ma sœur, et je n’y ai trouvé aucun mal… Mais mes supérieurs exigent que je les dénonce. Que vont devenir ces gens ?"),
                new Question("Émissaire de la secte", "Je représente des gens pieux, simplement pieux… autrement. Cette offrande est pour que la Couronne nous regarde d’un œil plus doux. Que disent vos cartes ?", new PotDeVin("Moyen", 3, 800, -10, -20, 0, "La secte s’infiltre jusque dans les casernes et ronge l’autorité de l’Église.")),
                new Question("Magistrat", "Trois villages refusent désormais la dîme au nom d’une « foi nouvelle ». Je dois ordonner des arrestations ou calmer les esprits. Que me conseille le tirage ?"),
            },
            new Reponse[]
            {
                new Reponse("Écrasez la secte : bûchers, confiscations, purge totale.", 5, 20, -20),
                new Reponse("Jugeons publiquement les chefs, mais soyons cléments envers les égarés.", 0, 10, -5),
                new Reponse("Laissons le clergé débattre : qu’il convainque au lieu de condamner.", -5, 5, 5),
                new Reponse("Tolérons la secte, mais qu’elle verse une taxe à l’Église.", 0, -5, 10),
                new Reponse("Aucune poursuite : chacun croit ce qu’il veut.", 0, -20, 15),
            }),
        new Theme("Dîme et cathédrale", Jauge.Religion, "OUI = lever la dîme et bâtir",
            new Question[]
            {
                new Question("Archevêque", "Les toits de la cathédrale s’effondrent et nos fidèles prient sous la pluie. Dieu attend une offrande digne de Lui. Que disent les cartes ?"),
                new Question("Intendant du temple", "Les caisses du temple sont vides et le clergé réclame un nouvel effort aux fidèles. Que dois-je leur annoncer au nom des cartes ?"),
                new Question("Paysan", "Le curé est passé : la dîme augmente encore. Je ne sais plus comment nourrir mes bêtes ni mes enfants. Que voient vos cartes pour nous ?"),
                new Question("Entrepreneur de chantiers", "J’ai déjà les plans et les maçons ; il ne me manque que le feu vert de l’État. Cette bourse n’est qu’un acompte. Que disent vos cartes ?", new PotDeVin("Petit", 0, 300, 0, 0, -10, "Surfacturation et malfaçons : le peuple paie pour une cathédrale bâclée.")),
                new Question("Chroniqueur", "Le peuple compare l’or de nos temples au prix du pain, et le clergé s’en offusque. Que prédisent les cartes pour la paix de l’État ?"),
            },
            new Reponse[]
            {
                new Reponse("Doublons la dîme et élevons la cathédrale, même au prix des récoltes.", -5, 20, -20),
                new Reponse("Accordons la dîme, mais l’armée en recevra sa part.", 5, 10, -10),
                new Reponse("Un impôt exceptionnel, une seule fois, pour les réparations urgentes.", 0, 5, -5),
                new Reponse("Pas de nouvel impôt, mais que le clergé vende ses ors et ses reliques.", 5, -10, 10),
                new Reponse("Plus un sou pour les temples : l’État a d’autres priorités.", 5, -20, 15),
            }),
        new Theme("Sorcellerie et superstitions", Jauge.Religion, "OUI = brûler les sorciers",
            new Question[]
            {
                new Question("Inquisiteur", "Une femme du faubourg lit l’avenir dans des osselets et guérit les fièvres avec des herbes. L’Église veut un exemple. Que disent vos cartes ?"),
                new Question("Voisin jaloux", "La vache de ma voisine a mis bas deux veaux et ma récolte a péri ! Elle a le mauvais œil, c’est sûr ! Que disent vos cartes ?"),
                new Question("Apprentie", "Ma maîtresse soigne les gens avec des herbes et des prières secrètes. On dit qu’elle est sorcière. Que va-t-il lui arriver ?"),
                new Question("Colporteur de talismans", "Mes amulettes se vendent bien, mais l’Église me tracasse. Une petite bourse pour qui saurait lire l’avenir… avec bienveillance. Que disent les cartes ?", new PotDeVin("Petit", 4, 300, 0, -10, 0, "Les talismans concurrencent les sacrements : les fidèles désertent un peu plus les temples.")),
                new Question("Greffier", "Les dénonciations pour sorcellerie se comptent par dizaines sur mon bureau. La moitié ne sont que des querelles de voisinage. Que me conseillent les cartes ?"),
            },
            new Reponse[]
            {
                new Reponse("Que les sorciers brûlent : purifions le royaume.", 0, 20, -20),
                new Reponse("Jugeons-les devant l’Église, mais seulement sur preuves solides.", -5, 10, 0),
                new Reponse("Bannissons-les au-delà des frontières.", 0, 5, -5),
                new Reponse("Aucun bûcher, mais que les devins soient enregistrés et taxés par l’État.", 5, -5, 5),
                new Reponse("Laissons chacun consulter les cartes de son choix.", 0, -20, 20),
            }),
        new Theme("Famine", Jauge.Peuple, "OUI = ouvrir les greniers",
            new Question[]
            {
                new Question("Paysanne", "Les greniers sont vides depuis le dernier hiver et mes enfants pleurent de faim. Que disent les cartes pour notre village ?"),
                new Question("Boulanger", "Il n’y a plus de farine, plus de levain, plus rien à vendre. Devant ma boutique, la file commence à se battre. Que dois-je annoncer ?"),
                new Question("Magistrat", "Des émeutes du pain ont éclaté ce matin au marché. Le calme n’est plus qu’une question d’heures. Quelle voie les cartes montrent-elles ?"),
                new Question("Négociant en grains", "Il se trouve que j’ai du blé en abondance, mais à prix d’or, naturellement. Cette bourse remercie qui saura lire dans les cartes… la voie la plus profitable.", new PotDeVin("Gros", 2, 2000, -20, -20, -30, "Marché noir du grain : le peuple s’endette, les prêtres sont accusés de complicité, les greniers militaires sont pillés.")),
                new Question("Prêtre", "Le peuple dit que Dieu nous a abandonnés : les récoltes pourrissent et les églises se vident. Que disent les cartes sur le salut du royaume ?"),
            },
            new Reponse[]
            {
                new Reponse("Ouvrez tous les greniers, ceux de l’armée comme ceux des temples.", -10, -10, 20),
                new Reponse("Distribuons le grain de l’armée, mais que les prêtres s’en chargent.", -10, 5, 10),
                new Reponse("Rationnement strict : une miche par foyer, pas une de plus.", 5, 5, -5),
                new Reponse("Pas de grain, mais une grande procession pour implorer la pluie.", 0, 10, -5),
                new Reponse("Les greniers restent fermés : l’armée d’abord, le peuple se débrouillera.", 15, -5, -20),
            }),
        new Theme("Impôts et révolte fiscale", Jauge.Peuple, "OUI = maintenir l’impôt",
            new Question[]
            {
                new Question("Percepteur", "Cinq villages refusent de payer l’impôt et ont chassé mes hommes à coups de fourche. Le Trésor attend son dû. Que disent les cartes ?"),
                new Question("Artisan", "Entre la taxe sur l’atelier, celle sur les outils et celle sur mon propre toit, il ne me reste rien pour vivre. Que disent vos cartes de l’avenir des gens comme moi ?"),
                new Question("Meneur masqué", "Nous ne voulons pas de violence, mais le peuple n’en peut plus de payer pour des guerres et des cathédrales. Dites-nous ce que l’avenir réserve à ceux qui disent non."),
                new Question("Percepteur véreux", "Les registres de collecte sont… flexibles. Si vos cartes me souriaient, je saurais en tenir compte dans mes comptes. Voici de quoi vous en convaincre. Que voient-elles ?", new PotDeVin("Moyen", 0, 800, -20, 0, -10, "Les collectes sont détournées : le Trésor est amputé, l’armée n’est plus payée, le peuple est taxé deux fois.")),
                new Question("Soldat de garde", "On me demande de frapper des paysans qui ne réclament que du pain. Où est la justice dans tout ça ? Que disent les cartes ?"),
            },
            new Reponse[]
            {
                new Reponse("Maintenez l’impôt, par la force s’il le faut : la loi est la loi.", 10, 5, -20),
                new Reponse("Maintenons l’impôt, mais que les plus riches et le clergé paient le double.", 5, -10, 5),
                new Reponse("Étalons les paiements sur deux ans.", -5, 0, 10),
                new Reponse("Moins d’impôt, mais deux semaines de corvée par an au service de l’armée.", 10, -5, 0),
                new Reponse("Supprimons l’impôt cette année : le peuple doit respirer.", -15, 0, 15),
            }),
        new Theme("Épidémie", Jauge.Peuple, "OUI = quarantaine totale",
            new Question[]
            {
                new Question("Médecin", "La fièvre noire s’est déclarée dans le quartier du port : quarante morts en deux jours. Le Conseil attend des mesures. Que disent les cartes ?"),
                new Question("Mère inquiète", "Mon petit tousse depuis trois jours et le voisin d’en face est mort cette nuit. On dit qu’on va fermer les quartiers… Dites-moi ce qui nous attend."),
                new Question("Capitaine du port", "Trois navires attendent à quai, les équipages refusent de débarquer, la ville panique. Qu’ordonnent les cartes ?"),
                new Question("Apothicaire", "J’ai un remède, un élixir exclusif ! Il suffirait que l’État le recommande. Cette bourse est un modeste remerciement. Que disent vos cartes ?", new PotDeVin("Moyen", 2, 800, 0, -20, -10, "L’élixir est inefficace : l’Église qui l’a béni perd la confiance du peuple, qui se méfie des autorités.")),
                new Question("Fossoyeur", "Je n’ai plus de place au cimetière, plus de bras pour enterrer. Les gens refusent d’approcher les corps. Quel destin attend la ville ?"),
            },
            new Reponse[]
            {
                new Reponse("Quarantaine totale : murons les quartiers touchés, sans exception.", 5, -15, 10),
                new Reponse("Quarantaine partielle, avec bénédictions et enterrements religieux autorisés.", 0, 5, -5),
                new Reponse("Isolons uniquement les malades déclarés, dans des maisons de soins.", -5, -5, 15),
                new Reponse("Aucune quarantaine, mais des processions et des prières : Dieu guérira.", 0, 15, -10),
                new Reponse("Laissons le mal suivre son cours : ne paralysons pas le royaume.", 10, 5, -20),
            }),
    };

    public static readonly List<Fin> Fins = new List<Fin>
    {
        new Fin(Jauge.Armee, false, "La frontière ne tient plus", "Les casernes sont vides, les sentinelles ont déserté. À l’aube, l’ennemi traverse le fleuve sans tirer un seul coup de feu. Le Maréchal s’enfuit par la porte de service, le Conseil se rend avant le déjeuner.", "Les nouveaux maîtres épluchent les registres et trouvent votre nom : délégataire de l’ancien régime. Votre dette n’est pas effacée, elle est rachetée par l’occupant. Avec intérêts.", "On dit que des sentinelles ont quitté leur poste pour aller labourer."),
        new Fin(Jauge.Armee, true, "Le Maréchal n’a plus besoin de vous", "L’armée est devenue si puissante qu’elle n’écoute plus personne. Un matin, les tambours couvrent les cloches : coup d’État. Le Conseil est dissous, la loi martiale proclamée, le Maréchal gouverne seul.", "Il n’a que faire de cartes pour deviner l’avenir : il le décrète. Votre poste est supprimé, vos tarots confisqués et votre dette « transférée à l’intendance militaire ». Vous la rembourserez en lavant le linge des casernes.", "Les généraux ne vous écoutent plus. Ils vous regardent."),
        new Fin(Jauge.Religion, false, "Le ciel se vide", "Plus personne ne prie. Les temples ferment, les prêtres se font marchands, et sans la crainte de Dieu l’obéissance se défait de village en village jusqu’à la capitale.", "Sans croyance, plus personne ne croit non plus à vos cartes. Plus de clients, plus de salaire. Vous restez seule dans votre échoppe, avec un jeu de tarot et toute votre dette.", "Les cloches ne sonnent plus que pour les enterrements."),
        new Fin(Jauge.Religion, true, "Le bûcher des devins", "Le Haut Clergé gouverne désormais seul. Premier décret : toute divination en dehors de l’Église est une hérésie.", "On vous arrête sur la dénonciation de ceux à qui vous avez lu l’avenir. Le procès est court. La dette meurt avec la débitrice : le Bureau des Dettes raye votre nom d’un trait, presque soulagé.", "On vous regarde avec un peu trop de dévotion, et vos cartes avec un peu trop de méfiance."),
        new Fin(Jauge.Peuple, false, "Les rues vides", "Le peuple a fui, s’est épuisé ou s’est éteint. Plus de laboureurs, plus d’impôts, plus de clients : la capitale n’est plus qu’un décor, et l’État s’effondre faute de sujets.", "Dans les ruines du Bureau des Dettes, un seul dossier a été sauvé des flammes : le vôtre. Vous le retrouvez sur un bureau, soigneusement classé.", "Les rues se vident. Même les mendiants sont partis."),
        new Fin(Jauge.Peuple, true, "Le peuple n’a plus peur", "Gonflé de confiance, le peuple ne baisse plus les yeux. Une foule prend le Palais et les registres brûlent dans la cour, y compris ceux de la dette.", "Mais la foule veut des coupables, et vous avez servi l’ancien régime. Vous fuyez de nuit avec vos cartes, libre de toute dette… et de tout le reste : sans nom, sans poste, sans toit.", "Les gens ne s’écartent plus sur votre passage."),
    };

    public static readonly string[] TitresEpilogue = { "Les mains propres", "Les mains grises", "Les mains sales" };
    public static readonly string[] TextesEpilogue = { "Vous quittez un État qui tient debout. On vous croit honnête, et vous laissez courir la rumeur.", "Vous laissez un royaume qui penche. Vous n’avez pas fait tomber la maison, seulement desserré quelques clous.", "Vous êtes libre, et le royaume est sur le point de l’être aussi, de tout ce qui le tenait. Vous partez avant l’inventaire." };

    public static Fin TrouverFin(Jauge jauge, bool parLeHaut)
    {
        foreach (Fin fin in Fins)
        {
            if (fin.jauge == jauge && fin.parLeHaut == parLeHaut)
            {
                return fin;
            }
        }
        return null;
    }
}