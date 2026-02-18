using SFML.Graphics;
using SFML.System;

class GameConfig
{
    public Vector2u WindowSize = new Vector2u(950, 950);
    public uint Fps = 60;
    public string CaptionName = "3D Raycaster";

    public Vector3f PlayerStartPosition = new Vector3f(50, 2, 50);
    public Vector3f PlayerColliderSize = new Vector3f(0.5f, 1.5f, 0.5f);

    public float MoveSpeed = 0.08f;
    public float Sensivity = 0.005f;
    public float JumpForce = 0.22f;

    public int MapSizeX = 100;
    public int MapSizeY = 100;
    public int MapSizeZ = 100;

    public string ShaderPath = "shader.frag";
    public string TexturesPath = "textures/";

    public string[] textureNames = 
    [
        "brick", "cloud", "gold", "lapis", "leaves", "log", "planks", "lily", "oof"
    ];

    public float RenderDistance = 100f;

    public Vector3f lightPos = new Vector3f(60.5f, 2f, 40.5f);
    public float lightDist = 20f;
}