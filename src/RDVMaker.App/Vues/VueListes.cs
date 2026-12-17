using RDVMaker.Core.Referentiels;
using RDVMaker.App.Interface;

namespace RDVMaker.App.Vues;

/// <summary>Les listes du poste : sites, techniciens et alias de service, une page chacune.</summary>
public sealed class VueListes : UserControl
{
    private readonly ReferentielsPartages _listes;
    private readonly OngletsDuBon _onglets = new() { Dock = DockStyle.Fill };
    private readonly List<EditeurDeListe> _pages = [];

    /// <param name="listes">Les listes, partagées avec le bon.</param>
    public VueListes(ReferentielsPartages listes)
    {
        _listes = listes;
        Dock = DockStyle.Fill;
        BackColor = Jetons.Papier;

        foreach (var (libelle, page) in new[] { ("Sites", PageSites()), ("Techniciens", PageTechniciens()), ("Services", PageServices()) })
        {
            page.Dock = DockStyle.Fill;
            page.Annonce += (_, texte) => Annonce?.Invoke(this, texte);
            _pages.Add(page);
            _onglets.Ajouter(libelle, page);
        }

        _onglets.OngletChoisi += (_, _) => _pages[_onglets.Index].Rafraichir();
        Controls.Add(_onglets);
        _pages[0].Rafraichir();
    }

    /// <summary>Levé pour une phrase à afficher dans la barre d'état.</summary>
    public event EventHandler<string>? Annonce;

    /// <summary>Levé quand la liste des sites a changé, pour que le bon relise ses sites.</summary>
    public event EventHandler? SitesModifies;

    /// <summary>Relit la page affichée : une liste a pu changer entre-temps.</summary>
    public void Rafraichir()
    {
        if (_onglets.Index >= 0)
        {
            _pages[_onglets.Index].Rafraichir();
        }
    }

    private static string Ecrit(bool ecrit, string phrase) => ecrit ? phrase + "." : phrase + " pour cette session seulement : la liste n'a pas pu être écrite.";

    private static string? Valeur(TextBox champ) => string.IsNullOrWhiteSpace(champ.Text) ? null : champ.Text.Trim();

    private EditeurDeListe PageSites()
    {
        var nom = Champs.Texte();
        var adresse = Champs.Texte("numéro, voie, code postal, commune");
        var batiment = Champs.Texte();
        var etage = Champs.Texte();
        var bureau = Champs.Texte();
        var alias = Champs.Lignes(4);
        var fiche = new SectionDuBon("Le site", "Ses autres noms sont ceux des fiches, un par ligne.");
        fiche.Ajouter("Nom", nom, large: true);
        fiche.Ajouter("Adresse", adresse, large: true);
        fiche.Ajouter("Bâtiment", batiment);
        fiche.Ajouter("Étage", etage);
        fiche.Ajouter("Bureau", bureau);
        fiche.Ajouter("Autres noms", alias, large: true);

        return new EditeurDeListe(fiche, "Nouveau site")
        {
            Noms = () => [.. _listes.Sites.Sites.Select(s => s.Nom).Order(StringComparer.CurrentCultureIgnoreCase)],
            Charger = n =>
            {
                var site = n is null ? null : _listes.Sites.Trouver(n);
                nom.Text = site?.Nom ?? string.Empty;
                adresse.Text = site?.Adresse ?? string.Empty;
                batiment.Text = site?.Batiment ?? string.Empty;
                etage.Text = site?.Etage ?? string.Empty;
                bureau.Text = site?.Bureau ?? string.Empty;
                alias.Text = string.Join(Environment.NewLine, site?.Alias ?? []);
            },
            Enregistrer = actuel =>
            {
                var site = new SiteConnu
                {
                    Nom = nom.Text.Trim(),
                    Adresse = Valeur(adresse),
                    Batiment = Valeur(batiment),
                    Etage = Valeur(etage),
                    Bureau = Valeur(bureau),
                    Alias = [.. alias.Lines.Select(l => l.Trim()).Where(l => l.Length > 0)],
                };

                if (ControleListes.Site(site) is { } erreur)
                {
                    return (null, erreur);
                }

                if (!(actuel is null ? _listes.Sites.Ajouter(site) : _listes.Sites.Modifier(actuel, site)))
                {
                    return (null, $"« {site.Nom} », ou l'un de ses autres noms, désigne déjà un autre site de la liste.");
                }

                SitesModifies?.Invoke(this, EventArgs.Empty);
                return (site.Nom, Ecrit(_listes.Sites.Enregistrer(), $"Site « {site.Nom} » {(actuel is null ? "ajouté" : "modifié")}"));
            },
            Supprimer = n =>
            {
                _listes.Sites.Oublier(n);
                SitesModifies?.Invoke(this, EventArgs.Empty);
                return Ecrit(_listes.Sites.Enregistrer(), $"Site « {n} » retiré");
            },
        };
    }

    private EditeurDeListe PageTechniciens()
    {
        var nom = Champs.Texte();
        var prenom = Champs.Texte();
        var matricule = Champs.Texte("facultatif");
        var courriel = Champs.Texte("prenom.nom@domaine");
        var fiche = new SectionDuBon("Le technicien", "Le courriel reçoit les invitations où le technicien est désigné.");
        fiche.Ajouter("Nom", nom);
        fiche.Ajouter("Prénom", prenom);
        fiche.Ajouter("Matricule", matricule);
        fiche.Ajouter("Courriel", courriel, large: true);

        return new EditeurDeListe(fiche, "Nouveau technicien")
        {
            Noms = () => [.. _listes.Techniciens.Techniciens.Select(t => t.Affichage).Order(StringComparer.CurrentCultureIgnoreCase)],
            Charger = n =>
            {
                var technicien = n is null ? null : _listes.Techniciens.Trouver(n);
                nom.Text = technicien?.Nom ?? string.Empty;
                prenom.Text = technicien?.Prenom ?? string.Empty;
                matricule.Text = technicien?.Matricule ?? string.Empty;
                courriel.Text = technicien?.Courriel ?? string.Empty;
            },
            Enregistrer = actuel =>
            {
                var technicien = new Technicien
                {
                    Nom = nom.Text.Trim(),
                    Prenom = prenom.Text.Trim(),
                    Matricule = Valeur(matricule),
                    Courriel = Valeur(courriel),
                };

                if (ControleListes.Technicien(technicien) is { } erreur)
                {
                    return (null, erreur);
                }

                if (!(actuel is null ? _listes.Techniciens.Ajouter(technicien) : _listes.Techniciens.Modifier(actuel, technicien)))
                {
                    return (null, $"« {technicien.Affichage} » existe déjà dans la liste des techniciens.");
                }

                return (technicien.Affichage, Ecrit(_listes.Techniciens.Enregistrer(), $"Technicien « {technicien.Affichage} » {(actuel is null ? "ajouté" : "modifié")}"));
            },
            Supprimer = n =>
            {
                _listes.Techniciens.Supprimer(n);
                return Ecrit(_listes.Techniciens.Enregistrer(), $"Technicien « {n} » retiré");
            },
        };
    }

    private EditeurDeListe PageServices()
    {
        var departement = Champs.Texte("tel que l'annuaire l'écrit");
        var alias = Champs.Texte("tel qu'il doit apparaître dans l'invitation");
        var fiche = new SectionDuBon("L'alias de service", "Remplace le département de l'annuaire à l'import.");
        fiche.Ajouter("Département", departement, large: true);
        fiche.Ajouter("Service à saisir", alias, large: true);

        return new EditeurDeListe(fiche, "Nouvel alias")
        {
            Noms = () => [.. _listes.Alias.Liste.Select(a => a.Departement)],
            Charger = n =>
            {
                departement.Text = n ?? string.Empty;
                alias.Text = n is null ? string.Empty : _listes.Alias.AliasDe(n) ?? string.Empty;
            },
            Enregistrer = actuel =>
            {
                var dep = departement.Text.Trim();

                if (ControleListes.Alias(dep, alias.Text) is { } erreur)
                {
                    return (null, erreur);
                }

                var memeDepartement = actuel is not null && string.Equals(
                    Core.Import.NormalisationTexte.FormeDeComparaison(actuel),
                    Core.Import.NormalisationTexte.FormeDeComparaison(dep),
                    StringComparison.Ordinal);

                if (!memeDepartement && _listes.Alias.AliasDe(dep) is not null)
                {
                    return (null, $"Le département « {dep} » a déjà un alias : modifiez-le plutôt.");
                }

                if (actuel is not null && !memeDepartement)
                {
                    _listes.Alias.Retirer(actuel);
                }

                _listes.Alias.Definir(dep, alias.Text);
                var retenu = _listes.Alias.Liste.First(a => Core.Import.NormalisationTexte.FormeDeComparaison(a.Departement) == Core.Import.NormalisationTexte.FormeDeComparaison(dep)).Departement;

                return (retenu, Ecrit(_listes.Alias.Enregistrer(), $"Alias de « {dep} » {(actuel is null ? "ajouté" : "modifié")}"));
            },
            Supprimer = n =>
            {
                _listes.Alias.Retirer(n);
                return Ecrit(_listes.Alias.Enregistrer(), $"Alias de « {n} » retiré");
            },
        };
    }
}
