using System.ComponentModel;

namespace SkyboxHubertSpawner;

public sealed class SkyboxHubertConfig
{

    [Description("The chance for the Hubert skybox to spawn (0-1)")]
    public float Chance { get; set; } = 1;

}
