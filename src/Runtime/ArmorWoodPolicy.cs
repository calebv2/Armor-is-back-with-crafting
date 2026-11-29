using Alta;

namespace PlayerArmorMod
{
    internal static class ArmorWoodPolicy
    {
        internal static float DurabilityMultiplier(PhysicalMaterial material)
        {
            if(material==null)return 1f;
            var settings=ArmorSettings.GetWoodMaterial(material.name);
            if(settings!=null)return settings.durabilityMultiplier;
            float native=material.DurabilityMultiplier;
            return ArmorMaterialPolicy.IsValidMultiplier(native)?native:1f;
        }

        internal static float WeightMultiplier(uint hash)
        {
            return SettingsFor(hash)?.weightMultiplier??1f;
        }

        static ArmorWoodMaterialSettings SettingsFor(uint hash)
        {
            var material=HashedGeneralValue<PhysicalMaterial>.Get(hash);
            return material==null?null:ArmorSettings.GetWoodMaterial(material.name);
        }

        internal static float EffectiveReduction(ArmorPickup pickup,float configured,bool projectile,bool blunt)
        {
            if(pickup.Style!=ArmorStyle.Woodland||configured<=0f)return configured;
            var state=pickup.GetComponent<ArmorMaterialState>();
            uint[] woods;
            uint layout;
            if(state==null||!state.ReadOldCraftPalette(out woods,out layout)||woods==null||woods.Length==0)
                return configured*ProtectionMultiplier(ArmorSettings.GetWoodMaterial("Oak"),projectile)+(blunt?.05f:0f);

            // A Woodland palette contains primary wood sections in craft order.
            // Every wedge contributes once, including repeated species.
            double total=0d;
            foreach(uint hash in woods)
            {
                total+=ProtectionMultiplier(SettingsFor(hash),projectile);
            }
            return configured*(float)(total/woods.Length)+(blunt?.05f:0f);
        }

        static float ProtectionMultiplier(ArmorWoodMaterialSettings settings,bool projectile)
        {
            float melee=settings?.damageReductionMultiplier??1f;
            return projectile?(settings?.projectileDamageReductionMultiplier??melee):melee;
        }
    }
}
