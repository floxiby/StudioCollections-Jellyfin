# Revue technique 1.1.1 TEST

- Administration : endpoints protégés par RequiresElevation, contrôles de taille et extension des uploads, GUID typés. Validation des groupes nuls renforcée.
- Médias : lecture publique conservée pour compatibilité avec les balises img/video. Ne pas importer de médias confidentiels. Filtrage des extensions à la lecture, nosniff, remplacement du fichier avant suppression des anciennes extensions. Les signatures de fichiers sont contrôlées à l’envoi (pas de décodage complet ni antivirus). Les quotas globaux restent à faire.
- Compteurs : API native avec utilisateur courant, cache mémoire 60 secondes isolé par utilisateur et serveur, pas de cache disque de résultats. Deux groupes simultanés (quatre requêtes maximum).
- Shim : réécriture limitée aux GET et à l’origine du serveur ; compatibilité à tester.
- URLs externes : HTTPS sans identifiants côté configuration ; le navigateur contacte directement le fournisseur, qui peut voir son IP.
- Sauvegarde : administrateur uniquement, ZIP temporaire supprimé à fermeture. Taille globale non plafonnée. Le ZIP n’immobilise plus la configuration : ne pas modifier les médias pendant une sauvegarde.
- Tests isolés du DOM et des contrats C# ; aucune analyse de dépendances ni test d’intrusion effectué. Droits de redistribution des médias prédéfinis à vérifier.

## Publication 1.0.0 / 1.0.0 release

No third-party preset images/videos are distributed in the public source or default CI build. The source is not a security certification. Validate access control, media upload handling, and privacy before public deployment.
