using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using InnerNet;
using MiraAPI.Events;
using MiraAPI.PluginLoading;
using MiraAPI.Events;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using Reactor;
using Reactor.Utilities.Extensions;
using Reactor.Networking.Attributes;
using HarmonyLib;
using System.Linq;
using System.Collections;
using UnityEngine;
using AmongUs.GameOptions;
using Reactor.Utilities;
using Reactor.Utilities.Extensions;
using MiraAPI.Events;
using MiraAPI.Events.Mira;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Map;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.Utilities;


namespace AdvancedAutoMute.Events.Mira;

public class PlayerDeath
{
    public static void PlayerDeathEvent(PlayerDeathEvent @event)
    {
        if (AdvancedAutoMutePlugin.Manager.checkHost())
        {
            if (AdvancedAutoMutePlugin.Manager.inMeeting)
            {
                AdvancedAutoMutePlugin.Manager.Meeting("start");
            }
        }
    }
}