# Chez Moi - Groupe 7

Walid et Mayssae

Theme : 2019 "What home means to you"
Mecaniques : Capturer et Eviter
Diversifiers : 20 (Art of the Tank), 6 (Cartridge Ready), 24 (Is This The End?)

## Le jeu

C'est un jeu en VR. On est dans une maison le jour du demenagement. Les souvenirs (les cubes de couleur) s'enfuient quand on s'approche. Il faut les attraper et les mettre dans le camion devant la maison. Le camion a seulement 3 places, donc il faut choisir. Il y a 2 ombres qui nous poursuivent, si elles nous touchent on perd une vie.

On gagne quand le camion est plein. On perd si on n'a plus de vies ou si le temps est fini.

## Comment lancer

Ouvrir le projet avec Unity 6000.4.5f1, ouvrir la scene Menu et faire Play. Sans casque on joue avec le simulateur XR (clavier et souris). Avec le casque Quest on utilise Link comme dans le TP.

Il y a aussi un exe dans le dossier Build.

## Nos choix techniques

On est partis du template VR du TP Navigation (XR Interaction Toolkit + simulateur).

Pour la navigation on utilise un NavMeshSurface sur la maison. La NavMesh est calculee au debut du jeu dans le GameManager. Les souvenirs et les ombres ont un NavMeshAgent. Les cartons ont un NavMeshObstacle pour bloquer le chemin.

Les souvenirs ont un XR Grab Interactable pour pouvoir les attraper avec la manette, et un Rigidbody pour qu'ils tombent quand on les lache. Le camion a un collider en trigger qui detecte quand un souvenir tombe dedans.

Les ombres vont d'un point A a un point B. Si le joueur est a moins de 5 metres elles le suivent.

Pour la lumiere, les lampes de la maison sont en Baked (lumiere statique) et le soleil baisse pendant la partie (lumiere dynamique).

Pour le son on a une musique et des sons quand on attrape, quand on depose, quand on est touche, quand on gagne et quand on perd.

Le HUD est un canvas en World Space attache a la camera parce qu'en VR le Screen Space ne marche pas.

On a mis Direct3D 11 dans les Player Settings parce que Direct3D 12 plantait sur notre PC.

## Diversifiers

24 - Plusieurs fins : la fin depend des souvenirs dans le camion (famille, enfance, confort, un de chaque, ou le miroir pour la fin secrete).

20 - Art of the Tank : quand on perd, on gagne 30 secondes en plus pour la prochaine partie. Apres 2 defaites un miroir apparait derriere la maison, il donne la fin secrete. On utilise PlayerPrefs pour sauvegarder.

6 - Cartridge Ready : on n'a pas importe de modeles ni de textures, tout est fait avec des cubes. Mais le exe VR fait plus de 10 Mo a cause de Unity.

## Scripts

GameManager : le temps, les vies, gagner et perdre
Souvenir : fuit le joueur, on peut l'attraper
Ombre : patrouille et poursuit le joueur
Camion : detecte les souvenirs
Fins : choisit la fin
Sauvegarde : compte les defaites
HUD : les textes
MenuPrincipal : les boutons du menu
AudioManager : les sons
HeadsetSimulatorSwitch : enleve le simulateur si un casque est branche
