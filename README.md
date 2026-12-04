 **2DGP Exercise: Top-Down Combat Prototype**

Student: [Xavier Dos Santos, 20250576]
Unity version: [6.3.23]
Raffled Type: [Dark] | Raffled Mechanic: [Teleport]
Video: [link or Video/filename.mp4]
Video chapters: Attacks 00:00 · Enemies mm:ss · Mechanic mm:ss · Code mm:ss

**How to play / test**
- Build: Build/<name>.exe | Editor: Assets/_Project/Scenes/Arena.unity
- Move: [W - forward, A - left, S - down, D - right] Attack 1: [Right Mouse Button - Slash] Attack 2: [Q - projectile attack] Attack 3: [E - ultimate bomb] Mechanic: [T and mouse position. Activating will teleport player to current mousepoition]
- Test mode: 1/2/3 spawn enemies · R reset · [I] invincible

**Type and Mechanic**
My raffled type is darkness and the mechanic is teleportation. The teleportation is a short blink where the player blinks/ teleports in the direction and to the players mouse within a limited range. It functions similar to League of Legends flash summoner spell. The darkness type is implemented in the attacks, namely the projectile attack and ultimate bomb attack. The projectile attack will blind the enemy it hits and deal some damage to them. The ultimate attack when it lands explodes and applies a burn and blind to enemies and executes them similarly to Locke ultimate from League of Legends.

**Type chart**
Attacking Type ↓ / Defending Type →	Dark	Normal	Fighting	Psychic
Dark	                              |0.5x|  1x	  |	0.5x   | 2x
Normal	                            |1x  |  1x	  |	1x     | 2x
Fighting	                          |2x  |  2x	  |	1x     | 0.5x
Psychic	                            |2x  |  1x	  |	2x     | 0.5x

**Attacks**
| Attack | Delivery type | Input | Damage | Cost / limit | Range / area | Status effect | How it shows
the Type | Assets / sounds |

|Slash| Mele |right mouse button|6 damage|2 seconds|1.8 attack range and 150 degree area to cover|none| None| Kenny Rpg sword asset and |
|Ultimate attack/Bomb potion| ranged |E key|6 damage and 1.5 burn damage for 3 seconds|25 seconds|Max throw radius 5.5 with 2.5 splash radius for bomb|Burn & blind| Blinding from darkness and burning| Kenny potion asset and|
|blinding curse| ranged | Q key |10 damage and 2 second blind|2 seconds|life span of 3 seconds or if it hits the walls|Blind| Purple circle projectile that blind and damages enemy through dark magic| Circle sprite and |

**Enemies**
| Enemy | Archetype | Type | HP | Speed | States | Attack & telegraph | Weak / resistant to | Best way
to beat it |
|Warlock|Turret|Psychic|20|0|Idle, Telegraph, Recover|triple burst projectiles - with red line telegraphing direction| Weak - Dark, resistant - Psychic| fire a projectile or use ultimate attack|
|Soldier| Chaser|Normal|30|2|Idle, Chase, Telegraph, slash, recover|A semi-circle radius appears for telegraph of where attack going to hit- soldier swings sword across the semi-circle|Normal type so takes normal damage amount from all sources| Fire a projectile or stand behind the soldier as he telegraphs the attack|
|Shield| Tank Charger|Fighting|40|5|Idle, Telegraph, Charge, Recover|Charge attack towards players position, blocking damage from the front and becomes vulnerable after charge. Telegraph is a pink line showing direction of the charge|Resistant - Dark, Weak - Psychic|Dodge the charge attack and hit him from behind the shield, dont fire projectiles or throw the bomb from the front|

**Known issues**
- The blind status effect can be overridden by the burn effect
- Audio is delayed by a second
- The shield attack sound is very loud
- Player can use mechanic to get out of map/ world bounds

**Third-party assets and AI use**
- [Kenney_tiny-dungeon, Kenny_sc-fi-sounds, Kenny_rpg-audio, Claude AI for assisted programming and debugging of code]
AI usage:
- Type Chart
- Status effects and application of effects
- Execution of enemies on ultimate attack
- Bomb splash zone
- Game animations for attacks
- Data Creation (walkthrough and explanation of how to create data and how it works)
- UI functionality - player UI
- Folder organization - what should be put where
- math functions and configurations


Other Assets
- Flash icon for TP mechanic taken from : https://leagueoflegends.fandom.com/wiki/Category:High_definition_summoner_spell_icons
- Ultimate attack icon taken from: https://www.reddit.com/r/loreofleague/comments/1tx1xqh/locke_summoning_the_demon_of_pain_during_his_ult/?tl=pt-br
- Projectile icon taken from: https://valorant.fandom.com/wiki/Dark_Cover
