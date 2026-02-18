using SFML.Graphics;
using SFML.System;
using SFML.Window;

class Game
{
    private RenderWindow _window;
    private Shader _renderShader;

    private Texture _renderTexture;
    private Sprite _renderSprite; 

    private Map _map;
    private Camera _camera;
    private BoxCollider _playerCollider;
    private RigidbodyObject _playerRB;
    private PlayerController _playerController;
    private Builder _playerBuilder;
    private UIDrawer _uiDrawer;

    private List<Texture> _textures;

    public Game(GameConfig cfg)
    {
        _window = new RenderWindow(new VideoMode(cfg.WindowSize), cfg.CaptionName, Styles.Close, State.Windowed);
        _window.SetFramerateLimit(cfg.Fps);
        _window.Closed += (sender, e) => _window.Close();

        float screenAspect = (float)_window.Size.X / _window.Size.Y;

        _renderShader = new Shader(null, null, cfg.ShaderPath);
        _renderTexture = new Texture(cfg.WindowSize);
        _renderSprite = new Sprite(_renderTexture);

        _map = new Map(cfg.MapSizeX, cfg.MapSizeY, cfg.MapSizeZ);

        _camera = new Camera();
        _playerCollider = new BoxCollider(cfg.PlayerColliderSize);
        _playerRB = new RigidbodyObject(_playerCollider, _map, cfg.PlayerStartPosition);
        _playerController = new PlayerController(_camera, _playerRB, _window, cfg.MoveSpeed, cfg.Sensivity, cfg.JumpForce);
        _playerBuilder = new Builder(_window, _camera, _map, new Tile(true, true, 4, true));

        _uiDrawer = new UIDrawer(_window);

        _textures = new List<Texture>();

        UpdateTextureMap();
        
        _renderShader.SetUniform("renderDist", cfg.RenderDistance);
        _renderShader.SetUniform("screenAspect", screenAspect);

        _renderShader.SetUniform("mapSize", _map.MapSize);
        _renderShader.SetUniform("lightPos", cfg.lightPos);
        _renderShader.SetUniform("lightDist", cfg.lightDist);

        LoadTexures(cfg);

        _map.OnMapUpdated += UpdateTextureMap;
    }
    private void UpdateTextureMap()
    {
        _renderShader.SetUniform("tileMap", _map.MapAsTexture);
    }
    private void LoadTexures(GameConfig cfg)
    {
        foreach(string textureName in cfg.textureNames)
        {
            string texturePath = cfg.TexturesPath + textureName + ".png";
            _textures.Add(new Texture(texturePath));
        }

        _renderShader.SetUniform("brick", _textures[0]);
        _renderShader.SetUniform("cloud", _textures[1]);
        _renderShader.SetUniform("gold", _textures[2]);
        _renderShader.SetUniform("lapis", _textures[3]);
        _renderShader.SetUniform("leaves", _textures[4]);
        _renderShader.SetUniform("log", _textures[5]);
        _renderShader.SetUniform("planks", _textures[6]);
        _renderShader.SetUniform("lily", _textures[7]);
        _renderShader.SetUniform("oof", _textures[8]);
    }
    public void Run()
    {
        while (_window.IsOpen)
        {
            Update();
        }
    }
    private void UseDebugFunc()
    {
        if (Keyboard.IsKeyPressed(Keyboard.Key.E))
        {
            _renderShader.SetUniform("lightPos", _camera.Position);
        }
    }
    private void Update()
    {
        _window.DispatchEvents();

        _playerRB.Update();

        _camera.Position = _playerRB.Position + new Vector3f(0, 0.75f, 0);
        _playerController.ReadInput();

        _renderShader.SetUniform("cameraPosition", _camera.Position);
        _renderShader.SetUniform("cameraPitch", _camera.Pitch);
        _renderShader.SetUniform("cameraYaw", _camera.Yaw);

        UseDebugFunc();

        _window.Draw(_renderSprite, new RenderStates(_renderShader));
        _uiDrawer.DrawAll();

        _window.Display();
    }
}