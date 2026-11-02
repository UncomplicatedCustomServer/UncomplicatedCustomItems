using System.Collections.Generic;
using System.Linq;
using LabApi.Features.Wrappers;

namespace UncomplicatedCustomItems.API.Features.CustomItemAPI
{
    public class CustomItemUtils
    {
        public static Pickup? FindTargetPickupInRoom(Room room, APICustomItem customItem)
        {
            List<Pickup> pickupsInRoom = [];
            if (customItem.ForceSameItemType)
            {
                pickupsInRoom = Pickup.List.Where(pickup => pickup.Room == room && pickup.Type == customItem.Item && !SummonedAPICustomItem.TryGet(pickup.Serial, out _) && !Utilities.IsSummonedCustomItem(pickup.Serial)).ToList();
            }
            else
                pickupsInRoom = Pickup.List.Where(pickup => pickup.Room == room && !SummonedAPICustomItem.TryGet(pickup.Serial, out _) && !Utilities.IsSummonedCustomItem(pickup.Serial)).ToList();

            return FilterAndSelectPickup(pickupsInRoom, customItem);
        }


        public static Pickup? FilterAndSelectPickup(List<Pickup> pickups, APICustomItem customItem)
        {
            if (customItem.ForceSameItemType)
                pickups = pickups.Where(pickup => pickup.Type == customItem.Item).ToList();

            return pickups.Count > 0 ? pickups.RandomItem() : null;
        }
    }
}