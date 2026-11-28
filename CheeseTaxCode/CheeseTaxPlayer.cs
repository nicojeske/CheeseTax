using System.Reflection;
using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes;

namespace CheeseTax.CheeseTaxCode;

/// <summary>
/// Plays and stops the cheese tax song. Only one instance plays at a time.
/// </summary>
public static class CheeseTaxPlayer
{
    private const string SongFileName = "CheeseTax.ogg";

    // Same bus the game uses for its Godot-side sounds, so the SFX volume slider applies.
    private static readonly StringName SfxBus = new("SFX");

    private static AudioStreamOggVorbis? _stream;
    private static AudioStreamPlayer? _player;

    public static bool IsPlaying => _player != null && GodotObject.IsInstanceValid(_player);

    public static void Play()
    {
        try
        {
            if (IsPlaying) return;

            var game = NGame.Instance;
            if (game == null) return;

            _stream ??= LoadSong();
            if (_stream == null) return;

            var player = new AudioStreamPlayer
            {
                Name = "CheeseTaxPlayer",
                Stream = _stream,
                Bus = SfxBus,
            };
            player.Finished += () => Release(player);
            player.Ready += () => player.Play(); // AddChildSafely may defer adding the node to the tree.
            game.AddChildSafely(player);
            _player = player;
            MainFile.Logger.Info("Chosen Cheese spotted - playing the cheese tax song.");
        }
        catch (Exception e)
        {
            MainFile.Logger.Error($"Failed to play cheese tax song: {e}");
        }
    }

    public static void Stop()
    {
        try
        {
            if (_player == null) return;
            var player = _player;
            if (GodotObject.IsInstanceValid(player)) player.Stop();
            Release(player);
        }
        catch (Exception e)
        {
            MainFile.Logger.Error($"Failed to stop cheese tax song: {e}");
        }
    }

    private static void Release(AudioStreamPlayer player)
    {
        if (ReferenceEquals(_player, player)) _player = null;
        if (GodotObject.IsInstanceValid(player)) player.QueueFree();
    }

    private static AudioStreamOggVorbis? LoadSong()
    {
        var dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "";
        var path = Path.Combine(dir, SongFileName);
        if (!File.Exists(path))
        {
            MainFile.Logger.Error($"Cheese tax song not found at '{path}'.");
            return null;
        }
        return AudioStreamOggVorbis.LoadFromFile(path);
    }
}
