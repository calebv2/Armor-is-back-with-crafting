using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace PlayerArmorMod
{
    public enum ArmorSlot : byte
    {
        Head=0,
        Chest=1,
        LeftShoulder=2,
        RightShoulder=3,
        LeftForearm=4,
        RightForearm=5,
        Hips=6
    }

    public enum ArmorStyle : byte
    {
        Metal=0,
        Leather=1,
        Woodland=2,
        Hebios=3,
        Mushroom=4,
        Wyrm=5,
        CrystalWyrm=6,
        // Values 7–14 were used by retired preview helmets.
        NewsboyHelmet=15,
        BucketHelmet=16,
        SpriggullFullHelmet=17,
        CauldronHelmet=18,
        Forgeguard=19,
        FireWyrm=20,
        Phantom=21,
        SalletHelmet=22
    }

    public sealed class ArmorPieceDefinition
    {
        public readonly ArmorStyle Style;
        public readonly ArmorSlot Slot;
        public readonly string PrefabName;
        public readonly string BoneName;
        public readonly string ArtRootName;

        internal ArmorPieceDefinition(ArmorSlot slot,string prefabName,string boneName,string artRootName)
            :this(ArmorStyle.Metal,slot,prefabName,boneName,artRootName)
        {
        }
        internal ArmorPieceDefinition(ArmorStyle style,ArmorSlot slot,string prefabName,string boneName,string artRootName)
        {
            Style=style;Slot=slot;PrefabName=prefabName;BoneName=boneName;ArtRootName=artRootName;
        }
    }

    public static class ArmorCatalog
    {
        public const int SlotCount=7;
        public const byte AllEquippedMask=127;
        // Keep the existing sparse helmet codes in bits 21–24. Bit 25 was
        // unused by every valid old code, leaving one extension bit per slot.
        // Extension + 7 is Fire Wyrm; extension + 6 is Phantom. All old codes stay fixed.
        public const int StyleBitsPerSlot=3;
        public const uint StyleValueMask=7;
        const int HelmetShift=StyleBitsPerSlot*SlotCount;
        const uint HelmetMask=15u<<HelmetShift;
        const uint SalletHelmetCode=13u;
        const int FireWyrmShift=HelmetShift+4;
        public const uint AllStyleBits=uint.MaxValue;
        internal const ArmorStyle LatestStyle=ArmorStyle.SalletHelmet;
        public const string HarnessName="ATT_PlayerArmor_Harness";
        internal const string CrystalWyrmPrefabPrefix="ATT_CrystalWyrmArmor_";
        internal const string FireWyrmPrefabPrefix="ATT_FireWyrmArmor_";
        internal const string StandaloneHelmetPrefabPrefix="ATT_Helmet_";
        internal const string SalletPrefabName=StandaloneHelmetPrefabPrefix+"Sallet";
        static readonly HashSet<string> retiredHelmetPrefabs=new HashSet<string>(StringComparer.Ordinal)
        {
            "ATT_Helmet_Spriggull","ATT_Helmet_RedwoodGotera","ATT_Helmet_Turabada","ATT_Helmet_Babu",
            "ATT_Helmet_Phantom","ATT_Helmet_PhantomGuard","ATT_Helmet_NightPhantom","ATT_Helmet_Respirator"
        };

        static readonly ReadOnlyCollection<ArmorPieceDefinition> pieces=Array.AsReadOnly(new[]
        {
            new ArmorPieceDefinition(ArmorSlot.Head,"ATT_IronArmor_Helmet","head_jnt","Armor_Head"),
            new ArmorPieceDefinition(ArmorSlot.Chest,"ATT_IronArmor_Cuirass","chest_jnt","Armor_Chest"),
            new ArmorPieceDefinition(ArmorSlot.LeftShoulder,"ATT_IronArmor_Pauldron_Left","shoulder_L_jnt","Armor_LeftShoulder"),
            new ArmorPieceDefinition(ArmorSlot.RightShoulder,"ATT_IronArmor_Pauldron_Right","shoulder_R_jnt","Armor_RightShoulder"),
            new ArmorPieceDefinition(ArmorSlot.LeftForearm,"ATT_IronArmor_Bracer_Left","forearm_L_jnt","Armor_LeftForearm"),
            new ArmorPieceDefinition(ArmorSlot.RightForearm,"ATT_IronArmor_Bracer_Right","forearm_R_jnt","Armor_RightForearm"),
            new ArmorPieceDefinition(ArmorSlot.Hips,"ATT_IronArmor_Tassets","hipBase_jnt","Armor_Hips")
        });

        static readonly ReadOnlyCollection<ArmorPieceDefinition> leatherPieces=Array.AsReadOnly(new[]
        {
            new ArmorPieceDefinition(ArmorStyle.Leather,ArmorSlot.Head,"ATT_LeatherArmor_Helmet","head_jnt","Leather/Armor_Head"),
            new ArmorPieceDefinition(ArmorStyle.Leather,ArmorSlot.Chest,"ATT_LeatherArmor_Cuirass","chest_jnt","Leather/Armor_Chest"),
            new ArmorPieceDefinition(ArmorStyle.Leather,ArmorSlot.LeftShoulder,"ATT_LeatherArmor_Pauldron_Left","shoulder_L_jnt","Leather/Armor_LeftShoulder"),
            new ArmorPieceDefinition(ArmorStyle.Leather,ArmorSlot.RightShoulder,"ATT_LeatherArmor_Pauldron_Right","shoulder_R_jnt","Leather/Armor_RightShoulder"),
            new ArmorPieceDefinition(ArmorStyle.Leather,ArmorSlot.LeftForearm,"ATT_LeatherArmor_Bracer_Left","forearm_L_jnt","Leather/Armor_LeftForearm"),
            new ArmorPieceDefinition(ArmorStyle.Leather,ArmorSlot.RightForearm,"ATT_LeatherArmor_Bracer_Right","forearm_R_jnt","Leather/Armor_RightForearm"),
            new ArmorPieceDefinition(ArmorStyle.Leather,ArmorSlot.Hips,"ATT_LeatherArmor_Tassets","hipBase_jnt","Leather/Armor_Hips")
        });
        static readonly ReadOnlyCollection<ArmorPieceDefinition> woodlandPieces=MakeFamily(ArmorStyle.Woodland,"ATT_WoodlandArmor_","Woodland/");
        static readonly ReadOnlyCollection<ArmorPieceDefinition> hebiosPieces=MakeFamily(ArmorStyle.Hebios,"ATT_HebiosArmor_","Hebios/");
        static readonly ReadOnlyCollection<ArmorPieceDefinition> mushroomPieces=MakeFamily(ArmorStyle.Mushroom,"ATT_MushroomArmor_","Mushroom/");
        static readonly ReadOnlyCollection<ArmorPieceDefinition> wyrmPieces=MakeFamily(ArmorStyle.Wyrm,"ATT_WyrmArmor_","Wyrm/");
        static readonly ReadOnlyCollection<ArmorPieceDefinition> crystalWyrmPieces=MakeFamily(ArmorStyle.CrystalWyrm,CrystalWyrmPrefabPrefix,"Crystal/");
        static readonly ReadOnlyCollection<ArmorPieceDefinition> phantomPieces=MakeFamily(ArmorStyle.Phantom,"ATT_PhantomArmor_","Phantom/");
        static readonly ReadOnlyCollection<ArmorPieceDefinition> fireWyrmPieces=MakeFamily(ArmorStyle.FireWyrm,FireWyrmPrefabPrefix,"Crystal/");
        static readonly ReadOnlyCollection<ArmorPieceDefinition> forgeguardPieces=MakeFamily(ArmorStyle.Forgeguard,"ATT_ForgeguardArmor_","Forgeguard/");
        static readonly ReadOnlyCollection<ArmorPieceDefinition> standaloneHelmets=Array.AsReadOnly(new[]
        {
            MakeHelmet(ArmorStyle.NewsboyHelmet,"Newsboy"),
            MakeHelmet(ArmorStyle.BucketHelmet,"Bucket"),
            MakeHelmet(ArmorStyle.SpriggullFullHelmet,"SpriggullFull"),
            MakeHelmet(ArmorStyle.CauldronHelmet,"Cauldron"),
            MakeHelmet(ArmorStyle.SalletHelmet,"Sallet")
        });
        static readonly ReadOnlyCollection<ArmorPieceDefinition> legacyPieces=MakePieces(false);
        static readonly ReadOnlyCollection<ArmorPieceDefinition> expansionPieces=MakeExpansions();
        // Mushroom pages and plans remain readable for old saves. Wyrm was
        // introduced as loot and has never had workbench pages or jig plans.
        static readonly ReadOnlyCollection<ArmorPieceDefinition> recipePagePieces=MakePieces(true);
        static readonly ReadOnlyCollection<ArmorPieceDefinition> allPieces=AddLootAndStandalonePieces();

        static ArmorPieceDefinition MakeHelmet(ArmorStyle style,string key)
        {return new ArmorPieceDefinition(style,ArmorSlot.Head,StandaloneHelmetPrefabPrefix+key,"head_jnt","Helmets/"+key);}

        static ReadOnlyCollection<ArmorPieceDefinition> MakeFamily(ArmorStyle style,string prefix,string artPrefix)
        {
            var result=new ArmorPieceDefinition[SlotCount];
            for(int i=0;i<result.Length;i++)
            {
                var original=pieces[i];string suffix=original.PrefabName.Substring("ATT_IronArmor_".Length);
                result[i]=new ArmorPieceDefinition(style,original.Slot,prefix+suffix,original.BoneName,artPrefix+original.ArtRootName);
            }
            return Array.AsReadOnly(result);
        }
        static ReadOnlyCollection<ArmorPieceDefinition> MakePieces(bool includeExpansions)
        {
            var all=new List<ArmorPieceDefinition>(pieces);
            all.AddRange(leatherPieces);
            if(includeExpansions){all.AddRange(woodlandPieces);all.AddRange(hebiosPieces);all.AddRange(mushroomPieces);all.AddRange(forgeguardPieces);}
            return all.AsReadOnly();
        }
        static ReadOnlyCollection<ArmorPieceDefinition> MakeExpansions()
        {
            var result=new List<ArmorPieceDefinition>(woodlandPieces);
            result.AddRange(hebiosPieces);result.AddRange(mushroomPieces);result.AddRange(wyrmPieces);result.AddRange(crystalWyrmPieces);
            result.AddRange(standaloneHelmets);result.AddRange(forgeguardPieces);result.AddRange(fireWyrmPieces);result.AddRange(phantomPieces);
            return result.AsReadOnly();
        }
        static ReadOnlyCollection<ArmorPieceDefinition> AddLootAndStandalonePieces()
        {
            var result=new List<ArmorPieceDefinition>(recipePagePieces);
            result.AddRange(wyrmPieces);
            result.AddRange(crystalWyrmPieces);
            result.AddRange(standaloneHelmets);
            result.AddRange(fireWyrmPieces);result.AddRange(phantomPieces);
            return result.AsReadOnly();
        }
        public static ReadOnlyCollection<ArmorPieceDefinition> ForgeguardPieces {get{return forgeguardPieces;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> Pieces {get{return pieces;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> LeatherPieces {get{return leatherPieces;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> WoodlandPieces {get{return woodlandPieces;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> HebiosPieces {get{return hebiosPieces;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> MushroomPieces {get{return mushroomPieces;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> WyrmPieces {get{return wyrmPieces;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> CrystalWyrmPieces {get{return crystalWyrmPieces;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> PhantomPieces {get{return phantomPieces;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> FireWyrmPieces {get{return fireWyrmPieces;}}
        internal static ReadOnlyCollection<ArmorPieceDefinition> StandaloneHelmets {get{return standaloneHelmets;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> LegacyPieces {get{return legacyPieces;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> ExpansionPieces {get{return expansionPieces;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> AllPieces {get{return allPieces;}}
        public static ReadOnlyCollection<ArmorPieceDefinition> RecipePagePieces {get{return recipePagePieces;}}
        public static bool IsValidSlot(ArmorSlot slot){return (int)slot>=0&&(int)slot<SlotCount;}
        public static bool IsValidStyle(ArmorStyle style){return style<=ArmorStyle.CrystalWyrm||style==ArmorStyle.Forgeguard||style==ArmorStyle.FireWyrm||style==ArmorStyle.Phantom||IsStandaloneHelmet(style);}
        internal static bool IsValidStyle(ArmorStyle style,ArmorSlot slot)
        {return IsValidStyle(style)&&IsValidSlot(slot)&&(!IsStandaloneHelmet(style)||slot==ArmorSlot.Head);}
        internal static bool IsStandaloneHelmet(ArmorStyle style)
        {return (style>=ArmorStyle.NewsboyHelmet&&style<=ArmorStyle.CauldronHelmet)||style==ArmorStyle.SalletHelmet;}
        internal static bool IsRetiredHelmetStyle(ArmorStyle style)
        {return style>ArmorStyle.CrystalWyrm&&style<ArmorStyle.NewsboyHelmet;}
        internal static bool IsRetiredHelmetPrefab(string prefabName){return retiredHelmetPrefabs.Contains(prefabName);}
        internal static int HelmetIndex(ArmorStyle style)
        {return style==ArmorStyle.SalletHelmet?4:(int)style-(int)ArmorStyle.NewsboyHelmet;}
        internal static bool IsWoodlandHelmet(ArmorPieceDefinition piece)
        {return piece.Style==ArmorStyle.Woodland&&piece.Slot==ArmorSlot.Head;}
        public static bool UsesMetalMaterials(ArmorStyle style){return style==ArmorStyle.Metal||style==ArmorStyle.Hebios||style==ArmorStyle.Forgeguard||style==ArmorStyle.SalletHelmet;}
        public static bool UsesCraftMaterials(ArmorStyle style){return UsesMetalMaterials(style)||style==ArmorStyle.Woodland||style==ArmorStyle.Leather;}
        public static bool IsChestOnly(ArmorStyle style){return style==ArmorStyle.Mushroom;}
        internal static bool IsWyrmStyle(ArmorStyle style){return style==ArmorStyle.Wyrm||style==ArmorStyle.CrystalWyrm||style==ArmorStyle.FireWyrm;}
        public static bool IsLootOnly(ArmorStyle style){return IsChestOnly(style)||IsWyrmStyle(style)||style==ArmorStyle.Phantom;}
        internal static bool IsCraftable(ArmorStyle style){return !IsLootOnly(style)&&!IsStandaloneHelmet(style);}
        public static bool TintsFasteners(ArmorStyle style){return UsesMetalMaterials(style)||style==ArmorStyle.Leather;}
        public static ReadOnlyCollection<ArmorPieceDefinition> ForStyle(ArmorStyle style)
        {
            switch(style)
            {
                case ArmorStyle.Metal:return pieces;
                case ArmorStyle.Leather:return leatherPieces;
                case ArmorStyle.Woodland:return woodlandPieces;
                case ArmorStyle.Hebios:return hebiosPieces;
                case ArmorStyle.Mushroom:return mushroomPieces;
                case ArmorStyle.Wyrm:return wyrmPieces;
                case ArmorStyle.CrystalWyrm:return crystalWyrmPieces;
                case ArmorStyle.FireWyrm:return fireWyrmPieces;
                case ArmorStyle.Phantom:return phantomPieces;
                case ArmorStyle.Forgeguard:return forgeguardPieces;
                default:
                    if(IsStandaloneHelmet(style))return Array.AsReadOnly(new[]{standaloneHelmets[HelmetIndex(style)]});
                    throw new ArgumentOutOfRangeException("style");
            }
        }
        public static uint PackLegacyLeather(byte leatherMask)
        {uint result=0;for(int i=0;i<SlotCount;i++)if((leatherMask&(1<<i))!=0)result=SetStyle(result,(ArmorSlot)i,ArmorStyle.Leather);return result;}
        static uint FireWyrmBit(ArmorSlot slot) => 1u<<(FireWyrmShift+(int)slot);
        public static ArmorStyle StyleAt(uint styles,ArmorSlot slot)
        {
            if(!IsValidSlot(slot))throw new ArgumentOutOfRangeException("slot");
            uint value=(styles>>(StyleBitsPerSlot*(int)slot))&StyleValueMask;
            // Reuse a previously invalid extended value; all published encodings remain unchanged.
            if(value==6&&(styles&FireWyrmBit(slot))!=0)return ArmorStyle.Phantom;
            if(value!=StyleValueMask)return (ArmorStyle)value;
            if((styles&FireWyrmBit(slot))!=0)return ArmorStyle.FireWyrm;
            if(slot!=ArmorSlot.Head)return ArmorStyle.Forgeguard;
            uint helmet=(styles&HelmetMask)>>HelmetShift;
            if(helmet==SalletHelmetCode)return ArmorStyle.SalletHelmet;
            return helmet==0?ArmorStyle.Forgeguard:(ArmorStyle)((uint)ArmorStyle.CrystalWyrm+helmet);
        }
        public static uint SetStyle(uint styles,ArmorSlot slot,ArmorStyle style)
        {
            if(!IsValidSlot(slot))throw new ArgumentOutOfRangeException("slot");
            if(!IsValidStyle(style,slot))throw new ArgumentOutOfRangeException("style");
            int shift=StyleBitsPerSlot*(int)slot;
            styles&=~FireWyrmBit(slot);
            if(slot==ArmorSlot.Head)
            {
                styles&=~HelmetMask;
                if(IsStandaloneHelmet(style))
                {
                    uint helmet=style==ArmorStyle.SalletHelmet?SalletHelmetCode:(uint)style-(uint)ArmorStyle.CrystalWyrm;
                    return (styles&~StyleValueMask)|StyleValueMask|(helmet<<HelmetShift);
                }
            }
            if(style==ArmorStyle.FireWyrm||style==ArmorStyle.Phantom)styles|=FireWyrmBit(slot);
            uint family=style==ArmorStyle.Forgeguard||style==ArmorStyle.FireWyrm?StyleValueMask:style==ArmorStyle.Phantom?6u:(uint)style;
            return(styles&~(StyleValueMask<<shift))|(family<<shift);
        }
        public static byte LeatherMaskOf(uint styles)
        {byte result=0;for(int i=0;i<SlotCount;i++)if(StyleAt(styles,(ArmorSlot)i)==ArmorStyle.Leather)result|=(byte)(1<<i);return result;}
        public static bool ValidStyles(byte occupied,uint styles)
        {
            if(occupied>AllEquippedMask)return false;
            if((styles&HelmetMask)!=0&&((styles&StyleValueMask)!=StyleValueMask||(styles&FireWyrmBit(ArmorSlot.Head))!=0))return false;
            if((styles&HelmetMask)!=0&&!IsStandaloneHelmet(StyleAt(styles,ArmorSlot.Head)))return false;
            for(int i=0;i<SlotCount;i++)
            {
                var slot=(ArmorSlot)i;var style=StyleAt(styles,slot);
                if(!IsValidStyle(style,slot)||((styles&FireWyrmBit(slot))!=0&&style!=ArmorStyle.FireWyrm&&style!=ArmorStyle.Phantom)||
                   ((occupied&(1<<i))==0&&style!=ArmorStyle.Metal))return false;
            }
            return true;
        }
        public static ArmorPieceDefinition Get(ArmorSlot slot)
        {return Get(ArmorStyle.Metal,slot);}
        public static ArmorPieceDefinition Get(ArmorStyle style,ArmorSlot slot)
        {
            if(!IsValidStyle(style))throw new ArgumentOutOfRangeException("style");
            if(!IsValidSlot(slot))throw new ArgumentOutOfRangeException("slot");
            if(IsStandaloneHelmet(style))
            {
                if(slot!=ArmorSlot.Head)throw new ArgumentOutOfRangeException("slot");
                return standaloneHelmets[HelmetIndex(style)];
            }
            return ForStyle(style)[(int)slot];
        }
        public static byte SlotMask(ArmorSlot slot)
        {
            if(!IsValidSlot(slot))throw new ArgumentOutOfRangeException("slot");
            return (byte)(1<<(int)slot);
        }
        public static bool IsEquipped(byte mask,ArmorSlot slot)
        {
            return IsValidSlot(slot)&&(mask&SlotMask(slot))!=0;
        }
    }
}
