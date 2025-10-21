using System.Text.Json.Serialization;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers.Impostor;
using TownOfUs.Utilities;

namespace AdvancedAutoMute.Resources;

using System.Linq;

[System.Serializable]
public class Player
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool Dead { get; set; }
    public bool Blackmailed { get; set; }
    
    [JsonIgnore]
    public PlayerControl controller { get; set; }
    public Player(int id, string name, bool dead, bool blackmailed)
    {
        Id = id;
        Name = name;
        Dead = dead;
        Blackmailed = blackmailed;
    }
    
    public Player(int id, string name, bool dead, bool blackmailed, PlayerControl controller)
    {
        Id = id;
        Name = name;
        Dead = dead;
        Blackmailed = blackmailed;
        this.controller = controller;
    }

    public void updateInformation()
    {
        this.Blackmailed = false;
        foreach (BlackmailedModifier blackmailedModifier in controller.GetModifiers<BlackmailedModifier>())
        {
            this.Blackmailed = true;
        }

        PlayerControl currentplayer = PlayerControl.AllPlayerControls.ToArray().FirstOrDefault(p => p.PlayerId == Id);
        if (currentplayer != null && currentplayer.Data.IsDead)
        {
            this.Dead = true;
        }
        else
        {
            this.Dead = false;
        }
    }

    public void reset()
    {
        this.Blackmailed = false;
        this.Dead = false;
    }

}