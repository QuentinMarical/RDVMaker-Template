# `src/RDVMaker.Navigateur/PanneauNavigateur.Instances.cs`

## Rôle

- `public sealed partial class PanneauNavigateur` — Le choix de l'instance au lancement, et le garde-fou du changement de fiche.

## Membres documentés

### `private void ConstruireLeVoile()`

Le voile posé sur le navigateur tant qu'aucune instance n'est choisie : un bouton par instance connue du catalogue, à la couleur de son compte.

### `private void RetirerLaSaisieDuTicket(Control racine)`

Détache la saisie du ticket de l'écran qu'on jette : elle sert à l'écran suivant, et la libérer avec lui la détruirait.

### `public async Task Aller(string adresse)`

Ouvre cette adresse dans le navigateur : le formulaire s'en sert pour envoyer le navigateur vers une page précise.

### `public void Reinitialiser()`

Remet le panneau comme à l'ouverture du programme : l'écran d'accueil à trois instances, aucune fiche chargée en arrière-plan.

### `private void AjouterLaSaisieDuTicket(FlowLayoutPanel colonne)`

Sous les trois instances, un séparateur « OU » et le numéro de ticket : on va soit sur l'instance à la main, soit directement à la fiche.

### `private string NomDeLInstance(string compte)`

Nom sous lequel les coordinateurs désignent l'instance : le premier élément de son hôte, à l'écriture usuelle.

### `private async Task OuvrirParTicket(string compte, string ticket)`

Ouvre la fiche de ce ticket sur l'instance du compte choisi : la fiche s'importe seule dès qu'elle s'affiche.

### `private void AfficherLeVoile(bool afficher)`

Montre ou retire le voile. Le navigateur est masqué dessous : une fenêtre native se dessine par-dessus ses voisines.
