# Studio Collections 1.1.1 TEST : validation locale

Aucune publication GitHub. Cette version est réservée au test.

## Installation

1. Arrêter Jellyfin ; sauvegarder la configuration et le dossier StudioCollectionsMedia.
2. Déplacer le dossier de l'ancienne version hors de `plugins`. Ne pas supprimer le XML de configuration ni les médias existants.
3. Décompresser le ZIP compilé dans `C:\ProgramData\Jellyfin\Server\plugins\StudioCollections_1.1.1.0` (adapter le chemin au serveur).
4. Redémarrer Jellyfin, vérifier 1.1.1.0 Active, puis effectuer Ctrl+F5.
5. Ouvrir la tâche Rotation quotidienne des studios. Si le déclencheur Au démarrage de la 1.0.5 subsiste, le supprimer et conserver le déclencheur quotidien (00 h 01 heure locale).

## Activation dans Home Screen Sections

1. Vérifier HSS 3.0.4.0, File Transformation, Plugin Pages, JavaScript Injector actifs.
2. Studio Collections > Diagnostic : section HSS enregistrée ; version détectée 3.0.4.0.
3. HSS > paramètres administrateur des sections : repérer Studio Collections, activer si nécessaire, déplacer et enregistrer. Sans cet enregistrement de configuration, HSS peut ne pas inclure la nouvelle section sur l'accueil.
4. Côté utilisateur, Modular Home : activer Studio Collections si HSS autorise les choix individuels, puis enregistrer. Rafraîchir l'accueil.
5. Vérifier que la section apparaît à son emplacement HSS, pas forcément en première position. Tester le déplacement, la désactivation, l'activation d'un autre utilisateur et le chargement différé/pagination HSS.
6. L'aperçu standard HSS peut afficher zéro média : les studios sont des groupes personnalisés, rendus uniquement dans l'accueil par Studio Collections.
7. Si la section manque, consulter les journaux Jellyfin (message Studio Collections: section registered with Home Screen Sections), puis vérifier la configuration d'ordre HSS et les réglages Modular Home.

## Tests fonctionnels

- Configuration des groupes : aucun sélecteur de couleur ; les anciens choix n'affectent plus les cartes.
- Paramètres généraux : régler 1000 ms, enregistrer, tester sur l'accueil (survol continu puis sortie avant 1 s).
- Tester 0 ms et 2000 ms, ainsi que l'option vidéos désactivées. Le délai est également utilisé dans l'aperçu admin. La mise en mémoire tampon peut ajouter un délai à la lecture réelle.
- Recharger les paramètres : vérifier que le délai est conservé. Vérifier l'export JSON et la sauvegarde ZIP.
- Ordre aléatoire activé : ouvrir l'accueil dans un second onglet ; lancer manuellement la tâche deux fois en attendant environ 30 secondes après chaque exécution. Vérifier les couleurs et l'ordre (si plusieurs groupes sont accessibles).
- Ordre aléatoire désactivé : vérifier que l'ordre reste administratif mais que la palette change à chaque exécution.
- Vérifier le diagnostic « Dernière rotation » et le fichier daily-studios.json. Le champ Revision doit changer à chaque lancement.
- Redémarrer le serveur hors déclenchement de la tâche : vérifier que le dernier tirage est conservé.
- Vérifier les flèches, les médias prédéfinis et locaux, la navigation et la non-apparition sur hidden-content/les autres pages.
- Vérifier les compteurs et le masquage des groupes vides, notamment avec un utilisateur aux droits restreints.

Le code a compilé sous .NET 10 (Jellyfin 12.4.0). Tests isolés : contrat de réflexion HSS simulé et montage/démontage DOM simulé. La validation sur un serveur Jellyfin avec le véritable HSS 3.0.4.0 reste nécessaire avant publication.

## Régressions spécifiques à la 1.1.1

- Ouvrir un groupe après le chargement : vérifier la recherche, l'ajout, le retrait et les modèles prédéfinis ; replier puis rouvrir le groupe.
- Enregistrer simultanément une modification de groupe et un paramètre général, puis recharger.
- Importer un logo et une vidéo valides ; essayer un fichier texte renommé en PNG (doit être refusé).
- Vérifier les presets dans le dossier historique, les médias importés précédemment et la sauvegarde ZIP. Ne pas modifier les médias locaux pendant la sauvegarde.
- Vérifier l'absence des anciens contrôles de cache disque. Le dossier historique éventuel n'est pas effacé automatiquement.
- Ouvrir l'accueil et lancer la rotation : attendre jusqu'à 30 s, ou revenir sur l'onglet pour forcer le contrôle de révision.
