# How the pound is drawn

Nothing in the scene is a texture file. The shapes come from the plain C# in `Assets/Game`, and the Unity layer gives every surface a look: a shader in `Assets/Unity/Resources/Shaders` that draws its detail from where it is in the world, so the same look holds from the helm to the far bank and a new surface needs no artwork.

## From a surface to a look

Every shape the game builds is filed under a `Surface` (`Assets/Game/Shapes/Surface.cs`): grass, towpath, coping, water, brick wall, slate roof, hull, cabin and the rest. `Assets/Unity/Looks/SurfaceLooks.cs` gives each surface its look, in one table, and `Finishes.For(surface)` makes that material once and shares it.

| Look | Draws | Used for |
| --- | --- | --- |
| Weathered | colour, worn patches, grain and soot | grass, banks, dirt towpath, tar, gravel, timber, iron, the leaf litter under the woods, and on the boat the deck, cloths, roof, tarnished brass and ironwork; at the farm the straw and thatch of the ricks, the farmer's tweed and corduroy, the rook rifle's walnut and blued steel, and the feathers, beaks and fur of the quarry |
| Stone | laid stones with mortar between | coping, setts on the paved towpath, kerbs, flagstones |
| Brick | Flemish bond in lime mortar with burnt headers, a blue-brick plinth, soot streaks and damp at the foot; limewash flaking off the brick with a tarred plinth; rubbed bricks on end for arches | house walls, gables, reveals, chimney stacks, window arches, the lock chamber |
| Slate | lapped courses with moss and lichen near the eaves: Welsh slate, or the smaller cambered Staffordshire plain tiles | house roofs, outshuts, dormers and tile-hung dormer cheeks |
| Window | box frames and sashes, two-over-two, six-over-six, cottage casements or four panes, in cream, white lead, Brunswick green or brown; old wavy glass, net curtains downstairs and curtains drawn back upstairs | every window, set back in its reveal |
| Door | four- and six-panel doors with a fanlight, or a ledged plank door with strap hinges; knob, letterbox and worn paint | every front and back door |
| Hedge | leaf clumps, autumn turning and haws | hedgerows and garden hedges |
| Foliage | leaf cards turned to face the eye, each a cluster of oak, ash, birch, hazel, alder or willow leaves or pine needle tufts, each tree its own way into autumn, with light through the leaves and a breeze in them | the crowns of every tree and hazel in the woods, and of the alder and willow at the water |
| Reeds | cards that turn to face the eye about their foot, each a tuft drawn stem by stem: common reed gone to straw with its flag leaves and purple-brown plumes, reedmace with its strap leaves and dark seed heads, sedge in arching tussocks, soft rush in stiff dark tufts; gusts rolling down the bed and light through the leaves | the reed, reedmace and sedge of the offside margin, and the sedge and rush along the towpath's edge |
| Bark | furrowed oak, netted ash, white birch with its black foot and lenticels, pine plates turning orange up the trunk, dark fissured alder, deep-ridged willow, lichen and moss at the foot | the trunks and limbs of every tree |
| Paintwork | faded panels and coach lines, SPARROW signwritten with roses, roses and castles, diamonds, all under soot, streaks and chipped paint | *Sparrow*'s cabin sides, back doors, cratch, deck board and Buckby cans |
| Hull Plates | riveted iron plates lapped in strakes, tar, coal dust, rust streaks, scrapes and weed at the waterline | *Sparrow*'s hull |
| Rope | laid strands, or hair | cloth strings, Turk's heads, the mop, the fender and coiled line, the horse tail |
| Smoke | puffs that rise, grow, drift and fade, left behind as the boat moves | the stove chimney, and the Bolinder's exhaust at one puff a second |
| Railway | ballast, sleepers and rails | all three railways |
| Crops | worked from each field's own direction: pasture with tussocks, the old ridge and furrow of the open fields, rushy water meadow, clover ley, wheat, barley and oat stubble in drilled rows, horse-ploughed furrow slices with the open furrows between the lands, winter wheat just drilled, mangolds, swedes, sugar beet and kale in rows of plants with some rows lifted and heaped, potato ridges half lifted, the rough grass and fallen leaves at the hedge foot, and the trodden dirt of a footpath | every field within a mile of the canal, its headland, its hedge foot and its footpath |
| Fields | a patchwork of pasture, stubble and plough with hedgerow lines | the countryside beyond the farmland, under everything |
| Water | ripples, the sky and its clouds reflected, and laid over them the far bank, the woods, the houses and *Sparrow* herself mirrored in the cut and broken up by the ripples and her wash; without the mirror, the banks darkening the edges; silt, fallen leaves, and *Sparrow*'s bow wave, her wake along the path she took, the prop wash and churned silt, and her wash breaking on the banks | the canal, the canals beyond the pound, the Tame |
| Sky | the sky gradient, sun, glow and a low, nearly unbroken deck of drifting cloud: grey by day, the poster's red and orange at dusk | the skybox |
| Drizzle | thin grey streaks falling on the wind in a box of air round the eye, fading near and far | the weather, everywhere the camera goes |
| Grade | exposure, a faint sepia warmth, muted colour, tone curve and a heavy vignette | the finished picture |
| Title Backdrop | a canal at dusk as a printed poster: the low sun and its glow, bars of cloud drifting, the far ridge and woods, a telegraph line, the hump of a bridge with *Sparrow* and her steerer under its arch and her smoke rising, all of it mirrored in moving water, a chain across the cut, and paper grain over the whole | the title screen, behind the menu |

The stone sills, steps and lintels take the Stone look, ridge tiles and chimney pots the Weathered look as terracotta, and fascias, bargeboards and door hoods as timber.

The colours are named in the palettes beside the looks (`CountryPalette`, `RoadPalette`, `StonePalette`, `BuildingPalette`, `BoatPalette`, `WaterPalette`, `SkyPalette`), written as they would be picked, and turned into linear light by Unity. The Title Backdrop is the one look that takes its colours from the interface instead: `DuskLook` hands it the seven dusk tones of the brand (`docs/design/brand.md`) from `Brand.uss`, so the painted picture and the lettering over it cannot drift apart. It is drawn by `TitleBackdrop` on the camera, with no scene behind it, from the `Title*.cginc` files: sky, bank and wood, bridge, boat, water, chain and print.

## The weather

October 1938 is a dreary month in a rough, grim year, and the weather says so. The day sky is a low overcast (`SkyDome` covers four fifths of it in cloud) over flat, weak sunlight with soft shadows, and a damp brown-grey haze closes the distance (`Daylight`), so a village a mile off is a shape and not a picture. Dusk turns the horizon and the underside of the cloud the red and orange of the poster (`SkyPalette`). A fine drizzle falls round the camera all day (`Drizzle`, `DrizzleLook`, `Drizzle.shader`): one mesh of streaks that the shader places, falls and wraps through a box of air round the eye, so it costs one draw. The grade mutes the colour and darkens the edges of the picture (`GradeLook`).

## The houses

The villages are the houses of 1938 as Hopwas, Whittington and Fazeley had them: brick terraces of the 1870s to 1890s, older low cottages, and the odd double-fronted Georgian house, all weathered by fifty years and more of coal smoke. Nothing about them is a new build. The shapes are plain C# in `Assets/Game/Houses`:

- The map gives rows, not houses (`tools/map/rows.py`): each block on the 1900 sheet becomes a row, or two back to back, fronting the nearest road or water. `Row` reads the street front from the row's first side.
- `RowPlan` splits each row into runs built at different times, and `Street` gives each row its character: mostly terraces, mostly cottages, or a mix. A run is two to six terraced houses, one to three cottages, or a Georgian house standing alone; runs abut or stand apart with an entry between, and each has its own eaves height, so the roofline steps along the street.
- `VictorianTerrace`, `OldCottage` and `GeorgianHouse` are the three styles. Each says how wide its houses are, how high its eaves and how steep its roof, what its walls and roof are made of, and where its doors and windows go, front and back (`TerraceFront`, `TerraceBack`, `CottageFront`, `CottageBack`, `GeorgianElevations`). Terrace doors pair up at the party walls, with a landing window over each; cottages have casements, gabled dormers breaking the eaves on a tiled roof, limewash, bargeboards and finials; a Georgian house is three bays round a fanlit door under a hood, with stone lintels and keystones, under a hipped roof when it stands alone.
- `RunWalls` pierces each wall with real openings (`PiercedWall`): the window or door is set back in a brick reveal (`Recess`), on a stone sill or step (`Dressings`), under a cambered brick arch, a soldier course or a stone lintel with a keystone (`Lintels`).
- `GabledRoof` and `HippedRoof` lay slate or tiles over a soffit, with a fascia, a cast-iron gutter and ridge tiles, and verge boards where a gable stands free (`RoofEdges`, `Gutters`, `RidgeTiles`). `Stacks` stands a chimney on every party wall and free gable, with oversailing courses (`StackCap`) and a row of pots, no two alike (`ChimneyPots`); `Downpipes` brings the gutters down every second house.
- Behind a terraced house is its outshut, a scullery under a lean-to roof, paired with its neighbour's (`OutshutShapes`, `LeanToRoof`); cottages may have a full-width one. `DormerShapes` and `DormerRoof` build the dormers and `DoorHood` the hoods.
- `RunFootings` gives the walker the ground each house actually stands on, so the entries between runs can be walked through.
- The one-inch sheet drops most small buildings and draws none in Tamworth, Kettlebrook or Wilnecote, so the map tool also lines every road through a village outline with rows on both sides (`tools/map/street_frontage.py`): a town's frontage built up nearly end to end, a village's broken by gardens and paddocks.
- The old inns stand where they stood in 1938 (`docs/map/traced/inns.json`, researched in `docs/map/inns-of-1938.md`): the Plough at Huddlesford, the Swan, the Dog and the Bell at Whittington, the Red Lion and the Chequers at Hopwas bridge, the Three Tuns and the Plough and Harrow at Fazeley, the Park Inn at Kettlebrook and the Anchor at Glascote. Each line of that file gives an inn its own walls, roof, frontage and eaves, and `InnHouse` builds the three-bay house from them. A timber post at its corner carries the hanging board with the inn's picture painted on both faces (`InnSign`), and a black name board over the door carries its name in cream block capitals between gold lines (`InnNameBoard`). The pictures and the lettering are drawn in `docs/art/signs` and painted by `python3 -m tools.signs` into `inn-signs.json` as coats of sign paint, six enamels in all, which `BoardPainting` lays a few millimetres proud of the board; `docs/art/inn-signs.png` shows every board as the game paints it. Behind each inn where the ground is clear is a walled yard with a gateway and a low brick stable range across the back (`InnYard`, `StableRange`). `Inns` raises them and `InnsLayer` puts them in the scene.

## The rivers

The Tame, the Anker, the brooks and the mill streams are shaped in plain C# in `Assets/Game/Rivers` and laid by `RiversLayer`. Each is a line in the `river` layer with its kind (`river`, `brook` or `millstream`) and its width in metres on a straight reach, traced mouth first, so a line runs upstream and the water flows towards its start.

- **How the Tame lay in 1938.** It is built as an unembanked lowland river cut into its own meadow. No source found so far shows flood banks on this reach before the war, and the 1900 sheet draws none; a dated photograph would settle it. The terrain survey puts its water about a metre below its meadow nearly all the way and six to twelve metres below the pound. October 1938 in the story is a low river, so the water lies 1.2 metres below the meadow and the shoals stand dry. Every river height is in `RiverHeights`, measured down from the meadow at the bank, so when the ground follows the land the river hangs off it. Until then the meadow is the flat ground and the Tame is only that 1.2 metres below it, not yet the valley below the cut.
- **The section.** `RiverSection` builds the channel across each station: on the outside of a bend the water scours a steep cut bank, on the inside a shoal of silt and gravel shelves up to a gentle grass bank, and a straight reach has a mud margin and a plain bank. `Meanders` reads the bends from the line, and the banks wander in and out by a fifth of the width, so no two reaches are the same width.
- **Where waters meet.** `RiverSystem` stops each brook at the bank of the river it joins, lets its water fall to the river's level over its last forty metres, and opens the river's bank across its mouth.
- **The opening in the ground.** The ground is flat sheets, so nothing below it would show. The channels are drawn first, then `GroundOpening.shader` writes only depth across each channel from bank top to bank top, just above the ground, and the ground drawn after it is left out there. Roads and the railway are higher than the opening, so they still cross. Anything else that stands below the meadow inside a channel has to take its finish from `RiverFinishes`, or the opening hides it.
- **The water.** `River.shader` runs the ripples, the fallen leaves and the Tame's scum downstream in the river's own coordinates, slower by the banks. The Tame is dark and foul, as it was below Birmingham (by 1945 it could support no life at all); the brooks run clearer over gravel. The cut keeps `Water.shader` and stays still.
- Fields, hedges, roadside hedges and houses keep clear of every channel, woodland trees are left out of them, and Askew cannot walk into the rivers or the mill streams. He steps straight across a brook.

### What crosses and lines the rivers

- **Culverts.** Where a brook passes under the canal, a road or the railway, `Culverts` cuts its reach in two and `Headwall` closes each cut end with a brick wall: a segmental arch at the water, a ring of voussoirs, a dark bore behind and a low parapet with a coping. No channel and no opening in the ground lies under the covering. Rivers and mill streams are left whole for the bridges.
- **Footbridges.** `Footbridges` puts a plank bridge wherever a footpath line from the field plan crosses a brook: three planks on two bearers, level with the turf, a handrail and knee rail upstream, and a trestle in the middle when the deck is over five metres.
- **Walking.** A brook now stops Askew (`BrookBarriers`), except at a footbridge and under a culvert's covering.
- **Reeds and trees.** A `RiverBank` is a waterside like the canal's offside, so the same reed, reedmace, sedge, alder and willow grow along it. Reeds keep off the bank the stream cuts and off a confluence; a brook carries sedge alone; trees stand behind the bank top, and a tree line grows only on the stretches the cattle are kept off, so the grazed meadow bank is mostly bare.

Everything here that lies below the meadow, the reeds included, is drawn with `RiverFinishes`.

## The railways

Three railways are on the map, and `Assets/Game/Railways` builds each the same way from its line in `railway.json`. A line may carry `levels`, the height of its rails above the natural ground beside them at every point; one that carries none runs on the ground. Only the Birmingham to Derby line has them so far (`docs/map/README.md`, "The railway's banks and cuttings").

- `Railway` is the line with its levels. `TrackBed` holds every figure of the cross-section: two tracks 3.4 metres apart, ballast 0.3 metres deep, a cinder cess to 4.5 metres from the middle, and banks battered at one and a half to one. `TrackSection` and `Formation` sweep that section along the line every ten metres. `Railway.shader` still draws the sleepers and rails, once for each track.
- Where the rails stand above the ground the bank is grass down to its toe. Where they run below it the cutting is built the way the rivers are: its track and slopes are drawn before the ground, and an opening from lip to lip (`RiverFinishes`) leaves the ground out above them. `RailwayShapes` keeps the two apart as `Raised` and `Sunk`.
- `CrossingFinder` finds every road, canal, river and other railway the line meets, with the angle it meets it at. `RailwayWorks` decides what is built there from the level alone: three metres or more above the ground and the railway is carried over on an `Arcade`; three metres or more below a road and the road is carried over on an `Overbridge`; anything between is a level crossing and nothing is built.
- An `Arcade` is one or more openings between piers, with jambs, a soffit, flanks, wing walls in line with the abutment, a string course and parapets with stone copings. A road goes through a brick arch with a ring of voussoirs; water or another railway is crossed on a flat iron girder span. The abutments stand parallel to what passes beneath, so a skew crossing gets a skew span.
- A `Viaduct` is an arcade between two named ends, filled with thirty-foot arches on six-foot piers, with a skew arch wherever a road passes beneath it.
- An `Overbridge` is a segmental brick arch over both tracks, skewed to the road, with its spandrels filling the cutting from slope to slope and parapets along the road.
- A brook that passes under a railway is culverted from one foot of the bank to the other, or one lip of the cutting to the other (`RailwayCoverings`), so its headwalls stand clear of the earthwork.
- The piers' footings go three metres below the ground and are drawn with the cuttings, so a pier standing in a river's channel reaches its bed.

Built on the Birmingham to Derby line, north to south: the bridge carrying the Coton to Amington road over the Wigginton cutting, the girder span over the Trent Valley line at Tamworth station, Bolebridge viaduct (nineteen arches over the Anker and the Glascote road), the girder span over the cut at Kettlebrook, and Watling Street's bridge over the cutting at Wilnecote.

Not built yet: the stations at Tamworth and Wilnecote, the signal boxes and signals, the lineside fences and telegraph, the goods yards and the Kettlebrook sidings, and any train. The other two railways run on the ground with the same double track and no bridges.

## The fields

The fields are the farmland of October 1938 within 1.5 kilometres of the pound, laid out in plain C# in `Assets/Game/Fields` and drawn by `FieldsLayer`. No field pattern survives on the one-inch sheet, so they are planted the way the enclosure landscape was made:

- `FarmBlocks` divides the land into farms of about 40 hectares round scattered steadings, and `FieldDivision` cuts each farm into fields of three to nine hectares along the farm's own grain, so neighbouring fields share a direction and a farm reads as one holding.
- `FieldsCutByLines` cuts a field in two wherever the canal, the Tame, a railway or a road runs through it straight enough, so no crop carries on across them; a road or the water is the field's edge there, with a grass margin and no hedge of its own.
- `Cropping` sows each field: mostly grass, as the Midlands were in the thirties (permanent pasture, old ridge and furrow, clover leys), then stubble from the harvest, autumn ploughing, winter wheat, and the roots of the time (mangolds, swedes, sugar beet for the factories, potatoes, kale). Fields within 260 metres of the Tame are water meadow and pasture.
- `FieldStrips` and `FieldShapes` build each field from its hedge inward: the rough grass of the hedge foot, a footpath where one runs, the headland where the plough team turned (worked along the hedge), then the body of the field worked along its length.
- Every farm boundary has a hedge, and three in five carry a public footpath, a narrow dusty dirt path along one side of the hedge, so a walker can cross the country from field to field without walking through the crops. `HedgeGaps` opens a gap with a stile wherever a footpath meets a hedge, and a gateway in most field hedges, with a five-bar gate shut or swung open, or left open (`Stile`, `FieldGate`).
- `HedgerowShapes` lays the hedges themselves: hawthorn, field hedges cut to about 1.6 metres and the older farm boundaries taller and ragged, stopping short of the roads, the water, the railway, the woods and the villages. `HedgerowTrees` stands open-grown oaks and some ash in them, closer together on the old farm boundaries, and the woods renderer draws them with the woods.

The ground sheet with the old patchwork drops a few centimetres below the fields and shows only beyond the farmland; M swaps the fields and the patchwork for the period map together.

## The works on the water

Three things close the pound, and each is built of what it was built of in 1938. They are plain C# like everything else, in `Assets/Game/Locks` and `Assets/Game/Obstructions`, measured from a `CutFrame` (`Assets/Game/Pound`): a place on a canal's centre line with the way ahead and the way across, so a wall or a gate is set out in metres ahead and metres from the centre line. `Baulk` (`Assets/Game/Shapes`) saws every squared timber, tapered or not, and the raking brick of the wing walls.

**Glascote bottom lock** (`LockShapes`) is a narrow lock at its true size: a chamber 2.2 metres wide and 22.4 between the gates, rising 2.08 metres, so the lockside stands 2.43 metres above the pound's water. Sparrow's limit is still `Pound.LockGatesAlong`, which is the lock's tail: the bottom gates hang 1.2 metres inside it, where their balance beams swing over the lockside and not over the water.

- `LockWalls` raises the brick chamber walls and the tail and head faces, with stone quoins at the tail corners, a nosed stone coping along the chamber and across both ends, setts on the lockside (`Lockside` says how far each side reaches and how much of it is paved) and grass beyond them on the offside.
- `LockBatter` grasses the slope down each side, `WingWall` rakes a brick wing wall with its coping down the slope at the offside tail and at both sides of the head, and `TowpathRamp` carries the towpath up beside the tail: sixteen metres of setts behind a stone edge on a brick wall that rises with it, following the pound's own curve.
- `BottomGates` hangs the pair of mitred gates and `TopGate` the single gate. `GateLeaf` is one leaf from its heel post to its head; `GateFrame` builds the heel and head posts, the upright sheeting board by board on the upstream face and the bars across the downstream face, closer together towards the bottom; `BalanceBeam` lays the tapered beam over the heel post with its iron strap and its end in white lead; `Footboard` hangs the plank a boatman crosses by on its two iron brackets.
- `PaddleGear` is the rack, the stand with its pinion, the square spindle a windlass fits and the rod down to the paddle. Each bottom gate carries one, and a ground paddle stands on a post either side of the top gate.
- `LockChamber` builds the cill under the top gate and the upper pound held behind it, with the company's stop-planks dropped across the head; `StrappingPosts` stands the rope-worn timber posts on the towpath side.

The chamber stands empty, at the pound's level, as an unattended lock does once its gates have leaked. The gates stay shut. `LockShapes.Footings` gives the walker the lock and its ramp as ground he cannot cross, because the walker's ground has no heights yet to climb them by.

**The Huddlesford stop-planks** (`StopNarrows`) lie in a narrows: two brick abutments under a stone coping that close the cut to 2.5 metres, with five oak planks (`StopPlank`) dropped between them, each with two iron staples to lift it by, and two spare planks left on bearers on the towpath side. The face of the narrows is `Pound.PlanksAlong`.

**The Fazeley chain** (`ChainAcross`) hangs 25 metres into the Birmingham and Fazeley between two cast-iron posts (`ChainPost`, each with an eye for the chain), sagging to 0.3 metres above the water along `ChainSag`. Every link is a link (`ChainLink`): an oval of iron bar, each turned a quarter to the one before, and the first is padlocked to the towpath-side post (`Padlock`).

In the Unity layer `GlascoteLock`, `HuddlesfordPlanks` and `FazeleyChain` only draw those shapes through `ShapeMeshes.BuildEach` and make them solid. Brick, stone, setts, timber and iron take the looks they have everywhere else; `Surface.WhiteLead` is the one new surface, the worn white paint of the beam ends.

## The farms and their barns

Every farm the 1900 sheet names stands as a farmstead on its own plot, sixty metres by fifty-two, with its front to the nearest road or water (`docs/map/farms-of-1938.md` says which details are from the records). `Assets/Game/Steadings` lays one out and `Assets/Game/Barns` builds what stands on it, in plain C# measured along a `Plot` like the houses.

- **The yard** (`YardLayout`, `SteadingPlan`) takes one of three plans. An L-plan has the threshing barn across the back and a cow house down the west side. A U-plan adds an open-fronted shelter shed down the east side. A courtyard closes the front with a stable and stands a cart shed apart. A brick wall with a brick coping (`YardWall`) closes what the ranges leave open, a five-barred gate stands open into the yard, and a midden lies in the middle of it. The house stands apart at the front and looks away from the yard.
- **The threshing barn** (`ThreshingBarn`) is brick under plain tiles, 6.6 metres deep and 4.7 to the eaves, in an odd number of bays so that the great doors stand in the middle bay, front and back opposite each other for the draught across the threshing floor. Every other bay has three ventilation slits, two low and one high (`Breathers`), dark inside. A timber-framed barn (`TimberFrame`) has no slits: square panels of posts and rails stand proud of the brick nogging on a brick plinth, with a king post in each gable.
- **The low ranges**: `StallRange` builds the cow house and the stable, a boarded door (`BoardedDoor`) to every other bay with a shuttered hatch between and slits along the back. `OpenShed` builds the shelter shed and the cart shed: a back wall and two ends, lined inside, with timber posts and a bressumer along the open front.
- **The Dutch barn** (`DutchBarn`, `DutchBarnRoof`) is the iron barn of the 1880s onward: four bays of fifteen feet, twenty-four feet across and sixteen to the eaves, on slender iron stanchions with a rail at the eaves, an arched rib and a tie rod at every frame, and a curved roof of corrugated iron with the curve sheeted in at both ends. Three bays are stacked with hay and the last stands empty. The roof is a smooth curve in the `CorrugatedIron` surface, whose places run along the barn and round the curve so a look can stripe the corrugations; a farm with no Dutch barn has two thatched ricks instead.
- **The farmhouse** (`Farmhouse`, `FarmhouseFront`) is one of four: a three-bay brick house with gables, the same with a hipped slate roof, a limewashed hipped house for Bonehill, and for Tamhorn Park a five-bay house with three dormers in a hipped tile roof.

Dunstall's steading (`HomeFarm`) stands behind the stackyard of the Rooks and Rats job. The hedges keep off every plot (`KeptClear.AroundAYard`), a track runs twenty metres out from each gate, and a roadside hedge opens where the track meets it. The farm tracks themselves are not on the traced map.

## Relief

Every look also shapes the light, not just the colour: mortar sits back from the brick, slates step down at their laps, rivets stand proud of the hull, leaf clumps bulge and furrows run across the plough. `Relief.cginc` turns a height in metres into a bent normal from the screen-space change in that height, so no normal maps are needed, and every mesh carries tangents (`ShapeMeshes`) so the bent normal can be handed to Unity's lighting. Fine relief fades with distance like the patterns do, so nothing sparkles far off.

## *Sparrow*

*Sparrow* is a 1912 FMC Josher motor as the story bible has her: FMC dark green and red under twenty years of coal dust, no brass kept bright, the name and the roses on the cabin side under the soot, roses and castles on the cabin doors, and a Bolinder beating once a second. The shapes are plain C# in `Assets/Game/Boat`, measured from the boat moored at the origin with her bow to the north, and `SparrowShapes` puts them together:

- `Hull`, `HullShapes`, `RubbingStrakes`: a fine raked bow and an overhanging counter, the decks dropped into wells inside a rising sheer, gunwale capping, two rubbing strakes sweeping up the bow
- `CabinShapes`, `RoofFittings`: tumblehome, a roof lip, handrails, the slide pushed open on its runners and the pigeon box
- `CabinBack`, `BackDoors`, `Hatchway`: the back of the cabin with its doorway under the slide, so doorway and hatch are one opening 0.84 metres wide and 0.85 long; the back doors swung open and pinned flat against the back on their hooks, castles outward; and the step the steerer stands on
- `Stovepipes`, `Chain`, `RoofStowage`, `RopeAndMop`: the stove chimney with its bands and chain, the exhaust, two Buckby cans, a coiled line and a mop
- `HoldShapes`, `Sheeting`, `ClothStrings`: cloths sagging between their strings, the top plank and the mast
- `ForeEnd`, `BowFender`: the deck board, headlamp, T-stud and bow fender
- `SternGear`: the rudder, swan-neck tiller, Turk's heads and horse tail, built about the rudder stock so that `TillerSwing` can turn the whole gear with the rudder as the boat is steered

`Lathe` (turned shapes) and `Tube` (ropes, rails, links) in `Assets/Game/Shapes` build most of the fittings.

In the Unity layer, `SparrowModel` launches her with `Riding` (a gentle roll and heave, squatting with speed and heeling as she swings), `WakeSignal` (which tells the water and the smoke where the boat is, how fast she is going and how hard the engine is working), `WakeTrail`, `EngineSound` and two `Plume`s of smoke.

Her wake follows where she has been, not where she is pointing. `WakeTrail` keeps the stern's last 24 places, one every 0.6 seconds, with her speed and the engine's work at each, and hands them to the water. `Kelvin.cginc` finds the nearest point of that trail for every patch of water and draws the Kelvin pattern from it: the transverse waves astern, and the diverging arms spreading at 19.5 degrees from the bow, their wavelength set by her speed and their height by its square, dying away over seven seconds. `Wake.cginc` adds the cushion of water heaped at the bow, the prop wash (streaky foam for a few seconds and churned silt for half a minute, as heavy as the engine was working) and foam on the crests when she goes faster than a walk; the water shader breaks the swell into foam where it reaches the banks. Turn her and the wake bends; stop her and it spreads out and settles.

## The boats the strike has trapped

Thirteen boats lie on the pound's moorings, tied up since the planks went in: two below Huddlesford Junction, one by Whittington, one above Hopwas bridge and two below it, a pair and three more above Fazeley Junction and two waiting below Glascote locks. The mooring under Hopwas Hays Wood is left empty, because that one is Granger's.

Each has a form of her own, a `BoatForm` in `Assets/Game/Boat`, and *Sparrow*'s is one of them (`BoatForm.OfSparrow`):

- A **motor** is *Sparrow*'s shape: the counter stern, the cabin with its engine room, the exhaust and the pigeon box, the steel rudder under a swan's neck.
- A **butty** has no engine. Her cabin stops where a motor's engine room begins and her hold and cloths run back to it, she has no exhaust, pigeon box, coiled line or mop on the roof, her stern closes to an upright stern post (`HullLines.OfAButty`), and she steers with a wooden rudder, the ellum (`Ellum`), whose tiller is turned up out of the hatches' way while she lies tied up. A Number One's horse boat is the same form.
- A boat whose range is cold is **shut up**: both back doors closed across the doorway with a hasp over the join, plain panels outside where the open doors show their painted insides, and the slide pulled back over the hatch.
- All of them are built to the gauge of the cut, `BoatSize`, which is the locks' and not any one boat's.

`BoatShapes.MooredAtTheOrigin(form)` builds one; `HullSection` is the hull's section at a station for whichever lines she has.

The game's side is plain C# in `Assets/Game/Trapped`:

- `TrappedBerths` is the list: each berth a distance south of a landmark, which way she heads, and the `Craft` that lies there, which is her name, whether she is a motor or a butty, whose she is (`BoatOwner`: the company's, a coal merchant's, or a Number One's) and whether her range is lit. `WithAbreast` puts a butty outside her. Moving, adding or taking away a boat is one line there.
- `BerthSlot` moves each berth to the nearest place where she lies midway between two bollards, so her bow line leads to the bollard ahead of her stem and her stern line to the one astern of her counter, and no two boats share a bollard.
- `Lying` lays her along the bank's own line there, not the centreline's, and brings her side to 0.3 metres off the edge, so she sits right on a bend. `Lying.Abreast` lays a butty outside her, a hand's breadth of water between the hulls.
- `MooringUp` makes her lines off with a little slack, between 0.12 and 0.32 metres, a different amount for each berth; `TrappedFleet` is the fleet, and knows which bollards it has left free for the player. A breasted butty takes no bollard: `BreastLines` are the two short ropes, stud to stud at the fore end and dolly to dolly at the stern, that hold her to her motor.
- `LineSurge` is what a passing boat does to her: a pull that draws her back towards the boat coming and then on after it, rising with the square of its speed and falling with the water between the two hulls. `SurgeOnTheLines` is how she answers: she swings on her lines over about five seconds, and when she reaches the end of her slack she comes up on the line with a jerk. Passed out of gear she barely stirs, at dead slow she ranges a couple of inches, and at full ahead down the middle of the cut every boat on the mooring snatches at her lines. `BerthSurge` is the surge of one berth: a breasted pair shares it, feels the passing boat from the butty's hull, which is the nearer, and ranges as one.
- `HullContact` keeps *Sparrow* off them. It runs after `Banks.Keep`, pushes her out through the moored hull's water side or its nearer end, never through the bank, tests her corners against their hulls and their corners against hers, and a running hit sets the moored boat ranging.
- `CabinLettering` lays a boat's lettering on both cabin sides, leaning in with the side, reading from the stern on the starboard side and from the fore end on the port.

In the Unity layer, `Assets/Unity/Trapped`:

- `TrappedBoats.Moor` is called once from `PoundBootstrap`. `TrappedBoatYard` builds each boat under one object, *Boats trapped by the strike*, each named for where she lies.
- `TrappedBoatParts` makes the meshes of each form once, and every boat of that form shares them and the finishes *Sparrow* has, so thirteen boats cost three boats' memory and the looks that allow it are drawn together.
- The cabin sides are a surface of their own, `PlainCabin`: the same panels, coach lines, engine room doors and porthole, with no name and no roses, so none of them reads SPARROW.
- `Liveries` gives each her paint through a property block on her own cabin sides, back doors, deck board and cans: the company's boats in *Sparrow*'s red and green, the coal merchant's in green and red, the Number Ones in red and blue or green and grained oak, and all of them cleaner than she is. `ShutDoorsLook` moves the door panels to where shut doors hang.
- A boat with her range lit has a `Plume` at her chimney, with `SmokeLook.StoveOfAMooredBoat`: the smoke look leaves a moving boat's smoke behind her, and `_Carried` turns that off for a boat that is not the one moving.
- `TrappedLines` draws her bow and stern lines with the same rope and the same drape as *Sparrow*'s, over her own deck and the coping, `BreastRopes` draws a butty's two, and `Ranging` moves her as `Riding` moves *Sparrow*: a slow roll and heave out of step with her neighbours, the surge along her lines, a rock as she surges, and her lines laid again whenever she has moved.
- Each has a box round her hull, so the camera and the rifle's sight line stop at her as they do at a wall.

### What is lettered on them

Every cabin side carries its owner on a small top line and the boat's name large beneath, cream with a black shade, in the same signwriter's capitals as the inn boards. The words are one line a boat in `docs/art/signs/boats.json`; `python3 -m tools.signs --preview` letters them into `Assets/StreamingAssets/map/boat-lettering.json` and draws them all on `docs/art/boat-lettering.png`, and a test holds every berth's name to a line in that file.

- **Fellows Morton & Clayton Ltd**, the company carrier of the story bible: motors *Peacock* (built at Saltley in 1915, fleet number 102), *Bream*, *Dory*, *Shad* and *Lamprey* (the company's fish class), and the butty *Kildare* breasted outside *Dory* above Fazeley Junction.
- **Samuel Barlow Coal Co. Ltd**, the Tamworth coal carrier whose dock was at Glascote: the motor *Beatty*, launched at Northwich in November 1937 and new in service in 1938, below Glascote locks.
- **Number Ones**: *Providence*, *Mayflower* and *Rose* are horse boats and *Elizabeth* and *Four Sisters* old motors, each lettered with her owner's name and home town on the Coventry. The owners and these five names are made up.
- **The odd one out** lies shut up below Huddlesford Junction: fresh green paint over both lines, and the old lettering, a company boat called *Linnet*, still to be read through it. *Linnet* is made up too.

Known to be unsure, and one line each to change: *Shad*, the fish class's building in the middle 1930s and *Kildare*'s in 1913 are from memory and were not checked against a source; the fleet numbers are left off because only *Peacock*'s could be checked; how the company set its lines out on the panel is not copied from a photograph; the coal merchant's green and red is a guess; and the lettering is clean paint laid over the cabin side, so it does not take the soot the panel takes. Sources: the Inland Waterways Association's historic boat spotting guide, the encyclopaedia entry for *Peacock*, the National Historic Ships register entry for *Beatty*, and the Canal & River Trust's catalogue of the Peter Nurser photographs of Barlow boats.

## The bridges

Every bridge over the pound is one of the real ones, and the register of them is `docs/map/traced/bridges.json`: 23 bridges from Bowmans Bridge No 82 below Huddlesford to Kettlebrook Bridge No 74 in Tamworth, by the name on the plate and, on the Coventry Canal's two ends, the number. The middle length, from Whittington Brook to Fazeley, was cut by the Birmingham and Fazeley company about 1787 and its bridges have names and no numbers. `tools/map/crossings.py` places each on the canal's own line: a road bridge where its traced road crosses the traced canal, an accommodation bridge by its surveyed position or its distance in furlongs from a neighbour. It stops if a traced road crosses the canal and no bridge claims it; the Glascote road at the lock tail is the one crossing excused, because the lock's own bridge is the lock's.

They are all built to the one pattern these two companies used, in `Assets/Game/Bridges`: a single segmental arch of red brick standing square to the canal, spanning 6 metres over a 4.4 metre channel and a 1.6 metre towpath, springing 1.85 metres above the water and rising 1.45, so that *Sparrow*'s chimney clears wherever she lies in the hole. The arch ring is a brick and a half deep, the road is 25 centimetres of fill above it, and the parapets stand a metre above the road under a stone coping, with a string course at road level, wing walls that splay out over 5 metres and a square brick pier with a stone cap at each end. Iron guards stand at the two towpath corners where the towing lines wore the brick. `BridgeForm` holds every one of those figures.

- **The hole.** `ChannelNeck` narrows the channel: straight through the barrel and 2 metres beyond, then opening to the full width over 14 metres, with stone coping on both sides. `Pound.HalfWidthAt` is what the boat, the bank's suction, a landing and a walker all ask, so the water is as narrow to steer in as it looks. `BridgeNeck` lays the ground through the hole in place of the canal's ordinary section, swinging the towpath in under the arch.
- **The road.** A road rarely meets the canal square, so `Approach` bends it: straight over the bridge between the piers, then one smooth curve down to the road's own line 50 metres off (38 for a farm track, which ends in its field). `DeckProfile` is the hump: a rounded crest, a straight grade of about 1 in 10 for a road and 1 in 7 for a farm track, and a sag onto the road. `Road.OnTheGround` leaves that length of the flat road out, with its hedges, kerbs and centre line.
- **The brick.** Walls take the plain Flemish bond of the houses. The arch has a look of its own, `Arch.shader` through `ArchLook`: the ring's bricks are laid on end round the curve, the soffit's run the length of the barrel, with soot along the crown, green damp up from the springing and lime run out of the joints. The two Tamhorn bridges take the houses' limewash.

A walker is stopped by the walls and passes under the arch on the towpath; the embankments and the decks are not yet ground to walk on. The ramps come down to today's flat ground, so they will want meeting to the real heights when the terrain is raised.

## The mirror in the cut

A still October cut is a mirror, and the pound is one level sheet of water, so the whole scene is drawn a second time, upside down, and the water shows it.

- `WaterMirror` sits on the helm camera (`HelmPicture.Frame` puts it there) and nowhere else, so the Scene view and any other camera keep the painted water. Each frame, once the camera and every figure have settled, it has `MirrorCamera` draw the world as the eye's mirror image under the water would see it: `MirrorMatrices` reflects the helm's view about the water level (`Heights.WaterMetres`) and tilts the near plane to lie along the water, so that nothing under the surface, the hull below her waterline, the bank below its edge, the fields that lie lower than the cut, gets into the picture.
- `MirrorPicture` is what it draws into: half the helm's pixels each way, no anti-aliasing, and no shadows, haze, drizzle or water drawn (`PictureLayers` keeps the water and the weather out). It clears to nothing, so the picture's alpha says where something stands over the water and where there is only sky. The depth it was drawn with is kept beside it.
- `MirrorSignal` hands the water shader the picture, its depth and the matrix that turns a stored depth back into metres, for the helm camera's own drawing only. Every one of those shader globals is set from C#; with none of them set the water is exactly the water it was.
- `Mirror.cginc` reads it. For each patch of water it finds how far beyond the surface the mirrored thing stands, then follows the ray the ripples and the wake actually send back that far and looks again. So a reflection is pinned where a bank or a hull meets the water and sways more the farther off its owner is, as it does on a real cut, and *Sparrow*'s wash tears it. The haze is laid on in the shader for the whole road the light travels, down to the water and on to the thing mirrored, because a tilted near plane spoils the haze Unity would have worked out. What the mirror does not cover is the sky and cloud the water already reflected, drawn as sharply as before, and anything mirrored hides the sun's glint behind it.
- The mirror is drawn on the High tier and above, which is the web build and everything over it. Medium and below never draw it or make its picture, and keep the banks darkening the edges; change the tier while playing and the mirror comes or goes with it. Water standing above the cut, the trough in the paddock, has no mirror; the Tame, a quarter of a metre lower, borrows the cut's and so shows its banks a little out of place.

`python3 -m tools.mirror` is the same arithmetic in numpy: it shows a point above the water landing in the mirror's picture exactly where the helm sees its mirror image, a point under the water cut away, and the depth coming back out in metres whichever way a platform stores it.

A new thing along the cut needs nothing to be mirrored. A new see-through look has to leave a true alpha behind it, as the smoke does (`Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha`), or the sky will show through its reflection wrongly; and a thing that should not be mirrored goes on the weather layer.

## The woods

The woods are the ones on the map, planted the way Hopwas Hays and the smaller woods of the pound were in 1938. `WoodPlanting` sets out each wood in `Assets/Game/Woods`:

- `Compartments` divides it into compartments of a few hectares; some deep inside are Scots pine plantations in rows, and the rest is broadleaf.
- `Rides` cuts one or two straight rides through the larger woods.
- `SpeciesMix` plants the broadleaf mostly with oak, with patches of birch and ash and more birch along the edges; a fifth of the trees are young, and the oaks on the edge grow open, wide and low.
- `Understorey` sets hazel coppice under the canopy, thickest along the edges.
- `WoodFloor` lays leaf litter under every wood.

A tree is not a mesh from a file. Each species has a `Habit` (`OakHabits`, `AshHabits`, `BirchHabits`, `PineHabits`, `HazelHabits`): how tall it grows, where the trunk forks, how many limbs it throws and at what angle, how they bend and droop, and how its leaves cluster. `TreeGrowth` grows a tree from a habit and a seed, limb by limb; the trunk flares at its foot and ends in a rounded knuckle where its limbs fork from it, so no cut-off stub stands among them. `TreeForms` keeps the twenty-two forms the woods are planted with, four of the woodland oak that fills most of every wood and two or three of everything else, so a tree is not met again a few paces on. `TreeFigures` draws each form three ways: near, with every branch and every leaf clump; middle, with the main limbs and the clumps merged; and far, with the trunk and a few large clumps.

In the Unity layer, `WoodsRenderer` draws the woods for every camera that looks at them, the game's and the Scene view's. `WoodTiles` lays the trees in 200-metre tiles; for each camera, `WoodView` picks near, middle or far for every tree within 320 metres and far for the tiles beyond, draws nothing past three kilometres, and draws each form as one instanced batch per tile. Only the near and middle trees cast shadows.

## The margins

The offside of the cut is left to grow, as it was in October 1938. The plants and where they stand are plain C# in `Assets/Game/Margins`:

- `Bank` is one side of the cut. `Bank.Offside` knows where the far bank is wild: every stretch without a hard edge and clear of the arm mouth, less the places `Crossings` finds a road, a railway, the Tame or another canal meeting the cut, and less the landing below Dunstall Farm, which is kept open so that Granger can step ashore and see the gate.
- `MarginGrowth` says what grows at each place along the bank: reed in beds of a hundred yards or so with breaks in them, reedmace in shorter stands, sedge in tussocks at the water's edge wherever the reed is not thick, and the lines of trees, under which the reed thins for want of light.
- `MarginPlanting` plants the tufts from `MarginHabits`: reed up to 2.7 metres, tallest in the heart of a bed and shorter at its ends, reedmace to 2.2 and sedge to one. Every tuft stands on the bank slope or the bank top, outside the channel, so the handling of the boat is untouched.
- `Bank.TowpathSide` is the other bank, wherever its edge is soft, and it is kept, not left. A horse's towing line swept that edge every day in 1938 and the lengthsman cut what the line did not, so nothing tall stands between the path and the water: `TowpathFringe` grows only sedge, grazed down to two feet, and clumps of soft rush to two and a half (`MarginHabits.UnderTheTowingLine`), all of it on the bank slope and none on the path, and leaves bare the reaches where boots and hooves have worn the edge.
- `ReedThickets` makes the offside beds a thing a walker meets. Wherever reed or reedmace stands thick, the bed from the water's edge to its back is closed to Granger as a hedge is (`LandSurvey` adds them to the `Obstacles`); thin reed, sedge and the towpath's fringe are walked through.
- `WatersideTrees` plants alder, singly and on coppiced stools, crack willow grown out and leaning, and rows of pollard willows (`AlderHabits`, `WillowHabits`, `WatersideStand`). Each stands on the bank top clear of the water and is turned so that its own lean (`TreeLean`) is over the cut. They join the woods' trees, so they are drawn, shaded and walked round as those are. A pollard is still a pollard far off: a form stands in at a distance only for one of its own species cut the same way.

In the Unity layer `MarginsLayer` grows them, `ReedBeds` gathers the tufts into 200-metre tiles, one mesh to a plant, and `TuftCards` lays each tuft as one card standing on its foot (`CardMesh`, which the woods' leaf cards share). `Reeds.shader` turns the card to the eye, leans it with the gust (`Gusted` in `Wind.cginc`) and draws the plant on it from `MarginPlants.cginc`: six stems to a reed tuft, each with its own height, lean and bow, leaves from the nodes flagging mostly downwind, a plume on about half; straps and headed stalks for reedmace; eleven arching blades for sedge; fifteen stiff stems fanned from one foot for soft rush, half of them with a brown flower cluster a quarter of the way down from the tip. A stem is never drawn thinner than three quarters of a pixel, so a bed thickens into a mass with distance and does not sparkle; past 110 metres the shader drops tufts by rank and widens the rest, and past a kilometre draws none. `MarginPalette` holds the colours: straw, what is still green, and the heads.

## Granger

Granger is not a mesh from a file either. `FigureShapes` builds him part by part, one `FigurePart` to a joint — hips, chest, head, the two skirts of the coat, and the thigh, shin and foot, upper arm, forearm and hand of each side — from the same lathes, tubes and balls as everything else, so he is drawn with the world's own looks. `AskewForm` holds his measurements and `FigureJoints` says where each part hangs from its parent. A `FigurePose` is three angles at every joint (`JointAngles`: swing, reach and twist, signed so that forward, outward and the outward turn are positive on either side) and where the hips sit; `FigurePlacement` works the frame of every part out from it, `LimbReach` bends an arm or a leg so its end lands on a point with the elbow or knee sent the way it is told, `Legs` and `Arms` use that to plant feet and put hands where they are wanted, and `PoseBlender` carries the figure from one pose to the next without a jump. The walk and the run are built from the feet up: `FootPath` says where each ankle is through the stride and how the foot is pitched, `GaitRhythm` sets the stride, the stance share and the crouch for the speed, `GaitHips` lowers the pelvis to what the legs can reach and sways and twists it, `GaitTorso` counter-turns the chest and steadies the head, `ArmSwing` swings the arms against the legs and `Skirts` lets the greatcoat follow the thighs; `Stance` is the idle, weight on one leg, breathing and looking about, and `Gait` blends the two by how fast he is going. `Carriage` then sets his chest and head for how he is travelling (`Travel`: gathering or checking pace, turning, on a slope, blown), `FootStep.OnSlope` sets each foot on the ground's slope, and `SteppingAcross` strides him between the hatch and the bank. `TillerHold` stands him at the helm (`HelmStance`) with the tiller-side hand on the handle, `LineInHand` puts the centre line in the nearer hand, `TyingPose` kneels him on the right knee with his hands at the post, and `AimingPose` blades him behind the rifle with both hands on it. The coat is `AskewCoat`, `AskewSkirt`, `FigureHips` and `FigureLimbs`; the head is `AskewSkull` (rings from `Sculpt.Rings`, whose radius changes with the angle round the head and swells at the brow, cheekbones and jaw), `AskewFace`, `AskewScarf` and `AskewCap`; `Hand` and `Boot` finish him. The farmer is the same figure in an `Outfit` of tweed and corduroy. In Unity, `FigureModel` mirrors the joints as transforms, `JointRotations` turns the angles into rotations, and `FigureAnimator` idles any figure that nothing else has posed that frame.

## Where a point sits on its surface

Some looks need to know where they are on the thing they cover, not just in the world: a window belongs in the middle of a wall, a rail a set distance from the middle of the track, the water's banks at its edges. Every point of a `Shape` carries a `SurfacePlace` for that, sent to the shader as the mesh's first texture coordinates:

- a ribbon (canal, road, railway) measures along its line and across from its middle;
- a window or door measures from its bottom left corner, and carries its size, its glazing or panelling and its paint as the mesh's second texture coordinates (`Fitting`);
- a roof slope measures along the ridge and up the slope from the eaves;
- the boat measures along its length and up from the waterline;
- a turned shape measures around it and up it, a tube along it and around it, and a limb along it and by the angle around it, so bark wraps without a seam.

## Things that move

World-space detail would slide over anything that moves, so the boat's looks are made with `WeatheredLook.Aboard`, which measures from the boat instead of the world, and the livery measures from its surface places. A new moving thing takes its looks the same way.

## The settings the look depends on

- Linear colour space (`ProjectSettings.asset`), so light adds up as light does.
- The camera renders in HDR with anti-aliasing and hands the frame to `PictureGrade`, which brings it down to the screen.
- Fog variants are kept (`m_FogStripping: 1` in `GraphicsSettings.asset`) and instancing variants are kept (`m_InstancingStripping: 2`), because every material is made at runtime and a build cannot see which fog mode or instancing it will need.
- Shadows reach 120 metres on High (the web), 160 on Very High and 220 on Ultra (PC and consoles), in two or four cascades (`QualitySettings.asset`).
- Two of Unity's built-in layers are used and no new one is made: the water is on *Water* and the drizzle on *TransparentFX* (`PictureLayers`), only so the mirror can leave them out. Nothing else reads a layer.
- The shaders live in a `Resources` folder so every build carries them, and `LookShaders.Made` names the file when one is missing.
