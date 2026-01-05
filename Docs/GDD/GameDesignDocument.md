# Game Design Document

**Titel van de game: Silent Prey**

**Teamnaam:** Sneaky Studios

**Teamleden/Rollen:** Lieuwe, Lucas, Julius en Milo


## Concept

In het spel probeer je een monster te verslaan die naar je op zoek is. Het monster zal je achterna rennen wanneer hij je ziet of hoort. Als je gezien bent moet je eerst ontsnappen, zodat je ongezien naar het monster kan sluipen om aan te vallen. Het monster zal zich na elke aanval anders gedragen, zoals omkijken en vallen plaatsen.

Tijdens het rondlopen zul je wapens vinden om te gebruiken en objecten om het monster af te leiden of vallen uit te schakelen. Je kunt winnen door het monster 3 keer aan te vallen, maar als het monster jou 1 keer pakt heb je verloren.

## Core gameplay:

* First-person stealth horror
* Geluid en zicht zijn de belangrijkste detectiemechanieken
* Speler is kwetsbaar en moet confrontaties vermijden
* De boss reageert adaptief op het gedrag van de speler
* Interactie met de omgeving (afleiding, traps, licht) staat centraal

## GamePlay Systems

### Health:

* Boss 5 levens
* Player 3 levens, zodat je niet gelijk doodgaat

### BossDetection System

- Boss detecteert de speler via zicht en geluid
- Geluiden ontstaan door lopen, rennen en objecten

### Trap System

- De boss kan traps plaatsen,
- De speler kan in traps vastzitten (activeren), aflaten gaan en ontwijken.

## UI:

* Main Menu
* Monster animatie op de achtergrond
* Win/Lose screen
* Pause screen
* Donker thema

## Map Layout/ design

* Grote afgesloten ruimtes
* Hoge muren zodat je er niet overheen kan kijken
* Fog / Low light zodat je beperkte vision hebt
* Bredere gangen (verhouding map moet goed zijn)

## Camera:

* Bounced bij sprinten
* Bounced bij low stamina / exhaust

## Audio:

* Traps
* Stabbing
* Running
* Die
* Background music (wind, cracks etc)
* Boss scream als hij je ziet (Reaper van Subnautica)

## Models:

* Boss
* Knife
* Items voor afleiding:
* Rusty tin can

## Animations:

* Player
* Stabbing
* Die
* Boss
* Attack
* Walk

## Assets brainstorm:

- [Map-Inspiratie](https://assetstore.unity.com/packages/3d/environments/urban/vintage-office-bip-98884)
- [Table](https://www.turbosquid.com/3d-models/old-table-2159452)
- [Map-Inspiratie](https://assetstore.unity.com/packages/3d/environments/vintage-living-room-3d-game-pack-314464 (hele kamer))
- [Meubel-pack](https://assetstore.unity.com/packages/3d/props/furniture/mix-furniture-pack-316978)
- [Knife](https://assetstore.unity.com/packages/3d/props/weapons/hq-kitchen-rusty-knife-83994)
- [Rusty closet](https://assetstore.unity.com/packages/3d/props/furniture/rustic-small-cabinet-246869)
- [Music, track 1 & 5](https://assetstore.unity.com/packages/audio/ambient/sci-fi/sci-fi-ambiances-234344)
- [SFX](https://assetstore.unity.com/packages/audio/sound-fx/ethereal-terror-fps-horror-sound-pack-289986)

**Monsters:**

- [Mutation-monster](https://assetstore.unity.com/packages/3d/characters/creatures/monster-mutant-7-188552)
- [Skinless-zombie](https://assetstore.unity.com/packages/3d/characters/humanoids/skinless-zombie-226029)
- [Creeper-monster](https://assetstore.unity.com/packages/3d/characters/creatures/creep-horror-creature-244853)
  **Dit het monster dat we als team gekozen hebben om voor onze game te gebruiken.**
- [Demon](https://assetstore.unity.com/packages/3d/characters/creatures/demon-horror-creature-with-weapon-247792)

**Stone:**

- [Rock-pack](https://assetstore.unity.com/packages/3d/props/exterior/hq-rock-pack-free-83388)
- [Stone](https://assetstore.unity.com/packages/3d/props/exterior/stones-40329)

**Can:**

- [Rusty-Tin-Can](https://sketchfab.com/3d-models/rusty-tin-can-8b8f267a9f9a48e18a03ecf9166f1cb4)
- [Rusty-Can](https://sketchfab.com/3d-models/rusty-can-09e994a3203e4c848f2a99c2ce60d674)

## Moodboard

Voor onze game willen we een donkere/horror stijl hebben.

![Moodboard](./Images/Moodboard.jpg)

**Inspiratie games:**

- [Alien-Isolation](https://www.youtube.com/watch?v=tCyVO7VJzs8)
- [Metal Gear Solid: Raven Boss Fight](https://www.youtube.com/watch?v=UtskWSpAjdA&t=196s)

## Boss Design

### Boss-Overview

In welke state de boss zich bevindt is op basis van het aantal levens wat de boss op dat moment heeft.
De boss heeft max 5 levens.
Uitbreidingen van mechanics zijn additief. De boss behoud dus mechanics die eerder geïntroduceerd zijn en wordt daardoor steeds sterker.
Hierdoor wordt het voor de speler steeds uitdagender, spannender en leuker!

### Boss-Progression

**Bij 5 levens beschikt het over:**

- Standaard mechanics, waaronder Patrol, Chase en Attack.

**Bij 4 levens beschikt het over:**

- Wanneer de speler in de rug loopt van de boss, zal de boss 30% van de tijd zich omdraaien om de speler te betrappen. (TurnAroundState)

**Bij 3 levens beschikt het over:**

- Net wanneer de boss is aangevallen, gebruikt hij meteen de DisruptTerrainState, daarna zal dit op interval basis gebeuren.
- Boss draait 35% van de tijd om.
- BearTrapState wordt geactiveerd.

**Bij 2 levens beschikt het over:**

- Net wanneer de boss is aangevallen, gebruikt hij meteen de DisruptTerrainState, daarna zal dit op interval basis gebeuren.
- Net wanneer de boss is aangevallen, vallen de lichten uit (LightsOutState). Daarna zal dit op interval basis gebeuren. Het LightsOutState effect duurt 15 seconden.
- Boss draait 40% van de tijd om.

**Bij 1 leven beschikt het over:**

- HearingExpandingState wordt geactiveerd.
- Net wanneer de boss is aangevallen, gebruikt hij meteen de DisruptTerrainState, daarna zal dit op interval basis gebeuren.
- Het LightsOutState effect duurt nu 30 seconden lang.

### Damage Rules

- Boss kan alleen schade krijgen van achteren (de rug).
- Speler kan dit bereiken door ongehoord en zachtjes te crouchen (sluipen).
- Na een hit/schade door de speler staat de boss voor 3 sec still (stuned), daarna zal de boss over gaan in de Hunt/Agressive state.

### BossStates explained

**BearTrapState**

Boss plaats random beartraps op basis van de HPThreshold (< 4). Traps worden op willekeurige interval geplaatst door de boss en zijn bedoelt om de speler te blokkeren. De speler zit 3 seconden vast in deze trap.

**DisruptTerrainState**

Boss beïnvloed de ruimte waarin hij zich bevindt. Lampen knipperen, meubels schudden heen en weer. Dit gebeurt op basis van een random interval tussen de 20 en 40 seconden.

**Hunt / AgressiveState**

Na het verliezen van een leven wordt de boss agressiever en onvoorspelbaar. De boss is sneller voor x-aantal seconden en beweegt richting de speler. Hij weet niet de exacte locatie maar wel de area, bij line of sight gaat hij naar ChaseState.

**HearingExpandingState**

De Boss kan bij zo veel levens (aantal levens) verder horen, dus de loop- en rengeluiden van de speler worden sneller opgepakt. De crouch mechanic van de speler blijft nog steeds ongehoord.

**LightsOutState**

Het licht valt uit en de fog wordt dikker. De speler kan aanzienlijk minder zien en zal op gehoor met surround sound moeten bepalen waar de boss zich bevindt. Dit effect speelt voor 15 seconden lang. Het effect wordt met een random interval tussen de 30 en 50 seconden geactiveerd.


## Mechanics

* Stealth
  * Sluipen
  * Geluid & zichtlijn systeem
  * Afleiden
  * Verstoppen
* Bewegen
  * Sluipen
  * Lopen
  * Rennen
    * Vluchten
  * Stamina
* Aanvallen
  * Wapen gebruiken
  * Monster evolueert
    * Verandering in gedragspatroon
      * Omkijken
      * Vallen plaatsen
* Omgevingsinteractie
  * Verzamelen
    * Wapens
    * Blikjes
    * Stenen
  * Vallen
    * Touw val
    * Beren val
  * Vallen uitschakelen

**Core en secundaire mechanics van de speler:**

![Core en secundaire mechanics image](./Images/PlayerMechanics.png)

## Feedback loops

## Flow theory

## Formal elements
### Players
Het spel is singleplayer. De speler bestuurt een karakter in third-person perspectief. De tegenstander is een AI-gestuurde boss.
### Procedures
De speler kan:
- Bewegen met WASD
- Sluipen (C) om stil te blijven
- Sprinten (Shift) wat veel geluid veroorzaakt
- Objecten oppakken/gooien om de boss af te leiden
- Aanvallen in de rug van de boss
- Interacteren met traps voor afleiding
### Objectives
Het doel van de game is om de boss 3 keer in de rug aan te vallen zonder gepakt te worden. De speler moet slim gebruikmaken van geluid, zicht en timing om dit waar te maken.
### Rules
- Als de boss de speler ziet/hoort, achtervolgt hij deze.
- Geluid is luider tijdens sprinten/interactie met objecten.
- De Speler heeft beperkte stamina zodat hij niet kan blijven rennen.
- Als de speler wordt gepakt is de game voorbij.
### Conflict
De spanning in de game ontstaat door de combinatie van het risico en voorzichtigheid. Snelle bewegingen & interacties veroorzaken geluid waardoor de boss naar jouw locatie toe komt. De boss is slim, onvoorspelbaar en verandert per fase.
### Resources
- Stamina (beperkt)
- Items (blikjes, schaar)
- Levens (1 leven voor de speler, 3 voor de boss)
### Outcome
De speler wint door 3 succesvolle aanvallen te doen op de boss. De speler verliest als hij gepakt wordt door de boss.
### Boundaries
De game speelt zich af in een afgesloten 3D ruimte. Map is opgesteld door gangen waar de speler & boss doorheen kunnen lopen. De speler kan niet buiten deze ruimte komen.

## Dramatic elements
### Challenge
De speler moet tactisch en geduldig zijn. Elk geluid kan de boss triggeren. De moeilijkheid groeit met elke fase van de boss wat zorgt voor een constante spanningsboog.
### Play
Binnen de regels en boundaries is de speler vrij om zijn eigen strategie te gebruiken. Sluipen, rennen, vluchten, afleiden. Alles is mogelijk.
### Character
De speler is een klein slim wezen die speelt tegen een sterkere vijand (boss). De boss is het centrale karakter: dreigend, slim & onvoorspelbaar.
### Premise
Jij als speler bevindt je in een duistere wereld samen met een krachtige boss. Je enige kans is om stil te blijven en toe te slaan op het juiste moment.
### Story
Na een korte introductie merkt de speler dat de boss een wezen is dat elk geluid hoort. De speler moet een weg naar de boss vinden zonder gezien te worden om hem te verslaan.
### World Building
De wereld bestaat uit een gangenstelsel met weinig licht. Je hoort je eigen voetstappen en die van de boss. Hierdoor wordt een duistere/horror toon gezet voor de game.
### Dramatic Arc
- Introductie: De speler leert de basis en ontdekt het gevaar.
- Rising tension: De boss wordt actiever en de spanning stijgt.
- Climax: Boss wordt in de laatste fase heel actief waardoor de speler alles op alles moet zetten.
- Resolution: De boss is verslagen / de speler is gepakt. Einde van de spanning.

## Design pillars

**Sluipen:** Sluipen is het belangrijkste onderdeel in het spel. De speler gebruikt het om aan te vallen, maar ook om te ontsnappen van het monster.

**Verzamelen:** Door de speler elke keer opnieuw naar een wapen of afleidingsobjecten te laten zoeken, stimuleren we dat de speler moet bewegen. Hierdoor kan de speler niet alleen maar ongezien stil blijven zitten.

**Spanning:** De spanning is een belangrijk onderdeel in het spel. Het spel heeft een horror uitstraling en de speler moet zich opgejaagd voelen. Zonder deze drang en spanning zal het spel saai aanvoelen.

#### MDA analyse

### Intro
We passen in dit document het MDA Framework toe op ons eigen gameproject: een 3D horror bossfight game, ontdek de gangen en hoop niet gehoord te worden. Versla de baas door zo goed mogelijk gebruik te maken van je omgeving en sluip/ ren mechanics. Dit Framework gaat ons helpen om meer inzicht te krijgen in hoe de game mechanisch is opgebouwd, hoe deze Mechanics samenspelen, hoe dit samenspelen in actie komt en hoe de spelers het spel ervaren.
Hier laten we zien wat voor connectie het MDA Framework in ons project heeft. Je zou dit ook kunnen verbinden aan de TMC-cyclus.

### Mechanics:
De regels, systemen en acties die de speler kan uitvoeren zijn de mechanics in één spel.
Er zijn meerdere mechanics in dit Sneaky Goblins horror spel.

**Bewegen:**
- De speler kan bewegen met WASD door de gangen/ map.
- De speler kan sprinten.
- De speler kan gebruik maken van crouchen.
- Bij sprinten gebruikt de speler stamina en krijgt terug als die crouched of trager loopt.

**Interacties:**
- De speler kan Items oppakken en gebruiken.
- De speler kan blikjes of andere objecten gooien om de boss af te leiden.
- Met bepaalde items (zoals een schaar) kan je traps ongedaan maken.

**Boss mechanics:**
- De boss gebruikt AI pathfinding om door de map te navigeren.
- De boss heeft 3 fases (levens):
- *Fase 1:* Patrol fase, zoeken + Chase.
- *Fase 2:* Kijkt achterom en heeft een groter hoorbereik.
- *Fase 3:* Plaatst traps om de speler in te sluiten + vervolgt nog agressiever.
- De boss kan op random momenten achterom kijken waardoor verrassingen van de speler beperkt of gecounterd worden.

### Dynamics:
De interactie van de mechanica, wat leidt tot de uiteindelijke spelervaring.

- Door gebruik te maken van items (zoals een schaar)om touwtraps doorknippen.
Dit zorgt voor zorgvuldigheid (tactisch gebruik en brengt risico's met zich mee).
- De speler kan sprinten, wanneer de stamina bar leeg raakt gaat het automatisch over in crouch state.
- De boss reageert op geluid en zicht, waardoor de speler de speler moet anticiperen op zijn bewegingen.
- De speler leert patronen van de boss te herkennen om zo te overleven.
- Door het gooien van blikjes, door de speler raakt de boss tijdelijk afgeleid.

### Aesthetics:
Dit is hoe diegene die het spel speelt verschillende gevoelens opvangt of krijgt bij het spel te spelen:
- **De spanning:** extreem belangrijk, het beperkte zicht sluit en de geluiden speler hier een grote rol. Dit zorgt voor verrassingen en voor het onbekende, wat veel spanning opwekt.
- **Angst:** Wetende dat je elk moment gepakt kan worden zorgt voor
- **Nieuwsgierigheid:** De speler wil de wereld blijven verkennen ondanks de omstandigheden.
- **Opluchting/ blijdschap:** Wanneer de speler is ontsnapt van de boss of juist schade toegebracht heeft zonder gezien te worden of gepakt te worden ervaart het in korte tijd dit effect.
- **Immersie:** Elke voetstap, ademhaling en geluid zorgt ervoor dat je helemaal in de game getrokken wordt.
- **Strategisch**: De speler moet de boss te slim af zijn en moet zo strategisch spelen en speloverzicht te bewaren.

### Bronnen:

**Deze bronnen zijn gebruikt:**
- [Ga naar HVA gemaakte website over MDA-Framework](https://tkdev.dss.cloud/gamedesign/toolkit/mda-framework/)

#### 8 types of fun


# Intro

We maken gebruik van het 8 kinds of fun model,
hierbij kijken we naar welke van deze 8 aspecten invloed hebben op onze game
en wat onze game als geheel samenvormt.
Daarbij vormt dit document een verdieping op de **Aesthetics** van het *MDA-Framework.*

## Het komt overeen met:

### Sensation:
Speciale effecten en beperkt zicht zorgen ervoor dat je iemand echt in de game meesleurt.
Sprinten (rennen) zorgt voor hard voetstapgeluid wat de boss eenvoudig binnen een bepaalde range kan horen en naar jouw toe beweegt.
De speler is hierdoor behoedzaam en bedachtzaam wat zijn volgende acties zullen zijn, daarbij wekt dit enige spanning en angst op bij de speler.

### Challenge:
Elke optie/ keuze telt. Je moet goed nadenken en anticiperen op de tegenstander/ boss en wat je volgende keuze gaat zijn. Elke game is anders iedereen speelt anders of heeft een andere strategie, dus blijft het een uitdaging. Daarbij is het beperkt zicht en de spanning/ angst die ontstaat ook weten te overwinnen wat al een uitdaging opzich is.

### Fantasy:
De game speelt zich af in een fantasierijke, duistere wereld met horrorachtige karakters/ vijanden, elk met een eigen rol en stijl.

### Discovery:
Spelers ontdekken nieuwe strategieën, om het spel te winnen. Bovendien door beperkt zicht is de speler nieuwsgierig naar wat komen gaat.

### Narrative:
De speler ontwaakt in een vervallen hotel dat ooit bloeide van welvaart, levendigheid en geluk. Maar nu wordt het opgevreten door een wereld vol duisternis en kwaadaardige energieën. De speler ontwaakt in de korte introductiekamer en er wordt verteld om de boss te verslaan, die het hotel heeft bezeten met zijn duistere krachten. Om het hotel te bevrijden moet de speler een weg banen door donkere ruimtes/ gangen en de boss zien te confronteren in een beslissend eindgevecht.

### Submission:
Voor de spelende speler kan de game een ontspannen moment zijn om je te verliezen van de realiteit en zich te bevinden in een andere onwerkelijke wereld ondanks de spanning die het met zich mee brengt.

## Bronnen:

**Deze bronnen zijn gebruikt:**
- [Link naar voorbeelden van 8 types of fun](https://gnomestew.com/the-eight-types-of-fun/)
- [Link naar wat 8 types of fun zijn](https://www.maitreyiplaysgames.com/blog/8-types-of-fun)
- [Link naar HVA gamedesign info over 8 types of fun](https://tkdev.dss.cloud/gamedesign/)

Dit document is een basis van het *8 kinds of fun* model, eventueel moeten we het in verbinding brengen met onze TMC-cyclus. Zo kunnen we nog het narrative aspect eraan toevoegen en eventuele feedback vragen.
