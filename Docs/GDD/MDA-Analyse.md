# MDA Framework / SneakyGoblins

## intro
We passen in dit document het MDA Framework toe op ons eigen gameproject: een 3D horror bossfight game, ontdek de gangen en hoop niet gehoord te worden. Versla de baas door zo goed mogelijk gebruik te maken van je omgeving en sluip/ ren mechanics. Dit Framework gaat ons helpen om meer inzicht te krijgen in hoe de game mechanisch is opgebouwd, hoe deze Mechanics samenspelen, hoe dit samenspelen in actie komt en hoe de spelers het spel ervaren.
Hier laten we zien wat voor connectie het MDA Framework in ons project heeft. Je zou dit ook kunnen verbinden aan de TMC-cyclus.

## Mechanics:
De regels, systemen en acties die de speler kan uitvoeren zijn de mechanics in één spel.
Er zijn meerdere mechanics in dit Sneaky Goblins horror spel.

**bewegen:**
- De speler kan bewegen met WASD door de gangen/ map,
- De speler kan sprinten,
- De speler kan gebruik maken van crouch en heeft gelimiteerde stamina.

**Interacties:**
- De speler kan Items oppakken en gebruiken.
- De speler kan blikjes of andere objecten gooien om de boss af te leiden.
- Met bepaalde items (zoals een schaar) kan je traps ongedaan maken.

**Boss mechanics:**
- De boss gebruikt AI pathfinding door de map te navigeren.
- De boss heeft 3 fases (levens):
- *Fase 1:* Patrol fase, zoeken.
- *Fase 2:* Rent achter speler aan, groter hoorbereik.
- *Fase 3:* Plaatst traps om de speler in te sluiten + vervolgt nog agressiever.
- De boss kan op random momenten achterom kijken waardoor verrassingen van de speler beperkt of gecounterd worden.
