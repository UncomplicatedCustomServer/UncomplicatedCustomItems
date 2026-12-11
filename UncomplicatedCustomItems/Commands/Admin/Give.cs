using System;
using CommandSystem;
using LabApi.Features.Wrappers;
using System.Linq;
using System.Text.RegularExpressions;
using UncomplicatedCustomItems.API;
using UncomplicatedCustomItems.API.Features;
using UncomplicatedCustomItems.API.Features.CustomItemAPI;
using UncomplicatedCustomItems.API.Features.SpecificData;
using InventorySystem.Items.Usables.Scp330;
using UncomplicatedCustomItems.Events;
using MEC;
using InventorySystem.Items;

namespace UncomplicatedCustomItems.Commands.Admin
{
    internal class Give : Subcommand
    {
        public override string Name { get; } = "give";

        public override string Description { get; } = "Give a Custom Item to a specific player or to yourself";

        public override string VisibleArgs { get; } = "<Item Id> <Player Id/All>";

        public override int RequiredArgsCount { get; } = 1;

        public override string RequiredPermission { get; } = "uci.give";

        public override string[] Aliases { get; } = ["g"];

        private static string StripTags(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            return Regex.Replace(input, "<.*?>", "");
        }

        public override bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            object customItemobj = null!;
            if (uint.TryParse(arguments.At(0), out uint id))
            {
                if (Utilities.TryGetCustomItem(id, out CustomItem CustomItem))
                {
                    customItemobj = CustomItem;
                }

                else if (APICustomItem.CustomItems.TryGetValue(id, out var baseItem))
                {
                    customItemobj = baseItem;
                }
            }
            else
            {
                string name = StripTags(arguments.At(0));

                if (Utilities.TryGetCustomItemByName(name, out CustomItem CustomItem))
                {
                    customItemobj = CustomItem;
                }

                else if (APICustomItem.CustomItems.Values.Any(c => c.Name == name))
                {
                    customItemobj = APICustomItem.CustomItems.Values.FirstOrDefault(c => c.Name == name);
                }
            }

            if (customItemobj == null)
            {
                response = $"Custom item '{arguments.At(0)}' not found!";
                return false;
            }

            switch (customItemobj)
            {
                case CustomItem customItem:
                    if (customItem.Item == ItemType.SCP330 && customItem.CustomData is CandyData candyData)
                    {
                        if (arguments.Count == 2 && arguments.At(1).ToLower() == "all")
                        {
                            int given = 0;
                            foreach (Player player in Player.ReadyList)
                            {
                                if (player.Role is PlayerRoles.RoleTypeId.Spectator or PlayerRoles.RoleTypeId.Destroyed)
                                    continue;

                                if (Scp330Bag.TryAddCandy(player.ReferenceHub, candyData.CandyType))
                                    given++;
                            }

                            response = $"Successfully gave '{customItem.Name}' to {given} players!";
                            return given > 0;
                        }

                        Player? target = arguments.Count == 2 ? (int.TryParse(arguments.At(1), out int candyPlayerId) ? Player.Get(candyPlayerId) : null) : Player.Get(sender);
                        if (target == null)
                        {
                            response = "Player not found!";
                            return false;
                        }
                        else if (target.Role is PlayerRoles.RoleTypeId.Spectator or PlayerRoles.RoleTypeId.Destroyed)
                        {
                            response = "Cannot give items to spectators!";
                            return false;
                        }
                        else if (!Scp330Bag.TryAddCandy(target.ReferenceHub, candyData.CandyType))
                        {
                            response = $"{target.Nickname}'s Candy Bag is full!";
                            return false;
                        }

                        response = $"Successfully gave '{customItem.Name}' to player {target.Nickname}";
                        return true;
                    }

                    if (arguments.Count == 2)
                    {
                        if (arguments.At(1).ToLower() == "all")
                        {
                            foreach (Player player in Player.ReadyList.Where(p => !p.IsInventoryFull))
                                new SummonedCustomItem(customItem, player);

                            response = $"Successfully gave '{customItem.Name}' to all players!";
                            return true;
                        }
                        else
                        {
                            Player? target = int.TryParse(arguments.At(1), out int customItemPlayerId) ? Player.Get(customItemPlayerId) : null;
                            if (target == null)
                            {
                                response = "Player not found!";
                                return false;
                            }
                            else if (target.Role == PlayerRoles.RoleTypeId.Spectator || target.Role == PlayerRoles.RoleTypeId.Destroyed)
                            {
                                response = "Cannot give items to spectators!";
                                return false;
                            }
                            else if (target.IsInventoryFull)
                            {
                                response = $"{target.Nickname} Inventory is full!";
                                return false;
                            }
                            new SummonedCustomItem(customItem, target);
                            response = $"Successfully gave '{customItem.Name}' to player {target.Nickname}";
                            return true;
                        }
                    }
                    else
                    {
                        Player? target = Player.Get(sender);
                        if (target == null)
                        {
                            response = "Player not found!";
                            return false;
                        }
                        else if (target.Role == PlayerRoles.RoleTypeId.Spectator || target.Role == PlayerRoles.RoleTypeId.Destroyed)
                        {
                            response = "Cannot give items to spectators!";
                            return false;
                        }
                        else if (target.IsInventoryFull)
                        {
                            response = $"{target.Nickname} Inventory is full!";
                            return false;
                        }
                        new SummonedCustomItem(customItem, target);
                        response = $"Successfully gave '{customItem.Name}' to player {target.Nickname}";
                        return true;
                    }

                case APICustomItem baseCustomItem:
                    if (baseCustomItem.Item == ItemType.SCP330 && baseCustomItem is CustomCandy customCandy)
                    {
                        if (arguments.Count == 2 && arguments.At(1).ToLower() == "all")
                        {
                            int given = 0;
                            foreach (Player player in Player.ReadyList)
                            {
                                if (player.Role is PlayerRoles.RoleTypeId.Spectator or PlayerRoles.RoleTypeId.Destroyed)
                                    continue;

                                if (Scp330Bag.TryAddCandy(player.ReferenceHub, customCandy.CandyType))
                                    given++;
                            }

                            response = $"Successfully gave '{baseCustomItem.Name}' to {given} players!";
                            return given > 0;
                        }

                        Player? target = arguments.Count == 2 ? (int.TryParse(arguments.At(1), out int apiCandyPlayerId) ? Player.Get(apiCandyPlayerId) : null) : Player.Get(sender);
                        if (target == null)
                        {
                            response = "Player not found!";
                            return false;
                        }
                        else if (target.Role is PlayerRoles.RoleTypeId.Spectator or PlayerRoles.RoleTypeId.Destroyed)
                        {
                            response = "Cannot give items to spectators!";
                            return false;
                        }
                        else if (!Scp330Bag.TryAddCandy(target.ReferenceHub, customCandy.CandyType))
                        {
                            response = $"{target.Nickname}'s Candy Bag is full!";
                            return false;
                        }

                        response = $"Successfully gave '{baseCustomItem.Name}' to player {target.Nickname}";
                        return true;
                    }

                    if (arguments.Count == 2)
                    {
                        if (arguments.At(1).ToLower() == "all")
                        {
                            foreach (Player player in Player.ReadyList.Where(p => !p.IsInventoryFull))
                                new SummonedAPICustomItem(baseCustomItem, player);

                            response = $"Successfully gave '{baseCustomItem.Name}' to all players!";
                            return true;
                        }
                        else
                        {
                            Player? target = int.TryParse(arguments.At(1), out int apiItemPlayerId) ? Player.Get(apiItemPlayerId) : null;
                            if (target == null)
                            {
                                response = "Player not found!";
                                return false;
                            }
                            else if (target.Role == PlayerRoles.RoleTypeId.Spectator || target.Role == PlayerRoles.RoleTypeId.Destroyed)
                            {
                                response = "Cannot give items to spectators!";
                                return false;
                            }
                            else if (target.IsInventoryFull)
                            {
                                response = $"{target.Nickname} Inventory is full!";
                                return false;
                            }
                            new SummonedAPICustomItem(baseCustomItem, target);
                            response = $"Successfully gave '{baseCustomItem.Name}' to player {target.Nickname}";
                            return true;
                        }
                    }
                    else
                    {
                        Player? target = Player.Get(sender);
                        if (target == null)
                        {
                            response = "Player not found!";
                            return false;
                        }
                        else if (target.Role == PlayerRoles.RoleTypeId.Spectator || target.Role == PlayerRoles.RoleTypeId.Destroyed)
                        {
                            response = "Cannot give items to spectators!";
                            return false;
                        }
                        else if (target.IsInventoryFull)
                        {
                            response = $"{target.Nickname} Inventory is full!";
                            return false;
                        }
                        new SummonedAPICustomItem(baseCustomItem, target);
                        response = $"Successfully gave '{baseCustomItem.Name}' to player {target.Nickname}";
                        return true;
                    }
                    
                default:
                    response = "Invalid custom item type.";
                    return false;
            }
        }
    }
}