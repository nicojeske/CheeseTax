using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace CheeseTax.CheeseTaxCode;

/// <summary>
/// Every event presents its options through EventModel.SetEventState. When the local player's
/// event offers Chosen Cheese, start the song.
/// </summary>
[HarmonyPatch(typeof(EventModel), "SetEventState")]
public static class EventSetStatePatch
{
    [HarmonyPostfix]
    public static void Postfix(EventModel __instance, IEnumerable<EventOption> eventOptions)
    {
        try
        {
            if (!LocalContext.IsMe(__instance.Owner)) return;
            if (eventOptions.Any(OffersChosenCheese)) CheeseTaxPlayer.Play();
        }
        catch (Exception e)
        {
            MainFile.Logger.Error($"Cheese tax check failed: {e}");
        }
    }

    private static bool OffersChosenCheese(EventOption option) =>
        option.Relic is ChosenCheese
        || option.HoverTips.OfType<HoverTip>().Any(tip => tip.CanonicalModel is ChosenCheese);
}

/// <summary>
/// Stop the song when the player leaves the event room.
/// </summary>
[HarmonyPatch(typeof(EventRoom), nameof(EventRoom.Exit))]
public static class EventRoomExitPatch
{
    [HarmonyPrefix]
    public static void Prefix() => CheeseTaxPlayer.Stop();
}
