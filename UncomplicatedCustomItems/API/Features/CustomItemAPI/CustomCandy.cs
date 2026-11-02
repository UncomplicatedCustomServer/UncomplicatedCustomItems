using InventorySystem.Items.Usables.Scp330;
using LabApi.Events.Arguments.PlayerEvents;
using MEC;
using System.Collections.Generic;
using System.Linq;
using PlayerEvent = LabApi.Events.Handlers.PlayerEvents;

namespace UncomplicatedCustomItems.API.Features.CustomItemAPI
{
    public abstract class CustomCandy : APICustomItem
    {
        public static List<(CustomCandy, ushort, int)> Candyidx = [];

        /// <summary>
        /// Gets or sets the Candy Type to spawn as
        /// </summary>
        public abstract CandyKindID CandyType { get; set; }

        /// <summary>
        /// Gets or sets the hint message shown when the candy is eaten
        /// </summary>
        public virtual string EatingMessage { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the hint message duration
        /// </summary>
        public virtual float EatingMessageDuration { get; set; }

        /// <summary>
        /// Gets or sets whether the candy will be destroyed when the player uses it.
        /// </summary>
        public abstract bool DestroyOnUse { get; set; }

        /// <summary>
        /// Gets or sets the chance for the candy to spawn.
        /// </summary>
        public abstract float Chance { get; set; }

        /// <summary>
        /// Gets or sets whether the candy will apply its effects to the player.
        /// </summary>
        public abstract bool ApplyEffects { get; set; }

        /// <summary>
        /// Gets or sets whether the candy can spawn as a candy bag on the map
        /// </summary>
        public virtual bool AllowSpawningAsItem { get; set; }

        // TODO:
        // Test events.
        public override void RegisterEvents()
        {
            PlayerEvent.UsingItem += new LabApi.Events.LabEventHandler<PlayerUsingItemEventArgs>(InternalOnUsingItem);
            PlayerEvent.ItemUsageEffectsApplying += new LabApi.Events.LabEventHandler<PlayerItemUsageEffectsApplyingEventArgs>(InternalOnEffectsApplying);

            base.RegisterEvents();
        }

        public override void UnregisterEvents()
        {
            PlayerEvent.UsingItem -= new LabApi.Events.LabEventHandler<PlayerUsingItemEventArgs>(InternalOnUsingItem);
            PlayerEvent.ItemUsageEffectsApplying -= new LabApi.Events.LabEventHandler<PlayerItemUsageEffectsApplyingEventArgs>(InternalOnEffectsApplying);

            base.UnregisterEvents();
        }

        private void InternalOnUsingItem(PlayerUsingItemEventArgs ev)
        {
            if (ev.UsableItem.Base is not Scp330Bag bag)
                return;

            int index = bag.SelectedCandyId;
            if (index < 0 || index >= bag.Candies.Count || bag.Candies[index] != CandyType)
                return;

            CustomCandy? selected = List.OfType<CustomCandy>().FirstOrDefault(candy => candy.CandyType == bag.Candies[index]);
            if (selected != this)
                return;

            if (UnityEngine.Random.Range(0f, 100f) >= Chance)
                return;

            if (!Candyidx.Any(i => i.Item2 == bag.ItemSerial && i.Item3 == index))
                Candyidx.Add((this, bag.ItemSerial, index));

            OnUsing(ev);
            Timing.CallDelayed(Timing.WaitForOneFrame, () => OnUsed(ev));
        }

        private void InternalOnEffectsApplying(PlayerItemUsageEffectsApplyingEventArgs ev)
        {
            if (ev.UsableItem.Base is not Scp330Bag bag)
                return;

            int index = bag.SelectedCandyId;
            if (index < 0 || index >= bag.Candies.Count || bag.Candies[index] != CandyType)
                return;

            bool tracked = Candyidx.Any(i => i.Item1 == this && i.Item2 == bag.ItemSerial && i.Item3 == index);
            if (!tracked)
                return;

            ev.Player.SendHint(EatingMessage, EatingMessageDuration);

            if (!ApplyEffects)
            {
                if (DestroyOnUse)
                {
                    bag.TryRemove(index);
                    Candyidx.RemoveAll(i => i.Item2 == bag.ItemSerial && i.Item3 >= index);
                }

                InventorySystem.Items.Usables.UsableItemsController.GetHandler(ev.Player.ReferenceHub).CurrentUsable.Item?.OnUsingCancelled();
                ev.Player.Connection.Send(new InventorySystem.Items.Usables.StatusMessage(InventorySystem.Items.Usables.StatusMessage.StatusType.Cancel, bag.ItemSerial), 0);
                ev.IsAllowed = false;
                ev.ContinueProcess = false;
                return;
            }

            OnEffectsApplying(ev);
            Timing.CallDelayed(Timing.WaitForOneFrame, () => OnEffectsApplied(ev));
            Candyidx.RemoveAll(i => i.Item2 == bag.ItemSerial && i.Item3 >= index);
        }

        /// <summary>
        /// Called after <see cref="OnUsing"/> setting ev.IsAllowed will do nothing
        /// </summary>
        /// <param name="ev"></param>
        protected virtual void OnUsed(PlayerUsingItemEventArgs ev) { }
        protected virtual void OnUsing(PlayerUsingItemEventArgs ev) { }
        protected virtual void OnEffectsApplying(PlayerItemUsageEffectsApplyingEventArgs ev) { }

        /// <summary>
        /// Called after <see cref="OnEffectsApplying"/> setting ev.IsAllowed will do nothing
        /// </summary>
        /// <param name="ev"></param>
        protected virtual void OnEffectsApplied(PlayerItemUsageEffectsApplyingEventArgs ev) { }
    }
}