using SmartDiningSystem.Domain.Entities;
using SmartDiningSystem.Domain.Enums;

namespace SmartDiningSystem.Infrastructure.Data.Seed;

public static class IraqiDemoDataBuilder
{
    // Shared rendering parameters so every Unsplash image loads fast, format-optimized and
    // cropped instead of serving a multi-megabyte original. All ids below were verified to
    // return HTTP 200 and to match their dish/subject.
    private const string ImageRenderParameters = "?auto=format&fit=crop&w=800&q=80";

    // Default seating photo reused for generated demo tables.
    public const string TableImageUrl =
        "https://images.unsplash.com/photo-1562050147-fda1cc9a6378?auto=format&fit=crop&w=800&q=80";

    private static string Img(string unsplashPhotoId) =>
        $"https://images.unsplash.com/photo-{unsplashPhotoId}{ImageRenderParameters}";

    public static IReadOnlyList<SeedOwnerDefinition> GetMenuOwners()
    {
        return new[]
        {
            // 1) Abu Nawas — historic riverside restaurant on Abu Nawas St, famous for
            //    Iraqi kebabs, grilled meats and meze.
            new SeedOwnerDefinition(
                Guid.Parse("11111111-1234-1111-1111-111111111111"),
                "أحمد البغدادي",
                "ahmed_baghdadi",
                "9647700000001",
                Guid.Parse("21111111-1234-1111-1111-111111111111"),
                "مطعم أبو نواس",
                "مطعم بغدادي عريق على ضفاف دجلة - كباب ومشاوي ومقبلات عراقية",
                "بغداد، الرصافة، شارع أبو نواس",
                "9647700000001",
                33.3135,
                44.4115,
                Img("1555939594-58d7cb561ad1"),
                GenerateGrillsCategories()
            ),
            // 2) Al-Khulafa — known for dolma and traditional Iraqi stews.
            new SeedOwnerDefinition(
                Guid.Parse("11111111-1234-1111-1111-111111111112"),
                "أم علي",
                "um_ali",
                "9647700000002",
                Guid.Parse("21111111-1234-1111-1111-111111111112"),
                "مطعم الخلفاء",
                "أكلات عراقية تقليدية أصيلة - دولمة وقوزي وبرياني",
                "بغداد، الرصافة، شارع الخلفاء",
                "9647700000002",
                33.3370,
                44.4015,
                Img("1549488344-1f9b8d2bd1f3"),
                GenerateTraditionalCategories()
            ),
            // 3) Zahr El-Laymoun — Lebanese house in Mansour: meze, manakish and pastries.
            new SeedOwnerDefinition(
                Guid.Parse("11111111-1234-1111-1111-111111111113"),
                "محمد التنور",
                "mohammed_t",
                "9647700000003",
                Guid.Parse("21111111-1234-1111-1111-111111111113"),
                "مطعم زهر الليمون",
                "مطبخ لبناني - معجنات ومناقيش ومقبلات طازجة",
                "بغداد، المنصور، شارع الأميرات",
                "9647700000003",
                33.3160,
                44.3370,
                Img("1509440159596-0249088772ff"),
                GenerateBakeryCategories()
            ),
            // 4) Al-Sayyad — Mansour seafood house famous for Tigris fish and masgouf.
            new SeedOwnerDefinition(
                Guid.Parse("11111111-1234-1111-1111-111111111114"),
                "حسن مسكوف",
                "hassan_m",
                "9647700000004",
                Guid.Parse("21111111-1234-1111-1111-111111111114"),
                "مطعم الصياد",
                "أطيب سمك مسكوف وأسماك نهرية طازجة في بغداد",
                "بغداد، المنصور، شارع نادي الصيد",
                "9647700000004",
                33.3120,
                44.3340,
                Img("1580476262798-bddd9f4b7369"),
                GenerateFishCategories()
            ),
            // 5) Al-Tahrir Restaurant & Tea House — Tahrir Square breakfast and tea spot.
            new SeedOwnerDefinition(
                Guid.Parse("11111111-1234-1111-1111-111111111115"),
                "فاطمة",
                "fatima_b",
                "9647700000005",
                Guid.Parse("21111111-1234-1111-1111-111111111115"),
                "مطعم وقهوة التحرير",
                "فطور عراقي تقليدي - قيمر وكاهي وشاي على ساحة التحرير",
                "بغداد، الرصافة، ساحة التحرير",
                "9647700000005",
                33.3080,
                44.4155,
                Img("1525385133512-2f3bdd039054"),
                GenerateBreakfastCategories()
            ),
            // 6) Al-Dimashqi Shawarma — popular Zayouna shawarma destination.
            new SeedOwnerDefinition(
                Guid.Parse("11111111-1234-1111-1111-111111111116"),
                "علي شاورما",
                "ali_shawarma",
                "9647700000006",
                Guid.Parse("21111111-1234-1111-1111-111111111116"),
                "مطعم الشاورما الدمشقي",
                "شاورما لحم ودجاج بالطريقة الشامية الأصيلة",
                "بغداد، زيونة، شارع الربيعي",
                "9647700000006",
                33.3115,
                44.4539,
                Img("1561651823-34feb02250e4"),
                GenerateShawarmaCategories()
            ),
            // 7) Al-Mosuli Broasted — Mansour broasted chicken spot.
            new SeedOwnerDefinition(
                Guid.Parse("11111111-1234-1111-1111-111111111117"),
                "زيد بروستد",
                "zaid_broasted",
                "9647700000007",
                Guid.Parse("21111111-1234-1111-1111-111111111117"),
                "شاورما وبروستد الموصلي",
                "أطيب دجاج بروستد مقرمش مع البطاطا والثومية",
                "بغداد، المنصور، شارع 14 رمضان",
                "9647700000007",
                33.3150,
                44.3380,
                Img("1626645738196-c2a7c87a8f58"),
                GenerateBroastedCategories()
            ),
            // 8) Shawarma 3a Saj — Karrada fast-food saj and snacks.
            new SeedOwnerDefinition(
                Guid.Parse("11111111-1234-1111-1111-111111111118"),
                "عمر صاج",
                "omar_saj",
                "9647700000008",
                Guid.Parse("21111111-1234-1111-1111-111111111118"),
                "شاورما ع صاج",
                "أطباق سريعة، صاج، بيتزا ووجبات خفيفة لذيذة",
                "بغداد، الكرادة خارج، شارع 62",
                "9647700000008",
                33.3060,
                44.4280,
                Img("1593504049359-74330189a345"),
                GenerateFastFoodCategories()
            ),
            // 9) Abu Afif Sweets — well-known sweets shop on 14 Ramadan St, Mansour.
            new SeedOwnerDefinition(
                Guid.Parse("11111111-1234-1111-1111-111111111119"),
                "حسين حلويات",
                "hussein_sweets",
                "9647700000009",
                Guid.Parse("21111111-1234-1111-1111-111111111119"),
                "حلويات أبو عفيف",
                "أشهى الحلويات الشرقية - بقلاوة وزنود الست والبوظة",
                "بغداد، المنصور، شارع 14 رمضان",
                "9647700000009",
                33.3145,
                44.3375,
                Img("1705663106388-6c1c51ff5a8d"),
                GenerateSweetsCategories()
            ),
            // 10) Bait Al Baghdadi — traditional Iraqi house: biryani, qoozi, grills.
            new SeedOwnerDefinition(
                Guid.Parse("11111111-1234-1111-1111-111111111120"),
                "علي العزائم",
                "ali_azaem",
                "9647700000010",
                Guid.Parse("21111111-1234-1111-1111-111111111120"),
                "مطعم بيت البغدادي",
                "أكلات عراقية تراثية - قوزي ومشاوي ودولمة بطعم البيت",
                "بغداد، الكرادة الداخل",
                "9647700000010",
                33.3050,
                44.4200,
                Img("1603894584373-5ac82b2ae398"),
                GenerateGrillsCategories().Concat(GenerateTraditionalCategories()).ToArray()
            )
        };
    }

    private static SeedCategoryDefinition[] GenerateGrillsCategories()
    {
        return new[]
        {
            new SeedCategoryDefinition(Guid.NewGuid(), "مشاوي", "أسياخ المشاوي على الفحم", 1, new[]
            {
                new SeedMenuItemDefinition(Guid.NewGuid(), "كباب لحم عراقي", "كباب لحم ضأن طازج", 12000m, Img("1685798830572-f07ff7635774"), 1),
                new SeedMenuItemDefinition(Guid.NewGuid(), "تكة عجل", "تكة لحم غنم بالبهارات", 14000m, Img("1555939594-58d7cb561ad1"), 2),
                new SeedMenuItemDefinition(Guid.NewGuid(), "معلاك شوي", "معلاك مشوي على الفحم", 10000m, Img("1529193591184-b1d58069ecdd"), 3)
            }),
            new SeedCategoryDefinition(Guid.NewGuid(), "مقبلات", "مقبلات باردة وحارة", 2, new[]
            {
                new SeedMenuItemDefinition(Guid.NewGuid(), "حمص بطحينة", "حمص مع زيت الزيتون وليمون", 3000m, Img("1591299177061-2151e53fcaea"), 1),
                new SeedMenuItemDefinition(Guid.NewGuid(), "جاجيك", "لبن مع الخيار والنعناع", 2500m, Img("1604085804781-04a7d1adba36"), 2)
            })
        };
    }

    private static SeedCategoryDefinition[] GenerateTraditionalCategories()
    {
        return new[]
        {
            new SeedCategoryDefinition(Guid.NewGuid(), "أكلات عراقية", "أطباق عراقية تقليدية غنية", 1, new[]
            {
                new SeedMenuItemDefinition(Guid.NewGuid(), "دولمة", "دولمة مشكلة مع لحم الضلع وورق العنب", 15000m, Img("1549488344-1f9b8d2bd1f3"), 1),
                new SeedMenuItemDefinition(Guid.NewGuid(), "برياني دجاج", "رز برياني مع الدجاج والمكسرات", 12000m, Img("1563379091339-03b21ab4a4f8"), 2),
                new SeedMenuItemDefinition(Guid.NewGuid(), "قوزي غنم", "قوزي لحم غنم مع الرز والشعرية", 18000m, Img("1603894584373-5ac82b2ae398"), 3)
            })
        };
    }

    private static SeedCategoryDefinition[] GenerateFishCategories()
    {
        return new[]
        {
            new SeedCategoryDefinition(Guid.NewGuid(), "أسماك", "أسماك نهرية مشوية", 1, new[]
            {
                new SeedMenuItemDefinition(Guid.NewGuid(), "مسكوف عراقي", "سمك كارب مشوي على الحطب ببطء", 25000m, Img("1580476262798-bddd9f4b7369"), 1),
                new SeedMenuItemDefinition(Guid.NewGuid(), "سمك زبيدي قلي", "سمك زبيدي بحري مقلي مع الخبز", 18000m, Img("1519708227418-c8fd9a32b7a2"), 2)
            })
        };
    }

    private static SeedCategoryDefinition[] GenerateBreakfastCategories()
    {
        return new[]
        {
            new SeedCategoryDefinition(Guid.NewGuid(), "فطورات", "وجبات الصباح العراقية", 1, new[]
            {
                new SeedMenuItemDefinition(Guid.NewGuid(), "قيمر وكاهي", "كاهي عراقي ساخن مع قيمر السدة", 8000m, Img("1692780941737-b928e690fa56"), 1),
                new SeedMenuItemDefinition(Guid.NewGuid(), "مخلمة لحم", "مخلمة لحم غنم مع البيض والطماطة", 6000m, Img("1525385133512-2f3bdd039054"), 2)
            }),
            new SeedCategoryDefinition(Guid.NewGuid(), "مشروبات الصباح", "شاي وحليب", 2, new[]
            {
                new SeedMenuItemDefinition(Guid.NewGuid(), "شاي مهيل", "شاي عراقي مهيل اصلي", 1000m, Img("1683533698664-12ee473e8c9d"), 1)
            })
        };
    }

    private static SeedCategoryDefinition[] GenerateShawarmaCategories()
    {
        return new[]
        {
            new SeedCategoryDefinition(Guid.NewGuid(), "شاورما", "شاورما دجاج ولحم", 1, new[]
            {
                new SeedMenuItemDefinition(Guid.NewGuid(), "لفة كص لحم", "لفة شاورما لحم بخبز الصاج", 4000m, Img("1561651823-34feb02250e4"), 1),
                new SeedMenuItemDefinition(Guid.NewGuid(), "لفة كص دجاج", "لفة شاورما دجاج مع المايونيز", 3500m, Img("1528735602780-2552fd46c7af"), 2)
            })
        };
    }

    private static SeedCategoryDefinition[] GenerateBroastedCategories()
    {
        return new[]
        {
            new SeedCategoryDefinition(Guid.NewGuid(), "بروستد", "وجبات دجاج مقرمش", 1, new[]
            {
                new SeedMenuItemDefinition(Guid.NewGuid(), "وجبة بروستد 4 قطع", "دجاج بروستد مقرمش مع البطاطا والثومية", 10000m, Img("1626645738196-c2a7c87a8f58"), 1),
                new SeedMenuItemDefinition(Guid.NewGuid(), "وجبة بروستد 8 قطع", "دجاج بروستد عائلي سبايسي", 18000m, Img("1626645738196-c2a7c87a8f58"), 2)
            })
        };
    }

    private static SeedCategoryDefinition[] GenerateFastFoodCategories()
    {
        return new[]
        {
            new SeedCategoryDefinition(Guid.NewGuid(), "صاج وساندويشات", "وجبات سريعة ومقرمشة", 1, new[]
            {
                new SeedMenuItemDefinition(Guid.NewGuid(), "صاج دجاج ماريا", "صاج دجاج مع صلصات خاصة وجبن", 5000m, Img("1593504049359-74330189a345"), 1),
                new SeedMenuItemDefinition(Guid.NewGuid(), "بيتزا بيبروني", "بيتزا إيطالية بلمسة عراقية", 10000m, Img("1604382354936-07c5d9983bd3"), 2)
            })
        };
    }

    private static SeedCategoryDefinition[] GenerateSweetsCategories()
    {
        return new[]
        {
            new SeedCategoryDefinition(Guid.NewGuid(), "حلويات", "حلويات شرقية وموطا", 1, new[]
            {
                new SeedMenuItemDefinition(Guid.NewGuid(), "بقلاوة بالفستق", "بقلاوة عراقية دهن حر", 12000m, Img("1705663106388-6c1c51ff5a8d"), 1),
                new SeedMenuItemDefinition(Guid.NewGuid(), "زنود الست", "زنود الست محشية بالقشطة", 8000m, Img("1617806501553-d3a6a3a7b227"), 2),
                new SeedMenuItemDefinition(Guid.NewGuid(), "موطا عربية", "موطا بالفسقتق الحلبي", 3000m, Img("1598110750624-207050c4f28c"), 3)
            })
        };
    }

    private static SeedCategoryDefinition[] GenerateBakeryCategories()
    {
        return new[]
        {
            new SeedCategoryDefinition(Guid.NewGuid(), "معجنات", "معجنات وخبز حار", 1, new[]
            {
                new SeedMenuItemDefinition(Guid.NewGuid(), "لحم بعجين", "لحم بعجين حار ومقرمش", 1500m, Img("1509440159596-0249088772ff"), 1),
                new SeedMenuItemDefinition(Guid.NewGuid(), "صمون عراقي", "صمون حار ومقرمش من التنور", 500m, Img("1521791697570-e1f13d0b81d0"), 2)
            })
        };
    }
}

public sealed record SeedOwnerDefinition(
    Guid OwnerId,
    string OwnerName,
    string OwnerUsername,
    string OwnerPhoneNumber,
    Guid RestaurantId,
    string RestaurantName,
    string RestaurantDescription,
    string RestaurantAddress,
    string RestaurantPhoneNumber,
    double Latitude,
    double Longitude,
    string ImageUrl,
    IReadOnlyList<SeedCategoryDefinition> Categories);

public sealed record SeedCategoryDefinition(
    Guid CategoryId,
    string Name,
    string? Description,
    int DisplayOrder,
    IReadOnlyList<SeedMenuItemDefinition> Items);

public sealed record SeedMenuItemDefinition(
    Guid MenuItemId,
    string Name,
    string? Description,
    decimal Price,
    string ImageUrl,
    int DisplayOrder);
