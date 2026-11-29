using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace PlayerArmorMod
{
    // The optional shop keeps ownership of payment, custody, and repair.
    internal static class ArmorDurabilityRepairShop
    {
        static HarmonyLib.Harmony harmony;static float nextProbe;static bool installed,reportedMissing;
        static FieldInfo quoteCoins;
        internal static void Install(HarmonyLib.Harmony value)
        {
            if(!Core.IsServer)return;
            harmony=value;Tick();
        }
        internal static void Tick()
        {
            if(!Core.IsServer||harmony==null||installed||Time.unscaledTime<nextProbe)return;nextProbe=Time.unscaledTime+30f;
            foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type=assembly.GetType("RepairShopMod.RepairItems",false);if(type==null)continue;
                var target=type.GetMethod("IsLooseHead",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic,null,new[]{typeof(Pickup)},null);
                var quote=type.GetMethod("Quote",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic,null,new[]{typeof(Pickup)},null);
                var restore=type.GetMethod("Restore",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic,null,new[]{typeof(Pickup)},null);
                if(target==null||target.ReturnType!=typeof(bool)||quote==null||quote.ReturnType.FullName!="RepairShopMod.ServiceQuote"||restore==null)
                {Core.Error("PLAYER_ARMOR_REPAIRSHOP_UNSUPPORTED optional repair adapter not installed; native armor retained");installed=true;return;}
                harmony.Patch(target,postfix:new HarmonyMethod(typeof(ArmorDurabilityRepairShop),"AdmitArmor"));
                quoteCoins=quote.ReturnType.GetField("coins",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
                if(quoteCoins?.FieldType==typeof(int)&&!quoteCoins.IsInitOnly)
                    harmony.Patch(quote,postfix:new HarmonyMethod(typeof(ArmorDurabilityRepairShop),"DiscountLeather"));
                installed=true;
                Core.Log("PLAYER_ARMOR_REPAIRSHOP_READY registered armor accepted by existing shop; native payment and repair flow retained");return;
            }
            if(!reportedMissing){reportedMissing=true;Core.Log("PLAYER_ARMOR_REPAIRSHOP_OPTIONAL_NOT_FOUND armor repair requires the compatible Repair Shop mod; checking again for late load");}
        }
        internal static bool IsRegisteredArmor(Pickup pickup)
        {
            var assets=Core.Instance==null?null:Core.Instance.Assets;
            if(assets==null||!assets.Ready||pickup==null||pickup.Entity==null||pickup.Entity.Prefab==null||pickup.Item==null||pickup.DurabilityModule==null)return false;
            var marker=pickup.GetComponent<ArmorPickup>();
            if(marker==null||(uint)marker.Slot>=ArmorCatalog.SlotCount||marker.GetComponent<DurabilityModule>()!=pickup.DurabilityModule)return false;
            var expected=assets.PrefabFor(marker.Style,(ArmorSlot)marker.Slot);
            return expected!=null&&pickup.Entity.Prefab.Hash==expected.Hash&&pickup.Item.Hash==expected.Hash;
        }
        static void AdmitArmor(Pickup pickup,ref bool __result)
        {if(!__result&&NetworkSceneManager.IsServer)__result=IsRegisteredArmor(pickup);}
        static void DiscountLeather(Pickup __0,object __result)
        {
            if(!NetworkSceneManager.IsServer||__result==null||!IsRegisteredArmor(__0)||
                __0.GetComponent<ArmorPickup>().Style!=ArmorStyle.Leather)return;
            int price=(int)quoteCoins.GetValue(__result);
            if(price>0)quoteCoins.SetValue(__result,(int)Math.Ceiling(price*.8d));
        }
        internal static void Dispose()
        {
            harmony=null;quoteCoins=null;installed=false;reportedMissing=false;nextProbe=0;
        }
    }
}
