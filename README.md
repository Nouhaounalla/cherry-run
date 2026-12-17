# Cherry Run

Jeu de plateforme 2D en pixel art réalisé sous Unity 2022.3.8f1 (projet individuel, cours de jeux vidéo, ISITCom, S1 2026-2027).

Le joueur court et saute dans un niveau construit avec une Tilemap et doit ramasser les 7 cerises du niveau. Un compteur s'affiche à l'écran ; le niveau redémarre après la victoire ou après une chute.

## Scripts C#
- `Assets/PlayerMovement.cs` : déplacement horizontal, saut, animation de course, orientation du sprite.
- `Assets/ItemCollector.cs` : collecte des cerises, compteur à l'écran, effets sonores, victoire, chute et rechargement de la scène.
- `Assets/BackgroundMusic.cs` : musique de fond persistante (singleton, `DontDestroyOnLoad`).

## Ouvrir le projet
Les packs de l'Unity Asset Store ne sont pas inclus dans ce dépôt, car leur licence ne permet pas de les redistribuer. Importez-les depuis l'Asset Store avant d'ouvrir `Assets/Scenes/SampleScene.unity` :
- Pixel Adventure 1 (Pixel Frog)
- 8 Bits Elements (Game Sound Solutions)
- Epic Adventure Orchestral Background Music

Police : Press Start 2P (SIL Open Font License).
