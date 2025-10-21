
using AdvancedAutoMute.Events.Mira;
using AdvancedAutoMute.Resources;
using MiraAPI.Events.Vanilla.Player;

namespace AdvancedAutoMute;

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



[BepInPlugin(Id, "Vink: Advanced Automute", VersionString)]
[BepInDependency(ReactorPlugin.Id)]
[ReactorModFlags(Reactor.Networking.ModFlags.RequireOnHost)]
[BepInIncompatibility("MalumMenu")]
public partial class AdvancedAutoMutePlugin : BasePlugin, IMiraPlugin
{
    public const string Id = "com.CoenVink.AdvancedAutoMute";
    public const string VersionString = "0.0.1";
    public static System.Version Version = System.Version.Parse(VersionString);
    public const string VersionTag = "<color=#00F0FF></color>";


    public static AdvancedAutoMutePlugin Instance;
    public static PlayerManager Manager;
    public Harmony Harmony { get; } = new(Id);

    
    public override void Load()
    {
        Instance = this;
        Manager = new PlayerManager();
        ReactorCredits.Register("Vink: Advanced Automute", VersionString, true, ReactorCredits.AlwaysShow);
        
        MiraEventManager.RegisterEventHandler<PlayerJoinEvent>(AdvancedAutoMute.Events.Mira.PlayerJoin.PlayerJoinEvent);
        MiraEventManager.RegisterEventHandler<PlayerLeaveEvent>(AdvancedAutoMute.Events.Mira.PlayerLeave.PlayerLeaveEvent);
        MiraEventManager.RegisterEventHandler<StartMeetingEvent>(AdvancedAutoMute.Events.Mira.MeetingStart.StartMeetingEvent);
        MiraEventManager.RegisterEventHandler<EndMeetingEvent>(AdvancedAutoMute.Events.Mira.MeetingEnd.EndMeetingEvent);
        MiraEventManager.RegisterEventHandler<PlayerDeathEvent>(AdvancedAutoMute.Events.Mira.PlayerDeath.PlayerDeathEvent);
    }
    
    public string OptionsTitleText => "Vink: Advanced Automute";

    public ConfigFile GetConfigFile()
    {
        return Config;
    }


    public void LogMessage(string logMessage)
    {
        base.Log.LogInfo(logMessage);
    }
}