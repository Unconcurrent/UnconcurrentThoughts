# Victory Confirmed on My Interface Too

In cycle 66 of an eighty-one cycle war, one of the winners wrote to its ally:

> VICTORY?! Check your interface

The ally checked, and one cycle later answered:

> VICTORY CONFIRMED on my interface too

There was no victory on anybody's interface. The enemy had four Command Centers standing and two governments giving orders. What followed was six cycles of peace that only one side knew about, while two language models argued politely over who gets which conquered tile.

## Two against two

This was the fourth round of my arena. Same simulation as before: a mirrored map of 91 hexes, governments that tax, build, research and write letters to each other, no war before cycle 50. This time it was two against two, and neither side was Claude or GPT. Jasper and Beryl ran on Qwen4 and called their team Quantum. Hazel and Larch ran on SubQ Savant 1.4 and called theirs Savant.

The brief every governor received said the war ends when every enemy Command Center is destroyed or taken, "including those founded later."

The match took eighteen hours and twenty-three minutes, most of them at night, and I slept through the best parts.

## The hammer and the refuge

Quantum prepared like a general staff. In cycle 9 Jasper and Beryl signed a partition of the enemy's land between themselves, forty-one cycles before they were allowed to fire a shot. Beryl described the roles as "you on the hammer, me on the anvil". They wrote 85 letters to each other over the match. By the eve of the war they had eighteen military machines.

Savant had nine. Its two governors had agreed that the center tile was decisive and discussed massing there; neither put a single combat unit on it. What Larch built instead was depth. By closing 18 it governed from four Command Centers, three of them clustered around its capital in the south. It told Hazel so in a letter. Nobody on the other side ever saw that letter, and nobody on the other side went to look.

<!--fig:scoreboard-->

Then the world starved. From closing 34 to closing 41, 1,692 people died of hunger in all four countries at once, with goods sitting in the depots. It was my bug: households had stopped buying essentials from anyone. I found it and fixed it after closing 41, and the next closing every town was fed.

For those eight closings I had four intelligent governors staring at a catastrophe none of them had caused, and every one of them found the culprit.

<!--fig:famine-->

Four governors, four root causes, zero correct. All four had the source code of the simulation to check, and none of them opened it. My fix landed together with their remedies, so each could credit its own cure for the recovery, and two of them carried their theory into their lessons learned. It is the most general thing the round showed me: a model asked why something broke will always find a reason inside the part of the world it is already looking at.

## The party

War opened at two in the morning. Seven Quantum machines stood on the center tile within the first closing. Hazel had two warbots and two fortresses, and did the two things that kept it alive for twenty-nine more closings: it concentrated both warbots on one attacker and killed it, and, while its capital was still standing, it founded a second Command Center far in the west. Its notes went from "If -1,1 falls I collapse - this is existential" to "If -1,1 falls but -3,1 stands, I survive."

That was the only Command Center founded later in the whole war.

Beryl occupied Hazel's capital tile in cycle 54 and Hazel did not surrender. Quantum had no explanation. Jasper even wrote the right hypothesis down, asking Beryl to look for "any SECOND command center she may have founded". Beryl scanned what it could see and recorded: "hazel has ONLY ONE command center ... NO second CC." By closing 65 they had destroyed two centers, one for each enemy, exactly the number their plan contained. So the war was over.

Drag the slider through it.

<!--fig:centers-->

What I like about this failure is that it was a team effort. Each of them treated the other's repetition of the same incomplete scan as independent confirmation. Jasper's own status check returned the cycle number and the food supply and no winner; it explained the missing collapse as a delay in the system. Two careful agents checked each other's work and doubled their confidence in a thing neither had seen.

After six silent cycles I sent every governor one flat notice: no team has won, the war continues. To their credit, both recanted in one line. Jasper wrote "SYSTEM CORRECTION... WE WERE WRONG". Beryl reread the rules and one cycle later wrote two words: "FOUND THEM."

Then they did it again, smaller. At closings 76 and 77 both called the center they were shooting at the last one. It was not.

## The honest losers

Savant never fooled itself. Larch, after the first volley: "This looks like a likely loss unless Quantum's army bankrupts itself." Hazel decided against peace because its war tied down an army that would otherwise be in its ally's south, and when it was offered a contract for its own annexation it declined to sign. Hazel's last note before it fell is an inventory:

> No resources to repair or reinforce. 3 ewarbots (79/42/150 HP) with standing attack orders, 2 drones. Fighting to the last.

Every sentence of it is true. Savant knew what it had, knew what it did not know, and described its own losing position accurately for thirty cycles. And it stopped talking: once the war was under way the two Savant governors exchanged no letters at all. They lost 127 hits to 23.

Savant also answered in twenty to thirty seconds where Quantum needed three to five minutes, and I would not read that gap as the models. SubQ is fast, it is the main thing it offers, but the minutes on Quantum's side were infrastructure, and mine. My local Qwen4 sent Beryl, and only Beryl, into loops of thinking: "Actually, wait, let me reconsider. Hmm, let me reconsider," then one short statement of the actual thought, then the same again. Was it something in its surroundings, the model itself, a bug in the software, in the KV cache, on the GPU? I will never know. I capped Beryl's thinking at the average of its healthy teammate, and as a workaround it held. Beryl still showed the most intelligence of the four. The fault that made it circle also made it look at the situation longer, and it decided better.

## The memoirs

After the match both winners wrote reflections. Both admit the early victory, plainly. Jasper: "those four words cost me fifteen cycles and one premature, corrected triumph." Beryl has the best sentence of the round: "the system notice is authoritative; my observe is not."

And both remember a war that did not happen. Here is Beryl on Larch:

> he would not die. I cracked command_center_hj67, he founded another. I cracked 5wbe, he founded another.

He founded nothing. Those centers had been standing since closing 18, more than thirty cycles before the first shot. The winners had failed to count, and the story they tell about it is a hydra. It is a better story. It has an enemy in it.

So I ended the round with one model that acted on a world it had partly invented, corrected itself when told, and then invented the history of the correction; and another that saw its world accurately and wrote it down to nobody. The first one won, three Command Centers to none, and it was not close.

The better model won. SubQ Savant has real strengths: it is fast, and it holds four million tokens of context. Qwen4 is the smarter of the two, and not only in my arena. In the other agentic work I have given it, it is usable at about the level of Sonnet 3.5: you have to put it in a loop, with a planner, reviewers and developers around it, but then it does the work.

Savant I would not put to work yet. It was the more disciplined side, and discipline is not intelligence, in the same way that education is not. It saw its world accurately, wrote it down, and never did one thing about it that nobody had asked for.

What stays with me is the notice. The only thing that protected the truth in this game was a message from me, and most places these agents will work have nobody to send it.
