using System;
using LabApi.Features.Console;
using LabApi.Loader.Features.Plugins;
using Random = UnityEngine.Random;

namespace SkyboxHubertSpawner;

public sealed class SkyboxHubertPlugin : Plugin<SkyboxHubertConfig>
{

    public override string Name => "SkyboxHubertSpawner";
    public override string Description => "Makes the Hubert skybox appear based on a configured chance";
    public override string Author => "Axwabo";
    public override Version Version => GetType().Assembly.GetName().Version;
    public override Version RequiredApiVersion { get; } = new(1, 1, 4);

    public override void Enable() => CharacterClassManager.OnRoundStarted += OnRoundStarted;

    public override void Disable() => CharacterClassManager.OnRoundStarted -= OnRoundStarted;

    private void OnRoundStarted()
    {
        if (SkyboxHubert._singleton)
            SkyboxHubert._singleton.NetworkHubert = Random.value < Config!.Chance;
        else
            Logger.Warn("SkyboxHubert not found!");
    }

}
