# The farms of 1938

The game stands a farmstead at each farm the 1900 one-inch sheet names in the demo area, and one more at Dunstall for the Rooks and Rats job. `traced/farms.json` holds one line per farm: where the sheet draws it, and four words the game builds it from. This note says where each word came from, so that a photograph or a record can correct it. To change a farm, change its line and run `python3 -m tools.map --traced`.

## What the records say

- **Tamhorn Park Farm** is a Grade II* farmhouse (list entry 1180228): early eighteenth century, red brick with flared headers, hipped plain tile roofs, two storeys and an attic, five bays of sashes under segmental heads, three gabled dormers and a central door with a rectangular overlight. The game's `FiveBayWithAttic` house is built to that description.
- **Bonehill Farm** is the Grade II Bonehill Farmhouse on the north-west side of Bonehill Road (list entry 1038786), which the 1900 sheet labels Bonehill Cottage: early nineteenth century, plastered and painted white, hipped plain tile roof, two storeys, three sixteen-pane sashes and a pedimented doorcase. The game's `LimewashedHipped` house is built to that description.
- **Dunstall Farm** is a recorded historic farmstead with no building description found; the bridge beside it is listed. The 1900 sheet draws the farm on the north-east side of the cut, astride Dunstall Lane east of the bridge. The story puts the stackyard of the Rooks and Rats job on the west bank, so the game stands the steading behind that stackyard, on the story's bank, until that is settled.

## What is a likely guess

Staffordshire's farmstead survey (Historic England and the county council) says that lowland farmsteads here are mostly eighteenth and nineteenth century red brick under plain clay tiles, that more than half around Tamworth and Lichfield are regular courtyards, about a fifth L-plans and many of the rest U-plans, that timber-framed barns are rare and usually nogged in brick, and that the farmhouse often stands apart and looks away from the yard. With no record for a farm, its yard plan, barn walling and house are shared out in about those proportions: the larger farms and park farms as courtyards, the small ones as L-plans. Which farms had a Dutch barn by 1938 is also a guess: eight of the twelve do.

| Farm | Yard | Barn | House | Dutch barn | From |
| --- | --- | --- | --- | --- | --- |
| Hill Farm | U-plan | brick | brick, gabled | yes | guess |
| Hurst Farm | courtyard | brick | brick, hipped | yes | guess |
| Fisherwick Park Farm | courtyard | brick | brick, hipped | yes | guess |
| Hademore Farm | L-plan | timber framed | brick, gabled | no | guess |
| Brook Leasow | L-plan | brick | brick, gabled | no | guess |
| Tamhorn Park Farm | courtyard | brick | five bays with attic | yes | house from the listing |
| Hopwas Farm | U-plan | timber framed | brick, gabled | yes | guess |
| The Bodnets | L-plan | brick | brick, gabled | no | guess |
| Bonehill Farm | U-plan | brick | limewashed, hipped | no | house from the listing |
| Mile Oak Farm | courtyard | brick | brick, hipped | yes | guess |
| Bangley Farm | courtyard | brick | brick, gabled | yes | guess |
| Kettlebrook Farm | courtyard | brick | brick, gabled | yes | guess |
| Dunstall Farm (not traced) | courtyard | brick | brick, gabled | yes | guess |

The words a line may use are `LPlan`, `UPlan` or `Courtyard` for the yard, `Brick` or `TimberFramed` for the barn, and `BrickGabled`, `BrickHipped`, `LimewashedHipped` or `FiveBayWithAttic` for the house. The game refuses any other word by name.

## What a photograph would settle

For each farm: which way the house faces and how many bays it has, whether the roof is hipped or gabled and tiled or slated, what the barn is walled in and where its great doors are, the pattern of its ventilation slits, and whether a curved-roofed Dutch barn stands in the rickyard and what colour its sheeting is.
