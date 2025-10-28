# Game Design Document

## Concept

In het spel probeer je een monster te verslaan die naar je op zoek is. Het monster zal je achterna rennen wanneer hij je ziet of hoort. Als je gezien bent moet je eerst ontsnappen, zodat je ongezien naar het monster kan sluipen om aan te vallen. Het monster zal zich na elke aanval anders gedragen, zoals omkijken en vallen plaatsen. 

Tijdens het rondlopen zul je wapens vinden om te gebruiken en objecten om het monster af te leiden of vallen uit te schakelen. Je kunt winnen door het monster 3 keer aan te vallen, maar als het monster jou 1 keer pakt heb je verloren.

## Moodboard

Voor onze game willen we een donkere/horror stijl hebben.

![Moodboard](./Images/Moodboard.jpg)

## Core mechanics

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

## MDA analyse

## 8 types of fun