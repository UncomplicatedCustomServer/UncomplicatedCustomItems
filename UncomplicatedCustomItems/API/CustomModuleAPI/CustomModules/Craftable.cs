using System;
using System.Linq;
using LabApi.Events.Arguments.Scp914Events;
using LabApi.Events.Handlers;
using Scp914;
using UncomplicatedCustomItems.API.Features;
using InventorySystem.Items;
using UncomplicatedCustomItems.API.Features.Manager;

namespace UncomplicatedCustomItems.API.CustomModuleAPI.CustomModules
{
    public class Craftable : CustomModuleBase
    {
        public override string Name => "Craftable";

        public Scp914KnobSetting KnobSetting { get; set; }
        public ItemType OriginalItem { get; set; }
        public float Chance { get; set; } = 100f;

        public override void OnRegistered()
        {
            Scp914Events.ProcessingPickup += OnProcessingPickup;
            Scp914Events.ProcessingInventoryItem += OnProcessingInventoryItem;
        }

        public override void OnDestroyed()
        {
            if (CustomItem == null)
            {
                Scp914Events.ProcessingPickup -= OnProcessingPickup;
                Scp914Events.ProcessingInventoryItem -= OnProcessingInventoryItem;
            }

            base.OnDestroyed();
        }

        private static void OnProcessingPickup(Scp914ProcessingPickupEventArgs ev)
        {
            if (ev.Pickup == null || !ev.IsAllowed)
                return;

            foreach (CustomItem customItem in Features.CustomItem.CustomItems.Values.ToArray())
            {
                Craftable? recipe = customItem.CustomModules.Keys.OfType<Craftable>()
                    .FirstOrDefault(candidate => candidate.OriginalItem == ev.Pickup.Type && candidate.KnobSetting == ev.KnobSetting);

                if (recipe == null || UnityEngine.Random.Range(0f, 100f) >= recipe.Chance)
                    continue;

                try
                {
                    new SummonedCustomItem(customItem, ev.NewPosition);
                    ev.IsAllowed = false;

                    if (Utilities.TryGetSummonedCustomItem(ev.Pickup.Serial, out SummonedCustomItem? processedPickup) && processedPickup != null)
                    {
                        processedPickup.Destroy();
                    }
                    else
                        ev.Pickup.Destroy();
                    LogManager.Debug($"CustomItem created successfully at {ev.NewPosition}");
                    return;
                }
                catch (Exception ex)
                {
                    LogManager.Error($"Error during Craftable CustomItem creation: {ex.Message}\n{ex.StackTrace}");
                }
            }
        }

        private static void OnProcessingInventoryItem(Scp914ProcessingInventoryItemEventArgs ev)
        {
            if (ev.Item == null || ev.Player == null || !ev.IsAllowed)
                return;

            foreach (CustomItem customItem in Features.CustomItem.CustomItems.Values.ToArray())
            {
                Craftable? recipe = customItem.CustomModules.Keys.OfType<Craftable>().FirstOrDefault(candidate => candidate.OriginalItem == ev.Item.Type && candidate.KnobSetting == ev.KnobSetting);
                if (recipe == null || UnityEngine.Random.Range(0f, 100f) >= recipe.Chance)
                    continue;

                ev.IsAllowed = false;

                if (Utilities.TryGetSummonedCustomItem(ev.Item.Serial, out SummonedCustomItem? processedItem) && processedItem != null)
                {
                    processedItem.Destroy();
                }
                else
                    ev.Player.RemoveItem(ev.Item);

                new SummonedCustomItem(customItem, ev.Player);
                LogManager.Debug($"Gave {customItem.Name} to {ev.Player.Nickname}...");
                return;
            }
        }
    }
}