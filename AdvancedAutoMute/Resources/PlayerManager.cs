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


namespace AdvancedAutoMute.Resources;

public partial class PlayerManager
{
    public List<Player> players { get; private set; }
    public bool inMeeting = true;

    public PlayerManager()
    {
        players = new List<Player>();
    }

    public void AddPlayer(int id, string name, bool dead, bool blackmailed)
    {
        // Work-around to fix double entries
        checkCurrentPlayers();
        
        if (GetPlayer(id) == null)
        {
            players.Add(new Player(id, name, dead, blackmailed));
        }
        
        AdvancedAutoMutePlugin.Instance.LogMessage("Aantal spelers: " + players.Count);
    }

    public void checkCurrentPlayers()
    {
        players.Clear();
        
        foreach(PlayerControl controller in PlayerControl.AllPlayerControls.ToArray())
        {
            players.Add(new Player(controller.PlayerId, controller.name, controller.Data.IsDead, false, controller));
            AdvancedAutoMutePlugin.Instance.LogMessage($"Speler doet mee aan meeting: {controller.name}");
        }
    }
    
    public Player? GetPlayer(string name)
    {
        return players.Find(p => p.Name == name);
    }

    public Player? GetPlayer(int Id)
    {
        return players.FirstOrDefault(p => p.Id == Id);
    }
    
    public void RemovePlayer(string name)
    {
        var player = GetPlayer(name);
        if (player != null)
            players.Remove(player);
            checkCurrentPlayers();
    }
    
    public void RemovePlayer(int Id)
    {
        var player = GetPlayer(Id);
        if (player != null)
            players.Remove(player);
    }

    public void Meeting(string pos)
    {
        checkCurrentPlayers();
        if (checkHost())
        {
            foreach (Player player in this.players)
            {
                AdvancedAutoMutePlugin.Instance.LogMessage($"{player.Name}, {player.Dead}, {player.Blackmailed}");
            }


            if (pos == "start")
            {
                inMeeting = true;
                AdvancedAutoMutePlugin.Instance.LogMessage("ER START NU EEN MEETING");
                foreach (Player player in this.players)
                {
                    player.updateInformation();
                    if (player.Dead || player.Blackmailed)
                    {
                        AdvancedAutoMutePlugin.Instance.LogMessage($"MUTE - Speler {player.Name}");
                    }
                    else
                    {
                        AdvancedAutoMutePlugin.Instance.LogMessage($" NO MUTE - Speler {player.Name}");
                    }
                }
            }
            else if (pos == "end")
            {
                inMeeting = false;
                AdvancedAutoMutePlugin.Instance.LogMessage("ER EINDIGD NU EEN MEETING");
                foreach (Player player in this.players)
                {
                    player.updateInformation();
                    if (player.Dead || player.Blackmailed)
                    {
                        AdvancedAutoMutePlugin.Instance.LogMessage($"NO MUTE - Speler {player.Name}");
                    }
                    else
                    {
                        AdvancedAutoMutePlugin.Instance.LogMessage($"MUTE - Speler {player.Name}");
                    }
                }
            }
        }
    }

    public bool checkHost()
    {
        return AmongUsClient.Instance.AmHost;
    }
}
