using System.Runtime.CompilerServices;
using SFML.Graphics;
using SFML.Graphics.Glsl;
using SFML.System;

class Map
{
    private Tile[,,] _map;
    private Tile _defaultTile = new Tile(false);
    private Random _random = new Random();

    private Image _imageMap;

    public event Action OnMapUpdated = delegate{};

    private int _sizeX;
    private int _sizeY;
    private int _sizeZ;

    public Vec3 MapSize => new Vec3(_sizeX, _sizeY, _sizeZ);
    public Texture MapAsTexture => new Texture(_imageMap);

    public bool PositionNotInMap(int mapPosX, int mapPosY, int mapPosZ) => mapPosX < 0 || mapPosX >= _sizeX || mapPosY < 0 || mapPosY >= _sizeY || mapPosZ < 0 || mapPosZ >= _sizeZ;

    public Map(int mapSizeX, int mapSizeY, int mapSizeZ)
    {
        _sizeX = mapSizeX;
        _sizeY = mapSizeY;
        _sizeZ = mapSizeZ;
        _map = new Tile[mapSizeX, mapSizeY, mapSizeZ];
        _imageMap = new Image(new Vector2u((uint)(_sizeX * _sizeZ), (uint)_sizeY));

        GenerateMap();

        for(int x = 0; x < _sizeX; x++)
        {
            for(int y = 0; y < _sizeY; y++)
            {
                for(int z = 0; z < _sizeZ; z++)
                {
                    UpdateTexturePixel(x, y, z);
                }
            }
        }
    }
    public Tile GetTile(Vector3f position)
    {
        int x = (int)MathF.Floor(position.X);
        int y = (int)MathF.Floor(position.Y);
        int z = (int)MathF.Floor(position.Z);
        
        if(PositionNotInMap(x, y, z))
            return _defaultTile;

        return _map[x, y, z];

        
    }

    private Tile GetGeneratedTile(int x, int y, int z)
    {
        Tile tile = _defaultTile; 

        float chance = (float)_random.NextDouble();
        float wallChance = 0.05f;
        float chanceInWall = chance / wallChance;
    
        if(chance < wallChance)
            tile = new Tile(true, true, (int)(chanceInWall * 6), false);
        
        
        if(y == 0 || y == _sizeY - 1)
            tile = new Tile(true, true, 4);

        if(x == 0 || x == _sizeX - 1)
            tile = new Tile(true, true, 1);

        if(z == 0 || z == _sizeZ - 1)
            tile = new Tile(true, true, 0); 
            
        return tile;
    }
    private void GenerateMap()
    {
        for(int x = 0; x < _sizeX; x++)
        {
            for(int y = 0; y < _sizeY; y++)
            {
                for(int z = 0; z < _sizeZ; z++)
                {
                    _map[x, y, z] = GetGeneratedTile(x, y, z);
                }
            }
        }
    }
    public void SetTile(Vector3f pos, Tile tile)
    {
        int x = (int)MathF.Floor(pos.X);
        int y = (int)MathF.Floor(pos.Y);
        int z = (int)MathF.Floor(pos.Z);

        if(PositionNotInMap(x, y, z))
            return;

        _map[x, y, z] = tile;
        UpdateTexturePixel(x, y, z);
        OnMapUpdated?.Invoke();
    }
    public void DeleteTile(Vector3f pos)
    {
        int x = (int)MathF.Floor(pos.X);
        int y = (int)MathF.Floor(pos.Y);
        int z = (int)MathF.Floor(pos.Z);

        if(PositionNotInMap(x, y, z))
            return;

        _map[x, y, z] = _defaultTile;
        UpdateTexturePixel(x, y, z);
        OnMapUpdated?.Invoke();
    }
    private void UpdateTexturePixel(int x, int y, int z)
    {
        Tile tile = _map[x, y, z];
        Vector2u pixelPosition = new Vector2u((uint)(x + z * _sizeX), (uint)y);
        Color pixelColor = new Color(
            (byte)(tile.HasWall ? 255 : 0),
            (byte)(tile.HasCollision ? 255 : 0),
            (byte)(tile.TextureId),
            (byte)(tile.IsMirror ? 255 : 0)
        );
        _imageMap.SetPixel(pixelPosition, pixelColor);
    }
}

struct Tile
{
    public bool HasWall;
    public bool HasCollision;
    public int TextureId;
    public bool IsMirror;

    public Tile(bool hasWall, bool hasCollision = false, int textureId = 0, bool isMirror = false)
    {
        HasWall = hasWall;
        HasCollision = hasCollision;
        TextureId = textureId;
        IsMirror = isMirror;
    }
}
