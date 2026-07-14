namespace LipCareHub.Data;

// Hard-coded catalogue of real lip balm products, standing in for a
// database. Includes SPF/non-SPF and tinted/non-tinted variants where
// they exist so the quiz answers actually change the result.
public static class ProductCatalog
{
    public static readonly List<Product> All = new()
    {
        new Product
        {
            Id = "vaseline-lip-therapy-cocoa-butter",
            Name = "Vaseline Lip Therapy Cocoa Butter — Vanilla Flavour",
            Color = "#F3D9B1",
            Ingredients = new[] { "Petroleum jelly", "Cocoa seed butter", "Vitamin E" },
            Benefits = new[] { "Deep hydration for very dry lips", "Repairs flaky, cracked skin overnight", "Sweet vanilla-cocoa scent with a glossy, non-sticky finish" },
            Price = 99.00m,
            LipType = "dry",
            Spf = false,
            Tint = false,
            Flavor = "vanilla"
        },
        new Product
        {
            Id = "vaseline-lip-therapy-rosy-lips",
            Name = "Vaseline Lip Therapy Rosy Lips — Strawberry Flavour",
            Color = "#E7A0AE",
            Ingredients = new[] { "Petroleum jelly", "Pink pigment tint", "Vitamin E" },
            Benefits = new[] { "Hydration for dry lips with a sheer rosy-pink tint", "Fruity, berry-sweet finish", "Non-sticky, glossy look" },
            Price = 109.00m,
            LipType = "dry",
            Spf = false,
            Tint = true,
            Flavor = "strawberry"
        },
        new Product
        {
            Id = "dot-key-vitamin-c-tint",
            Name = "Dot & Key Vitamin C Tinted Lip Balm SPF 30 — Strawberry Flavour",
            Color = "#B33A52",
            Ingredients = new[] { "SPF 30", "Vitamin C", "Shea butter", "Squalane" },
            Benefits = new[] { "Sun protection with a natural berry tint", "Evens out lip tone", "Lightweight, all-day wear" },
            Price = 399.00m,
            LipType = "normal",
            Spf = true,
            Tint = true,
            Flavor = "strawberry"
        },
        new Product
        {
            Id = "dot-key-cocoa-butter",
            Name = "Dot & Key Cocoa Butter Lip Balm — Chocolate Flavour",
            Color = "#7A4B36",
            Ingredients = new[] { "Cocoa butter", "Shea butter", "Vitamin E", "Squalane" },
            Benefits = new[] { "Deep nourishment for pigmented lips", "No tint, rich chocolate scent", "Smooths and softens over time" },
            Price = 349.00m,
            LipType = "pigmented",
            Spf = false,
            Tint = false,
            Flavor = "chocolate"
        },
        new Product
        {
            Id = "wishcare-mint-repair",
            Name = "WishCare Lip Repair Balm — Mint Flavour",
            Color = "#A8CBB7",
            Ingredients = new[] { "Peppermint oil", "Cocoa butter", "Beeswax", "Vitamin E" },
            Benefits = new[] { "Cooling relief for chapped, sore lips", "Speeds up healing of cracks", "Leaves a fresh minty tingle" },
            Price = 249.00m,
            LipType = "chapped",
            Spf = false,
            Tint = false,
            Flavor = "mint"
        },
        new Product
        {
            Id = "wishcare-vitamin-c-pigmentation",
            Name = "WishCare Vitamin C Pigmentation Lip Balm — Unflavoured",
            Color = "#9C5B4A",
            Ingredients = new[] { "Vitamin C", "Licorice extract", "Shea butter", "Almond oil" },
            Benefits = new[] { "Helps reduce dark lip pigmentation over time", "Deep nourishment, no tint", "Soft matte-finish feel" },
            Price = 279.00m,
            LipType = "pigmented",
            Spf = false,
            Tint = false,
            Flavor = "unflavored"
        },
        new Product
        {
            Id = "wishcare-cocoa-butter",
            Name = "WishCare Cocoa Butter Lip Balm — Chocolate Flavour",
            Color = "#8C5A44",
            Ingredients = new[] { "Cocoa butter", "Shea butter", "Vitamin E" },
            Benefits = new[] { "Deep hydration for very dry lips", "Rich cocoa scent", "Softens overnight" },
            Price = 229.00m,
            LipType = "dry",
            Spf = false,
            Tint = false,
            Flavor = "chocolate"
        },
        new Product
        {
            Id = "nykaa-chocolate-tint",
            Name = "Nykaa Tinted Lip Balm — Chocolate Flavour",
            Color = "#6B4331",
            Ingredients = new[] { "Cocoa extract", "Shea butter", "Iron oxide tint", "Vitamin E" },
            Benefits = new[] { "Rich tint that suits pigmented lips", "Smooths uneven texture", "Sweet cocoa scent" },
            Price = 299.00m,
            LipType = "pigmented",
            Spf = false,
            Tint = true,
            Flavor = "chocolate"
        },
        new Product
        {
            Id = "nykaa-vitamin-e",
            Name = "Nykaa Vitamin E Lip Balm — Unflavoured",
            Color = "#EADFC8",
            Ingredients = new[] { "Vitamin E", "Shea butter", "Almond oil" },
            Benefits = new[] { "Deep hydration for very dry lips", "No tint, fragrance-free", "Gentle everyday repair" },
            Price = 189.00m,
            LipType = "dry",
            Spf = false,
            Tint = false,
            Flavor = "unflavored"
        },
        new Product
        {
            Id = "nivea-sun-protect",
            Name = "Nivea Sun Protect Lip Balm — Unflavoured",
            Color = "#E8D9C3",
            Ingredients = new[] { "SPF 15", "Shea butter", "Almond oil", "Vitamin E" },
            Benefits = new[] { "Daily sun protection, unscented", "No tint, pure protective barrier", "Ideal for daily outdoor use" },
            Price = 175.00m,
            LipType = "normal",
            Spf = true,
            Tint = false,
            Flavor = "unflavored"
        },
        new Product
        {
            Id = "nivea-fruity-shine-strawberry",
            Name = "Nivea Fruity Shine Lip Balm — Strawberry Flavour",
            Color = "#E38FA1",
            Ingredients = new[] { "Shea butter", "Almond oil", "Vitamin E" },
            Benefits = new[] { "Light strawberry shine for normal lips", "No tint, no SPF, just everyday care", "Soft glossy finish" },
            Price = 129.00m,
            LipType = "normal",
            Spf = false,
            Tint = false,
            Flavor = "strawberry"
        },
        new Product
        {
            Id = "nivea-repair-care-spf",
            Name = "Nivea Repair & Care Lip Balm SPF15 — Vanilla Flavour",
            Color = "#E3C9A8",
            Ingredients = new[] { "SPF 15", "Shea butter", "Almond oil", "Vitamin E" },
            Benefits = new[] { "Protects and repairs chapped lips", "Locks in moisture for hours", "Soft vanilla scent" },
            Price = 145.00m,
            LipType = "chapped",
            Spf = true,
            Tint = false,
            Flavor = "vanilla"
        },
        new Product
        {
            Id = "body-shop-coconut",
            Name = "The Body Shop Lip Butter — Coconut Flavour",
            Color = "#F5EFE0",
            Ingredients = new[] { "Coconut oil", "Shea butter", "Vitamin E", "Cupuacu butter" },
            Benefits = new[] { "Tropical hydration for dry lips", "Softens and smooths over time", "Light coconut fragrance" },
            Price = 495.00m,
            LipType = "dry",
            Spf = false,
            Tint = false,
            Flavor = "coconut"
        },
        new Product
        {
            Id = "lakme-strawberry-spf",
            Name = "Lakme Lip Balm SPF — Strawberry Flavour",
            Color = "#D98A9A",
            Ingredients = new[] { "SPF 15", "Strawberry extract", "Almond oil", "Vitamin E" },
            Benefits = new[] { "Sun protection with a fruity strawberry scent", "Non-tinted, everyday wear", "Smooth, soft finish" },
            Price = 175.00m,
            LipType = "normal",
            Spf = true,
            Tint = false,
            Flavor = "strawberry"
        },
        new Product
        {
            Id = "lakme-naturale-aloe-coconut",
            Name = "Lakme Naturale Aloe Lip Balm SPF — Coconut Flavour",
            Color = "#EDE3C8",
            Ingredients = new[] { "SPF 15", "Aloe vera", "Coconut oil", "Vitamin E" },
            Benefits = new[] { "Sun protection with soothing aloe vera", "Light coconut fragrance", "Non-tinted, all-day wear" },
            Price = 185.00m,
            LipType = "normal",
            Spf = true,
            Tint = false,
            Flavor = "coconut"
        },
        new Product
        {
            Id = "maybelline-dr-rescue-mint",
            Name = "Maybelline Baby Lips Dr. Rescue Medicated Lip Balm — Mint Flavour",
            Color = "#7FA98F",
            Ingredients = new[] { "Menthol", "Eucalyptus extract", "Almond oil", "Vitamin E" },
            Benefits = new[] { "Cooling, medicated relief for chapped lips", "Sheer coral tint with a glossy finish", "Icy menthol sensation on application" },
            Price = 149.00m,
            LipType = "chapped",
            Spf = false,
            Tint = true,
            Flavor = "mint"
        },
        new Product
        {
            Id = "maybelline-cherry-me",
            Name = "Maybelline Baby Lips Cherry Me — Strawberry Flavour",
            Color = "#C33F52",
            Ingredients = new[] { "Iron oxide tint", "Shea butter", "Almond oil", "Vitamin E" },
            Benefits = new[] { "Berry-red tint that brightens pigmented lips", "Sweet fruity scent", "Glossy, hydrating finish" },
            Price = 149.00m,
            LipType = "pigmented",
            Spf = false,
            Tint = true,
            Flavor = "strawberry"
        },
        new Product
        {
            Id = "mcaffeine-coffee-balm",
            Name = "mCaffeine Coffee Lip Balm — Coffee Flavour",
            Color = "#6F4E37",
            Ingredients = new[] { "Coffee extract", "Shea butter", "Cocoa butter", "Vitamin E" },
            Benefits = new[] { "Deep hydration with a rich coffee aroma", "Softens dry, dull lips", "Light tint of natural coffee brown" },
            Price = 199.00m,
            LipType = "dry",
            Spf = false,
            Tint = false,
            Flavor = "coffee"
        },
        new Product
        {
            Id = "himalaya-lip-balm",
            Name = "Himalaya Lip Balm — Unflavoured",
            Color = "#D8C7A1",
            Ingredients = new[] { "Carrot seed oil", "Castor oil", "Coconut oil", "Wheat germ oil" },
            Benefits = new[] { "Herbal relief for sore, chapped lips", "No SPF, no tint — pure herbal care", "Best for winter dryness" },
            Price = 65.00m,
            LipType = "chapped",
            Spf = false,
            Tint = false,
            Flavor = "unflavored"
        },
        new Product
        {
            Id = "himalaya-sun-protect-spf30",
            Name = "Himalaya Sun Protect Lip Balm SPF 30 — Unflavoured",
            Color = "#EADFC0",
            Ingredients = new[] { "SPF 30", "Sunflower seed oil", "Grapeseed oil", "Vitamin E" },
            Benefits = new[] { "Shields chapped lips from UVA/UVB rays", "No tint, unscented", "Water-resistant, all-day wear" },
            Price = 150.00m,
            LipType = "chapped",
            Spf = true,
            Tint = false,
            Flavor = "unflavored"
        },
        new Product
        {
            Id = "himalaya-vanilla-lip-care",
            Name = "Himalaya Natural Soft Vanilla Lip Care — Vanilla Flavour",
            Color = "#EFDFC4",
            Ingredients = new[] { "Shea butter", "Almond oil", "Vitamin E" },
            Benefits = new[] { "Soothing repair for chapped lips", "Soft vanilla fragrance", "No SPF, no tint" },
            Price = 210.00m,
            LipType = "chapped",
            Spf = false,
            Tint = false,
            Flavor = "vanilla"
        },
        new Product
        {
            Id = "himalaya-cocoa-butter-lip-care",
            Name = "Himalaya Rich Cocoa Butter Lip Care — Chocolate Flavour",
            Color = "#7A5236",
            Ingredients = new[] { "Cocoa butter", "Shea butter", "Vitamin E" },
            Benefits = new[] { "Rich, herbal hydration for normal lips", "Deep cocoa fragrance", "No SPF, no tint" },
            Price = 210.00m,
            LipType = "normal",
            Spf = false,
            Tint = false,
            Flavor = "chocolate"
        },
        new Product
        {
            Id = "himalaya-strawberry-shine",
            Name = "Himalaya Strawberry Shine Lip Care — Strawberry Flavour",
            Color = "#E6899A",
            Ingredients = new[] { "Shea butter", "Almond oil", "Vitamin E" },
            Benefits = new[] { "Light strawberry shine for chapped lips", "No SPF, no tint", "Gentle herbal formula" },
            Price = 199.00m,
            LipType = "chapped",
            Spf = false,
            Tint = false,
            Flavor = "strawberry"
        },
    };
}
