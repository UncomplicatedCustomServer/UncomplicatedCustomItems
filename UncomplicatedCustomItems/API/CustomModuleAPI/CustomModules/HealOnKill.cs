using System;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;

namespace UncomplicatedCustomItems.API.CustomModuleAPI.CustomModules
{
    public class HealOnKill : CustomModuleBase
    {
        public override string Name => "HealOnKill";

        public float HealAmount { get; set; }
        public bool ConvertToAhpIfFull { get; set; }

        public override void Run(EventArgs eventArgs)
        {
            if (!Check(eventArgs))
                return;
                
            if (eventArgs is PlayerDeathEventArgs ev)
            {
                if (ev.Attacker == null || !Utilities.TryGetSummonedCustomItem(ev.Attacker.CurrentItem?.Serial ?? 0, out var item) || item?.CustomItem != CustomItem)
                    return;

                if (ev.Attacker.Health >= ev.Attacker.MaxHealth && ConvertToAhpIfFull)
                {
                    ev.Attacker.ArtificialHealth += HealAmount;
                }
                else
                {
                    ev.Attacker.Heal(HealAmount);
                }
            }
        }

        public override void RegisterEvents()
        {
            PlayerEvents.Death += Run;
        }

        public override void UnregisterEvents()
        {
            PlayerEvents.Death -= Run;
        }
    }
}