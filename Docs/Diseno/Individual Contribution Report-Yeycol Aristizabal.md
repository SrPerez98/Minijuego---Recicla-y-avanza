## Contributions – Yeycol David Aristizabal Torres
**Role:** Game Designer

---

### Version 1.0

#### What I did
- Defined and documented the game's core mechanics (Guardian movement, waste collection, progress bar, enemy spawning, and final boss).
- Wrote the individual technical document describing the mechanics and how they stay consistent with the art and audio.
- Supervised the integration of sprites and HUD in relation to gameplay and accessibility.
- Wrote the AI usage declaration, specifying the prompts used and the manual modifications made.

#### Files I uploaded
- `Docs/Diseno/[technical-document-name]`: individual technical document for the Game Designer role.
- `Docs/Diseno/[ai-usage-declaration]`: declaration of generative AI use.
- `Assets/Art/Yeycol` folder: designed sprites and graphic elements.
- `README.md`: updated with my role and contributions in the team members section.

---

### Version 2.0 – Stage 4: Game Logic Programming (Initial Prototype)

#### What I did
- Designed the game's visual identity for the main title screen, with the Play, Settings, and Exit buttons integrated into the cover.
- Designed the main menu interface: stylized rusted-metal buttons with toxic slime, each with normal, hover, and pressed states.
- Designed the pause menu (Resume, Settings, Exit) following the same visual style.
- Designed the full HUD: health bar, cleaning progress bar, boss health bar, score counter, level counter, timer, and inventory slots, plus Win and Game Over panels, character portraits, and icons.
- Designed the upgrade selection screen shown after completing a recycling stage (Magnet, More good waste, Greater collection range).
- Created the dialogue system prototype with the scientist professor villain, whose lines carry a double meaning and word self-corrections to hide his intentions. Six dialogue situations: welcome, objective explanation, positive feedback, failure feedback, questions, and farewell.
- Updated the AI usage declaration (Claude, Gemini, and Copilot), documenting the original prompts, their English versions, the results, and the manual modifications for each asset.

#### In progress
- Final difficulty balance adjustments and playtesting together with the QA team.
- Consistency review between art, audio, and mechanics before the final delivery.

#### Files I uploaded
- `Docs/Diseno/DECLARATION_OF_AI_USAGE`: updated AI usage declaration, with evidence per asset.
- `Assets/[ui-folder]`: buttons, menus, HUD pieces, dialogue images, and upgrade screen.
- `README.md`: contributions section updated with Version 2.0.
- 
### Learnings
I learned the importance of designing clear and accessible mechanics, making sure the player understands the objectives and rules without relying only on color or audio.

I strengthened my ability to coordinate with the art and programming teams to keep both aesthetic and functional consistency in the minigame.

---

## Version 3.0 – Stage 4: UI Asset Production and Modular Interface Design

### What I did

- Established the visual direction for the game's UI production, ensuring consistency with the existing pixel art identity of *Eco-Guardian: The Secret of Muranium*.
- Reviewed the previous AI-generated UI assets and identified improvements required to meet the professor's feedback, particularly regarding asset separation, visual consistency, reusability, and technical documentation.
- Designed and documented the requirements for a modular waste classification interface, including three categories: Organic Waste (green), Recyclable Waste (blue), and Non-Recyclable Waste (red). These colors are part of the game's internal visual classification system.
- Specified the design and technical requirements for three instructional panels with identical structures and dimensions (266 × 190 pixels), reserving dedicated areas for instructions to be implemented manually using Unity TextMeshPro.
- Defined the required independent graphical components, including category icons, waste item icons, correct and incorrect indicators, navigation buttons, and their interaction states (normal, hover, and pressed).
- Planned the production of reusable PNG assets and separate sprite atlases for each waste classification category, prioritizing modularity and compatibility with Unity 2D.
- Developed detailed AI image-generation prompts directly in English, specifying the artistic direction, asset dimensions, transparency requirements, component separation, sprite atlas organization, and Unity import specifications.
- Revised the AI usage documentation approach to provide clearer evidence of the original prompts, generated outputs, human editing, and final implementation, addressing the feedback received in the previous evaluation.

### In progress

- Generating and refining the three waste classification UI systems while preserving the established pixel art style.
- Producing individual transparent PNG assets and organizing them into reusable sprite atlases.
- Reviewing the dimensions, transparency, visual consistency, and technical quality of the generated assets.
- Preparing the modular UI components for integration into Unity using the Sprite Editor and appropriate import settings.
- Updating the AI usage declaration with production evidence, original English prompts, generated results, and documented manual modifications.
- Integrating and testing the classification interfaces within the gameplay to verify readability, usability, and functional consistency.

### Files I uploaded

- `Docs/Diseno/DECLARATION_OF_AI_USAGE`: AI usage declaration update, including the production process, original prompts, generated assets, and evidence of human intervention.
- `Assets/Art/Yeycol/UI/Classification/`: waste classification interface assets, including individual category icons, panel backgrounds, navigation buttons, and classification indicators.
- `Assets/Art/Yeycol/UI/SpriteAtlases/`: modular sprite atlases organized by waste classification category.
- `README.md`: contributions section updated with Version 3.0.

*Note: Files and directories listed above should only be reported as uploaded once the corresponding resources have actually been created and committed to the repository.*

### Learnings

I strengthened my understanding of modular UI production for 2D video games, particularly the importance of generating independent graphical components rather than complete flattened interface screens.

I learned to use generative AI more systematically by defining precise technical requirements, writing prompts directly in English, and establishing a clear workflow for asset generation, review, editing, and documentation.

I also reinforced the importance of accessibility and visual communication in educational games, ensuring that waste categories are not distinguished exclusively by color and that interface instructions remain editable through Unity TextMeshPro.

Finally, I gained a better understanding of how reusable sprites, sprite atlases, transparent PNG assets, and Unity import configurations contribute to a more efficient and maintainable game development pipeline.
