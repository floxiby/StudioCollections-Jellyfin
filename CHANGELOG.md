# Changelog / Historique des versions

## 1.1.1 (2026-12-19)

- FR : sources restructurées, un appel accueil, sauvegarde commune des réglages et groupes, éditeurs différés, catalogue commun des presets, suppression des restes de l'ancien cache disque, contrôle des signatures des médias, vérification de rotation toutes les 30 s ou au retour de focus, tests automatisés.
- EN: reorganized sources, single home request, combined configuration save, lazy editors, shared preset catalog, old disk cache remnants removed, upload signature validation, 30-second rotation checks and checks on focus, automated tests.

## 1.1.0 TEST (non publiée)

- FR : Home Screen Sections 3.0.4.0 obligatoire, inscription par l'API officielle, rendu des cartes dans l'emplacement attribué par HSS, suppression de l'insertion forcée et diagnostic HSS. Nettoyage des observateurs de carrousel et limitation de la réécriture de navigation aux liens du plugin.
- EN: Required Home Screen Sections 3.0.4.0 integration via registration API, custom cards rendered in the HSS placement, no standalone row, HSS diagnostics. Dispose carousel observers and restrict navigation rewriting to plugin routes.

## 1.0.6 TEST (non publiée)

- FR : Suppression des couleurs manuelles, délai de survol configurable (0 à 5000 ms), nouveau tirage à chaque exécution de la tâche, révision indépendante du jour et actualisation de l'accueil actif en environ 10 secondes.
- EN: Remove manual colors, configurable hover delay (0–5000 ms), new draw on every task execution, revision independent of date, active home refresh in about 10 seconds.

## 1.0.5 TEST (non publiée)

- FR : Dégradés HSL à trois niveaux et ombres colorées inspirés de JMSFusion, teintes calculées sur le serveur et éloignées pour les cartes voisines. Tirage de l’ordre une fois par jour via tâche planifiée native Jellyfin, persistant après redémarrage. Couleurs personnalisées conservées.
- EN: JMSFusion-inspired three-stop HSL gradients and colored shadows; server-side per-position palette and once-daily persisted shuffle via a native Jellyfin scheduled task. Custom colors preserved.


## 1.0.4 TEST
- FR : Navigation horizontale par flèches en surimpression et scrollbar masquée. Défilement tactile conservé.
- EN: Overlay edge chevrons for horizontal navigation, hidden scrollbar, touch scrolling retained.

## 1.0.0 (2026-12-15)

- Public GitHub source distribution and documentation. / Publication du code source et de la documentation sur GitHub.
- Maintainer set to **floxiby** in the project and plugin metadata. / Développeur indiqué : **floxiby**.
- Jellyfin catalog manifest and packaging procedure prepared. / Préparation du manifeste et de la procédure de publication.
- Third-party preset images/videos no longer downloaded automatically for every build. / Téléchargement automatique des médias tiers désactivé par défaut.
- Functional behavior preserved from 0.9.0; release build and Jellyfin runtime still to validate. / Fonctionnalités 0.9.0 conservées, compilation et exécution 1.0.0 à valider.

## 0.9.0
- FR : Métadonnées enrichies, mainteneur Le Dragon, documentation bilingue et miniature 16:9 centrée. Aucun changement fonctionnel.
- EN: Expanded metadata, maintainer Le Dragon, bilingual documentation and centered 16:9 thumbnail. No functional changes.

## 0.8.0
- FR : Correction du chemin de miniature, masquage optionnel des groupes vides selon les permissions.
- EN: Thumbnail path fix and optional permission-aware empty-group filtering.

## 0.7.0
- FR : Compteurs, ordre aléatoire, chargement différé et revue statique de sécurité.
- EN: Counts, random ordering, lazy loading and static security review.

## 0.6.2
- FR : Administration à quatre onglets, listes défilantes, StudioIds copiables, diagnostic lisible ; suppression de la section Du même studio et du cache disque associé.
- EN: Four-tab administration, scrollable lists, copyable studio IDs, readable diagnostics; removed related-studio section and associated disk cache.

## 0.6.0
- FR : Sauvegarde ZIP, diagnostic, cache des correspondances et délai de survol vidéo.
- EN: ZIP backup, diagnostics, group matching cache and hover delay.

## 0.5.2
- FR : Icônes de réorganisation et de repli, titre personnalisé de la liste native.
- EN: Reorder and collapse icons, custom native list title.

## 0.5.1
- FR : Groupes repliables, navigation native multi-studios et avertissements de doublons.
- EN: Collapsible groups, native multi-studio navigation and duplicate warnings.

## 0.5.0
- FR : Glisser-déposer, import/export JSON, paramètres d'accueil et de vidéo.
- EN: Drag and drop, JSON import/export, home and video settings.

## 0.4.x
- FR : Médias prédéfinis, locaux et externes, couleurs, prévisualisation et correctifs d'import.
- EN: Preset, local and external media, colors, previews and upload fixes.

## 0.3.0
- FR : Administration native et intégration automatique JavaScript Injector.
- EN: Native administration and automatic JavaScript Injector integration.

## 0.1–0.2
- FR : Premières versions autonomes des groupes de studios.
- EN: Initial standalone studio group versions.
