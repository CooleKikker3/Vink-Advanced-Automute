using System.Text.Json.Serialization;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers.Impostor;
using TownOfUs.Utilities;

namespace AdvancedAutoMute.Resources.Api;

using System.Linq;

[System.Serializable]
public class PlayerData
{
    public int Id;
    public string Name;
    public bool Dead;
    public bool Blackmailed;

    public PlayerData(Player player)
    {
        Id = player.Id;
        Name = player.Name;
        Dead = player.Dead;
        Blackmailed = player.Blackmailed;
    }
}

[System.Serializable]
public class PlayerDataList
{
    public PlayerData[] players;
}