using System;
using System.Linq;
using Alta;

namespace PlayerArmorMod
{
    public sealed class ArmorMetalMaterialSettings
    {
        public string material;
        public uint materialHash;
        public float protection, forgeguardMelee, forgeguardProjectile;

        internal ArmorMetalMaterialSettings() { }

        internal ArmorMetalMaterialSettings(string name, float regular, float melee, float projectile, uint hash = 0)
        {
            material = name;
            materialHash = hash;
            protection = regular;
            forgeguardMelee = melee;
            forgeguardProjectile = projectile;
        }
    }

    internal static class ArmorMetalProtection
    {
        internal static ArmorMetalMaterialSettings[] Defaults() => new[]
        {
            new ArmorMetalMaterialSettings("Gold", .15f, .15f, .15f, 56394),
            new ArmorMetalMaterialSettings("Copper", .22f, .40f, .45f, 20186),
            new ArmorMetalMaterialSettings("Iron", .35f, .65f, .75f, 1),
            new ArmorMetalMaterialSettings("Red Iron", .38f, .675f, .765f, 31468),
            new ArmorMetalMaterialSettings("Electrum", .41f, .70f, .78f, 24028),
            new ArmorMetalMaterialSettings("Silver", .44f, .725f, .795f, 28618),
            new ArmorMetalMaterialSettings("Palladium", .46f, .742f, .805f, 24094),
            new ArmorMetalMaterialSettings("Viridium", .49f, .767f, .82f, 16222),
            new ArmorMetalMaterialSettings("Mythril", .52f, .792f, .835f, 31174),
            new ArmorMetalMaterialSettings("Valyan", .55f, .817f, .85f, 31502),
            new ArmorMetalMaterialSettings("Darksteel", .57f, .833f, .86f, 55232),
            new ArmorMetalMaterialSettings("Crysteel", .58f, .842f, .865f, 0x43574D02),
            new ArmorMetalMaterialSettings("Ember Steel", .59f, .85f, .87f, 0x454D4D01),
            new ArmorMetalMaterialSettings("Pink Diamond", .60f, .858f, .875f, 0x50444D01),
            new ArmorMetalMaterialSettings("Jade Steel", .62f, .875f, .885f, 0x4A444D01),
            new ArmorMetalMaterialSettings("Light & Dark Steel", .63f, .883f, .89f, 0x4C444D01),
            new ArmorMetalMaterialSettings("Death Steel", .65f, .90f, .90f, 0x44454D01)
        };

        internal static float EffectiveReduction(ArmorPickup pickup, float configured, bool projectile)
        {
            if (configured <= 0f || !ArmorCatalog.UsesMetalMaterials(pickup.Style)) return configured;
            var state = pickup.GetComponent<ArmorMaterialState>();
            if (state == null || !state.ReadOldCraftPalette(out var metals, out var layout) || metals == null)
                return configured;

            int count = ArmorWeightPolicy.PlateCount(pickup.Style, (ArmorSlot)pickup.Slot, layout, metals.Length);
            if (count == 0) return configured;
            float baseline = .35f;
            if (pickup.Style == ArmorStyle.Hebios) baseline = .31f;
            if (pickup.Style == ArmorStyle.Forgeguard) baseline = projectile ? .75f : .65f;

            double total = 0;
            for (int i = 0; i < count; i++)
            {
                var material = Find(metals[i]);
                total += material == null ? baseline : Rating(material, pickup.Style, projectile);
            }
            // Per-piece server tuning shifts the whole material curve. An
            // unrecognized material contributes the configured base rating.
            return configured + ((float)(total / count) - baseline);
        }

        static ArmorMetalMaterialSettings Find(uint hash)
        {
            var profiles = ArmorSettings.Current.metalMaterials;
            var exact = Array.Find(profiles, profile => profile.materialHash == hash);
            if (exact != null) return exact;
            var physical = HashedGeneralValue<PhysicalMaterial>.Get(hash);
            if (physical == null) return null;
            string name = physical.name.EndsWith(" Alloy", StringComparison.OrdinalIgnoreCase)
                ? physical.name.Substring(0, physical.name.Length - " Alloy".Length) : physical.name;
            return profiles.FirstOrDefault(profile => string.Equals(profile.material, name, StringComparison.OrdinalIgnoreCase));
        }

        static float Rating(ArmorMetalMaterialSettings material, ArmorStyle style, bool projectile)
        {
            if (style == ArmorStyle.Forgeguard)
                return projectile ? material.forgeguardProjectile : material.forgeguardMelee;
            return style == ArmorStyle.Hebios ? .15f + (material.protection - .15f) * .8f : material.protection;
        }
    }
}
