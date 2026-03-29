# Règles du jeu — Infiltration nocturne

## Contexte

Un ou deux voleurs s'infiltrent dans une usine gardée de nuit. Collectez des minerais et des lingots d'or produits par la machine, évitez le garde, puis quittez les lieux avec votre butin via le camion.

Depuis le **menu principal**, choisissez :
- **Solo** — un joueur au clavier + souris
- **Multijoueur** — deux joueurs en écran partagé (gauche / droite)

---

## Contrôles

### Joueur 1 — Clavier + Souris

| Touche | Action |
|---|---|
| `W` `A` `S` `D` | Se déplacer |
| `Ctrl` (maintenu) | Se déplacer furtivement (vitesse réduite de moitié) |
| `Espace` | Sauter |
| `Souris` | Orienter la caméra |
| `E` | Ramasser l'objet visé (portée : 8 unités) |
| `J` | Déposer l'objet sélectionné |
| `1` / `2` / `3` | Sélectionner un emplacement d'inventaire |
| Molette | Changer d'emplacement d'inventaire |

### Joueur 2 — Manette (Switch)

| Bouton | Action |
|---|---|
| Stick gauche | Se déplacer |
| Gâchette gauche `L` | Se déplacer furtivement |
| `B` (South) | Sauter |
| Stick droit | Orienter la caméra |
| `A` (East) | Ramasser l'objet visé |
| `Y` (West) | Déposer l'objet sélectionné |
| D-Pad ← / ↑ / → | Sélectionner l'emplacement 1 / 2 / 3 |

---

## Inventaire

- Tu disposes de **3 emplacements**. Les objets identiques s'empilent automatiquement.
- Pour déposer un objet, sélectionne l'emplacement souhaité puis appuie sur `J`.

| Objet | Valeur |
|---|---|
| Minerai (Ore) | 100 $ |
| Lingot d'or (Gold Bar) | 1 250 $ |

---

## Chaîne de production

1. Des **minerais apparaissent automatiquement** à intervalles aléatoires (entre 3 et 20 secondes).
2. Récupère-les et mets les sur la partie arrière de la machine
3. La **machine à or** transforme un minerai en lingot toutes les **5 secondes**.
4. Le lingot apparaît en sortie de machine — ramasse-le avec `E`.

Tu peux aussi ramasser les minerais directement sur le tapis avant qu'ils n'atteignent la machine.

---

## Le garde de nuit

Le garde patrouille en permanence et réagit à ta présence selon 4 états :

| État | Comportement |
|---|---|
| **Patrouille** | Se déplace aléatoirement dans la zone |
| **Alerte** | Fonce vers ta dernière position connue |
| **Investigation** | Se rend à l'endroit où il t'a perdu de vue |
| **Recherche** | S'arrête, tourne sur lui-même pendant 10 secondes, puis reprend sa patrouille |

- **Champ de vision :** 90°, portée de 20 unités.
- **Les obstacles te cachent** — utilise les props pour briser la ligne de vue du garde.
- Si le garde te rattrape (distance ≤ 1,5 unité), tu es **capturé et envoyé en prison**. En multijoueur, l'autre joueur peut continuer.

---

## Conditions de fin de partie

### Victoire
1. Ramasse des objets de valeur (minerais et/ou lingots).
2. Dépose-les dans la zone du camion en appuyant sur `J`.
3. Vise le camion et appuie sur `E` pour **prendre la fuite**.

Le jeu affiche alors : **VICTOIRE — Butin récolté : $X**

### Défaite
Si **tous les joueurs sont capturés** par le garde, la partie se termine immédiatement.

Le jeu affiche : **GAME OVER — Tous les joueurs ont été capturés !**

> En solo, une seule capture suffit. En multijoueur, les deux joueurs doivent être capturés.

---

## Après la partie

- **Recommencer** — recharge la partie depuis le début.
- **Menu principal** — retourne au menu pour lancer une nouvelle session.
