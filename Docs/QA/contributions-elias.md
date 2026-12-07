# Contributions - Elias Pérez

**Role:** QA Tester & Accessibility Specialist

---

## Stage 3

### What I did
- Prepared the game's accessibility report, applying WCAG 2.2 and UDL (Universal Design for Learning) criteria to the art and audio.
- Prepared the accessibility evaluation and measurements report with results and screenshots.
- Provided design recommendations to the team.
- Helped team members organize their work and decide where to begin.
- Structured the GitHub repository and created folders for each team member.
- Drafted the README with the game description, controls and run instructions.

### Files uploaded
- `Docs/QA/Documentos-QA/ReportedeaccesibilidadWCAG2.2yDUA–Escena1,Nivel1.pdf`: accessibility report
- `Docs/QA/Documentos-QA/Reporte_Evaluacion_Mediciones_Accesibilidad_UNAD.pdf`: evaluation and measurements report
- `README.md`: game description, controls and basic instructions

---

## Stage 4

### What I did
- Tested the game in two rounds (intermediate and final builds), covering movement, item collection, enemies, menus, upgrades and accessibility (no audio, grayscale mode, keyboard-only navigation and approximate color contrast).
- Wrote the formal QA test report with 29 bug reports (steps, expected vs. actual result, severity, status and screenshots).
- Verified fixes between builds (character animation and stage boundaries) and documented pending issues (low contrast on waste items and enemies, missing numeric value on the progress bar, keyboard navigation in the upgrades screen).
- Designed the informed consent and usability form (Google Forms) and ran supervised test sessions with three target-age players (ages 11, 14 and 17) to evaluate controls and waste-sorting clarity. Results and improvements are in `Docs/QA/Player-Testing-Report.md`.
- Reviewed the repository and updated the README.

### AI use
I used Claude to help structure the test plan and polish the report writing. I ran all tests, took all screenshots and wrote all observations myself. Details are in the AI Usage Declaration.

### Challenge and how I solved it
Assets were still changing while I was testing. I split QA into two structured rounds and added a comparison column to track which issues were fixed and which stayed open.

### What I learned
- Game QA is not only finding bugs; it also means making sure everyone can play.
- Clear, reproducible bug reports with visual evidence speed up fixes.
- Comparing two testing rounds gives objective proof of what was resolved.

### Files
- `Docs/QA/Stage4-QA-Report/QA_Final_Report_Eco-Guardian_Stage4.docx`
- `Docs/QA/Player-Testing-Report.md`

### Reflection
Making a video game is harder than it looks: you need a well-prepared team and you must keep the end user in mind before calling the game finished. Testing with a specific target group shows whether we are on the right track. Even if we pass accessibility tests and meet technical criteria, a game is only truly functional if the end user approves it and feels comfortable playing it.
