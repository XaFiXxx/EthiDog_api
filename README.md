# EthiDog API

## Présentation du projet

EthiDog est une plateforme d'information et de prévention visant à promouvoir l'adoption responsable et le bien-être animal.

L'objectif est d'aider les futurs propriétaires à mieux comprendre les caractéristiques, les besoins et les particularités des différentes races de chiens avant de prendre une décision d'adoption.

À terme, un questionnaire d'orientation permettra de proposer des recommandations adaptées au mode de vie de chaque utilisateur.

Ce dépôt contient l'API REST du projet EthiDog.

## Technologies utilisées

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- PostgreSQL
- ASP.NET Core Identity
- Git et GitHub

## Architecture du backend

Le projet repose sur une architecture en couches avec une séparation des responsabilités :

- **Controllers** : gestion des requêtes HTTP et des réponses de l'API.
- **Services** : logique applicative et opérations en base de données.
- **Models** : entités métier, relations et règles métier.
- **DTOs** : validation des données entrantes et structuration des réponses.
- **Data** : configuration d'Entity Framework Core et accès aux données.
- **Migrations** : gestion de l'évolution du schéma de la base de données.
- **Helpers** : fonctions utilitaires réutilisables.

## Fonctionnalités actuelles

- Authentification et autorisation des administrateurs.
- Authentification par cookies et protection CSRF.
- Gestion des groupes et sections de la Fédération Cynologique Internationale (FCI).
- Gestion des races de chiens (en cours de développement).
- Validation des données et des règles métier.
- Gestion des relations et contraintes en base de données.

## Feuille de route

- [x] Modélisation des entités métier
- [x] Configuration de la base de données
- [x] Authentification des administrateurs
- [x] CRUD des groupes et sections FCI
- [ ] CRUD des races de chiens
- [ ] Gestion des caractéristiques et des images
- [ ] Gestion du questionnaire
- [ ] Consolidation des validations et des règles métier
- [ ] Tests unitaires et d'intégration avec xUnit
- [ ] Questionnaire d'orientation
- [ ] Algorithme de recommandation personnalisé
- [ ] Conteneurisation avec Docker
- [ ] Intégration et déploiement continus avec GitHub Actions
- [ ] Déploiement sur un VPS

## Sécurité

Les informations sensibles, notamment les identifiants de connexion à la base de données et les identifiants administrateur, sont gérées en dehors du code source.

Les opérations administratives sont protégées par des mécanismes d'authentification, d'autorisation et de protection CSRF.

## Écosystème du projet

EthiDog s'articule autour de trois applications :

| Application | Technologies |
|---|---|
| API backend | ASP.NET Core, EF Core, PostgreSQL |
| Interface d'administration | React, TypeScript, Vite, Tailwind CSS |
| Site public | Next.js, TypeScript, Tailwind CSS |

## État du projet

**Projet personnel en cours de développement.**

EthiDog est développé de manière indépendante avec une attention particulière portée à la maintenabilité du code, à la modélisation des données, à la sécurité et à la séparation des responsabilités.

Ce projet me permet également d'approfondir mes compétences en développement backend .NET, en conception logicielle, en tests automatisés et en déploiement d'applications.