using System;
using CommandSystem;
using LabApi.Features.Wrappers;
using UncomplicatedCustomItems.API;
using UncomplicatedCustomItems.API.Features;

namespace UncomplicatedCustomItems.Commands
{
    public class EquipCustomItemDebug : Subcommand
    {
        public override string Name { get; } = "equipcustomitem";

        public override string Description { get; } = "";

        public override string VisibleArgs { get; } = string.Empty;

        public override int RequiredArgsCount { get; } = 2;

        public override string RequiredPermission { get; } = "uci.equipcustomitem";

        public override string[] Aliases { get; } = ["eci"];

        public override bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!Plugin.Instance.Config.Debug)
            {
                response = "Debug is disabled.";
                return false;
            }

            if (!int.TryParse(arguments.At(0), out int playerId) || !uint.TryParse(arguments.At(1), out uint itemId))
            {
                response = "Invalid player or item Id.";
                return false;
            }

            Player? player = Player.Get(playerId);
            if (player == null)
            {
                response = "Player not found!";
                return false;
            }

            foreach (Item item in player.Items)
            {
                if (Utilities.TryGetSummonedCustomItem(item.Serial, out var customItem) && customItem?.CustomItem.Id == itemId)
                    player.CurrentItem = item;
            }

            response = $"Equipped custom item {itemId} on {player.Nickname}.";
            return true;
        }
    }
}