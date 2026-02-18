#version 130

uniform sampler2D tileMap;
uniform vec3 mapSize;

uniform float renderDist;

uniform vec3 cameraPosition;
uniform float cameraPitch;
uniform float cameraYaw;

uniform sampler2D brick;
uniform sampler2D cloud;
uniform sampler2D gold;
uniform sampler2D lapis;
uniform sampler2D leaves;
uniform sampler2D log;
uniform sampler2D planks;
uniform sampler2D lily;
uniform sampler2D oof;

uniform vec3 lightPos;
uniform float lightDist;

uniform float screenAspect;

int reflectCount;
int maxReflect = 10;
float shadowCap = 0.03;

struct HitData
{
    bool hit;
    vec3 pos;
    float dist;
    vec3 normal;
    int textId;
    bool mirror;
};

vec4 GetTexturePixel(int textureId, vec2 uv)
{
    switch(textureId)
    {
        case 0: return texture2D(brick, uv);
        case 1: return texture2D(cloud, uv);
        case 2: return texture2D(gold, uv);
        case 3: return texture2D(lapis, uv);
        case 4: return texture2D(leaves, uv);
        case 5: return texture2D(log, uv);
        case 6: return texture2D(planks, uv);
        case 7: return texture2D(lily, uv);
        case 8: return texture2D(oof, uv);
        default: return texture2D(brick, uv);
    }
}
bool PosInMap(vec3 mapPosition)
{
    return all(greaterThanEqual(mapPosition, vec3(0, 0, 0))) && all(lessThan(mapPosition, mapSize));
}

vec4 GetTileData(vec3 position)
{
    
    vec3 mapPosition = floor(position);

    if(!PosInMap(mapPosition))
        return vec4(0, 0, 0, 0);

    vec2 texturedPos = vec2(
        mapPosition.x + (mapPosition.z) * mapSize.x + 0.5, 
        mapPosition.y + 0.5
    );
    

    return texture2D(tileMap, texturedPos / vec2(mapSize.x * mapSize.z, mapSize.y));
}

HitData CastRay(vec3 origin, vec3 direction, float maxDist)
{
    vec3 mapPos = floor(origin);
    vec3 deltaDist = abs(vec3(1, 1, 1) / direction + 0.001);

    vec3 stepSize = sign(direction);

    vec3 sideDistance = ((mapPos - origin) * stepSize + step(0.0, direction)) * deltaDist;
    
    float dist = 0;
    vec3 normal = vec3(0);

    while(true)
    {
        float minSideDistance = min(min(sideDistance.x, sideDistance.y), sideDistance.z);
        dist = minSideDistance;

        vec3 minVec = vec3
        (   
            float(sideDistance.x == minSideDistance), 
            float(sideDistance.y == minSideDistance),  
            float(sideDistance.z == minSideDistance)
        );
        
        normal = -minVec * sign(stepSize);

        sideDistance += deltaDist * abs(normal);
        mapPos += stepSize * abs(normal);

        if(dist > maxDist)
        {
            HitData misHit;
            misHit.hit = false;
            return misHit;
        }   

        vec4 tile = GetTileData(mapPos);

        if(tile.r > 0)
        {
            vec3 rayPos = origin + direction * (dist - 0.0001);

            HitData hitData;

            hitData.hit = true;
            hitData.pos = rayPos;
            hitData.dist = dist;
            hitData.normal = normal;
            hitData.textId = int(tile.b * 255);
            hitData.mirror = tile.a > 0 ? true : false;

            return hitData;
        }
    }
}
vec2 GetTextureShift(HitData data)
{
    vec3 f = clamp(fract(data.pos), vec3(0), vec3(0.999));
    vec3 n = abs(data.normal);

    vec2 ts = f.zy * n.x + f.xz * n.y + f.xy * n.z;
    ts.y = 1 - ts.y;

    return ts;
}

vec3 UVToDir(vec2 uv)
{
    vec3 rayDir = normalize(vec3(uv.x, -uv.y, 1));

    float pcos = cos(cameraPitch);
    float psin = sin(cameraPitch);

    float ycos = cos(cameraYaw);
    float ysin = sin(cameraYaw);

    rayDir.yz = vec2
    (
        rayDir.y * pcos - rayDir.z * psin,
        rayDir.y * psin + rayDir.z * pcos
    );

    rayDir.xz = vec2
    (
        rayDir.x * ycos + rayDir.z * ysin,
        -rayDir.x * ysin + rayDir.z * ycos
    );

    return rayDir;
}

vec4 GetColor(HitData data)
{
    vec4 color = vec4(0, 0, 0, 1);
    vec2 textShift = GetTextureShift(data);
    color = GetTexturePixel(data.textId, textShift);

    return color;
}

float GetBright(HitData data, vec3 lightDir)
{
    float bright = 0;
    if(data.hit)
    { 
        float dotLight = dot(data.normal, lightDir);

        if(dotLight > 0)
        {
            float distToLight = distance(lightPos, data.pos);

            HitData shadowHit = CastRay(data.pos, lightDir, distToLight);

            if(distToLight < lightDist)
            {
                if(shadowHit.hit == false)
                {
                    bright = dotLight;
                    bright *= 1 - (distToLight / lightDist);
                }
            } 
        }
    }
    return bright;
}

float GetSpecularLight(HitData data, vec3 lightDir)
{
    vec3 cameraDir = normalize(cameraPosition - data.pos);
    vec3 reflectDir = reflect(-lightDir, data.normal);

    return pow(max(dot(cameraDir, reflectDir), 0.0), 32);  
}

HitData CastReflectRay(vec3 origin, vec3 pixelDir)
{
    float totalDist = 0;
    
    HitData hitData = CastRay(origin, pixelDir, renderDist);

    totalDist = hitData.dist;

    reflectCount = 0;

    vec3 prevDir = pixelDir;
    while(hitData.mirror)
    {
        prevDir = reflect(prevDir, hitData.normal);
        hitData = CastRay(hitData.pos, prevDir, renderDist);
        totalDist += hitData.dist;

        reflectCount ++;

        if(reflectCount > maxReflect)
        {
            hitData.hit = false;
        }
    }

    hitData.dist = totalDist;

    return hitData;
}
float GetFog(float dist)
{
    float fogShift = 0.5;

    float k = dist / renderDist;

    k = max(k - fogShift, 0) * (1 / (1 - fogShift));

    return k;
}
void main()
{
    vec2 uv = gl_TexCoord[0].xy * 2 - vec2(1, 1);
    uv.x *= screenAspect;
    vec3 fogColor = vec3(0, 0.07, 0.1);

    vec3 pixelDir = UVToDir(uv);

    HitData hitData = CastReflectRay(cameraPosition, pixelDir);

    vec4 color;
    color.rgb = fogColor;

    if(hitData.hit == true)
    {
        color = GetColor(hitData);
        vec3 lightDir = normalize(lightPos - hitData.pos);
        float bright = GetBright(hitData, lightDir);
        float specular = GetSpecularLight(hitData, lightDir);

        if(bright == 0)
        {
            color.rgb *= shadowCap; 
        }
        else
        {
            bright = bright * (1 - shadowCap) + shadowCap;
            color.rgb *= bright;  
            color.rgb += vec3(specular) * bright;
        }
        
        color.rgb = pow(color.rgb, vec3(0.45));

        if(reflectCount > 0)
            color.rgb *= 1 - float(reflectCount) / (maxReflect + 1);

        float fog = GetFog(hitData.dist);

        color.rgb = mix(color.rgb, fogColor, fog);
    }

    color.a = 1;
    gl_FragColor = color;
}