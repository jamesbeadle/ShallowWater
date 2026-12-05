#ifndef SHALLOW_WATER_MARGIN_PLANTS_INCLUDED
#define SHALLOW_WATER_MARGIN_PLANTS_INCLUDED

#define STEMS 6
#define BLADES 11
#define THINNEST_PIXELS 0.75
#define STEM_SALT 91.3
#define STEM_SWAY_METRES 0.035
#define STEM_SWAY_SPEED 1.7
#define SHORTEST_STEM 0.58
#define REED_FAN 0.22
#define REED_WANDER 0.16
#define REED_BOW 0.035
#define REED_STEM_FOOT 0.0045
#define REED_STEM_TIP 0.002
#define REED_NODE_METRES 0.23
#define REED_BARE_SHARE 0.2
#define REED_LEAF_REACH 0.3
#define REED_LEAF_RISE 0.3
#define REED_LEAF_DROOP 0.2
#define REED_LEAF_WIDTH 0.011
#define REED_LEAVES_KEPT 0.72
#define REED_LEAVES_DOWNWIND 0.72
#define PLUMED_STEMS 0.5
#define PLUME_LENGTH 0.27
#define PLUME_BELOW_THE_TIP 0.03
#define PLUME_HALF_WIDTH 0.05
#define PLUME_NOD 0.07
#define PLUME_STRANDS 150.0
#define PLUME_STRAND_LENGTHS 22.0
#define STEM_SPREAD 0.72
#define FAINTEST_COVER 0.001
#define STRAP_FAN 0.3
#define STRAP_BOW 0.07
#define STRAP_FOOT 0.011
#define STRAP_TIP 0.0025
#define HEADED_SLOTS 0.34
#define HEAD_BELOW_THE_TIP 0.1
#define HEAD_HALF_LENGTH 0.1
#define HEAD_HALF_WIDTH 0.017
#define SEDGE_BLADE_WIDTH 0.008
#define SEDGE_FOOT_SPREAD 0.16
#define RUSH_STEMS 15
#define RUSH_FOOT_SPREAD 0.09
#define RUSH_FAN 0.8
#define RUSH_BOW 0.3
#define RUSH_SHORTEST 0.55
#define RUSH_STEM_FOOT 0.0019
#define RUSH_STEM_TIP 0.0007
#define RUSH_FLOWERED 0.5
#define RUSH_FLOWER_UP_THE_STEM 0.78
#define RUSH_FLOWER_RADIUS 0.009
#define RUSH_FLOWER_ASIDE 0.007
#define MASS_FROM_METRES_A_PIXEL 0.02
#define MASS_BY_METRES_A_PIXEL 0.08
#define MASS_TUFTS_PER_METRE 5.0

struct PlantCover
{
    float amount;
    float tone;
    float head;
};

float Stroke(float across, float halfWidth, float pixelMetres)
{
    float drawn = max(halfWidth, pixelMetres * THINNEST_PIXELS);
    return saturate((drawn - abs(across)) / pixelMetres + 0.5);
}

PlantCover Laid(PlantCover under, float amount, float tone, float head)
{
    bool isOnTop = amount >= max(under.amount, FAINTEST_COVER);
    PlantCover cover;
    cover.amount = max(under.amount, amount);
    cover.tone = isOnTop ? tone : under.tone;
    cover.head = isOnTop ? head : under.head;
    return cover;
}

float StemAcross(float2 place, float4 card, float stem, float2 fanAndBow, out float tall)
{
    float2 chance = Hash22(float2(card.y * STEM_SALT + stem, stem * 7.1));
    float2 shape = Hash22(float2(card.y * STEM_SALT + stem, stem * 3.3 + 13.0));
    float foot = (stem + 0.5 - STEMS * 0.5 + (chance.x - 0.5) * 0.8) * card.z * STEM_SPREAD / STEMS;
    float lean = foot / card.z * fanAndBow.x + (shape.x - 0.5) * REED_WANDER;
    float bow = (shape.y - 0.5) * fanAndBow.y + sign(foot) * fanAndBow.y * 0.5;
    float lift = place.y / card.x;
    float sway = sin(_Time.y * STEM_SWAY_SPEED + (chance.x + card.y) * 40.0) * STEM_SWAY_METRES * lift * lift;
    tall = card.x * lerp(SHORTEST_STEM, 1.0, chance.y);
    return place.x - (foot + lean * place.y + bow * place.y * place.y + sway);
}

float Blade(float2 fromTheNode, float3 reachRiseDroop, float halfWidth, float pixelMetres)
{
    float along = fromTheNode.x / reachRiseDroop.x;
    float isAlongIt = step(0.0, along) * step(along, 1.0);
    float height = reachRiseDroop.y * along - reachRiseDroop.z * along * along;
    float slope = (reachRiseDroop.y - 2.0 * reachRiseDroop.z * along) / abs(reachRiseDroop.x);
    float apart = (fromTheNode.y - height) / sqrt(1.0 + slope * slope);
    float taper = (1.0 - along * along) * smoothstep(0.0, 0.08, along);
    return Stroke(apart, halfWidth * taper, pixelMetres) * isAlongIt * step(0.02, taper);
}

float ReedLeaf(float2 place, float4 card, float stem, float node, float2 acrossAndTall, float pixelMetres)
{
    float2 chance = Hash22(float2(card.y * STEM_SALT + stem * 17.0, node));
    float nodeHeight = (node + 0.3 * chance.x) * REED_NODE_METRES + card.x * REED_BARE_SHARE;
    float isGrown = step(chance.y, REED_LEAVES_KEPT) * step(nodeHeight, acrossAndTall.y * 0.93) * step(0.0, node);
    float downwind = frac(card.y * 37.0) < 0.5 ? 1.0 : -1.0;
    float side = frac(chance.y * 13.7) < REED_LEAVES_DOWNWIND ? downwind : -downwind;
    float size = 0.7 + 0.6 * chance.x;
    float3 reachRiseDroop = float3(side * REED_LEAF_REACH, REED_LEAF_RISE, REED_LEAF_DROOP * (0.6 + 0.8 * frac(chance.x * 9.1))) * size;
    float2 fromTheNode = float2(acrossAndTall.x, place.y - nodeHeight);
    return Blade(fromTheNode, reachRiseDroop, REED_LEAF_WIDTH * size, pixelMetres) * isGrown;
}

float Plume(float2 fromTheTip, float seed, float2 place, float pixelMetres)
{
    float along = (fromTheTip.y + PLUME_BELOW_THE_TIP) / PLUME_LENGTH;
    float isAlongIt = step(0.0, along) * step(along, 1.0);
    float reach = saturate(along);
    float nod = (frac(seed * 37.0) < 0.5 ? 1.0 : -1.0) * PLUME_NOD;
    float halfWidth = PLUME_HALF_WIDTH * sqrt(reach) * (1.0 - reach) * 2.2;
    float strands = ValueNoise(place * float2(PLUME_STRANDS, PLUME_STRAND_LENGTHS)) * saturate(1.0 - pixelMetres * PLUME_STRANDS * 0.5);
    float inside = halfWidth * (1.0 - 0.75 * strands) - abs(fromTheTip.x - nod * reach * reach);
    return saturate(inside / pixelMetres + 0.5) * isAlongIt;
}

PlantCover Reed(float2 place, float4 card, float pixelMetres)
{
    PlantCover cover = (PlantCover)0;
    for (int slot = 0; slot < STEMS; slot++)
    {
        float stem = float(slot);
        float tall;
        float across = StemAcross(place, card, stem, float2(REED_FAN, REED_BOW), tall);
        float tone = Hash21(float2(card.y * STEM_SALT + stem, 5.5));
        float halfWidth = lerp(REED_STEM_FOOT, REED_STEM_TIP, saturate(place.y / tall));
        cover = Laid(cover, Stroke(across, halfWidth, pixelMetres) * step(place.y, tall), tone, 0.0);
        float node = floor((place.y - card.x * REED_BARE_SHARE) / REED_NODE_METRES);
        cover = Laid(cover, ReedLeaf(place, card, stem, node, float2(across, tall), pixelMetres), frac(tone + node * 0.37), 0.0);
        cover = Laid(cover, ReedLeaf(place, card, stem, node - 1.0, float2(across, tall), pixelMetres), frac(tone + node * 0.37 - 0.37), 0.0);
        float isPlumed = step(frac(tone * 7.7), PLUMED_STEMS);
        cover = Laid(cover, Plume(float2(across, place.y - tall), card.y + stem, place, pixelMetres) * isPlumed, tone, 1.0);
    }
    return cover;
}

float Head(float across, float fromTheMiddle, float pixelMetres)
{
    float beyondTheEnds = max(0.0, abs(fromTheMiddle) - HEAD_HALF_LENGTH + HEAD_HALF_WIDTH);
    return Stroke(length(float2(across, beyondTheEnds)), HEAD_HALF_WIDTH, pixelMetres);
}

PlantCover Reedmace(float2 place, float4 card, float pixelMetres)
{
    PlantCover cover = (PlantCover)0;
    for (int slot = 0; slot < STEMS; slot++)
    {
        float stem = float(slot);
        float tall;
        float across = StemAcross(place, card, stem, float2(STRAP_FAN, STRAP_BOW), tall);
        float tone = Hash21(float2(card.y * STEM_SALT + stem, 5.5));
        float isHeaded = step(frac(tone * 7.7), HEADED_SLOTS);
        float lift = saturate(place.y / tall);
        float strap = lerp(STRAP_FOOT, STRAP_TIP, lift * lift);
        float stalk = lerp(REED_STEM_FOOT, REED_STEM_TIP, lift);
        float standing = tall * lerp(1.0, 0.88, isHeaded);
        cover = Laid(cover, Stroke(across, lerp(strap, stalk, isHeaded), pixelMetres) * step(place.y, standing), tone, 0.0);
        float headMiddle = standing - HEAD_BELOW_THE_TIP - HEAD_HALF_LENGTH;
        cover = Laid(cover, Head(across, place.y - headMiddle, pixelMetres) * isHeaded, tone, 1.0);
    }
    return cover;
}

PlantCover Sedge(float2 place, float4 card, float pixelMetres)
{
    PlantCover cover = (PlantCover)0;
    for (int slot = 0; slot < BLADES; slot++)
    {
        float blade = float(slot);
        float2 chance = Hash22(float2(card.y * STEM_SALT + blade, blade * 7.1));
        float2 shape = Hash22(float2(card.y * STEM_SALT + blade, blade * 3.3 + 13.0));
        float side = fmod(blade, 2.0) < 0.5 ? 1.0 : -1.0;
        float foot = (chance.x - 0.5) * SEDGE_FOOT_SPREAD;
        float rise = card.x * lerp(0.95, 1.5, shape.x);
        float reach = side * card.z * lerp(0.1, 0.46, chance.y);
        float droop = rise * lerp(0.35, 0.85, abs(reach) / (card.z * 0.46)) * lerp(0.8, 1.2, shape.y);
        float sway = sin(_Time.y * STEM_SWAY_SPEED + (chance.x + card.y) * 40.0) * STEM_SWAY_METRES * place.y / card.x;
        float amount = Blade(float2(place.x - foot - sway, place.y), float3(reach, rise, droop), SEDGE_BLADE_WIDTH, pixelMetres);
        cover = Laid(cover, amount, chance.y, 0.0);
    }
    return cover;
}

PlantCover Rush(float2 place, float4 card, float pixelMetres)
{
    PlantCover cover = (PlantCover)0;
    for (int slot = 0; slot < RUSH_STEMS; slot++)
    {
        float stem = float(slot);
        float2 chance = Hash22(float2(card.y * STEM_SALT + stem, stem * 7.1));
        float2 shape = Hash22(float2(card.y * STEM_SALT + stem, stem * 3.3 + 13.0));
        float aside = (stem + chance.x) / RUSH_STEMS - 0.5;
        float lean = aside * RUSH_FAN * card.z / card.x;
        float bow = aside * RUSH_BOW * card.z / (card.x * card.x) * shape.y;
        float tall = card.x * lerp(RUSH_SHORTEST, 1.0, chance.y) * (1.0 - aside * aside);
        float lift = place.y / card.x;
        float sway = sin(_Time.y * STEM_SWAY_SPEED + (chance.x + card.y) * 40.0) * STEM_SWAY_METRES * 0.5 * lift * lift;
        float middle = aside * RUSH_FOOT_SPREAD + lean * place.y + bow * place.y * place.y + sway;
        float across = (place.x - middle) / sqrt(1.0 + lean * lean);
        float halfWidth = lerp(RUSH_STEM_FOOT, RUSH_STEM_TIP, saturate(place.y / tall));
        cover = Laid(cover, Stroke(across, halfWidth, pixelMetres) * step(place.y, tall), chance.y, 0.0);
        float2 fromTheFlower = float2(across - RUSH_FLOWER_ASIDE * sign(aside), place.y - tall * RUSH_FLOWER_UP_THE_STEM);
        float isFlowered = step(shape.x, RUSH_FLOWERED);
        cover = Laid(cover, Stroke(length(fromTheFlower), RUSH_FLOWER_RADIUS, pixelMetres) * isFlowered, chance.y, 1.0);
    }
    return cover;
}

float Mass(float2 place, float4 card, float plant)
{
    float ragged = ValueNoise(float2(place.x * MASS_TUFTS_PER_METRE + card.y * 31.0, card.y * 7.0));
    float side = abs(place.x) / (card.z * 0.5);
    float dome = sqrt(saturate(1.0 - side * side));
    float top = plant < 1.5 ? lerp(SHORTEST_STEM, 1.0, ragged) * step(side, 0.92) : 0.75 * dome * lerp(0.6, 1.0, ragged);
    return step(place.y, card.x * top);
}

PlantCover MarginPlant(float2 place, float4 card, float plant)
{
    float pixelMetres = max(max(fwidth(place.x), fwidth(place.y)), 1e-5);
    PlantCover cover;
    if (plant < 0.5) cover = Reed(place, card, pixelMetres);
    else if (plant < 1.5) cover = Reedmace(place, card, pixelMetres);
    else if (plant < 2.5) cover = Sedge(place, card, pixelMetres);
    else cover = Rush(place, card, pixelMetres);
    float farAway = smoothstep(MASS_FROM_METRES_A_PIXEL, MASS_BY_METRES_A_PIXEL, pixelMetres);
    cover.amount = lerp(cover.amount, Mass(place, card, plant), farAway);
    cover.tone = lerp(cover.tone, ValueNoise(place * MASS_TUFTS_PER_METRE + card.y * 17.0), farAway);
    cover.head *= 1.0 - farAway;
    return cover;
}

#endif
