using Lucky38.Survival.Contracts.Inventory;

namespace Lucky38.Survival.Domain.Inventory
{
    internal sealed class ItemModel
    {
        public ItemKind Kind { get; private set; }
        public float Quality { get; private set; }
        public float Durability { get; set; }
        public bool IsBroken => Durability <= 0f;

        public ItemModel(ItemKind kind, float quality, float durability)
        {
            Kind = kind;
            if (quality < 1f) quality = 1f;
            if (quality > 100f) quality = 100f;
            if (durability < 0f) durability = 0f;
            Quality = quality;
            Durability = durability;
        }

        public void Set(ItemKind kind, float quality, float durability)
        {
            Kind = kind;
            if (quality < 1f) quality = 1f;
            if (quality > 100f) quality = 100f;
            if (durability < 0f) durability = 0f;
            Quality = quality;
            Durability = durability;
        }

        public void CopyFrom(ItemModel other)
        {
            if (other == null) return;
            Set(other.Kind, other.Quality, other.Durability);
        }
    }
}
