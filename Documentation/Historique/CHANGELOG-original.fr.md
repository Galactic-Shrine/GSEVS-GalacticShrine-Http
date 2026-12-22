# Changelog

Toutes les modifications notables du dépôt `GSEVS-GalacticShrine-Http` doivent être documentées dans ce fichier.

Format inspiré de [Keep a Changelog](https://keepachangelog.com/fr/1.1.0/).
Ce projet utilise une logique de versionnement alignée sur les versions d'assembly du projet `.csproj`.

---

## [1.0.0.5] - 2026-07-12

### Modifié

- Simplification et normalisation des clés de traduction selon une convention courte et explicite en `PascalCase`.
- Suppression des préfixes et formulations redondants tels que `MessageException`, les articles grammaticaux et le suffixe `AvecVars`.
- Mise à jour des ressources de toutes les cultures, des classes `Resources.Designer.cs` et de toutes les références C#.


## [1.0.0.4] - 2026-07-12

### Corrigé

- Révision des traductions de toutes les cultures prises en charge.
- Normalisation de la ponctuation et conservation des paramètres de format.
- Correction des contresens, artefacts de traduction et termes techniques protégés.
- Déclaration explicite du français comme langue neutre de l’assembly.

## [1.0.0.3] - 2026-07-12

### Modifié

- Utilisation de la ressource localisée `ErreurConnexionServeur` lors des erreurs de vérification HTTP.

## [1.0.0.1] - 2026-07-04

### Résumé

Cette version extrait les services HTTP du cœur `GalacticShrine` dans une DLL dédiée, notamment la vérification de disponibilité serveur.

### Dépôt

- Projet `GalacticShrine.Http` : dépôt `GSEVS-GalacticShrine-Http`.
- Modèle cible : une DLL = un dépôt GitHub dédié.

### Dépendances projet

- `GalacticShrine`

### Ajouté

- Ajout de `VerificateurDeServeur` dans la DLL HTTP.
- Ajout de `ResultatVerificationServeurEventArgs` comme événement dédié.
- Séparation des services HTTP hors du cœur `GalacticShrine`.

### Notes

- Première entrée de changelog créée à partir de l’état réel de l’archive récente.
- Les changements antérieurs éventuels ne sont pas détaillés dans ce dépôt.
