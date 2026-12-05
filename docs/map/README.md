# The period map

Ordnance Survey one-inch to the mile, second edition, surveyed and revised around 1898 to 1904, from the National Library of Scotland's tile service. It is the last full survey before the game's decade, and the ground is the 1938 ground: the same canal, the same railway alongside it, the same villages, farms, mills and woods.

`one-inch-1900-huddlesford-to-fazeley.jpg` is the whole stretch stitched, a mile and more either side of the water. `tiles/` holds the 256 source tiles as downloaded, for a map overlay in the game.

## Georeferencing the tiles

The tiles are Web Mercator, zoom 15, named `x_y.png`. They cover x 16220 to 16235 and y 10720 to 10735, which is longitude -1.8018 to -1.6260 and latitude 52.5897 to 52.6964: from just west of Streethay to Amington, and from Drayton Bassett to Elford. Tile (16220, 10720) is the top-left corner. Each tile is 256 pixels and about 740 metres across at this latitude. To place a point, convert its longitude and latitude to zoom-15 tile coordinates the usual way and subtract the origin.

## Licence

The National Library of Scotland publishes these tiles under Creative Commons Attribution-NonCommercial-ShareAlike 4.0, so they are fine for design reference and for the build while the game is not sold. The underlying Ordnance Survey map is out of Crown copyright. Before the map ships in a sold game, either license the scans from the library or source a public-domain scan of the same sheets.

## What is 1938 and not on the map

- Whittington Heath is drawn as the old racecourse; by 1938 it is the barracks golf course.
- The Wyrley and Essington arm west from Huddlesford is drawn live; by 1938 it is silted and hardly used.
- Drayton Manor, the Peel house west of Fazeley, was demolished in 1929. The park and lodges remain.
- Watling Street is drawn as a country road. By 1938 it is the A5 and carries the lorries.
- Tamworth has grown a little towards Fazeley along the Bonehill road.

## The ground the game is built on

The game is laid out in metres on a flat plan: x east and z north of Hopwas bridge, where the Lichfield to Tamworth road crosses the canal (longitude -1.7373, latitude 52.6433), one metre to one Unity unit. Everything the game reads about the map is in these metres, in `Assets/StreamingAssets/map/`, and nothing in the game knows about latitude.

Those files are generated, never edited by hand. From the repository root:

```
python3 -m tools.map                          # fetch from Overpass and write every layer
python3 -m tools.map --answer overpass.json   # write every layer from a saved Overpass answer
python3 -m tools.map --traced                 # write every layer traced by hand from the period map
```

Public Overpass servers are often busy and answer 504 or 429. The script asks overpass-api.de, overpass.private.coffee and maps.mail.ru in turn, for three rounds a few minutes apart, and refuses an answer the server cut short. If none answers in full, it prints the query: run that at overpass-turbo.eu, export the raw data, and pass the file back with `--answer`.

`ground.json` says which rectangle of metres the stitched period map covers, worked out from the tiles above, and `period-map.jpg` is a copy of it for the game to load. The map is laid as one flat quad, so the Mercator rows sit up to four metres from where they belong in the middle of the sheet, round Hopwas; everything else is exact to the decimetre the layers are written to.

The layers come from one Overpass request for the box longitude -1.868 to -1.692, latitude 52.567 to 52.685, widened to cover the whole period map: the canals and the rivers, railways, roads from primary down to unclassified, woods and forest, and the buildings within 900 metres of Hopwas, Whittington, Fazeley and Huddlesford. `pound.json` is the canal from Huddlesford Junction to Fazeley Junction as one line, north to south, the water Sparrow steers along, found as the shortest way along the canals between the two places where three of them meet; `canal.json` is the rest of the canals, the water beyond the two junctions. The script prints how many features each layer holds and how long the pound came out: about 11 kilometres is right. Trunk roads and motorways are left out: the A5 and A38 dual carriageways and the M6 Toll came after 1938.

The game's map is drawn by hand off the period map, which is the 1938 ground; OpenStreetMap is today's, with the post-war estates and bypasses. `traced/` here holds each layer as points read off the stitched sheet in pixels, one file per layer: `pound.json` (the canal from Huddlesford Junction round Fazeley Junction to the foot of Glascote locks in Tamworth, 13.1 kilometres), `canal.json` (the Coventry Canal towards Fradley and the Birmingham and Fazeley towards Drayton Bassett), `river.json` (the Tame from Elford to Dosthill, the Anker from Amington to the Castle, the Leasow, Bourne and Kettle brooks, and the mill streams of the Alders paper mill and Tamworth Castle mill, each with its width in metres, traced mouth first and settled onto the Tame where it joins), `railway.json` (the Trent Valley line, the line from Lichfield towards Burton, and the Birmingham to Derby line with its long section, below), `roads.json` (the eighteen roads of the demo area, from Watling Street and the Lichfield to Tamworth road down to New Street in Fazeley and the farm track over the canal below Huddlesford, each with its class: primary, secondary, tertiary or unclassified, and after them the back streets and courts of the towns, below), `bridges.json` (the 23 bridges over the pound as they stood in 1938, each by name and number, the road it carries or how it is placed, and whether it is lime-washed), `villages.json` (the outlines of Whittington, Hopwas, Fazeley, Tamworth, Kettlebrook and Glascote, and Wilnecote, where a road becomes a street with kerbs and pavements), `woods.json` (Hopwas Hays Wood with Tamhorn Park, Packington, Comberford Hall, Wigginton Hall, Kendall's Wood, the Bonehill strip, Drayton Manor park and the Hints woods) `buildings.json` (the blocks of buildings in Whittington, Hopwas and Fazeley), `inns.json` (the thirteen inns of 1938, each a point where it stood, named and described, with the walls, roof, frontage and eaves it is built with; the script stands each on a plot sixteen metres wide fronting its nearest road or water, keeps the ground behind it for a yard and stable range where that ground is clear, and the rows of houses give way to both; `inns-of-1938.md` says how each was found) and `farms.json` (the twelve farms the sheet names off the roads and beside the cut, each a point where the sheet draws its buildings, with how the buildings range round the yard, what the threshing barn is walled in, what kind of house the farmhouse is and whether a Dutch barn had gone up by 1938; the script stands each on a plot sixty metres by fifty-two facing its nearest road or water, and the rows of houses give way to it; `farms-of-1938.md` says what is from the records and what is a likely guess). `python3 -m tools.map --traced` turns them into metres, with every line smoothed into a point every ten metres, and writes the layers the game reads. Every line is snapped onto the feature as the sheet prints it, and checked at close zoom against the sheet: the canal and its arms onto the middle of the lined water between their two banks, never onto the embankment hachures beside them, the Tame onto the middle of its water lines, each railway onto its chequered band, and each road onto the middle of its two printed edges. Where the Tame parts, the line keeps to the river and leaves the mill races: over the weir below Elford, by the east channel round the island above Hopwas bridge, over the weir at the paper mill, and through Tamworth along the channel the sheet dots down its middle, round Broad Meadow, under Lady Bridge and the Castle and over the Tamworth weir. Through Hopwas the canal leaves the village street it runs beside, bends west round the inn and passes under the Lichfield road there, and rejoins its course below the next bridge; the line follows it, and Hopwas bridge in the game is where the Lichfield road crosses it. At Hopwas the canal and the Tame run side by side, both drawn as lined bands, so the river there is traced by eye and only settled onto its band within a few pixels, and so are the reaches at Elford and through Tamworth where the sheet crowds the channels together. At Lichfield Trent Valley, at the western edge of the sheet, the South Staffordshire line crosses over the Trent Valley line at the station; the Trent Valley line is taken straight through the station, north-west towards Rugeley, and the South Staffordshire line south-west towards Lichfield City, each on its own band. The sheet draws a road about forty metres wide and the canal about twenty-five, so the game's roads and water, drawn at their real widths, run down the middle of the printed ones and look narrower. Every road that joins another ends on that road's middle line. The one-inch sheet draws buildings solid black at about twice their size and runs a row of them into one block, so each block in the traced `buildings.json` is the rectangle of one black block on the sheet, and the script lays a row of houses 9.5 metres deep along it, fronting the nearest road or water, or two rows back to back with a yard between where the block is deep enough for both, broken by an entry every 34 metres or so; each row is written front first and round clockwise, and the game splits it into the houses that stand on it. The black dashes the sheet prints down the middle of the Tame are the parish boundary, not buildings, and are left out. Because the sheet draws the blocks and the roads beside them far wider than they are, a row can land on a road or at the water's edge; the script moves it straight back until it stands its distance from every road, canal, river and railway, halves it until its parts can if it cannot, and leaves out any part that would then overlap a neighbour. Huddlesford's few buildings are lost among the canal, the railway and the lanes at this scale, so none are drawn there. The sheet also leaves out most small buildings and draws none at all in Tamworth, Kettlebrook or Wilnecote, so after the blocks the script lines every road inside a village outline with rows on both sides, ten metres from the road's middle (`street_frontage.py`): in the towns nearly end to end with entries between, in Whittington and Hopwas broken by gardens, yards and paddocks; each is set back and kept clear of the rows already standing the same way. Fazeley Junction is taken where the Birmingham and Fazeley turns south under Watling Street; from there the pound runs east along the Coventry Canal, over the Tame aqueduct and past Kettlebrook, and ends where the Glascote road crosses above the locks. The game builds whichever layers it finds and says in the console which are missing; a full run of `python3 -m tools.map` would replace them all with OpenStreetMap's.

## The heights of the ground

`heights.json` is the natural ground of 1938: a height at a node every 20 metres across the whole sheet, in decimetres above the water of the pound, so the game's water is nought, a meadow below the cut is negative and a hillside above it is positive. The nodes are counted row by row from the south-west corner (`west`, `south`), west to east. It is written by its own run, which leaves every other layer alone:

```
python3 -m tools.map --heights
```

The heights are the Environment Agency's LIDAR terrain model at two metres, the bare ground with trees and buildings already taken off, read from Mapzen's open terrain tiles on Amazon's open data (`s3.amazonaws.com/elevation-tiles-prod`), which the run fetches and keeps in the machine's temporary folder. The LIDAR puts the pound's water at 63.8 metres above sea level from Huddlesford to the foot of Glascote locks, and that figure is taken off every height.

The survey is of today, so three things are taken back out, and the ground is laid across each gap as the smoothest surface that meets the surveyed ground all round it:

- **The canal's and the railway's own banks and cuttings**, within 55 metres of the pound and the other canals and 45 metres of a railway. The game's lines are drawn off the one-inch sheet and sit up to 25 metres from the surveyed ones, so the game builds its own earthworks along its own lines, from its water down or up to this ground.
- **What has been built since 1938**, drawn by hand in `survey/since-1938.json` in the sheet's pixels, each with its name and date: the A5 Hints and Fazeley bypass, the M42, and the pits of Hints quarry on the hill above Hopwas. The quarry is the roughest of these: the hillside there is carried across from its rim, not surveyed.
- **The seams round the areas of coarse survey**, in `survey/coarse-survey.json`. Where the LIDAR had not been flown when the tiles were made, they fall back on the European model at 25 metres, which is good to a few metres and reads high over woodland, and the two meet at a step. A hundred metres either side of each seam is laid across so the step becomes a slope. The coarse areas are the hills west of Whittington with the top of Hopwas Hays Wood, the country from Wigginton to Amington, and three small corners of the sheet; the Tame's valley, the whole of the pound but 250 metres at Whittington, Hopwas, Fazeley and Tamworth are all LIDAR.

Left as surveyed, outside the demo area: the M6 Toll and the quarries at Weeford in the south-west corner, the clay pit and the tip south of Wilnecote, the gravel workings by the Tame at Elford, and the retail parks on the meadows at Bitterscote, which stand within a metre of the meadow they were built on.

The land itself has not moved. The bench marks and contours on the six-inch map of the same survey as the period sheet agree with the LIDAR to within a metre wherever they are on open ground: at Hopwas the marks on the hill road at 244.5 and 292.3 feet are 74.5 and 89.1 metres against 74.0 and 88.7 surveyed, and the 200 and 300 foot contours fall within half a metre.

The Environment Agency has since flown the whole country at one metre. That survey would replace the coarse areas, but its server (`environment.data.gov.uk`) is not among the hosts a cloud session may reach, so a session cannot fetch it until that host is allowed on the Claude account the session runs under.

The LIDAR is © Environment Agency copyright and/or database right 2015, all rights reserved, under the Open Government Licence v3.0, which allows it in a sold game with that credit. The European model is produced using Copernicus data and information funded by the European Union (EU-DEM layers). Both credits go wherever the game's other credits are shown. `levels-to-check.md` lists what these heights say at each place along the cut, to be checked from the boat.

## The railway's banks and cuttings

The Birmingham to Derby line, the Midland Railway's, part of the LMS by 1938, was traced off the six-inch survey, not the one-inch: it is snapped onto the middle of its printed tracks from Elford station at the top of the sheet to the collieries below Wilnecote, and it lies within about four metres of them throughout.

Its `levels` in `traced/railway.json` are its long section: at each traced point, how far the rails are above the natural ground beside the line, in metres, so a bank is positive and a cutting negative. They were read off the same LIDAR as the heights of the ground, the rail level at the line less the ground forty-five to seventy-five metres either side of it, and they agree with where the six-inch survey hachures a bank or a cutting. `tools/map/earthworks.py` carries them onto the smoothed line, a level for every point, and stands the rows of houses back from the foot of the bank. A line with no `levels` runs on the ground.

What the survey gives, north to south: a low bank at Elford; a cutting eight metres deep south of Willow Bottom Lane; the long cutting past Wigginton, nine metres deep at the Ashby road; a bank from there through Tamworth station, five and a half metres above the Trent Valley line; Bolebridge viaduct over the Anker meadows, the rails eight metres up; nearly level through Bolehall; a bank over the cut at Kettlebrook, the rails five metres above the water; a cutting at Wilnecote station, under Watling Street.

Because the game's ground is still flat, three figures are not the surveyed ones, and each is to be put back when the ground follows `heights.json`:

- At the cut the level is set from the water, 5.0 metres from water to rail, not from the fields, which fall away east of the line.
- At Watling Street the cutting is 6.2 metres deep where the survey has about 5.5, because the real road humps over the bridge and the game's cannot.
- North of the Anker the bank is held at eight metres up to the viaduct's end.

A line may also carry `viaducts`, each a name and the two ends of the structure in the sheet's pixels. Bolebridge viaduct is the only one: its ends are placed so that it comes out at the nineteen arches it has. Its arches are square to the line except the one over the Glascote road, which is skewed to the game's road and is wider than the real one.

`heights.json` was written before this line was traced, so it still holds the Birmingham to Derby line's own banks and cuttings as if they were natural ground. The next run of `python3 -m tools.map --heights` takes them out, as it does the other two railways'.

## The back streets and the courts

The one-inch sheet draws a town as its main roads and little else, so the back streets of Tamworth, Kettlebrook, Glascote, Fazeley and Wilnecote are read off a larger survey: the Ordnance Survey six-inch second edition, revised about 1900, from the National Library of Scotland (`https://mapseries-tilesets.s3.amazonaws.com/os/6inchsecond/{z}/{x}/{y}.png`, to zoom 17, the same Web Mercator tiles as the one-inch, so a pixel of the stitched sheet is four of its pixels). Nothing of it is kept in the repository; what is kept is what was read from it, in the same pixels as every other tracing.

- **Streets** are lines in `traced/roads.json` like any road, each named for the street it is: `tertiary` for a street with houses down it, `unclassified` for a lane such as King Street or Church Lane. Forty-three were added, from Market Street, George Street, Lower Gungate, Upper Gungate and Aldergate to Bamford Street in Glascote and Coleshill Street in Fazeley.
- **Courts** are lines of their own kind, `court`: the yards behind a street's frontage, entered through it, with a row of small houses at the yard's edge. Each is a straight line from the street's middle to the head of the yard, and the rows that stood in it are blocks in `traced/buildings.json`, named for the court, drawn on the side of the yard the survey hatches. The survey names none of them, so each is named for where it lies. The game paves a court three metres wide, with no kerb, garden or hedge, and its rows stand two metres from its middle (`tools/map/courts.py`).
- **Mill rows** at Fazeley, the long terraces on either bank of the Birmingham and Fazeley below the junction and the row at the Old Mill, are blocks too, and face the water.

Where a street or a court ends on another road, the frontage on that side of the road stops at its mouth (`tools/map/mouths.py`): the rows are cut to stand the joining road's distance from its middle, so a corner is two rows meeting, and a court's entry is a gap of five metres in the terrace.

Three things about the fit, because the main roads were traced from the one-inch sheet, which draws a road forty metres wide and moves it to make room:

- A street is traced where the six-inch puts it, and each end that meets a road already in the game is moved onto that road's middle line. Through the middle of Tamworth and at Fazeley the two surveys agree to a few metres.
- Kettlebrook's four streets lie where the survey puts them, west of the Kettlebrook road on its true line.
- Four main roads were moved onto the six-inch where the one-inch tracing had them well off it. The Lichfield to Tamworth road now comes down Colehill and Bolebridge Street to Bole Bridge, where it had run up to a hundred metres north through the gasworks. The Kettlebrook road starts at Bole Bridge and runs south beside the viaduct, and the Glascote road leaves it under the railway. The Glascote road bends south-east past Argyle Street into St George's Avenue and ends at the lane by Diamond Row. The Tamworth to Fazeley road leaves Lichfield Street by Silver Street, goes down the Holloway and over Lady Bridge, and keeps west of the Tame to the weir, where it had run down the river; the Bonehill road meets it at the public house south of the bridge.
- The Dolphin stands on the corner block the six-inch draws on the north side of the Glascote road opposite New Street, where the Campaign for Real Ale's map point puts it. The street between the two terraces east of the schools reaches the road by a dog-leg west of it.

The town outlines in `traced/villages.json` say where rows may stand. Tamworth's runs north to the Trent Valley line and up Upper Gungate beyond it, taking in Cherry Street and Cross Street, and stops short of the viaduct and of the meadows south of Lady Bridge; Kettlebrook and Glascote's takes in Kettlebrook's streets and stops at East View, where the houses stopped.

The survey is of about 1900. What was laid out between then and 1938, and which courts had been cleared by then, is not on it: the tracing holds what stood in 1900.

## The demo area

The demo is the canal from Whittington through Hopwas and Fazeley to Tamworth, and `demo-area-on-the-1900-map.webp` is its boundary, drawn in green on this map. The land's natural edges are the roads and the river marked there:

- the Lichfield road from Whittington Heath to Hopwas
- the lane south from Hopwas to Bonehill
- Watling Street through Fazeley and Wilnecote
- the Tame from Elford down to Coton
- the road north of Tamworth by Wigginton to Amington
- the road from Bonehill towards Bassett's Pole

On the water, obstacles close every way out upstream: the stop-planks at Huddlesford, the closed bottom gates of Glascote locks, and the chain across the Birmingham and Fazeley at Fazeley Junction.

## OpenStreetMap

The layers in `Assets/StreamingAssets/map/` other than `ground.json` and `period-map.jpg` are derived from OpenStreetMap: © OpenStreetMap contributors, available under the Open Database Licence (https://www.openstreetmap.org/copyright). The layers are a derived database and stay under the ODbL; the game that draws them is a produced work and must credit "© OpenStreetMap contributors" wherever it is shown or shipped.
