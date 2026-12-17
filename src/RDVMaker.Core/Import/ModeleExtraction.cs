namespace RDVMaker.Core.Import;

/// <summary>
/// Racine du catalogue d'extraction, tel qu'il se lit dans le fichier.
/// </summary>
public sealed class CatalogueExtractionDto
{
    public int Version { get; set; } = 1;

    public List<InstanceExtraction> Instances { get; set; } = new();
}

/// <summary>Sélecteurs d'une instance ServiceNow.</summary>
public sealed class InstanceExtraction
{
    /// <summary>Hôte, en minuscules : « exemple.service-now.com ».</summary>
    public string Hote { get; set; } = string.Empty;

    /// <summary>Compte client de l'instance.</summary>
    public string? Compte { get; set; }

    /// <summary>Hôte dont cette instance reprend les modèles, quand elle n'en déclare aucun.</summary>
    public string? ModelesDe { get; set; }

    /// <summary>
    /// Adresse complète à ouvrir quand on choisit l'instance, si la racine de l'hôte ne convient
    /// pas.
    /// </summary>
    public string? Accueil { get; set; }

    public List<ModeleExtraction> Modeles { get; set; } = new();
}

/// <summary>
/// Un type de fiche : incident, tâche de catalogue…
/// </summary>
public sealed class ModeleExtraction
{
    public string Nom { get; set; } = string.Empty;

    /// <summary>Ce que le rapport affiche : « Incident ».</summary>
    public string Libelle { get; set; } = string.Empty;

    /// <summary>
    /// Préfixes que porte le numéro de ticket de ce type de fiche : « INC », « SCTASK ».
    /// Vide, tout numéro convient.
    /// </summary>
    public List<string> PrefixesTicket { get; set; } = new();

    /// <summary>
    /// Champs du formulaire, désignés par leur nom technique. Les identifiants d'éléments s'en
    /// déduisent — voir <see cref="SelecteursServiceNow.Candidats"/>.
    /// </summary>
    public List<RegleChamp> Champs { get; set; } = new();

    /// <summary>
    /// Variables de l'article de catalogue, désignées par leur libellé affiché. Elles n'ont pas
    /// de nom technique lisible : leur conteneur ne porte qu'un <c>sys_id</c>.
    /// </summary>
    public List<RegleVariable> Variables { get; set; } = new();

    /// <summary>
    /// Dernier recours, pour les cibles qu'aucun sélecteur n'a su remplir : libellé cherché dans le
    /// texte, puis décalage de lignes.
    /// </summary>
    public List<RegleTexte> ReplisTexte { get; set; } = new();

    /// <summary>Recombinaisons appliquées après extraction, dans l'ordre du fichier.</summary>
    public List<PostTraitement> Composition { get; set; } = new();

}

/// <summary>Une valeur cherchée dans le texte brut, .</summary>
public sealed class RegleTexte
{
    public string Cible { get; set; } = string.Empty;

    /// <summary>Libellé tel qu'il apparaît dans le texte copié, espace initiale comprise.</summary>
    public string Libelle { get; set; } = string.Empty;

    public int Decalage { get; set; } = 1;

    /// <summary>Occurrence visée quand le libellé apparaît plusieurs fois.</summary>
    public int Occurrence { get; set; } = 1;

    /// <summary>Compte le décalage en lignes non vides.</summary>
    public bool SauterLignesVides { get; set; }

    public List<PostTraitement> PostTraitements { get; set; } = new();
}

/// <summary>Un champ de formulaire à relever.</summary>
public sealed class RegleChamp
{
    public string Cible { get; set; } = string.Empty;

    /// <summary>Nom technique : « incident.caller_id ».</summary>
    public string Champ { get; set; } = string.Empty;

    public List<PostTraitement> PostTraitements { get; set; } = new();
}

/// <summary>Une variable de catalogue, reconnue à son libellé.</summary>
public sealed class RegleVariable
{
    public string Cible { get; set; } = string.Empty;

    /// <summary>Libellé affiché : « Date du rendez-vous ».</summary>
    public string Libelle { get; set; } = string.Empty;

    public List<PostTraitement> PostTraitements { get; set; } = new();
}

/// <summary>
/// Une opération de recombinaison. Le remplaçant déclaratif des corrections qu'on recopierait sinon
/// dans chaque règle d'extraction.
/// </summary>
public sealed class PostTraitement
{
    public string Operation { get; set; } = string.Empty;

    /// <summary>Cibles lues par l'opération, dans l'ordre.</summary>
    public List<string> Sources { get; set; } = new();

    /// <summary>Paramètres littéraux : préfixes à refuser, séparateur, longueur maximale…</summary>
    public List<string> Arguments { get; set; } = new();

    /// <summary>Cible écrite. Nulle pour une opération qui corrige la valeur d'une règle.</summary>
    public string? Cible { get; set; }

    /// <summary>Valeur posée quand l'opération ne produit rien.</summary>
    public string? Defaut { get; set; }
}
