# Contributions stage 3 - Angel Carrasquilla
*Role:* Programmer

## What I did
- Developed and integrated the core minigame mechanics in Unity, including player movement, dashing, jumping, melee attacks, a health system, and item collection.

- Implemented behavior for melee and ranged enemies, including chasing, shooting, taking/dealing damage, health management, animations, and death logic.

- Set up the system for "good" and "bad" waste items, including their randomized spawning, collection mechanics, and their impact on the progress bar.

- Implemented an upgrade system that activates when the collection bar is filled, providing benefits such as item magnetism, an increased chance of spawning "good" waste, and an expanded collection radius.

- Integrated the game interface, including the main menu, "Game Over" screen, upgrade panel, collection progress bar, health (hearts), and a dash cooldown indicator.

- Integrated player and enemy animations using spritesheets, Animation Clips, and Animator Controllers.

- Added sound effects for correct/incorrect item collection, level completion, taking damage, death, dashing, jumping, shooting, projectile impacts, selecting upgrades, UI button interactions, and ambient audio.

- Configured prefabs, colliders, Rigidbody2D components, AudioSources, scenes, and Inspector references.

- Conducted testing and debugging to ensure all mechanics functioned correctly together.

## In progress
- Continuing the integration of new enemies, visual effects, and other assets provided by team members.

- Making final adjustments based on QA testing results.

- Reviewing and optimizing the gameplay experience before finalizing the build.

## Files uploaded
- Programming scripts for the player, enemies, projectiles, collection system, upgrades, UI, and game managers.

- Configured prefabs for the player, enemies, projectiles, and waste items.

- "MainMenu" and "MainArena" scenes. - Animation Clips and Animator Controllers used for the characters.

- Integrated assets for audio, user interface, and visual elements.

- Development-related files located in the `Docs/Programacion` folder, along with the project structure in Unity.

## Key Takeaways
I learned how to integrate various Unity systems, working with scripts, prefabs, animations, audio, user interfaces, collisions, and scene transitions. I also reinforced the importance of testing each mechanic incrementally, maintaining an organized project structure, and coordinating the integration of assets developed by other team members.



## Stage 4 contribution 

*What I did*
- Replaced the player sprites and integrated the new directional animations in Unity.
- Improved the movement system using Blend Trees for running, rolling, jumping and attacking.
- Updated the main menu and upgrade screens while keeping the existing button logic.
- Improved button interaction by adding visual highlight feedback on hover.
- Modified the Game Over system so the gameplay completely pauses when the player loses.
- Added a configurable lifetime to collectibles so they disappear automatically if they are not collected.
- Tested the implemented changes and corrected integration problems in Unity.

*What I learned*
- I learned how to connect new visual assets to existing gameplay systems without rebuilding the whole project.
- Blend Trees make directional animations cleaner and easier to manage.
- Small gameplay improvements, such as pausing on Game Over or removing old collectibles, help make the game feel more complete.
- Testing each change separately helps avoid breaking systems that were already working.

## Stage 5 contribution
- **Specific Tasks & Contributions:** Responsible for the overall programming of the video game in C#, integrating sprites and audio assets, and gathering and assembling everything in Unity to ensure a fully functional prototype.
- **Visual Evidence & Captures:**

**Main Scene**

<img width="992" height="588" alt="image" src="https://github.com/user-attachments/assets/f58ce5a9-0e57-4f00-b79e-6b22f4b2a6ac" />


**Player Animator**

<img width="845" height="323" alt="image" src="https://github.com/user-attachments/assets/d71439fa-3205-416a-b99d-5f96b694c69b" />


**Player Inspector**

<img width="420" height="884" alt="image" src="https://github.com/user-attachments/assets/685174c6-2f8c-48c5-bb40-fe4c148634d4" />


**Boss Inspector**

<img width="397" height="854" alt="image" src="https://github.com/user-attachments/assets/d3226748-fab2-4f95-b7db-1fcfe59a9e6f" />


**Player Controller**

https://app.notion.com/p/Team-Roles-Individual-Reflections-42e4ea97f28580e5a162c2825a79e611?source=copy_link#42f4ea97f285806692dadb4aa4681085

**Boss Controller**

<img width="1083" height="749" alt="image" src="https://github.com/user-attachments/assets/7887ff21-cc9f-46e2-be64-40f7e6cbcdcd" />

<img width="1020" height="731" alt="image" src="https://github.com/user-attachments/assets/a6f23c1f-aa94-4787-9c5c-1ec168ff95b6" />



- **Reflection:**
Working as the programmer helped me understand that developing a video game is not only about writing code, but also about making different systems work together correctly. One of the biggest challenges was integrating the bosses, animations, UI, and level transitions without affecting mechanics that were already working. I learned to solve these problems by testing each change separately before integrating it into the complete game. If I started the project again, I would organize the scripts, scenes, prefabs, and animations from the beginning and document the code during development instead of leaving it for the final stage. If where the case do you need see the entire code you can see it in the GitHub repository.
