# Studio Collections 1.1.1

**Développeur / mainteneur : [floxiby](https://github.com/floxiby)** · GPL-3.0-only · Jellyfin 12.4 / .NET 10

[English documentation](README.md) | [Historique](CHANGELOG.md) | [Revue de sécurité](SECURITY-REVIEW.md)

Studio Collections ajoute des groupes de studios personnalisés dans une section Home Screen Sections sur l'accueil web Jellyfin. Regroupez plusieurs StudioIds dans une carte, personnalisez logos et vidéos au survol, avec des dégradés automatiques, puis accédez à la liste native des films et séries. Les compteurs et le masquage des groupes vides tiennent compte des contenus accessibles à l'utilisateur connecté. L'ordre aléatoire ne modifie pas l'ordre enregistré.

## Installation et mise à jour (Windows)

Installer et activer **Home Screen Sections 3.0.4.0**, ses dépendances File Transformation et Plugin Pages, et JavaScript Injector, ainsi que le SDK .NET 10 pour compiler. Décompresser les sources, copier éventuellement un dossier `presets` contenant uniquement des médias que vous avez le droit d’utiliser, puis lancer dans PowerShell :

```powershell
dotnet restore
dotnet build -c Release
```

Arrêter Jellyfin. Sauvegarder l'ancien dossier du plugin **hors** du dossier plugins. Conserver le XML de configuration et le dossier de données `StudioCollectionsMedia`. Copier uniquement `bin/Release/net10.0/Jellyfin.Plugin.StudioCollections.dll`, `meta.json`, `thumb.png` et `icon.png` dans un nouveau dossier `StudioCollections_1.1.1.0` sous le dossier plugins Jellyfin (habituellement `%ProgramData%\Jellyfin\Server\plugins`). Redémarrer puis actualiser le navigateur avec Ctrl+F5. Le chargeur est enregistré automatiquement auprès de JavaScript Injector.


## Intégration Home Screen Sections 3.0.4.0 (obligatoire)

1. Dans le tableau de bord, ouvrir Home Screen Sections > configuration des sections.
2. Repérer **Studio Collections**, l'activer si nécessaire, choisir son emplacement et enregistrer. HSS 3.0.4.0 découvre les nouvelles sections mais leur configuration d'ordre doit être enregistrée.
3. Dans Modular Home, activer la nouvelle section pour l'utilisateur si les réglages de HSS autorisent les choix individuels.
4. Retourner à l'accueil et effectuer Ctrl+F5.

Le plugin ne crée jamais de section autonome. HSS décide de la présence et de la position de son emplacement. Le moteur Studio Collections monte les cartes dans cet emplacement, y compris si HSS charge les sections par pagination. Les options de format des cartes natives HSS ne modifient pas les cartes Studios. L'aperçu natif HSS peut être vide : l'API HSS attend des médias Jellyfin, pas des groupes de studios. Aucun média fictif n'est créé. Le diagnostic Studio Collections indique si l'enregistrement HSS a réussi et la version détectée.

L'ancien injecteur demeure nécessaire au rendu des cartes et à la navigation multi-studios. La 1.1.1 ne nécessite aucune modification du code ou de la configuration de HSS hors activation et placement de sa section.

## Rotation quotidienne : rotation et vidéo

- Les couleurs sont exclusivement automatiques, selon les dégradés HSL inspirés de JMSFusion. Les anciens choix manuels sont ignorés, y compris lors de l'import de configurations.
- La tâche Jellyfin **Rotation quotidienne des studios** crée une nouvelle palette et un nouvel ordre à chaque exécution, planifiée (00 h 01 locale) ou manuelle. Le dernier tirage est conservé dans `StudioCollectionsMedia/daily-studios.json` jusqu'à la prochaine exécution, même après redémarrage. Si le serveur était arrêté à l'heure prévue, lancer la tâche manuellement ou attendre le prochain déclenchement.
- Si la version précédente a enregistré un déclencheur « Au démarrage » dans Jellyfin, le retirer dans les paramètres de la tâche pour ne conserver que le déclencheur quotidien.
- L'ordre aléatoire reste optionnel. Les couleurs changent dans tous les cas, après filtrage des groupes vides. Les nouvelles entrées sont ajoutées à la fin du tirage jusqu'à la prochaine rotation.
- L'accueil web actif détecte la nouvelle révision toutes les 30 secondes environ. Le diagnostic indique la date de la dernière génération.
- Le délai de lecture au survol est global, réglable de 0 à 5000 ms, 180 ms par défaut. Quitter la carte annule la lecture prévue. Le délai s'applique aussi à la prévisualisation admin, et sa valeur est incluse dans les sauvegardes.

## Configuration

Tableau de bord > Plugins > Studio Collections > Paramètres. Créer les groupes, sélectionner les studios associés, choisir les médias prédéfinis, locaux, HTTPS ou aucun, et le délai de survol. Réordonner par glisser-déposer ou avec les flèches. Enregistrer. Les paramètres généraux contrôlent le titre, les vidéos et leur délai de lancement, les compteurs, l'ordre aléatoire et le masquage des groupes vides. Les compteurs et le filtrage utilisent l'API native et un cache mémoire temporaire par utilisateur. Une erreur API ne masque pas un groupe.

## Sauvegarde et restauration

L'onglet Sauvegarde exporte un JSON ou un ZIP contenant la configuration enregistrée et les médias locaux. Les médias prédéfinis et caches sont exclus. Pour restaurer, sauvegarder les données actuelles, importer `configuration.json` et enregistrer, arrêter Jellyfin, puis copier le contenu de `media/` dans `StudioCollectionsMedia` sous le DataPath de Jellyfin. Redémarrer et vérifier. La restauration ZIP reste manuelle.

## Métadonnées et distribution

La miniature locale `thumb.png` (1280 × 720) est référencée par `imagePath` dans `meta.json`. Le développeur est floxiby. Une installation manuelle peut toujours afficher une description native vide ou un dépôt inconnu : Jellyfin récupère les informations du catalogue depuis un dépôt. Le dépôt GitHub est https://github.com/floxiby/StudioCollections-Jellyfin. Le manifeste ne permet pas l’installation tant qu’une archive DLL compilée correspondant à son URL et à son checksum MD5 n’est pas publiée. Le script `Publish-Repository.ps1` prépare ces fichiers. Voir `RELEASING.md`.

## Sécurité et crédits

Voir SECURITY-REVIEW.md pour la revue statique précédente et ses limites. Les URL des médias locaux sont publiques en lecture : ne pas importer de fichiers confidentiels. Code GPL-3.0-only (LICENSE), inspiré de ParticularFlix-JMSFusion (https://github.com/hebolysouza/ParticularFlix-JMSFusion), notamment pour la navigation multi-studios. Les droits de redistribution des médias prédéfinis téléchargés séparément restent à vérifier avant toute publication d'un binaire les intégrant. Le fonctionnement avec HSS reste à valider sur le serveur cible. Les médias prédéfinis ne sont pas inclus dans le code source public ni dans les compilations CI propres.

## Code source et médias

Le code est publié sous licence GPL-3.0-only. Les logos et vidéos des studios tiers ne sont pas redistribués par défaut. Pour une compilation personnelle, copier dans `presets/` uniquement les fichiers dont vous avez les droits d’utilisation. Sans ce dossier, le plugin fonctionne avec des logos personnalisés, des médias locaux ou des URL, mais les médias prédéfinis intégrés seront indisponibles.
