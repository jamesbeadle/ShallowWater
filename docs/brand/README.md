# Shallow Water brand kit

First edition, December 2026. Made from the title screen of *Locked*, the tokens in `Assets/Unity/Resources/Hud/Brand.uss`, the roles in `docs/design/brand.md` and the story bible in `docs/story/`.

![The key art of Shallow Water: Locked](keyart/locked-key-art-16x9.jpg)

Shallow Water is a crime story told at three miles an hour. Its brand has to carry menace the way the cut does, without noise: flat water, one light, and something in the way.

This kit sets the brand down so that every title, trailer, store page and poster in the series is made from the same parts. It starts from what *Locked* already has on its title screen, and adds what a series needs: a logo with room for later chapters, rules for the picture, a voice, and a set of finished images to use now.

The same book is published as a page with live specimens at https://claude.ai/artifact/FJH2wVaN23yiMgAjvHuzcP. That page is private to its owner until it is shared.

**Where the brand is stated.** `Brand.uss` states every colour, typeface and duration, once. `docs/design/brand.md` gives each token its role in the interface. This folder is the rest: the logo, the picture, the voice and the finished images. Nothing here states a colour that `Brand.uss` owns. Colours are named by their token.

## Contents

1. [The idea](#1-the-idea)
2. [The logo](#2-the-logo)
3. [The emblem](#3-the-emblem)
4. [Colour](#4-colour)
5. [Type](#5-type)
6. [The picture](#6-the-picture)
7. [Print and pencil](#7-print-and-pencil)
8. [Voice](#8-voice)
9. [Interface](#9-interface)
10. [Key art and store](#10-key-art-and-store)
11. [Promotional images](#11-promotional-images)
12. [The series](#12-the-series)
13. [Rules and files](#13-rules-and-files)

## 1. The idea

> Not cosy heritage. Not gangster. Cramped, smoky, proud, slightly doomed.

The story bible gives the title three meanings and asks every chapter to show all three. Each one has a place in the brand.

| The title means | In the story | In the brand |
| --- | --- | --- |
| The water | A neglected canal silts up. The pounds drain and boats ground on the mud. | The lower third of every picture is water: dark, flat, and a mirror. It shows what is above it and nothing of what is under it. |
| The work | You can wade into it, but you cannot see the bottom. | The tagline, and the way all copy is written: what can be seen is stated, and the rest is left unsaid. |
| The man | Granger stays shallow on purpose and lets nobody see how deep he goes. | Restraint. He is a silhouette, seen from behind or far off. He writes one word at a time, in pencil. |

**Every picture is three decisions.**

- **The hour.** What light it is, and so which seven tones the picture is printed in. *Locked* is dusk.
- **The silhouette.** What stands against the light. In *Locked* it is a hump bridge with *Sparrow* in the bridge hole.
- **The obstruction.** What lies between the viewer and the picture, nearest of all. In *Locked* it is the chain.

| What holds still | What moves |
| --- | --- |
| The name, drawn once, in the same two lines | The word in the notch: the chapter |
| Five typefaces, each with one voice | The hour, and the tones that come with it |
| Words on the dark side, the light on the other | The silhouette against the light |
| The waterline, three tenths of the way up | The obstruction in the foreground |
| The print: grain, fibres, and darker corners | The line above the name: the ground, the season and the year |
| Granger's pencil | |

## 2. The logo

The logo is the name in two lines, with the chapter written beside the second. It was on the title screen already. This section fixes how it is built, so it can be drawn the same way at any size and for any chapter.

<picture><source media="(prefers-color-scheme: dark)" srcset="logo/svg/shallow-water-locked-stacked-dusk.svg"><img src="logo/svg/shallow-water-locked-stacked-print.svg" alt="The primary lockup of Shallow Water: Locked" width="420"></picture>

**How it is built.** Everything is measured in **X**, the height of a capital.

- The name is League Gothic in capitals, tracked by a hundredth of its size (2 at the title's size of 204).
- The second line sits an eighth of X under the first.
- WATER is 71% as wide as SHALLOW, so it leaves a square notch one X high. The chapter is written there.
- The chapter is Caveat SemiBold at two fifths of the name's size, turned 5° anticlockwise. It starts a quarter of X after WATER, and its baseline is a sixth of X above the name's.
- A one-word chapter is written on one line. A longer one takes two lines at 86% of the size. A chapter that has no name yet is its number, written at twice the size.

**Three arrangements.**

| Arrangement | Use |
| --- | --- |
| Stacked, with a chapter | The primary lockup |
| Stacked, the name alone | The series, when no single chapter is meant |
| In line | Strips: a footer, a trailer's end card, the corner of a poster |

The emblem, in the next section, is for places too small for any name.

**Four colourways.**

| Colourway | The name | The chapter | Ground |
| --- | --- | --- | --- |
| Dusk | `--sunset` | `--paper` | Night, or the dark side of a picture. The default |
| Ink | `--ink` | `--ink` | Any dark ground: an end card over footage, an emboss, a row of partner logos |
| Print | `--oxblood` | `--pencil` | Paper. A new role for oxblood, see [Colour](#4-colour) |
| Pencil | `--pencil` | `--pencil` | Paper or any light ground: a stamp, a form, a fax |

**Room around it, and how small it goes.**

- Keep half an X clear on every side. Nothing else enters that space: no other logo, no edge, no line of type.
- With a chapter, the name is at least 160 px wide, or 40 mm in print. Below that the handwriting stops being readable, so the chapter is dropped before the name is made any smaller.
- The name alone goes down to 64 px, or 16 mm.
- In line, the capitals are at least 14 px high.
- Smaller than that, use the emblem.

**What not to do with it.**

- Recolour it. The name is sunset, ink, oxblood or pencil, and nothing else.
- Stretch or squeeze it. League Gothic is already as narrow as it should be.
- Set the chapter in type. The chapter is always written by hand.
- Move the chapter out of the notch, or straighten it.
- Outline it, or add a shadow or a glow. Nothing in this brand casts a shadow.
- Tilt the name. Only the pencil is ever at an angle.
- Put it on the light. The name sits on the dark side of the picture.
- Respace the letters or the lines.

**The files.** Every lockup is in `logo/svg/` with its letters as outlines, so no font is needed to use one. A file is named `shallow-water[-<chapter>]-<stacked|line>-<dusk|ink|print|pencil>.svg`. The series and *Locked* are there in all four colourways. *The Grand Union*, *The Tidal Thames* and chapter 4 are there in dusk and print. `logo/png/` holds the series and *Locked* lockups at 2400 px wide on a transparent ground.

## 3. The emblem

Where there is no room for the name, the brand is the title picture cut down to three things: the sun, the bridge hole, and the boat in it.

<img src="logo/icon/icon-256.png" alt="The square icon" width="160"> <picture><source media="(prefers-color-scheme: dark)" srcset="logo/svg/emblem-stencil-ink.svg"><img src="logo/svg/emblem-stencil-oxblood.svg" alt="The emblem cut for one ink" width="200"></picture>

- **The square icon** is for an app tile, an avatar or a favicon. It is drawn from the same numbers as the title's painted picture. It has three levels of detail: from 128 px up the boat and its steerer are in the hole, from 48 to 128 the hole is empty, and at 32 and under only the sun and the hole are left. The files in `logo/icon/` are each exported from the right drawing.
- **The stencil** is for anything stamped, embossed, etched or printed in a single colour. The sun is cut away where the bridge crosses it, and the hole's reflection is cut into bars.
- The emblem never stands in for the name where the name fits.
- It is never set beside the wordmark as a pair. The picture is already beside the words.
- The square icon is not cropped to a circle by hand. Where a platform crops it, the sun and the hole stay inside the circle.

**Proposal.** The emblem is new in this kit. The title screen had the picture but no small mark. If it is accepted, the square icon becomes the game's app icon and the stencil its stamp.

## 4. Colour

The brand has two families of colour. The dusk is what a picture is painted in. The kit is what Granger holds: oilskin, brass, enamel, paper and pencil. Ink is the words on both. `docs/design/brand.md` gives every token its role in the interface. This section adds its role in print and marketing.

**How much of a picture each tone covers.** Measured from the title picture at 16:9, counting each pixel as its nearest tone:

| `--night` | `--umber` | `--oxblood` | `--brick` | `--ember` | `--sunset` | `--glow` |
| --- | --- | --- | --- | --- | --- | --- |
| 21% | 38% | 30% | 6% | 2% | 2% | mixed in only |

The three dark tones cover 90% of it. The light, ember and above, covers 4%. Glow is never a flat area: it only appears mixed into the sun, the lamp and the glints. That is the ratio to keep: a picture in this brand is nine parts dark.

**Which words go on which ground.** Contrast ratios, worked out from the tokens. A ratio of 4.5 or more is readable at any size. Between 3 and 4.5 is for large type only.

| Words | Ground | Ratio | Use |
| --- | --- | --- | --- |
| `--ink` | `--night` | 15.9 | Reading, on a page or a picture |
| `--ink-soft` | `--night` | 8.8 | Taglines, hints, captions |
| `--ink-faint` | `--night` | 3.9 | Eyebrows and footers only. Large type only |
| `--sunset` | `--night` | 7.4 | The name and headings |
| `--paper` | `--night` | 14.5 | Granger's hand on dark |
| `--ember` | `--night` | 5.8 | A mark, never words |
| `--ink` | `--oilskin` | 14.1 | Words on a HUD card |
| `--brass` | `--oilskin` | 7.4 | The accent in play |
| `--signal-red` | `--oilskin` | 3.7 | Astern, in large stencil only |
| `--pencil` | `--paper` | 10.2 | Anything written or printed on paper |
| `--pencil-soft` | `--paper` | 4.1 | Asides and section names. Large type only |
| `--oxblood` | `--paper` | 10.1 | The name, printed on paper |
| `--enamel-ink` | `--enamel` | 12.8 | The clock's figures |
| `--key-ink` | `--key-face` | 14.4 | The letter on a key cap |

**New role: oxblood is the printer's second ink.** Until now oxblood was for painted pictures only. This kit gives it one more job: on paper, the name and a display line are printed in oxblood, with everything else in pencil. It is the two-colour work of a jobbing printer, black and one red. It is never used for words on a dark ground and never in the interface. `docs/design/brand.md` records the role as proposed.

**The hours.** The series runs for twenty years, from the autumn of 1938 to 1958. This kit proposes to tell it as one long night. *Locked* is dusk. Each chapter after it is a later hour, printed in the same seven roles with different tones, until the last chapter is morning. The ladder of light to dark is the same in every hour, so the name, the words and the picture keep working without change.

![The series as one night: seven discs of light, one for each chapter](promo/promo-series-seven-hours-16x9.jpg)

| Hour | Chapter | Years | The light | night | umber | oxblood | brick | ember | sunset | glow |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Dusk | *Locked* | Autumn 1938 | The low sun behind the bridge | The seven dusk tokens in `Brand.uss` | | | | | | |
| Gaslight | *The Grand Union* | 1938 to 1939 | A gas lamp in the smoke of the town | `#070908` | `#0E1612` | `#18382C` | `#3A6648` | `#C9A24A` | `#DDBB5E` | `#F4E2A0` |
| Night tide | *The Tidal Thames* | 1939 | The moon on the tideway | `#05070B` | `#0A1220` | `#122A4A` | `#245079` | `#86A9C6` | `#B5CCDB` | `#E7EFF1` |
| Blackout | Chapter 4 | 1940 to 1945 | A searchlight, and nothing else lit | `#050506` | `#0C0D0F` | `#1B1E23` | `#343A41` | `#8C9297` | `#C0C5C5` | `#EDEEE8` |
| The grey hour | Chapter 5 | 1945 to 1950 | First light through fog, before the sun | `#0A0B08` | `#171A12` | `#2E3424` | `#586044` | `#A9A27A` | `#C9C39B` | `#EDE8C8` |
| Red sky | Chapter 6 | 1950 to 1955 | A red sky in the morning | `#0B0406` | `#1E060C` | `#5E0A1C` | `#9C1628` | `#E0423A` | `#F06A50` | `#FBB49C` |
| Morning | Chapter 7 | 1955 to 1958 | The sun up, on water that has come back | `#0B1418` | `#14262F` | `#2B5262` | `#5A8D9E` | `#E6C173` | `#F3D48C` | `#FDF0C4` |

**Proposal.** Only dusk is in the game. The other six hours are working palettes, written here because no stylesheet holds them yet, and the idea of one night across seven chapters is this kit's suggestion. When a chapter is built its hour goes into the brand's tokens first, as any new look does. In each hour the name takes the colour of that hour's light, the way it takes sunset now. The series lockup, with no chapter, stays in dusk.

## 5. Type

Five typefaces, each with one voice. All five are under the SIL Open Font Licence and are kept in `Assets/Unity/Resources/Hud/Fonts`.

| Face | Voice | Used for | Never |
| --- | --- | --- | --- |
| League Gothic | The title's voice: a jobbing printer's condensed gothic, the lettering of a canal company's notices | The name, headings, menu entries, headlines. Capitals only | Running text |
| Stardos Stencil | What is stencilled or stamped | The line above a name, a panel's title, an order. Capitals, widely tracked | A sentence |
| Caveat | Granger's own hand | The chapter, the pocket book, a note on a notice | What the game says in its own voice |
| Cabin | The reading face | Descriptions, prompts, speech, credits, and the tagline in italic | |
| Josefin Sans | Figures that must not shift as they change | The clock, a countdown, a price | |

**Sizes.** The game measures everything in units of a 1080th of the screen's height. Marketing uses the same units: on a poster, a unit is a 1080th of its shorter side.

| Use | Face | Size | Setting |
| --- | --- | --- | --- |
| The name | League Gothic | 204 | Capitals, tracked 2, lines an eighth of a capital apart |
| A headline | League Gothic | 150 to 204 | Capitals, tracked a hundredth of the size, ranged left |
| A page heading | League Gothic | 88 | Capitals |
| A menu entry | League Gothic | 40 | Capitals, tracked 2 |
| The chapter | Caveat SemiBold | 80 | Two fifths of the name, turned 5° anticlockwise |
| A pencilled line | Caveat SemiBold | 44 to 100 | Turned between 2° and 6° anticlockwise, never level |
| The line above the name | Stardos Stencil | 13 to 18 | Capitals, tracked three tenths of the size |
| An order or a panel title | Stardos Stencil Bold | 24 to 36 | Capitals, tracked 2 to 5 |
| The tagline | Cabin Italic | 21 to 26 | Sentence case, soft ink |
| Reading | Cabin | 15 to 22 | Medium for prompts, speech and names |
| Figures | Josefin Sans SemiBold | 32 | Each figure the same width |

**The line above the name.** Every title carries one stencilled line above its name. It says where and when, and nothing else: the ground, from one end to the other, then the season and the year. *Locked* has `HUDDLESFORD TO FAZELEY · AUTUMN 1938`.

**Setting it.**

- Gothic and stencil are always capitals. Everything else is sentence case.
- Type ranges left. Only a printed notice is centred or set to a measure.
- Nothing is bold for emphasis, and nothing is underlined except in pencil.
- Headlines end with a full stop when they are a sentence. There are no exclamation marks.
- Numbers under ten are words in a sentence: three miles an hour, seven miles, two ends.

**Recommendation.** The game slants Cabin Regular for the tagline, because no italic of it is loaded in Unity. Print and marketing in this kit use Cabin's own italic, which is drawn and reads better. It is under the same licence, and the two weights used here are in `fonts/` as web fonts, with the licence beside them. The game can keep its slant, or take the italic the same way it holds the other faces.

## 6. The picture

The picture is a print. It has seven tones, one disc of light, and flat shapes that get paler with distance. The title screen's backdrop is the pattern for all of it.

![The picture without words](keyart/locked-key-art-16x9-no-words.jpg)

1. **One disc of light.** There is one light in a picture and it is a plain disc. It sits on the side away from the words. Nothing else is as bright.
2. **The silhouette.** What the chapter is about stands against the light, in the two darkest tones, with no outline and no detail inside it except a lit doorway.
3. **The waterline.** It is level and three tenths of the way up. Everything under it is a mirror, darker than what it mirrors, broken into streaks.
4. **The obstruction.** It is nearer than anything else, it runs off the picture, and it is almost black. It is what the chapter has to get past.
5. **The words' side.** The left of the picture is darkened by 45% so that words can sit on it. The name goes here and nowhere else.
6. **The far bank.** Flat layers, each paler and redder than the one in front. A hedge, two poplars, a telegraph line. No detail.
7. **The print.** A fine grain, paper fibres, and corners darker than the middle. It is laid over the finished picture, words and all.

| Do | Do not |
| --- | --- |
| Use the seven tones of the hour, and only those | Show Granger's face, or anyone's eyes |
| Keep shapes flat. A gradient belongs to the sky and the disc | Show the rifle assembled. It is in three pieces, hidden, and the world never sees it |
| Keep nine tenths of the picture dark | Show a shot, a flash, blood or a body. The violence is short and it costs, and it is not the advertisement |
| Show people as silhouettes, from behind or far off | Draw a pleasure boat, a wide barge, or anything painted for a holiday |
| Draw the boat as she is: a narrow working motor, with her counter, cabin, chimney and water can, and a steerer in a cap | Add a second light, a lens flare, a glow or a drop shadow |
| Leave something out. A picture shows the place and the trouble, never the deed | Use a photograph. If one must be used, print it in the seven tones |

**One picture, every shape.** The title picture is drawn by a formula, so it can be framed for any shape and printed at any size without stretching. Every image in this kit is the same scene, framed again.

## 7. Print and pencil

The brand speaks in two registers. **The print says what the world says. The pencil says what Granger knows.**

It is the oldest thing in the identity. On the title screen the name is printed and the chapter is written beside it by hand. The same pairing works on a poster, a store page, a trailer card and a box: a printed statement, and a few pencilled words that know better.

<img src="promo/promo-closed-notice-4x5.jpg" alt="A printed notice that the junction is closed, with a pencilled note: Same at Fazeley." width="360"> <img src="promo/promo-heat-notice-4x5.jpg" alt="A printed notice of the four levels of heat, with pencilled notes" width="360">

| The print | The pencil |
| --- | --- |
| League Gothic, Stardos Stencil and Cabin | Caveat SemiBold, turned between 2° and 6° anticlockwise |
| On paper it is pencil black, with oxblood for the name or one display line | Pencil on paper, paper on dark |
| On a picture it is sunset for the headline and ink for the rest | A few words, lower case where he would write it so, with one unsteady underline at most |
| It states. It is the company, the police, the rule, the notice | One pencilled thing to a piece, or one to a printed row |
| | Never the legal line, the price, the date of release or anything in the interface |

## 8. Voice

The brand talks the way Granger does. It says little, it says it plainly, and it leaves the reader to work out the rest.

- **Say what can be seen.** A place, a year, a number, a thing. *Seven miles of canal.* The copy gives the facts and stops. What they add up to is the reader's to feel.
- **Short sentences that close.** One fact to a sentence, and a full stop. Three plain things in a row do more than one adjective. There are no exclamation marks anywhere in the brand.
- **Name the work sideways.** A job. The work. What he was paid for. The violence is short and it costs, and the copy never dwells on it or sells it.
- **Never boast.** No superlatives and no promises of scale. The claim is made by a fact that is funny because it is true: *an open world you cross at three miles an hour.*
- **Stay in 1938.** Story copy uses no word a working man would not have used that year, and no word from the trade of making games.
- **Leave something out.** Every line stops one step short of the point. The title does it first: you can wade it, and you cannot see the bottom.

**The words of the water.**

| Say | In place of | Because |
| --- | --- | --- |
| The cut | The canal, said by anyone in the world | Nobody who lives on it says canal. The pitch may say canal once, to tell a stranger where they are, and the logline does |
| A boat, a working boat, a motor, a butty | A barge, a narrowboat | A barge is a wide boat on a river. Narrowboat is a later word, for holidays. It is allowed once in a store description and in tags, because it is the word a stranger searches for |
| A Number One | An owner, a skipper, a captain | A boatman who owns his own boat |
| The pound | A level, a stretch, a zone | The water between two locks. *Locked* is one pound, seven miles long |
| The planks, the chain | A barrier, a blockade, a wall | What the company has dropped across the water |
| A long gun, the rifle | A sniper rifle, a weapon | The word sniper was not used in front of him, and the brand does not use it either |
| A job, the work | A mission, a contract, a hit | He would tell you he takes the work for the money |
| Heat, who knows | A wanted level, stars | Its four levels have names: Talk, Watch, Bridge, Hunt |
| Granger | Arthur, the sniper, the assassin, the hero | Surname only, the way a foreman would say it |
| *Sparrow* | The narrowboat, the vessel, the ship | She has a name and it is set in italic. She is a 1912 Josher motor |
| A chapter | An episode, a season, a sequel | The series is one story told in chapters, and each chapter closes its own case |

**Lines.** The first is the series line. The rest are for headlines, trailer cards and posts. All but two are the game's own sentences, taken from the README and the story bible, so the marketing and the game say the same thing.

| Line | Use |
| --- | --- |
| You can wade it. You cannot see the bottom. | The series line. It sits under the name on every title, in Cabin Italic |
| An open world at three miles an hour. | The genre line, for someone who has never heard of the game |
| Seven miles. Two ends. Both shut. | *Locked*'s own line. Each chapter gets one, made of its ground and its obstruction |
| Nobody escapes on a canal. | The first rule of the water. Use it wherever a chase would be promised by another game |
| Heat is who knows. | The system in four words. It never drops by outrunning anyone |
| Everything you do is remembered. | The third rule. Good over a picture of the bank with nobody on it |
| The boat is the freedom and the boat is the problem. | The second rule. For anything about *Sparrow* herself |
| A long gun is a social problem. | The fourth rule. The only line that mentions the gun, and it does so as a nuisance |

**What kind of game it is.** In print the brand calls it an open-world crime game, set on the English canals in 1938. People will reach for a comparison with the best-known open-world crime series, and that is welcome. The brand lets them make it. It never names another game, and it never borrows another game's lettering, layout or look.

**Copy to lift.**

One line:

> 1938. Seven miles of canal. One man, one boat, one long gun, and a strike that has locked the water shut.

Short, for a store's summary (281 characters):

> An open-world crime game at three miles an hour. It is 1938, the lock-keepers have walked out, and seven miles of canal are chained shut at both ends. You are Granger, with one old working boat and one long gun, and everything you do is remembered by somebody standing on the bank.

Long, for a store page or a press sheet:

> The lock-keepers have walked out. Pounds are draining across the county, so the company has dropped the planks and chained the junctions to hold what water is left. Between Huddlesford and Fazeley the cut has no locks, which makes it the only deep water for thirty miles, and the only place still moving.
>
> You are Granger. You live on *Sparrow*, an old working boat, and you keep moving. Sometimes there is a job. You tie the boat up somewhere quiet, walk into a town, find a high place, and do what you were paid for.
>
> Nobody escapes on a canal. There are two directions and three miles an hour, so the heat is who knows. A word travels along the towpath at boat speed, pub to pub, family to family. It is a sandbox with two ends, and both of them are shut.

**Writing the name.**

- The series is **Shallow Water**, two words, each with a capital.
- A chapter follows a colon: *Shallow Water: Locked*. On its own it is *Locked*.
- Titles and the boat's name are in italic in running text. Nothing else is.
- It is never ShallowWater, SW or SHALLOW WATER in a sentence. The capitals belong to the logo.
- A chapter is named for its water or its ground, in one to three words. Until those are known it has a number, as the story bible says.

## 9. Interface

The title speaks in the dusk. The HUD in play speaks in the kit. `docs/design/brand.md` is the full sheet: every token with what it is for and never for, the pieces every screen shares, spacing, radius and motion. This is the short of it.

| Matter | The title | The HUD in play |
| --- | --- | --- |
| Family of colour | The dusk, over the painted picture | The kit, over the world |
| Accent | `--sunset`, with one `--ember` mark | `--brass`. `--signal-red` means astern and nothing else |
| Voice | League Gothic | Cabin, with stencil for a label and an order |
| Margin | 132 units | 27 units |
| Surfaces | None. Words sit on the picture | Oilskin cards and pills, paper for the job label and the book |

- Oilskin is what the game tells the player. Paper is what Granger wrote or was handed.
- Nothing casts a shadow. Surfaces are told apart by tone, and an oilskin surface by its lit top edge.
- There is one accent to a view. A second one means something has been decorated.
- Sunset never appears in play, and brass never appears on the title.

## 10. Key art and store

One finished picture, framed for every place it has to go.

| File | Pixels | What it is |
| --- | --- | --- |
| `keyart/locked-key-art-16x9.jpg` | 3840 × 2160 | Key art: the title screen's own arrangement, a fifth larger |
| `keyart/locked-key-art-16x9-no-words.jpg` | 3840 × 2160 | The same picture without words |
| `keyart/locked-poster-2x3.jpg` | 2400 × 3600 | The poster |
| `social/social-link-card-1200x630.jpg` | 1200 × 630 | What shows when the game's page is pasted into a message |
| `social/social-video-thumbnail-1280x720.jpg` | 1280 × 720 | A video's thumbnail |
| `social/social-banner-1500x500.jpg` | 1500 × 500 | A channel banner. It carries the series name, so it does not change with the chapter |

<img src="keyart/locked-poster-2x3.jpg" alt="The poster" width="300">

**Placing the name.**

- The name goes on the dark side, which is the left, or above the light where the picture is tall. It never crosses the disc.
- The margin is 132 units, where a unit is a 1080th of the shorter side. At 16:9 that is about an eighth of the height.
- The line above the name, the name and the tagline stack in that order and range left on one edge.
- In a small frame the tagline goes first, then the line above, then the chapter. The name is last to go.
- The chain stays in the frame. If a frame loses it, the picture is of a sunset and nothing more.

**Steam.** Eight assets are made, at the sizes Steamworks asked for when this kit was written in December 2026. Steam allows no words on a capsule but the game's name, so the capsules carry the lockup and nothing else.

| Asset | Pixels | What it carries | File in `store/` |
| --- | --- | --- | --- |
| Header capsule | 920 × 430 | The name | `steam-header-capsule-920x430.jpg` |
| Small capsule | 462 × 174 | The name, as large as it goes. Steam also shows this one at 184 × 69 and 120 × 45 | `steam-small-capsule-462x174.jpg` |
| Main capsule | 1232 × 706 | The name | `steam-main-capsule-1232x706.jpg` |
| Vertical capsule | 748 × 896 | The name, above the light | `steam-vertical-capsule-748x896.jpg` |
| Library capsule | 600 × 900 | The name, above the light | `steam-library-capsule-600x900.jpg` |
| Library hero | 3840 × 1240 | No words. Steam crops it as its window changes, so the boat and the bridge hole are in the middle | `steam-library-hero-3840x1240.jpg` |
| Library logo | 1280 wide | The lockup alone, on nothing | `steam-library-logo-1280.png` |
| Page background | 1438 × 810 | No words. The picture is darkened by 42% so the page's own text reads over it | `steam-page-background-1438x810.jpg` |
| Library header | 920 × 430 | Steam uses the header capsule when none is set | `steam-header-capsule-920x430.jpg` |
| Screenshots | 1920 × 1080 or larger | At least five, all of real play. Key art is never a screenshot | Taken from the game |

Sizes and rules are from Steamworks' own pages on [store assets](https://partner.steamgames.com/doc/store/assets/standard) and [library assets](https://partner.steamgames.com/doc/store/assets/libraryassets). Steam changes them from time to time, so they are worth one look before an upload.

**Every other shop.** Other shops and consoles ask for the same five shapes at sizes of their own. Start from the file with the nearest shape, and read that shop's current specification before exporting. Only Steam's sizes were checked for this kit.

| Shape | Used for | Start from |
| --- | --- | --- |
| 16:9 | Key art, a trailer's poster frame, a console store's banner | `keyart/locked-key-art-16x9-no-words.jpg` |
| 2:3 | A poster, a box front, a portrait store tile | `keyart/locked-poster-2x3.jpg` |
| 1:1 | An avatar, a feed post, a square store tile | The four rule cards in `promo/` |
| 4:5 | A portrait feed post, a printed notice | The two notices in `promo/` |
| 3:1 | A channel banner, a page header | `social/social-banner-1500x500.jpg` |

## 11. Promotional images

Nine finished images, ready to post. They sell an open-world crime game in Shallow Water's own terms: the map, the rules, the heat, and the two shut ends. There is an open world, a map with edges, a crime, and a level of heat that rises. All of it is said in the print of a canal company and the pencil of one boatman.

![An open world at three miles an hour. Two ends, and both of them shut.](promo/promo-open-world-16x9.jpg)

| File in `promo/` | Pixels | Printed | Pencilled |
| --- | --- | --- | --- |
| `promo-open-world-16x9.jpg` | 3840 × 2160 | An open world at three miles an hour. | Two ends, and both of them shut. |
| `promo-rule-1-nobody-escapes-1x1.jpg` | 2160 × 2160 | Nobody escapes on a canal. | Two directions and three miles an hour. |
| `promo-rule-2-the-boat-1x1.jpg` | 2160 × 2160 | The boat is the freedom and the boat is the problem. | Diesel is money, and money is the job you did not want. |
| `promo-rule-3-remembered-1x1.jpg` | 2160 × 2160 | Everything you do is remembered. | By somebody standing on the bank. |
| `promo-rule-4-long-gun-1x1.jpg` | 2160 × 2160 | A long gun is a social problem. | In pieces, hidden. He walks the towpath like any other man. |
| `promo-heat-notice-4x5.jpg` | 2160 × 2700 | Heat is who knows. Talk, Watch, Bridge, Hunt. | How word really travels, level by level |
| `promo-closed-notice-4x5.jpg` | 2160 × 2700 | Notice. This junction is closed to all traffic until further notice. | Same at Fazeley. |
| `promo-seven-miles-16x9.jpg` | 3840 × 2160 | Seven miles. Two ends. Both shut. The pound as a strip map, with seven places | Chained, at each end |
| `promo-series-seven-hours-16x9.jpg` | 3840 × 2160 | One story, seven chapters, 1938 to 1958 | The chapters' names |

<img src="promo/promo-rule-1-nobody-escapes-1x1.jpg" alt="Rule 1" width="200"> <img src="promo/promo-rule-2-the-boat-1x1.jpg" alt="Rule 2" width="200"> <img src="promo/promo-rule-3-remembered-1x1.jpg" alt="Rule 3" width="200"> <img src="promo/promo-rule-4-long-gun-1x1.jpg" alt="Rule 4" width="200">

![The pound as a strip map: seven miles, two ends, both shut](promo/promo-seven-miles-16x9.jpg)

**Making the next one.**

1. **Choose the frame.** Take the picture without words and frame it so the light is on one side and there is dark for the words on the other.
2. **Print one statement.** League Gothic capitals in sunset, ranged left, ending in a full stop. Take it from the game's own sentences where one will do.
3. **Pencil one answer.** Caveat in paper, turned a few degrees, under the statement. It says the plain fact the statement was hiding.
4. **Sign it small.** The lockup in line, in a corner on the dark side, with capitals no smaller than 14 px.
5. **Print over everything.** Grain, fibres and darker corners go on last, over the words as well as the picture.
6. **Check what is not there.** No face, no assembled rifle, no shot, no second light, no other game's name.

## 12. The series

Seven chapters, one story, twenty years. The brand is built so that a new chapter changes three things and leaves the rest alone.

<picture><source media="(prefers-color-scheme: dark)" srcset="logo/svg/shallow-water-the-grand-union-stacked-dusk.svg"><img src="logo/svg/shallow-water-the-grand-union-stacked-print.svg" alt="Shallow Water: The Grand Union" width="260"></picture> <picture><source media="(prefers-color-scheme: dark)" srcset="logo/svg/shallow-water-the-tidal-thames-stacked-dusk.svg"><img src="logo/svg/shallow-water-the-tidal-thames-stacked-print.svg" alt="Shallow Water: The Tidal Thames" width="260"></picture> <picture><source media="(prefers-color-scheme: dark)" srcset="logo/svg/shallow-water-4-stacked-dusk.svg"><img src="logo/svg/shallow-water-4-stacked-print.svg" alt="Shallow Water 4" width="230"></picture>

| Chapter | Title | Years | The hour | The silhouette | The obstruction |
| --- | --- | --- | --- | --- | --- |
| Demo | *Locked* | Autumn 1938 | Dusk | A hump bridge, with *Sparrow* in the bridge hole | The chain |
| 2 | *The Grand Union* | 1938 to 1939 | Gaslight | Suggested: a flight of locks climbing to a town's chimneys | Suggested: a lock gate, shut |
| 3 | *The Tidal Thames* | 1939 | Night tide | Suggested: a ship's side and dock cranes, with Westminster far off | Suggested: the tide, gone out from under her |
| 4 | Shallow Water 4 | 1940 to 1945 | Blackout | When its ground is known | When its ground is known |
| 5 | Shallow Water 5 | 1945 to 1950 | The grey hour | When its ground is known | When its ground is known |
| 6 | Shallow Water 6 | 1950 to 1955 | Red sky | When its ground is known | When its ground is known |
| 7 | Shallow Water 7 | 1955 to 1958 | Morning | When its ground is known | When its ground is known |

The titles, years and ground are the story bible's. The hours are this kit's proposal. For chapters 2 and 3 the silhouette and the obstruction are suggestions drawn from their ground, to be settled when each chapter is planned. For the rest they wait, as the names do, until the water and the ground are known.

| A new chapter needs | It never changes |
| --- | --- |
| Its name, or its number, written in the notch | The drawing of the name |
| Its hour: seven tones in the seven roles, proved by printing the *Locked* picture in them | The five typefaces and what each is for |
| Its silhouette against the light | The waterline, the words' side and the print |
| Its obstruction, nearest of all | The kit: the HUD is oilskin, brass and paper in every chapter, because he carries the same things |
| The line above the name: its ground, its season and its year | The series line under the name |
| One line of its own, and one pencilled answer to it | |

## 13. Rules and files

**Ten rules.**

1. **The name is drawn, never typed.** Use the files. Typing it in League Gothic gets the spacing and the notch wrong.
2. **The chapter is in Granger's hand.** In the notch, turned 5°, and never in type.
3. **One light, and the words on the other side.** A picture has one disc. The name sits on the dark.
4. **Seven tones to an hour.** Nine parts of a picture are dark.
5. **Five typefaces, one voice each.** Gothic for the title, stencil for a stamp, Caveat for his hand, Cabin for reading, Josefin for figures.
6. **Print states. Pencil knows.** One pencilled thing to a piece.
7. **Nothing casts a shadow.** Nothing is outlined, and nothing glows but the light.
8. **Granger is a silhouette.** No face, no assembled rifle, no shot, no body.
9. **The world says the cut.** Nobody says barge, and nobody says sniper.
10. **A colour is stated once.** In `Brand.uss`. Everything else reads it, and a look the brand does not yet name is added there first.

**The files.**

| Folder | Holds | As |
| --- | --- | --- |
| `logo/svg/` | The lockups: series and four chapters, stacked and in line. The emblem as a square icon at three levels of detail and as a one-ink stencil | SVG, with the letters as outlines |
| `logo/png/` | The series and *Locked* lockups in the four colourways, and the stencil in four inks | PNG on a transparent ground, 2400 px wide for a lockup |
| `logo/icon/` | The square icon from 16 to 1024 px, and a favicon | PNG and ICO |
| `keyart/` | Key art at 16:9 with and without words, and the poster at 2:3 | JPEG |
| `store/` | The eight Steam assets | JPEG, and PNG for the library logo |
| `social/` | The link card, the banner and the video thumbnail | JPEG |
| `promo/` | The nine promotional images | JPEG |
| `fonts/` | Cabin Italic, the one face the game does not already hold | WOFF2, with its licence |

**Whose it is.** Every image in this kit was drawn in code that Claude wrote, from the game's own tokens and the title picture's own formula. No image-generating model and no stock picture was used. The five typefaces are under the SIL Open Font Licence, which allows them in a logo and in a product that is sold.

**How it was made.** Claude wrote a Python port of the title's painted backdrop, which drew the picture at each shape, and set the lockups from the fonts' own outlines. That generator is not in this repository, because it is not written to the standard the repository's audit holds code to. It is kept in the project's library, under `brand/source/`.

**Still to decide.** Four things in this kit go further than what the game already had. Each can be taken or left without touching the rest.

1. **The emblem.** The square icon and the one-ink stencil are new. If accepted, the icon becomes the game's app icon and favicon.
2. **The hours.** One night across seven chapters, with a palette for each. Only dusk exists in the game. The other six are working palettes.
3. **Oxblood on paper.** Oxblood was for painted pictures only. This kit also prints the name and one display line in it on paper.
4. **Cabin's own italic.** For the tagline in print and marketing, in place of the slanted Regular the game uses.
