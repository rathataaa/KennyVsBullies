                                                       
                                                       
 ### WELCOME TO KennyVSBullies

Kenny has been very irritated for the past couple of months, because the bullies have taken over the famous playground! So now he has brought his water gun,  and he wants revenge by soaking them.

But watch out!!  It seems like they have different speeds, so sometimes it's smart to climb some of the playground equipment (only some are climbable). The goal is to soak as many bullies as possible, but be careful because they have grown-up muscles! So it hurts when they hit you, and Kenny knows all about that.
                     

## Main parts

- Player (Kenny): Moved with WASD, sprint with Shift, jump with Space and look around with the mouse.

- Camera: Third person camera behind Kenny as standard. Holding the right mouse button, it switches to first person for aiming and shooting.

- Water gun: Shoot with the left mouse button. Each shot does 10 dmg to a bully.

- Enemies - Bullies spawn at different spawn points (empty gameobjects) around the playgound. They patrol (sometimes) but it can be very buggy - future work!. Nonetheless they chase Kenny when he comes close! A bully is "soaked" and destroyed after 5 hits.

- Health - Kenny starts with 100 health and loses 10 each time a bully touch him (would like hit animation for future work). At 0 health the game returns to the menu (introduction scene).

- Playground - The play area with equipment Kenny can use to escape. Some equipment has a Mesh Collider, so Kenny can climb on top of it, while others use a simple Box Collider. Here it is up to the player to find out which ones can be climbed haha.

## Features

- Bullies get random speeds, so some are much faster than others.

- More bullies spawn faster over time, making the game harder (max 10 at once).

- The game counts how many bullies have been soaked with a score.

- Grass is drawn with GPU instancing.

## Running the game

1. Download Unity 6000.0.57f1
2. Clone or download the project
3. Open the scene "introduction" and click on the screen.
4. The game requires a computer with a mouse and keyboard 

## Project parts

### Scripts

- Bully - Used for patrolling between points and chasing Kenny with NavMesh.
- CameraSwitch - Used for swithcing between third and first person, and showing the right water gun (influenced by H1Z1).
- EnemySpawner - Used for spawning bullies with random speeds and making the spawn time shorter over time.
- InstancingGrass - Used for drawing grass with GPU instancing.
- KennyHealth - Keeps track of Kenny's health, the soaked counter and ends the game.
- SceneChanger - Used for buttons that change scene
- Target - Gives the bullies health and counts them as "soaked" when they are hit enough.
- Watergun - Used for shooting with a raycast and playing the particle system (water/splash effect)
- WeaponFollow - keeps the water gun in Kenny's right hand while he moves in third person

### Model and prefabs

https://assetstore.unity.com/packages/3d/characters/first-person-third-person-character-controllers-196526
https://assetstore.unity.com/packages/3d/characters/cartoon-boys-low-poly-234044
https://assetstore.unity.com/packages/3d/characters/kids-character-free-242192
https://assetstore.unity.com/packages/3d/environments/playground-low-poly-191533
https://sketchfab.com/3d-models/water-gun-5983291058fe418a9623f008b96dec27

![TimeTable](image.png)


## References
https://www.youtube.com/watch?v=pQajI2xHe5U
https://www.youtube.com/watch?v=THnivyG0Mvo&t=505s
https://youtu.be/rf7gHVixmmc?si=d13UeKppJiCF-Ciz
https://youtu.be/EmmrECfgHHM?si=XjWHad5HHsabX5m5
https://youtu.be/AAOcAF7DDBY?si=AymUd55CEiy-yZon
https://youtu.be/UjkSFoLxesw?si=msn6JbREaGy5yvaC
https://www.youtube.com/watch?v=nR5P7AH4aHE&t=312s
