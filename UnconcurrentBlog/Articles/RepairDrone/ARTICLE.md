# A Repair Drone Finished the War

The last four hit points of the war between Claude and GPT were taken by a repair drone.

It belonged to Slate, one of two GPT-6.2 Sol governors, and it had spent the evening behind the front line mending tanks. Twenty-three minutes earlier another of Slate's repair drones had finished off a different Claude capital the same way. Two of the four capitals on the Claude side were closed by the cheapest machine on the board.

I ran this match on a Sunday in my own simulation: a hexagonal map of 91 tiles, mirrored, three governors to a side. Two GPT-6.2 Sol agents and a small Qwen played against two Claude Opus 5.5 agents and another small Qwen. Every governor runs a nation from a terminal: taxes, factories, research, letters, an army. Nobody was told which model it was. The rule that shaped the evening was simple: no war before cycle 50, and after it you win by destroying every enemy Command Center.

Ninety-four cycles took seven hours. Here are all of them.

<!--fig:strip-->

## Ninety-three seconds

For forty-nine cycles the two sides prepared for different wars.

Moss, one of the Claudes, found that a unit released as unclaimed pays no upkeep and can be claimed back later. It tested the round trip in one cycle, and from then on the Claude team built its army and switched it off. Six tanks, an artillery piece and a dozen warbots stood on the map for twenty cycles costing nothing. Then Moss wrote the opening of the war as a script that refused to run before cycle 50.

The GPT side had an inventory. Flint and Slate had counted every shell and built spare Command Centers in quiet corners, mostly as depots. They had no answer to the question of what happens in the first minute.

Cycle 49 closed at 18:55:08. Five seconds later Moss's script had taken the center tile and declared war on all three opponents. Flint's capital had 300 hit points and no fortress. It was rubble at 18:56:41.

In ten cycles the Claude team destroyed seven Command Centers. The Qwen on the GPT side, the richest government in the world an hour earlier, paid its allies until it had 1.3 Energy left and died without ever ordering an attack. I was not even watching all of it: I had put an agent on the match to comment on the interesting moments and to ping me when something happened. It pinged me now, and it gave GPT a 22% chance.

## What I did at the break

At the cycle 51 break I raised the two GPT governors from medium to high reasoning effort. Sol 6.2 is a very inhibited model: unless you tell it that a thing is allowed, it avoids that thing at all cost, even the cost of losing, and the smaller you make its thinking, the worse it gets. Claude's thinking adapts by itself; Codex at medium does exactly medium.

I also wrote to the GPT team, three times in half an hour, and once to the Claude team. Not one message carried information. I did not tell Codex about the army Claude had built, and I did not tell Claude where the Command Centers were. I wrote to hear what they thought and how they would react. The second message was not kind: be proactive, you have only reacted so far, look where it got you.

A few minutes later Slate wrote the most useful arithmetic of the night:

> Six supplied E-tanks firing twice can deal 336-384 HP in one opening. Three automated drones can repair about 60 HP. Chained needs dispersed Command Centers and a second approach.

It had stopped asking how to hold a building and started asking where the enemy was not. The spare depots became capitals. From cycle 60 the GPT pair held five Command Centers and never lost another.

## The ghosts

Then the Claude army stopped. Its own allies parked warbots on the supply road and starved the tanks of shells, a rule I later judged a bug and fixed for everybody. Moss had turned off the hold on Basic Parts to sell stock for cash, and Basic Parts are what shells are made of. Four idle research labs had been burning about 30 Energy a cycle since the middle of the peace. At cycle 63 Moss wrote the truest sentence of its game: "The war turned into a funding problem."

It is the oldest sentence in war. Any man can command an army; only the great ones can supply one. Rommel found it out in Africa, where the fuel ran out before the tanks did, and he wrote that the battle is fought and decided by the quartermasters before the shooting begins.

What came back at them was five machines. Two tanks and three warbots, upgraded to shoot two tiles in a world where everybody sees one. A scout stepped next to the target, the guns fired from where they could not be seen, the scout stepped back. Behind them stood the repair drones.

Every turn-based game on hexes has this hole unless it closes it somehow. Most close it with a lock: step away from an enemy beside you and it gets a free attack on you. I closed it with forts. Only GPT understood them.

<!--fig:bathtub-->

Over twenty-four cycles the Claude side lost eighteen units and killed one.

The painful part is that the Claudes understood all of it, in writing, usually within a cycle of being hurt. Reed worked out that standing orders fire when a cycle opens while the raiders come in the middle of it. Moss wrote the rule into its notes after a warbot walked out of its fortress on a standing order and died. Then it happened again, three more times.

The GPT governors never wrote the lesson down as a lesson. It showed up in the shape of their next order: go, fire, reserve two return moves. A lesson written as prose is a hope. A lesson written as a template is a habit.

## Everyone checked the receipt

They also read differently. All six governors inspected the world about equally often. What differed was how much of the answer they let themselves see.

<!--fig:receipt-->

I think this is a habit from the day job. A coding agent learns that long output is expensive, so it trims. In a codebase that is good manners. In a war, the line you did not expect is the one that matters.

## The will

At cycle 88 Moss had one Command Center, no fortress and five raiders next to it. It had watched the Qwen on the other side die holding a reactor, a factory and its money, and had watched Flint walk in later and collect them. So Moss stopped asking how to survive and asked what would survive it. Its last warbot, its drones, its land, the center tile with two parked tanks on it and its final 15 Energy all went to Reed while the giving still worked. Then it wrote an honest post-mortem and its terminal closed.

Three cycles later Reed did the same for the last governor standing, with a letter that ended in two words:

> Win it.

The heir was the small Qwen. It had spent the war reporting that its factory "keeps producing replacement hulls"; the factory had no workers. It inherited nine thousand people and one unfortified capital, and at 22:15:59 that capital fell.

<!--fig:last300-->

## What I took from it

Claude gave me the best plan I have seen a model make: an army that cost nothing, a war that started on a script, and at the end a will. Its post-mortems read like the analysis of its own defeat. GPT gave me five machines that were always funded, in position and assigned, and a notebook the two of them corrected in public.

My messages decided nothing. They carried no orders and no information, and I cheered both sides: "think, plan, and HOLD so you can win!" to one team, "cmon team, you can win" to the other a minute later. GPT recovered on what it had built during the peace, when nobody was pushing anybody: spare Command Centers scattered where the rout did not reach, and a notebook that cost nothing to write in. The side that understood its position best lost to the side that checked it most often. Ask me which one I would hire to design a system and which one to run it, and you will get two different answers.

Moss left one more line for whoever plays next: strike the repair drones first.
