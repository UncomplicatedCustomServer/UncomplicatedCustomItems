#if EXILED
using Exiled.API.Features;
using Exiled.Loader;
#else
using LabApi.Features.Wrappers;
#endif
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UncomplicatedCustomItems.API.Features.SpecificData;
using UncomplicatedCustomItems.API.Enums;
using UnityEngine;
using YamlDotNet.Core;
using InventorySystem.Items.Usables.Scp330;
using UncomplicatedCustomItems.API.ItemUpdater;
using LabApi.Loader.Features.Yaml;
using System.Linq;
using InventorySystem.Items;

namespace UncomplicatedCustomItems.API.Features.Manager
{
    public class FileConfig
    {
        private FileSystemWatcher? DirWatcher { get; set; }
        private FileSystemWatcher? PortWatcher { get; set; }
        private FileSystemWatcher? ActionsWatcher { get; set; }

        private readonly Dictionary<string, uint> _itemFiles = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, uint> _actionFiles = new(StringComparer.OrdinalIgnoreCase);

        public static readonly List<YAMLCustomItem> _examples =
        [
            new()
            {
                CustomData = YAMLCaster.Encode(new ItemData()
                {
                    Data =
                    [
                        new()
                        {
                            Event = ItemEvents.Command,
                            Command = "/SERVER_EVENT DETONATION_INSTANT",
                            ConsoleMessage = "UHUHUHUH!"
                        }
                    ]
                })
            },
            new()
            {
                Id = 2,
                Name = "FunnyGun",
                Description = "A FRMG0 that has a shotgun-like bullet spread",
                BadgeName = "FunnyGun",
                BadgeColor = "pumpkin",
                Item = ItemType.GunFRMG0,
                CustomItemType = CustomItemType.Weapon,
                Scale = Vector3.one,
                Spawn = new(),
                Arguments = new Dictionary<ArgumentType, string>
                {
                    [ArgumentType.OnShotWeapon] = "action Example",
                    [ArgumentType.OnAimedWeapon] = "Player::Damage(10, \"Test\", 'AIMING')",
                },
                CustomData = YAMLCaster.Encode(new WeaponData())
            },
            new()
            {
                Id = 3,
                Name = "Titanium Armor",
                Description = "A super heavy armor",
                BadgeName = "Armor",
                BadgeColor = "pumpkin",
                Item = ItemType.ArmorHeavy,
                CustomItemType = CustomItemType.Armor,
                Scale = Vector3.one,
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new ArmorData()
                {
                    HeadProtection = 150,
                    BodyProtection = 200,
                    StaminaUseMultiplier = 2
                })
            },
            new()
            {
                Id = 4,
                Name = "Incredible beautiful keycard",
                Description = "UWU owo keycard",
                BadgeName = "Keycard",
                BadgeColor = "pumpkin",
                Item = ItemType.KeycardCustomSite02,
                CustomItemType = CustomItemType.Keycard,
                Scale = Vector3.one,
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new KeycardData())
            },
            new()
            {
                Id = 5,
                Name = "My favourite grenade",
                Description = "Throw it my friend :)",
                BadgeName = "Grenade",
                BadgeColor = "pumpkin",
                Item = ItemType.GrenadeHE,
                CustomItemType = CustomItemType.ExplosiveGrenade,
                Scale = Vector3.one,
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new ExplosiveGrenadeData()
                {
                    MaxRadius = 250f
                })
            },
            new()
            {
                Id = 6,
                Name = "Blinder",
                Description = "Make every people in the facility blind",
                BadgeName = "Blinder",
                BadgeColor = "pumpkin",
                Item = ItemType.GrenadeFlash,
                CustomItemType = CustomItemType.FlashGrenade,
                Scale = Vector3.one,
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new FlashGrenadeData()
                {
                    AdditionalBlindedEffect = 250f
                })
            },
            new()
            {
                Id = 7,
                Name = "Overpowered medikit",
                Description = "This medikit will heal you 100%",
                BadgeName = "Medikit",
                BadgeColor = "pumpkin",
                Item = ItemType.Medkit,
                CustomItemType = CustomItemType.Medikit,
                Scale = new(2, 2, 2),
                Spawn = new(),
                Arguments = new Dictionary<ArgumentType, string>
                {
                    [ArgumentType.OnUsedItem] = "if {Player.Health} < 100 then Player::EnableEffect[CustomPlayerEffects.Flashed](2, 10, true)",
                },
                CustomData = YAMLCaster.Encode(new MedikitData()
                {
                    Health = 250f
                })
            },
            new()
            {
                Id = 8,
                Name = "Really fast painkillers",
                Description = "This painkillers regenerate lots of health within seconds but you'll have to wait...",
                BadgeName = "Painkillers",
                BadgeColor = "pumpkin",
                Item = ItemType.Painkillers,
                CustomItemType = CustomItemType.Painkillers,
                Scale = new(5, 5, 5),
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new PainkillersData()
                {
                    TickHeal = 1f,
                    TickTime = 0.1f,
                    TimeBeforeStartHealing = 10f,
                    TotalHealing = 50f
                })
            },
            new()
            {
                Id = 9,
                Name = "Just a Jailbird",
                Description = "Just a Jailbird",
                BadgeName = "Jailbird",
                BadgeColor = "pumpkin",
                Item = ItemType.Jailbird,
                CustomItemType = CustomItemType.Jailbird,
                Scale = new(1, 1, 1),
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new JailbirdData())
            },
            new()
            {
                Id = 10,
                Name = "Shitty adrenaline",
                Description = "This adrenaline just give you 10AHP",
                Item = ItemType.Adrenaline,
                CustomItemType = CustomItemType.Adrenaline,
                Scale = new(1, 1, 1),
                CustomData = YAMLCaster.Encode(new AdrenalineData()
                {
                    Amount = 10,
                    Decay = 0.01f,
                    Persistant = true,
                    Sustain = 1000
                })
            },
            new()
            {
                Id = 11,
                Name = "SCP-500",
                Description = "SCP-500",
                BadgeName = "SCP-500",
                BadgeColor = "pumpkin",
                Item = ItemType.SCP500,
                CustomItemType = CustomItemType.SCPItem,
                Scale = Vector3.one,
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new SCP500Data())
            },
            new()
            {
                Id = 12,
                Name = "SCP-207",
                Description = "SCP-207",
                BadgeName = "SCP-207",
                BadgeColor = "pumpkin",
                Item = ItemType.SCP207,
                CustomItemType = CustomItemType.SCPItem,
                Scale = Vector3.one,
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new SCP207Data())
            },
            new()
            {
                Id = 13,
                Name = "SCP-018",
                Description = "SCP-018",
                BadgeName = "SCP-018",
                BadgeColor = "pumpkin",
                Item = ItemType.SCP018,
                CustomItemType = CustomItemType.SCPItem,
                Scale = Vector3.one,
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new SCP018Data())
            },
            new()
            {
                Id = 14,
                Name = "SCP2176",
                Description = "SCP2176",
                BadgeName = "SCP2176",
                BadgeColor = "pumpkin",
                Item = ItemType.SCP2176,
                CustomItemType = CustomItemType.SCPItem,
                Scale = new(2, 2, 2),
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new SCP2176Data())
            },
            new()
            {
                Id = 15,
                Name = "SCP244",
                Description = "SCP244",
                BadgeName = "SCP244",
                BadgeColor = "pumpkin",
                Item = ItemType.SCP244a,
                CustomItemType = CustomItemType.SCPItem,
                Scale = new(5, 5, 5),
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new SCP244Data())
            },
            new()
            {
                Id = 16,
                Name = "SCP244",
                Description = "SCP244",
                BadgeName = "SCP244",
                BadgeColor = "pumpkin",
                Item = ItemType.SCP244b,
                CustomItemType = CustomItemType.SCPItem,
                Scale = new(5, 5, 5),
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new SCP244Data())
            },
            new()
            {
                Id = 17,
                Name = "SCP1853",
                Description = "SCP1853",
                BadgeName = "SCP1853",
                BadgeColor = "pumpkin",
                Item = ItemType.SCP1853,
                CustomItemType = CustomItemType.SCPItem,
                Scale = new(1, 1, 1),
                Spawn = new(),
                CustomData = YAMLCaster.Encode(new SCP1853Data())
            },
            new()
            {
                Id = 18,
                Name = "SCP1576",
                Description = "SCP1576",
                Item = ItemType.SCP1576,
                CustomItemType = CustomItemType.SCPItem,
                Scale = Vector3.one,
                CustomData = YAMLCaster.Encode(new SCP1576Data())
            },
            new()
            {
                Id = 19,
                Name = "SCP127",
                Description = "SCP127",
                Item = ItemType.GunSCP127,
                CustomItemType = CustomItemType.SCPItem,
                Scale = Vector3.one,
                CustomData = YAMLCaster.Encode(new SCP127Data())
            },
            new()
            {
                Id = 20,
                Name = "SCP268",
                Description = "SCP268",
                Item = ItemType.SCP268,
                CustomItemType = CustomItemType.SCPItem,
                Scale = Vector3.one,
                CustomData = YAMLCaster.Encode(new SCP268Data())
            },
            new()
            {
                Id = 24,
                Name = "MicroHID",
                Description = "MicroHID",
                Item = ItemType.MicroHID,
                CustomItemType = CustomItemType.MicroHID,
                Scale = Vector3.one,
                CustomData = YAMLCaster.Encode(new MicroHIDData())
            },
            new()
            {
                Id = 25,
                Name = "Flashlight",
                Description = "Flashlight",
                Item = ItemType.Flashlight,
                CustomItemType = CustomItemType.Light,
                Scale = Vector3.one,
                CustomData = YAMLCaster.Encode(new FlashlightData())
            },
            new()
            {
                Id = 26,
                Name = "Lantern",
                Description = "Lantern",
                Item = ItemType.Lantern,
                CustomItemType = CustomItemType.Light,
                Scale = Vector3.one,
                CustomData = YAMLCaster.Encode(new FlashlightData())
            },
            new()
            {
                Id = 27,
                Name = "ParticleDisruptor",
                Description = "ParticleDisruptor",
                Item = ItemType.ParticleDisruptor,
                CustomItemType = CustomItemType.ParticleDisruptor,
                Scale = Vector3.one,
                CustomData = YAMLCaster.Encode(new ParticleDisruptorData())
            },
            new()
            {
                Id = 28,
                Name = "SCP330",
                Description = "SCP330",
                Item = ItemType.SCP330,
                CustomItemType = CustomItemType.Candy,
                Scale = Vector3.one,
                CustomData = YAMLCaster.Encode(new CandyData()
                {
                    CandyType = CandyKindID.Rainbow,
                    Chance = 100,
                    DestroyOnUse = false,
                    EatingMessage = ""
                })
            },
            new()
            {
                Id = 29,
                Name = "SCP1509",
                Description = "SCP1509",
                Item = ItemType.SCP1509,
                CustomItemType = CustomItemType.SCPItem,
                Scale = Vector3.one,
                CustomData = YAMLCaster.Encode(new SCP1509Data())
            },
        ];

        public YAMLCustomItem GenerateCustomItem(uint id, string name, ItemType itemType, CustomItemType customType, string description)
        {
            Dictionary<string, object> customData = [];
            switch (customType, itemType)
            {
                case (CustomItemType.SCPItem, ItemType.SCP1509):
                    customData = YAMLCaster.Encode(new SCP1509Data());
                    break;
                    
                case (CustomItemType.SCPItem, ItemType.SCP244a):
                case (CustomItemType.SCPItem, ItemType.SCP244b):
                    customData = YAMLCaster.Encode(new SCP244Data());
                    break;

                case (CustomItemType.SCPItem, ItemType.SCP2176):
                    customData = YAMLCaster.Encode(new SCP2176Data());
                    break;

                case (CustomItemType.SCPItem, ItemType.SCP018):
                    customData = YAMLCaster.Encode(new SCP018Data());
                    break;

                case (CustomItemType.SCPItem, ItemType.SCP500):
                    customData = YAMLCaster.Encode(new SCP500Data());
                    break;

                case (CustomItemType.SCPItem, ItemType.SCP207):
                case (CustomItemType.SCPItem, ItemType.AntiSCP207):
                    customData = YAMLCaster.Encode(new SCP207Data());
                    break;

                case (CustomItemType.SCPItem, ItemType.SCP1853):
                    customData = YAMLCaster.Encode(new SCP1853Data());
                    break;

                case (CustomItemType.SCPItem, ItemType.SCP1576):
                    customData = YAMLCaster.Encode(new SCP1576Data());
                    break;

                case (CustomItemType.SCPItem, ItemType.GunSCP127):
                    customData = YAMLCaster.Encode(new SCP127Data());
                    break;

                case (CustomItemType.SCPItem, ItemType.SCP268):
                    customData = YAMLCaster.Encode(new SCP268Data());
                    break;

                case (CustomItemType.Candy, ItemType.SCP330):
                    customData = YAMLCaster.Encode(new CandyData());
                    break;

                case (CustomItemType.Weapon, _):
                    customData = YAMLCaster.Encode(new WeaponData());
                    break;

                case (CustomItemType.Keycard, _):
                    customData = YAMLCaster.Encode(new KeycardData());
                    break;

                case (CustomItemType.Armor, _):
                    customData = YAMLCaster.Encode(new ArmorData());
                    break;

                case (CustomItemType.ExplosiveGrenade, ItemType.GrenadeHE):
                    customData = YAMLCaster.Encode(new ExplosiveGrenadeData());
                    break;

                case (CustomItemType.FlashGrenade, ItemType.GrenadeFlash):
                    customData = YAMLCaster.Encode(new FlashGrenadeData());
                    break;

                case (CustomItemType.Jailbird, ItemType.Jailbird):
                    customData = YAMLCaster.Encode(new JailbirdData());                
                    break;

                case (CustomItemType.Medikit, ItemType.Medkit):
                    customData = YAMLCaster.Encode(new MedikitData());
                    break;

                case (CustomItemType.Painkillers, ItemType.Painkillers):
                    customData = YAMLCaster.Encode(new PainkillersData());
                    break;

                case (CustomItemType.Adrenaline, ItemType.Adrenaline):
                    customData = YAMLCaster.Encode(new AdrenalineData());
                    break;

                case (CustomItemType.MicroHID, ItemType.MicroHID):
                    customData = YAMLCaster.Encode(new MicroHIDData());
                    break;

                case (CustomItemType.ParticleDisruptor, ItemType.ParticleDisruptor):
                    customData = YAMLCaster.Encode(new ParticleDisruptorData());
                    break;

                case (CustomItemType.Light, ItemType.Lantern):
                case (CustomItemType.Light, ItemType.Flashlight):
                    customData = YAMLCaster.Encode(new FlashlightData());
                    break;

                case (CustomItemType.Item, _):
                    customData = YAMLCaster.Encode(new ItemData());
                    break;
            }

            YAMLCustomItem NewItem = new()
            {
                Name = name,
                Description = description,
                BadgeName = name,
                BadgeColor = "pumpkin",
                Item = itemType,
                CustomItemType = customType,
                Scale = Vector3.one,
                Spawn = new(),
                Id = CustomItem.CustomItems.ContainsKey(id) ? CustomItem.GetFirstFreeId(1) : id,
                CustomData = customData,
            };

#if EXILED
            string filePath = Path.Combine(Paths.Configs, "UncomplicatedCustomItems", $"{name.ToLower().Replace(" ", "-")}.yml");
#else
            string filePath = Path.Combine(LabApi.Loader.Features.Paths.PathManager.Configs.ToString(), "UncomplicatedCustomItems", $"{name.ToLower().Replace(" ", "-")}.yml");
#endif
            
            string serializedItem =
#if EXILED
            Loader.Serializer.Serialize(NewItem);
#else
            YamlConfigParser.Serializer.Serialize(NewItem);
#endif

            MainThreadDispatcher.Dispatch(() =>
            {
                File.WriteAllText(filePath, serializedItem);
                CustomItem.Register(YAMLCaster.Converter(NewItem));
                LogManager.Info($"Generated and registered custom item: {NewItem.Name} with ID {NewItem.Id}");
            });

            return NewItem;
        }
        
#if EXILED
        internal string Dir = Path.Combine(Paths.Configs, "UncomplicatedCustomItems");
#else
        internal string Dir = Path.Combine(LabApi.Loader.Features.Paths.PathManager.Configs.ToString(), "UncomplicatedCustomItems");
#endif

        public bool Is(string localDir = "")
        {
            return Directory.Exists(Path.Combine(Dir, localDir));
        }

        public string[] List(string localDir = "")
        {
            return Directory.GetFiles(Path.Combine(Dir, localDir));
        }

        internal bool IsActionFile(string fileContent) => fileContent.Contains("actions:") || fileContent.Contains("parameters:");

        public void SetupWatcher()
        {
            KillWatcher();

            if (Directory.Exists(Dir))
            {
                DirWatcher = new FileSystemWatcher(Dir)
                {
                    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.CreationTime,
                    EnableRaisingEvents = true
                };

                DirWatcher.Changed += OnChanged;
                DirWatcher.Created += OnChanged;
                DirWatcher.Renamed += OnChanged;
                DirWatcher.Deleted += OnDeleted;
            }

            string portDir = Path.Combine(Dir, Server.Port.ToString());
            if (Directory.Exists(portDir))
            {
                PortWatcher = new FileSystemWatcher(portDir)
                {
                    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.CreationTime,
                    EnableRaisingEvents = true
                };

                PortWatcher.Changed += OnChanged;
                PortWatcher.Created += OnChanged;
                PortWatcher.Renamed += OnChanged;
                PortWatcher.Deleted += OnDeleted;
            }

            string actionsDir = Path.Combine(Dir, "Actions");
            if (Directory.Exists(actionsDir))
            {
                ActionsWatcher = new FileSystemWatcher(actionsDir)
                {
                    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.CreationTime,
                    EnableRaisingEvents = true
                };

                ActionsWatcher.Changed += OnChanged;
                ActionsWatcher.Created += OnChanged;
                ActionsWatcher.Renamed += OnChanged;
                ActionsWatcher.Deleted += OnDeleted;
            }
        }

        public void KillWatcher()
        {
            if (PortWatcher != null)
            {
                PortWatcher.EnableRaisingEvents = false;
                PortWatcher.Dispose();
                PortWatcher = null;
            }

            if (DirWatcher != null)
            {
                DirWatcher.EnableRaisingEvents = false;
                DirWatcher.Dispose();
                DirWatcher = null;
            }

            if (ActionsWatcher != null)
            {
                ActionsWatcher.EnableRaisingEvents = false;
                ActionsWatcher.Dispose();
                ActionsWatcher = null;
            }
        }

        private void OnChanged(object sender, FileSystemEventArgs ev)
        {
            try
            {
                if (!File.Exists(ev.FullPath) || !IsYamlFile(ev.FullPath))
                    return;

                using FileStream stream = new(ev.FullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 4096, true);
                using StreamReader streamReader = new(stream);
                string fileContent = streamReader.ReadToEnd();
                        
                if (string.IsNullOrWhiteSpace(fileContent))
                    return;

                string filePath = Path.GetFullPath(ev.FullPath);
                string? oldPath = ev is RenamedEventArgs renamed ? Path.GetFullPath(renamed.OldFullPath) : null;

                if (IsActionFile(fileContent))
                {
                    YAMLCustomAction? action = YamlConfigParser.Deserializer.Deserialize<YAMLCustomAction>(fileContent);
                    if (action == null)
                    {
                        LogManager.Warn($"Could not deserialize {ev.FullPath}");
                        return;
                    }

                    MainThreadDispatcher.Dispatch(() =>
                    {
                        uint? previousMappedId = null;
                        if (_actionFiles.TryGetValue(filePath, out uint mappedId))
                            previousMappedId = mappedId;

                        if (oldPath != null && _actionFiles.TryGetValue(oldPath, out uint oldMappedId))
                        {
                            previousMappedId ??= oldMappedId;
                            _actionFiles.Remove(oldPath);
                        }

                        if (previousMappedId.HasValue && previousMappedId.Value != action.Id)
                            CustomAction.Unregister(previousMappedId.Value);

                        CustomAction registeredAction = YAMLCaster.Converter(action);
                        CustomAction.Register(registeredAction);
                        _actionFiles[filePath] = registeredAction.Id;
                        LogManager.Info($"Reloaded action {action.Name}");
                    });
                    return;
                }

                YAMLCustomItem yamlitem = YamlConfigParser.Deserializer.Deserialize<YAMLCustomItem>(fileContent);
                if (yamlitem == null)
                {
                    LogManager.Warn($"Could not deserialize {ev.FullPath}");
                    return;
                }

                MainThreadDispatcher.Dispatch(() =>
                {
                    uint? previousMappedId = null;
                    if (_itemFiles.TryGetValue(filePath, out uint mappedId))
                        previousMappedId = mappedId;

                    if (oldPath != null && _itemFiles.TryGetValue(oldPath, out uint oldMappedId))
                    {
                        previousMappedId ??= oldMappedId;
                        _itemFiles.Remove(oldPath);
                    }

                    CustomItem replacement;
                    if (previousMappedId.HasValue &&
                        Utilities.TryGetCustomItem(previousMappedId.Value, out CustomItem item) && item != null)
                    {
                        List<Vector3> pickuppos = [];
                        List<Player> owners = [];
                        DestroyInstancesOf(item, pickuppos, owners);

                        CustomItem.Unregister(item);
                        replacement = YAMLCaster.Converter(yamlitem);
                        CustomItem.Register(replacement);
                        foreach (Vector3 pos in pickuppos)
                        {
                            new SummonedCustomItem(replacement, pos);
                        }

                        foreach (Player owner in owners)
                        {
                            new SummonedCustomItem(replacement, owner);
                        }

                        LogManager.Info($"Reloaded {item.Name}");
                    }
                    else
                    {
                        replacement = YAMLCaster.Converter(yamlitem);
                        CustomItem.Register(replacement);
                        LogManager.Info($"Registered new item {yamlitem.Name}");
                    }

                    _itemFiles[filePath] = replacement.Id;
                });
            }
            catch (Exception ex)
            {
                LogManager.Error($"Failed to process file change for {ev.Name}: {ex.Message}");
            }
        }

        private void OnDeleted(object sender, FileSystemEventArgs ev)
        {
            if (!IsYamlFile(ev.FullPath))
                return;

            string filePath = Path.GetFullPath(ev.FullPath);

            MainThreadDispatcher.Dispatch(() =>
            {
                if (_itemFiles.TryGetValue(filePath, out uint itemId))
                {
                    _itemFiles.Remove(filePath);
                    DestroyInstancesOf(Utilities.TryGetCustomItem(itemId, out CustomItem item) ? item : null);
                    CustomItem.Unregister(itemId);
                    LogManager.Info($"Unregistered item {itemId} because its file was deleted");
                }

                if (_actionFiles.TryGetValue(filePath, out uint actionId))
                {
                    _actionFiles.Remove(filePath);
                    CustomAction.Unregister(actionId);
                    LogManager.Info($"Unregistered action {actionId} because its file was deleted");
                }
            });
        }

        private static void DestroyInstancesOf(CustomItem? item, List<Vector3>? pickups = null, List<Player>? owners = null)
        {
            if (item == null)
                return;

            foreach (SummonedCustomItem summoned in SummonedCustomItem.List.Where(i => i.CustomItem?.Id == item.Id).ToArray())
            {
                if (summoned.IsPickup && summoned.Pickup != null)
                {
                    pickups?.Add(summoned.Pickup.Position);
                }
                else if (summoned.Owner != null)
                    owners?.Add(summoned.Owner);

                summoned.Destroy();
            }
        }

        private static bool IsYamlFile(string path) =>
            path.EndsWith(".yml", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase);

        public async Task LoadAllAsync(string localDir = "")
        {
            await Task.Run(async () =>
            {
                foreach (string filepath in List(localDir))
                {
                    try
                    {
                        if (Directory.Exists(filepath))
                            continue;

                        using FileStream stream = new(filepath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 4096, true);
                        using StreamReader streamReader = new(stream);
                        string fileContent = streamReader.ReadToEnd();
                        
                        if (IsActionFile(fileContent))
                        {
                            YAMLCustomAction action = YamlConfigParser.Deserializer.Deserialize<YAMLCustomAction>(fileContent);
                            CustomAction registeredAction = YAMLCaster.Converter(action);
                            CustomAction.Register(registeredAction);
                            _actionFiles[Path.GetFullPath(filepath)] = registeredAction.Id;
                            LogManager.Debug($"Registering action {registeredAction.Id} [{registeredAction.Name}] from {filepath}");
                        }
                        else
                        {
                            try
                            {
                                if (await ItemUpdateManager.TryUpdateAsync(filepath).ConfigureAwait(false))
                                {
                                    LogManager.Silent($"Updated Item {filepath}");
                                    fileContent = FileManager.ReadAllTextSafe(filepath);
                                }

                                YAMLCustomItem item = YamlConfigParser.Deserializer.Deserialize<YAMLCustomItem>(fileContent);
                                CustomItem registeredItem = YAMLCaster.Converter(item);
                                CustomItem.Register(registeredItem);
                                _itemFiles[Path.GetFullPath(filepath)] = registeredItem.Id;
                                LogManager.Debug($"Registering item {registeredItem.Id} [{registeredItem.Name}] from {filepath}");
                            }
                            catch (YamlException yamlEx)
                            {
                                CustomItem.ErrorCustomItems.Add(new ErrorCustomItem(filepath, File.ReadAllLines(filepath), yamlEx));
                                string errorMessage = $"Failed to parse {filepath}. YAML syntax error: {yamlEx.Message}";
                                if (yamlEx.Start.Line > 0)
                                {
                                    errorMessage += $" at line {yamlEx.Start.Line}, column {yamlEx.Start.Column}";
                                    string[] lines = fileContent.Split('\n');
                                    if (yamlEx.Start.Line <= lines.Length)
                                        errorMessage += $"\nProblematic line: \"{lines[yamlEx.Start.Line - 1].Trim()}\"";
                                }

                                LogManager.Error(errorMessage + (Plugin.Instance.Config.Debug ? $"\nStack trace: {yamlEx.StackTrace}" : ""));
                            }
                            catch (Exception ex)
                            {
                                string errorMessage = $"Failed to process {filepath}. Error: {ex.Message}";
                                if (ex.Message.Contains("type") || ex.Message.Contains("convert"))
                                {
                                    errorMessage += "\nType mismatch error.";                                        
                                }
                                else if (ex.Message.Contains("property") || ex.Message.Contains("member"))
                                {
                                    errorMessage += "\nUnknown property error.";
                                }
                                    
                                LogManager.Error(errorMessage + (Plugin.Instance.Config.Debug ? $"\nStack trace: {ex.StackTrace}" : ""));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogManager.Error($"Failed to process {filepath}: {ex.Message}");
                    }
                }
            }).ConfigureAwait(false);
        }

        public void Welcome(string localDir = "", bool loadExamples = false)
        {
            if (!Is(localDir))
            {
                Directory.CreateDirectory(Path.Combine(Dir, localDir));
                if (!loadExamples)
                {
                    if (localDir != "Actions")
                    {

                        File.WriteAllText(Path.Combine(Dir, localDir, "example-item.yml"), YamlConfigParser.Serializer.Serialize(new YAMLCustomItem()
                        {
                            Id = CustomItem.GetFirstFreeId(1)
                        }));
                    }
                    else
                    {
                        File.WriteAllText(Path.Combine(Dir, localDir, "example-action.yml"), YamlConfigParser.Serializer.Serialize(new YAMLCustomAction()
                        {
                            Id = CustomAction.GetFirstFreeId(1)
                        }));
                    }
                }
                else
                {
                    foreach (YAMLCustomItem customItem in _examples)
                    {
                        File.WriteAllText(Path.Combine(Dir, localDir, $"{customItem.Name.ToLower().Replace(" ", "-")}.yml"), YamlConfigParser.Serializer.Serialize(customItem));
                    }
                }
                LogManager.Info($"Plugin does not have a item folder, generated one in {Path.Combine(Dir, localDir)}");
            }
        }
    }
}